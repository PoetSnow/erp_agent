# NXAI Enterprise Agent

按分层实现：Identity / Context / Runtime / Capability / Tooling / Policy / Integration / Knowledge / Audit。

## Console 集成

- Vue 后台：`client/` 经 Vite 代理 `VITE_APP_AGENT_API` → 本服务（默认 `http://localhost:5002`）。
- 悬浮窗 + 菜单页：智能对话 / 知识库 / 会话审计 / LLM 运行时。
- 菜单 SQL：`docs/sql/agent_console_menu.mysql.sql`（执行后重新登录）。
- 请求自动带 Console JWT；办事时 Capability 可 `forward-caller` 调 Host。

## 最小演示（推荐）

见仓库根文档 [docs/agent-demo.md](../../../docs/agent-demo.md)：Host `:5295` + Agent `:5002` + `client` `pnpm dev`，用自然语言查库存/问售后。  
不要用 Aspire 动态端口做 Console 联调。

## 启动

```bash
dotnet run --project src/Services/NXAI.Agent.Host
```

- http://localhost:5002/swagger  
- `GET /api/agent/capabilities`  
- `GET /api/agent/llm`  

## 对话（带身份上下文）

```http
POST /api/agent/chat
Authorization: Bearer <可选-企业SSO-Token>
Content-Type: application/json

{
  "message": "查库存 物料Id 10086",
  "tenantId": "t001",
  "roles": ["warehouse"],
  "permissionCodes": ["agent.inventory.read"],
  "confirmed": false
}
```

也可把 Token 放在 body 的 `accessToken`。`forward-caller` AuthProfile 会把它转给 Host。

## 鉴权怎么落地（不另搞权限中台）

1. **入口**：企业 SSO Token / 显式 roles + permissionCodes  
2. **Policy**：`RolePermissions` 映射到 Capability.Permission；`DenyByDefault` 生产建议 true  
3. **下游**：Capability.Http.AuthProfile  
   - `forward-caller`：转发用户 Token  
   - `bearer` / `api_key_header`：服务账号或客户 API Key  
   - `none`：内网开放  
4. **Approval**：`ConfirmRequired=true` 时需 `confirmed=true`  
5. **Audit**：每轮对话写入 PostgreSQL 表 `agent_audit_record`（与知识库同连接串 `Agent:Knowledge:ConnectionString`）；未配连接串时回退内存（仅联调）。先执行 `docs/sql/agent_audit.postgresql.sql`。查询：`GET /api/agent/sessions/{sessionId}/audit` 

## 扩展客户 API

在 `Capabilities` 加一条，`Http.Adapter=external` + `BaseUrl` + 对应 `AuthProfiles`，**不发版**。

## 健壮性

- 下游超时 / GET 有限重试  
- 失败可 `FallbackToStub`（仅联调）  
- LLM 20s 超时，失败可回退规则意图  
- 密钥不进日志 URL  

## 编排（高级玩法）

1. 在 `Agent:Capabilities` 按 [Capability 标准](../../docs/capability-standard.md) 注册原子 API（语义 / Domain / Tags / Related / Http）。  
2. `Planner.Retrieval.Enabled=true`：先动态检索 TopK，再交给 LLM Planner。  
3. Runtime 状态机：Retrieve → Plan → Authorize → Execute → Observe。  
4. **不要**写 C# 硬编码多接口流水线；**不要**把全量 Capability 塞进 Planner。

检索预览：`GET /api/agent/capabilities/search?q=查库存`。

## 知识库（向量 / pgvector）

生产路径：上传文件 → 切块 → Embedding HTTP → PostgreSQL，**不维护词库**。

1. 执行 `docs/sql/agent_knowledge_pgvector.sql`  
2. 配置 `Agent:Knowledge:ConnectionString` + `Embedding`  
3. `POST /api/agent/knowledge/upload`（`multipart file`）  
4. `GET /api/agent/knowledge/search?q=...`

说明：[agent-rag-vector.md](../../docs/agent-rag-vector.md)

## Sprint 1：Agent Trace

- ActivitySource：`NXAI.Agent`  
- 开发默认控制台导出；OTLP：`Telemetry:OtlpEndpoint`  
- 路线图：[agent-ops-sprints.md](../../docs/agent-ops-sprints.md)

一次 chat 可见：`agent.chat` → `retrieve` / `plan` / `llm` / `execute` / `integration`。

## Sprint 2：IChatClient

- `IChatClient`（MEAI）+ `ChatCompletionClientAdapter`  
- Planner/Intent/Reply 仍用 `IChatCompletionClient`，业务零改动  
- OTel source：`NXAI.Agent.Llm`

## Prompt 约束

按车道拆分（`Agent:Prompts`）：
- **Knowledge**：`KnowledgeReply*`（仅 RAG 作答）
- **Action**：`Planner*` + `Reply*`（编排 API + 基于 Tool 事实回复）
- **Intent***：仅 Legacy 细粒度分类

粗分流由 Lane Router 完成，Prompt 不再负责「该不该调 API」。  
查看：`GET /api/agent/prompts`。

## Sprint 3：Registry

- `Permissions: string[]`（AND）；兼容单字段 `Permission`
- `domain` / `risk` / `confirmRequired` / `whenToUse` / `relatedCodes`

## Sprint 4：Aspire

```bash
dotnet run --project src/Aspire/NXAI.AppHost --launch-profile http
```

一键：`nxai-host` + `nxai-agent` + Dashboard Trace。说明见 `src/Aspire/NXAI.AppHost/README.md`。
