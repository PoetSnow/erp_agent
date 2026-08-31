# Agent 演示指南（最小可跑）

> 目标：**用自然语言办事**（查库存等）+ 后台悬浮窗能看对话，架子能讲清落地场景。  
> **不推荐**一上来 Docker 三件套——依赖多、排障慢。演示用本机三进程即可。

---

## 你要展示什么（3 分钟话术）

| 场景 | 用户说 | 系统走什么 | 你强调什么 |
|------|--------|------------|------------|
| 知识 | 「设备进水怎么办？」 | 知识车道 → 知识库 | 不瞎调库存接口 |
| 办事 | 「查一下 NX100 库存」 | 办事车道 → 能力/工具 → Host API | 自然语言操作业务数据 |
| 失败 | Host 挂了或无权限 | 固定话术 / Stub 兜底 | 失败不编数字（有结果裁定） |

主线一句：**大模型编排，业务系统出事实。**

---

## 启动（三窗口）

### 0. 前置（一次性）

- 本机已有 **MySQL**（Host 业务库），连接串与 `NXAI.Host.API` 一致  
- Agent 能访问的 **LLM**（见 `Agent.Host/appsettings.Development.json` 里 `Agent:Llm`）  
- （可选）PostgreSQL + pgvector：知识库向量检索；没有也能演示**办事工具**（库存）  
- Console 菜单已执行：`docs/sql/agent_console_menu.mysql.sql`，并重新登录  

### 1. 业务 Host（固定端口 5295）

```powershell
dotnet run --project src/NXAI.Host.API --launch-profile http
```

### 2. Agent（固定端口 5002）

```powershell
dotnet run --project src/Services/NXAI.Agent.Host --launch-profile http
```

确认：浏览器打开 `http://localhost:5002/health` 返回 ok。

### 3. Console 前台

```powershell
cd client
pnpm install   # 首次
pnpm dev
```

打开 `http://localhost:3000`，登录后台 → 右下角 **智能助手**，或侧栏「智能助手 / 智能对话」。

> 端口约定：Console 代理 `/api` → Host `:5295`，`/agent-api` → Agent `:5002`（见 `client/.env.development`）。  
> **不要用 Aspire 动态端口做这场 Console 演示**（端口会对不上）；Aspire 仅适合单独看 Host+Agent Trace。

---

## 演示脚本（建议按序）

1. **知识（分流）**  
   - 输入：`设备进水怎么办？`  
   - 期望：政策/售后类回答，气泡 meta 里意图偏知识，**不应**出现查库存工具成功。  

2. **办事（工具 → 数据）**  
   - 输入：`查一下 NX100 还有多少库存`（换成你们库里真实有的品名/SKU 更好）  
   - 期望：出现 `products.search` → `inventory.balances.query`（或业务能力 `inventory.query`）  
   - Host 正常：数字来自业务库；Host 短暂不可用且配置了 `FallbackToStub`：会走演示 Stub，仍能走通编排（说明时诚实说「Stub 兜底」）。  

3. **运营面（可选）**  
   - 菜单「知识库」上传一篇售后 FAQ，再问相关问题。  
   - 「会话审计」粘贴会话 Id 查看落库/内存审计。  

---

## 数据从哪来

```
用户自然语言
  → Agent 分流 / 规划
  → Capability 调 Host Console API（Authorization 转发登录 JWT）
  → MySQL 业务数据
```

- **真实落地感**：Host + MySQL 必须通，用真实 SKU。  
- **架子能跑**：`EnableStubTools` + `FallbackToStub` 已开，Host 挂了仍能演示「会调工具」的链路（数字是演示数据）。

---

## 不要做什么（保持简单）

| 别做 | 原因 |
|------|------|
| Docker 一次打 Host+Agent+Console+MySQL+PG+LLM | 排障成本高，演示时间会被吃掉 |
| 现场改车道关键词表 | 演示重点是工具与边界，不是调词 |
| 吹「报告是大模型生成」 | 诊测报告不是这条演示线 |

---

## 出问题速查

| 现象 | 处理 |
|------|------|
| 悬浮窗连不上 | Agent 是否在 5002；Console 是否重启过（读新 `.env`） |
| 办事一直失败 / 401 | 是否已登录 Console；Token 是否带到 Agent；Host 权限 |
| 知识没内容 | pgvector / Embedding 未配；先演示库存工具 |
| 只会闲聊 | LLM 不通 → 检查 Development 里 Endpoint；或看 Agent 日志 |

---

## 一键提示脚本

仓库提供：

```powershell
powershell -File scripts/demo/start-agent-demo.ps1
```

会检查端口并打印上述启动命令（可选自动开两个 `dotnet run` 窗口）。

---

## 外网可访问

基础件（MySQL / Redis / Rabbit / LLM）**必须先全绿**，再经 Nginx 同域反代。  
见 [agent-demo-public.md](./agent-demo-public.md) 与：

```powershell
powershell -File scripts/demo/preflight-public.ps1 -HostBase http://127.0.0.1:8080 -AgentBase http://127.0.0.1:5002
```
