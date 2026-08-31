# 外网可访问演示：基础件必须先绿

> 目标：公网打开 Console，悬浮窗能用自然语言办事，**不允许** MySQL / Redis / Rabbit / LLM 等基础依赖现场报错。  
> 本机三进程适合内网联调；**上外网必须把依赖和网关一次配齐。**

---

## 1. 结论（先看这）

| 组件 | 外网演示是否必须健康 | 挂了会怎样 |
|------|----------------------|------------|
| **MySQL（业务库）** | 必须 | Host 起不来或接口全挂，Agent 调不到真数据 |
| **MySQL（日志库）** | 必须（若 Host 配置了 SysLogDb） | Host 启动/写日志失败 |
| **Redis** | 必须（当前 Host 默认启用） | Host 缓存/登录相关易炸 |
| **RabbitMQ** | 必须（当前 Host 接了 EventBus） | Host 启动或发消息失败 |
| **LLM（Agent 对话）** | 必须 | 聊天无回复 / 规划失败 |
| **PostgreSQL + 向量 / Embedding** | 建议有；可先不做知识演示 | 知识问答空/报错；**不影响库存工具** |
| Brain / Integration | 本演示不需要 | — |

一句话：**上外网 = 基础设施先全绿，再暴露端口；不要指望 Stub 撑公网演示。**

---

## 2. 推荐公网拓扑（一个域名）

```
用户浏览器
   https://demo.你的域名
        │
     Nginx（或云负载均衡）
        ├─ /              → Console 静态资源（pnpm build）
        ├─ /api/          → Host.API:8080   （注意保留 /api/console 路径约定）
        └─ /agent-api/    → Agent.Host:5002 （去掉前缀转 /api/agent/...）
```

同域反代后：

- 浏览器无跨域问题  
- Console 生产环境：`VITE_APP_BASE_API=/api`，`VITE_APP_AGENT_API=/agent-api`  
- **不要**把 `:5295` / `:5002` 直接映射到公网（缺鉴权、易被扫）

---

## 3. 上线前检查清单（全部打勾再开公网）

### 基础设施

- [ ] MySQL 业务库可连，账号密码与 Host 一致，库已跑过业务脚本/迁移  
- [ ] MySQL 日志库可连  
- [ ] Redis `PING` 通，密码与 Host 一致  
- [ ] RabbitMQ 可连，虚拟主机/账号正确  
- [ ] （可选）Postgres `nxai_agent` + `agent_audit` / `agent_knowledge_*` 脚本已执行  

### 应用

- [ ] Host 本机/内网：`GET /health` 或关键登录接口 200  
- [ ] Agent：`GET http://内网:5002/health` → ok  
- [ ] Agent：`POST /api/agent/llm/probe` → ok（LLM 真通）  
- [ ] Console `pnpm build`，用生产 env 指向相对路径 `/api`、`/agent-api`  
- [ ] 已执行 `docs/sql/agent_console_menu.mysql.sql`，演示账号有菜单权限  
- [ ] 演示用真实 SKU/库存已备好（别靠 Stub 数字）  

### 安全（公网最低限度）

- [ ] 仅 80/443 对外开放；Host/Agent/DB/Redis/Rabbit **不对公网**  
- [ ] HTTPS 证书有效  
- [ ] 演示账号强密码；演示完可关站或改密  
- [ ] Agent 当前中间件层偏开放 → **必须挂在反代后**，勿单独暴露  
- [ ] JWT 密钥不要用仓库默认值（Host `JWT:SymmetricSecurityKey`）  

---

## 4. Nginx 示例（按路径改 upstream）

```nginx
server {
    listen 443 ssl;
    server_name demo.example.com;
    # ssl_certificate ...;

    root /var/www/nxai-console;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }

    # 与本地 Vite 一致：/api → Host 的 /api/console
    location /api/ {
        proxy_pass http://127.0.0.1:8080/api/console/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header Authorization $http_authorization;
        proxy_read_timeout 120s;
    }

    # /agent-api/api/agent/chat → http://127.0.0.1:5002/api/agent/chat
    location /agent-api/ {
        proxy_pass http://127.0.0.1:5002/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header Authorization $http_authorization;
        proxy_read_timeout 180s;
    }
}
```

> Host 若容器映射为 8080，按实际上游改；本地调试仍是 5295。

Console 构建：

```bash
cd client
# .env.production 已含 VITE_APP_BASE_API=/api 与 VITE_APP_AGENT_API=/agent-api
pnpm build
# dist/ 拷到 Nginx root
```

---

## 5. 依赖怎么部署才「不能报错」

### 方案 A：服务器上已有 MySQL/Redis/Rabbit（常见）

- Host / Agent 用 **环境变量或 appsettings.Production.json** 指向这些实例（勿用 `127.0.0.1` 指错机器）  
- Docker 跑 Host/Agent 时，连宿主机服务用 `host.docker.internal` 或内网 IP（见根目录 `.env.example`）  
- 上线前在**同一台跑 Host 的机器**上用连接串测：`mysql` / `redis-cli` / Rabbit 管理台  

### 方案 B：本机/演示机用 Compose **一键**起基础件

仓库根目录执行：

```powershell
powershell -File deploy/start-infra.ps1
```

会拉起 **MySQL + Redis + RabbitMQ + Postgres(pgvector)**，并打印给 Host/Agent 用的连接串。  

- 停止：`powershell -File deploy/start-infra.ps1 -Down`  
- 状态：`powershell -File deploy/start-infra.ps1 -Status`  
- 密码：`deploy/.env.infra`（首次从 `.env.infra.example` 复制）  

**先等脚本显示 healthy，再启 Host。** MySQL 空库需自行导入业务脚本/跑迁移。

### Agent 配置注意

- `Agent__HostApi__BaseUrl` 必须是 Agent 容器/进程能访问的 Host 地址（内网 `http://host-api:8080` 或 `http://127.0.0.1:8080`），**不是**公网域名（除非走回环）  
- LLM Endpoint 必须是演示机出网可达的地址；内网 LLM 要保证路由通  
- 公网演示建议：`FallbackToStub=false`（或接受「假数据」就别对客户说是真库存）  

---

## 6. 上线当天 5 分钟预检

在**演示服务器**执行：

```powershell
powershell -File scripts/demo/preflight-public.ps1 `
  -HostBase http://127.0.0.1:8080 `
  -AgentBase http://127.0.0.1:5002
```

全部 PASS 再开域名给外部。任一项 FAIL → **先修依赖，不要硬开公网。**

---

## 7. 和「内网三进程演示」的差别

| | 内网联调 | 外网演示 |
|--|----------|----------|
| 依赖 | 可临时 Stub | **必须真通** |
| 入口 | localhost:3000 | HTTPS 域名 + Nginx |
| 端口 | 5295/5002 直连 | 仅 443，后端只监听本机 |
| 知识库 | 可跳过 | 要演示售后则 PG+Embedding 也要通 |

---

## 8. 演示话术（外网版）

仍用：

1. 「设备进水怎么办？」→ 知识  
2. 「查一下 {真实SKU} 库存」→ 工具打 Host → **真库数据**  

开场加一句：后台与 Agent 经统一网关访问，业务数据在现有中台，助手不直连数据库。
