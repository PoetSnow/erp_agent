# Agent 分层演进 · Phase 1 配置结构草图

> 目标：把「Capability ≈ API」拆成 **Business Capability / Tool / Workflow** 三层。  
> 原则：**不推倒 Runtime**；Planner 先只面对业务能力；HTTP 细节进 Tool；固定多步进 Workflow。  
> 状态：设计底稿，供对齐后再改代码。

相关现状：[capability-standard.md](./capability-standard.md)、[enterprise-agent.md](./enterprise-agent.md)

---

## 1. 目标调用链（Phase 1 结束后）

```
用户问句
  → Retrieve Business Capabilities（TopK，不是 1000 API）
  → Planner 决策：activate_capability | clarify | confirm | finish
       │
       ├─ 若 Capability 绑定单个 Tool → 直接 Execute Tool
       ├─ 若 Capability 绑定 Workflow → Workflow Engine 按步骤调 Tools
       └─ Knowledge（并列，开关控制）→ 注入或 knowledge 类 Capability
  → Authorize / Audit（仍在 Runtime）
```

对比现在：

```
Planner 直接选 API 级 Capability → HTTP
```

---

## 2. 三层职责

| 层 | 给谁看 | 数量级 | 含什么 | 不含什么 |
|----|--------|--------|--------|----------|
| **Business Capability** | 用户说法 / Planner | 几十～两百 | 业务目标、语义、权限、风险、入口类型 | URL、Method、字段映射细节 |
| **Tool** | 执行器 / OpenAPI 生成 | 可到数千 | Http、参数 Schema、Adapter、Auth | 「用户想干什么」的文案 |
| **Workflow** | Workflow Runtime | 按需 | 有序步骤、输入输出映射、失败策略 | LLM 临场发挥的随意组合 |

Knowledge 仍是并列通道，不塞进 Tool 海。

---

## 3. 配置结构草图

### 3.1 Tool（技术能力）

```jsonc
{
  "Code": "host.products.search",
  "Name": "产品检索",
  "Description": "按品名/SKU 搜索产品，返回 productId 列表",
  "Source": "openapi",              // manual | openapi | stub
  "Enabled": true,
  "Parameters": [
    { "Name": "keyword", "Type": "string", "Required": true, "Description": "品名或 SKU" }
  ],
  "Http": {
    "Adapter": "host",
    "Method": "GET",
    "Path": "/api/products",
    "AuthProfile": "forward-caller",
    "Query": { "keyword": "{{keyword}}" }
  }
}
```

字段来源（从现有 `AgentCapabilityDefinition` 迁出）：

| 现字段 | 迁到 |
|--------|------|
| `Http` | Tool.Http |
| `Parameters`（偏 API） | Tool.Parameters |
| 技术向 Description | Tool.Description |
| Stub 实现名 | Tool.Code + Source=stub |

### 3.2 Business Capability（业务能力）

```jsonc
{
  "Code": "inventory.query",
  "Name": "库存查询",
  "Description": "按品名或 SKU 查询现存/预留数量",
  "WhenToUse": "用户要查某个商品还剩多少、库存够不够",
  "Domain": "inventory",
  "Tags": ["库存", "现存", "SKU"],
  "Aliases": ["查库存", "库存多少"],
  "Risk": "read",
  "Permissions": ["agent.inventory.read"],
  "ConfirmRequired": false,
  "Enabled": true,

  // 入口：二选一（Phase 1 允许先只支持一种）
  "Entry": {
    "Kind": "workflow",              // tool | workflow
    "Target": "wf.inventory.query.by_keyword"
  }
}
```

单 Tool 直绑示例：

```jsonc
"Entry": { "Kind": "tool", "Target": "host.order.fulfillment.query" }
```

字段来源：

| 现字段 | 迁到 |
|--------|------|
| Code/Name/Description/WhenToUse/Domain/Tags/Aliases | Business Capability（语义层） |
| Risk / Permissions / ConfirmRequired | Business Capability（治理挂在业务入口） |
| RelatedCodes | **废弃为检索扩展主手段**；固定编排改 Workflow；可选保留 `SuggestCapabilityCodes` 作弱提示 |
| IntentCode | 可保留在 Capability，供统计 |

**Planner 的 tools_json 只序列化 Business Capability**，不再带 Path/Method。

### 3.3 Workflow（声明式编排）

```jsonc
{
  "Code": "wf.inventory.query.by_keyword",
  "Name": "按关键字查库存",
  "Input": [
    { "Name": "keyword", "Type": "string", "Required": true }
  ],
  "Steps": [
    {
      "Id": "s1",
      "Tool": "host.products.search",
      "Arguments": { "keyword": "{{input.keyword}}" },
      "Assign": { "productId": "{{result.items[0].id}}" },
      "OnEmpty": "clarify"           // clarify | fail | continue
    },
    {
      "Id": "s2",
      "Tool": "host.inventory.balances.query",
      "Arguments": { "productId": "{{vars.productId}}" },
      "Assign": { "balances": "{{result}}" }
    }
  ],
  "Output": {
    "SummaryFrom": "s2"
  }
}
```

说明：

- **不是** C# 里写死产品→库存；步骤在配置里，业务变更改 Workflow。  
- Planner **不逐步选** `products.search`；只 `activate inventory.query`。  
- `RelatedCodes` 的历史职责由 Workflow 正式接管。

---

## 4. 现有目录迁移映射（示例）

| 现在 Code（API 味） | Phase 1 之后 |
|---------------------|--------------|
| `products.search` | Tool: `host.products.search`；一般 **不再**单独作为 Business Capability（除非「只查产品主档」是独立业务） |
| `materials.search` | Tool: `host.materials.search` |
| `inventory.balances.query` | Tool: `host.inventory.balances.query` |
| （新） | Business: `inventory.query` → Workflow `wf.inventory.query.by_keyword` |
| `order.fulfillment.query` | Business: `order.track` → Entry.tool = 原 HTTP Tool |
| `alert.low_stock.list` | Business: `alert.low_stock` → Entry.tool |
| `knowledge.search` | Business: `knowledge.ask` → Entry.tool（或 Runtime 旁路 Knowledge，二选一保持简单） |

兼容期策略（推荐）：

1. 保留旧 `Capabilities[]` 仍可跑（Adapter：每条 API Capability 自动视为 `Entry.Kind=tool` 的薄封装）。  
2. 新增 `Tools[]` / `Workflows[]` / `BusinessCapabilities[]`。  
3. 特征开关：`Agent:Catalog:Mode = legacy | layered`。  
4. `legacy`：行为与今天一致；`layered`：Planner 只看 BusinessCapabilities。

---

## 5. Runtime 改动面（Phase 1 最小）

| 组件 | 改什么 | 先不改什么 |
|------|--------|------------|
| 检索 | 对 Business Capability 做 TopK | 向量替换词法检索 |
| Planner Prompt | action 增加 `activate`（或继续 `call_tool` 但 code=业务码） | 大改 Reply |
| 执行 | `activate` → 查 Entry → Tool 或 Workflow | 完整可视化流程引擎 |
| Workflow 执行器 | 线性步骤 + 简单 `{{vars}}` 映射即可 | 条件分支、并行、补偿事务 |
| Policy | 仍按 Business Capability.Permissions | 按 Tool 再拆一套权限（可后期） |
| Audit | 记录 capability + workflow + 各 tool 调用 | — |

Planner 动作建议（二选一，推荐 B 迁移成本低）：

- **A**：新动作 `activate` + `capability`  
- **B**：仍用 `call_tool`，但 `tool` 填的是 **Business Capability Code**（执行层解析 Entry）

Phase 1 推荐 **B**，少改 Prompt 协议。

---

## 6. 配置减少怎么落地（对应你关心的点）

```
OpenAPI/Swagger
    → 生成 Tools（URL/Method/参数）
    → 人工只维护 Business Capabilities + 少量 Workflows
```

人工维护清单（应越来越短）：

- 业务能力语义（WhenToUse / Tags）  
- 权限 / 风险 / 确认  
- Workflow 步骤与字段映射  

不再人工维护：每个 REST 的重复业务文案副本。

---

## 7. Phase 1 完成定义（可验收）

1. 配置中能区分 `Tools` / `BusinessCapabilities` / `Workflows`（或等价类）。  
2. `Catalog:Mode=layered` 时，打进 Planner 的只有业务能力（无 Path）。  
3. `inventory.query` 经 Workflow 跑通「搜索产品 → 查余额」（可用 Stub）。  
4. 旧 `legacy` 模式回归：现有 Chat 库存类用例不挂。  
5. Knowledge 开关行为不变（关=不检索，不回退词法）。

---

## 8. 刻意不做（本阶段）

- 不上完整 BPM / 可视化流程平台  
- 不把所有 Capability 强行改成 Workflow  
- 不开放自由外网爬取  
- 不推倒 Intent/Planner/Authorize/Execute 状态机  

---

## 9. 建议的下一步实现顺序

1. 定协议：采用 Planner **B**（`call_tool` = 业务码）还是 **A**（`activate`）。  
2. 加选项与模型：`AgentToolDefinition` / `AgentBusinessCapabilityDefinition` / `AgentWorkflowDefinition`。  
3. 兼容加载器：`legacy` 从现 `Capabilities` 投影。  
4. 实现线性 `WorkflowExecutor`。  
5. 试点 `inventory.query` + 两个 host/stub Tools。  
6. 再改文档 `capability-standard.md` 为「分层标准」。

---

## 10. 已确认决策（2026-08-07）

| # | 议题 | 结论 |
|---|------|------|
| 1 | Planner 协议 | **B**：仍用 `call_tool`，`tool` = **Business Capability Code**；执行层解析 Entry |
| 2 | 权限 | Phase 1 **只校验 Business Capability.Permissions**（入口级 AND）。Tool 级不再单独 AND，避免双层扯皮；下游仍靠 `Http.AuthProfile` |
| 3 | knowledge.search | **保留为 Business Capability**（可与 AutoRetrieve 并存） |

实现开关：`Agent:Catalog:Mode = legacy | layered`（默认 `legacy` 保兼容；试点改 `layered`）。
