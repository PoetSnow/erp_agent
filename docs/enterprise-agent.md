# 企业 Agent（Enterprise.Agent）

> **目标架构（组织协作）：** 见 [enterprise-agent-org-collaboration.md](./enterprise-agent-org-collaboration.md)  
> **企业级 RAG（理论与演进）：** 见 [enterprise-rag-architecture.md](./enterprise-rag-architecture.md)  
> **下文描述当前已落地的单 Runtime 形态**，是目标架构中 Conversation / Knowledge / Worker 的底盘。

```
Identity → Context → Runtime
                      ↓
               Lane Router（意图分流）
                /              \
         Knowledge            Action
              ↓                  ↓
            RAG              Planner
              ↓                  ↓
            Reply          Capability → API
                                 ↓
                         Tool Result Evaluator
                          /              \
                      成功              失败/空结果
                        ↓                  ↓
                   Reply(LLM)      Clarify/Error（确定性文案，禁幻觉）
```

## 硬边界

- **不**直连 Brain / ERP / 业务库  
- 业务下游只经 **Integration Adapter**（默认 `host` = NXAI.Host；`external` = 客户 API）  
- 权限 = **能力白名单 + 下游再鉴权**，不自建用户中台  

## 分层

| 层 | 职责 |
|----|------|
| Identity | SSO Token 薄解析（claims） |
| Context | UserContext（用户/租户/角色/Token） |
| Runtime | **Lane Router** 分流后：Knowledge=RAG；Action=Retrieve→Plan→Authorize→Execute→Observe |
| Capability | **注册中心**（全量）+ 语义字段 |
| Retrieval | **动态 Tool 检索**（TopK + Related），仅 Action 车道 |
| Tooling | HTTP Executor（单接口执行，不写死流水线） |
| Policy | Permission + Approval |
| Integration | AuthProfile + 超时/重试 |
| Knowledge | RAG（仅 Knowledge 车道 AutoRetrieve） |
| Audit | Trace / 会话审计 |

## 编排原则

**先路由再执行**：用户要求系统做事 → Action；只是提问/描述异常 → Knowledge。  
不确定时默认 **Knowledge**（Action 误伤成本更高）。  
Action 内维护 Capability；Retriever 挑候选，Planner 编排；Evaluator 裁定成败。  
禁止把全量接口塞进每次规划 Prompt；禁止用 Reply Prompt「硬约束」代替分流。  

**演进：** 语义理解归模型、规则变安全护栏（避免关键词表爆炸）→ [agent-lane-router-evolution.md](./agent-lane-router-evolution.md)。

本地一键联调（Aspire）：

```bash
dotnet run --project src/Aspire/NXAI.AppHost --launch-profile http
```

详见 [Capability 标准](./capability-standard.md)、[企业内部 Agent 组织协作形态](./enterprise-agent-org-collaboration.md)、[Host README](../src/Services/NXAI.Agent.Host/README.md)、[AppHost](../src/Aspire/NXAI.AppHost/README.md)、[运维 Sprint](./agent-ops-sprints.md)。
