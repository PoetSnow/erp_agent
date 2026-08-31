# Agent 可运维改造路线（Sprint）

## 总原则

不重写 Semantic Kernel；在现有 Capability / Planner / Policy 上补齐企业运维能力。

| Sprint | 内容 | 产出 | 状态 |
|--------|------|------|------|
| **1** | OpenTelemetry + Agent Trace | 一次 chat 可见完整链路 | **完成** |
| **2** | Microsoft.Extensions.AI + `IChatClient` Adapter | 统一模型接口，不改业务 | **完成** |
| **3** | Capability Registry 增强 | domain / risk / confirm / permission 多码 | **完成** |
| **4** | Aspire | 统一本地开发环境 | **完成** |

---

## Sprint 1 — Agent Trace（本迭代）

### 你能看到什么

一次 `POST /api/agent/chat` 的 Span 树：

```
HTTP POST /api/agent/chat
└─ agent.chat
   ├─ agent.retrieve
   ├─ agent.plan
   │    └─ agent.llm
   ├─ agent.execute
   │    └─ agent.integration
   └─ （多步则重复 retrieve/plan/execute）
```

关键 Tags：`agent.trace_id` / `session_id` / `phase` / `capability` / `llm.model` / `integration.path` …

### 怎么看

1. **开发默认**：`Telemetry:ConsoleExporter=true`，控制台打印 Activity  
2. **OTLP**：配置 `Telemetry:OtlpEndpoint`（如 `http://localhost:4317`）接到 Jaeger / Tempo / Aspire Dashboard  
3. ActivitySource 名：`NXAI.Agent`

```json
"Telemetry": {
  "Enabled": true,
  "ConsoleExporter": true,
  "OtlpEndpoint": ""
}
```

---

## Sprint 2 — IChatClient（已完成）

- 包：`Microsoft.Extensions.AI` 9.10.1  
- `OpenAiCompatibleChatClient` 实现 `IChatClient`（OpenAI 兼容 + Profile 热切换）  
- `ChatCompletionClientAdapter`：业务门面 `IChatCompletionClient` → `IChatClient`  
- Planner / Intent / Reply **零改动**  
- MEAI `UseOpenTelemetry(sourceName: NXAI.Agent.Llm)` + Sprint 1 ActivitySource 并存  

## Sprint 3 — Registry 增强（已完成）

契约示例：

```json
{
  "code": "inventory.balances.query",
  "domain": "inventory",
  "risk": "read",
  "confirmRequired": false,
  "permissions": ["agent.inventory.read"],
  "permission": "agent.inventory.read"
}
```

- `Permissions` 多码 AND 校验（`IsAllowedAll`）
- 旧单字段 `Permission` 仍兼容；启动时 `NormalizeContract`
- `risk` 兼容 low/medium/high → read/write/admin

## Sprint 4 — Aspire（已完成）

```bash
dotnet run --project src/Aspire/NXAI.AppHost --launch-profile http
```

- 编排：`nxai-host` + `nxai-agent`  
- Agent 的 `Agent__HostApi__BaseUrl` 自动指向 Host  
- Trace 进 Aspire Dashboard（`OTEL_EXPORTER_OTLP_*`）  
- 不改变生产部署；详见 [AppHost README](../src/Aspire/NXAI.AppHost/README.md)

---

详见 [enterprise-agent.md](./enterprise-agent.md)、[capability-standard.md](./capability-standard.md)。
