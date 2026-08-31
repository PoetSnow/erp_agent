# Enterprise Agent · RAG 检索 MVP

> 目标：让 Agent 能基于企业文档回答「政策 / FAQ / 售后 / 营销 / 竞品」类问题。  
> **词法 MVP** 仅验证闭环；**生产请看** [agent-rag-vector.md](./agent-rag-vector.md)（上传 → Embedding → pgvector，不维护词库）。

---

## 1. 当前架构（RAG 相关）

```
                    ┌─────────────────────────────┐
                    │  knowledge/seed/*.md        │
                    │  (启动时加载 / 内置 fallback) │
                    └──────────────┬──────────────┘
                                   │
                    ┌──────────────▼──────────────┐
                    │  FileKnowledgeStore         │
                    │  (IKnowledgeStore)          │
                    └──────────────┬──────────────┘
                                   │
                    ┌──────────────▼──────────────┐
                    │  LexicalKnowledgeRetriever  │
                    │  (IKnowledgeRetriever)      │
                    │  词法打分 TopK + MinScore   │
                    └──────────────┬──────────────┘
                                   │
          ┌────────────────────────┼────────────────────────┐
          │                        │                        │
          ▼                        ▼                        ▼
 AutoRetrieve              knowledge.search           GET /api/agent/
 (每轮 Chat 注入)          (Capability / Tool)        knowledge/search
          │                        │
          └────────────┬───────────┘
                       ▼
              Planner / Reply 提示词
                 {{knowledge}}
```

| 组件 | 职责 |
|------|------|
| `FileKnowledgeStore` | 从 `knowledge/seed` 读 Markdown；无文件时用内置种子 |
| `LexicalKnowledgeRetriever` | 按 query 词法打分，返回 TopK 片段 |
| `KnowledgeSearchTool` | 注册为 `knowledge.search`，供 Planner `call_tool` |
| `AgentOrchestrator` | `AutoRetrieve=true` 时先检索再规划 |
| `AgentKnowledgeController` | 调试：列出文档 / 直接搜 |

**边界不变**：仍不直连 Brain/ERP/Customer DB；业务数据走 Host HTTP；知识走本地/后续向量库。

**演进路径**：`IKnowledgeRetriever` → 换成向量检索（embedding + 向量库）即可，Orchestrator / Planner / Capability 不用改。

---

## 2. 运转流程

### 2.1 Chat（自动 RAG）

```
用户自然语言
    │
    ▼
[可选] Knowledge AutoRetrieve  ──►  TopK 文档片段
    │
    ▼
Capability TopK 检索（工具目录）
    │
    ▼
LLM Planner（带 tools_json + knowledge）
    │
    ├─ call_tool → Authorize → Execute → Observe → 再 Plan …
    ├─ clarify / confirm
    └─ finish
    │
    ▼
Reply LLM（可再带 KnowledgeSummary）
    │
    ▼
Audit + Trace
```

### 2.2 显式搜知识

Planner 也可直接选 `knowledge.search`：

- 入参：`query`（必填）、`domain`（可选）、`topK`
- 权限：`agent.knowledge.read`

### 2.3 调试 API（无需 LLM）

```http
GET /api/agent/knowledge
GET /api/agent/knowledge/search?q=退货&domain=aftersales&topK=3
```

### 2.4 快速验收

1. 启动 `NXAI.Agent.Host`
2. 调搜索接口：`q=7天无理由` → 应命中售后政策
3. Chat：`我们7天无理由退货怎么算？` → 回复应引用知识片段，而不是瞎编库存 API

配置（`appsettings.json` → `Agent:Knowledge`）：

```json
"Knowledge": {
  "Enabled": true,
  "AutoRetrieve": true,
  "TopK": 3,
  "MinScore": 0.08,
  "SeedRelativePath": "knowledge/seed"
}
```

种子文档：`src/Services/NXAI.Agent.Host/knowledge/seed/`  
（售后 / 营销 / 库存 FAQ / 竞品）
