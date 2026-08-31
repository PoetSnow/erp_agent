# Capability 标准与调度

## 目标

接口规模上来后，**禁止**把全量 Capability 塞进 Planner 的 `tools_json`。

## Action 三层 + 待办任务（连续对话）

```
用户
 → Lane Router
 → [Action]
      ① 若会话有 PendingTask → IPendingTaskDispatcher 按 kind 分发 Handler
      ② 否则 Intent+Entity（LlmTaskPlanner）→ Resolver → Capability
```

### 采购待办状态机（`purchase_create`）

| step | 用户动作 | 系统行为 |
|------|----------|----------|
| `await_confirm` | 「确认/创建草稿」 | 比价（不写单） |
| `await_supplier_price` | 序号 `1` / `供应商Id=… 单价=…` | 补槽；齐了进入最终确认 |
| `await_final_confirm` | 「确认创建」 | 抬升 Confirmed → `purchase.order.create.*` |
| 任意 | 「取消」 | Clear meta + 业务槽（保留 productId） |

**确认语义**：补槽 / 选商 ≠ 写授权。仅 `await_final_confirm` 的 Affirm 可旁路 `ConfirmRequired`。

| 槽位 | 含义 |
|------|------|
| `_pending.kind` | 如 `purchase_create`（可插拔，未来 sales_order / stock_inbound） |
| `_pending.step` | 见上表 |
| `_pending.idempotencyKey` / `_pending.lineIdempotencyKey` | 挂起时生成，同待办复用 |
| `_pending.supplier_candidates` | 比价候选（序号选择） |

扩展：实现 `IPendingTaskHandler` 并 DI 注册即可，不必改 Orchestrator 主循环。

## Capability 标准字段

| 字段 | 用途 |
|------|------|
| `Code` | 稳定唯一码 |
| `Name` / `Description` | 接口语义（人 + Planner） |
| `WhenToUse` | 何时调用（检索强信号） |
| `Domain` | 业务域：inventory / order / alert / purchase … |
| `Tags` / `Aliases` | 检索标签与用户说法（给能力检索，不是 Lane 叠词） |
| `RelatedCodes` | 编排邻居 |
| `Risk` | read / write / admin |
| `Permissions` | Policy 白名单（AND） |
| `ConfirmRequired` | 写操作确认闸门（与 Pending 最终确认对齐） |
| `Parameters` / `Http` | 参数与 Integration 绑定 |

## 权限模型

1. 入口身份：SSO / roles / permissionCodes  
2. 能力白名单：`Capability.Permissions` + `Policy.RolePermissions`  
3. 下游再鉴权：`Http.AuthProfile`  
4. 审批：`ConfirmRequired` → ApprovalGate；对话态最终确认抬升 `_confirmed`

## 后续

### Phase 2 — Workflow Runtime

声明式 workflow：resolve → query_inventory → check_stock → compare → final_confirm → create。

### Phase 3 — Task Center

任务中心、通知、审批流与 Pending 快照持久化。

### 其他

- 向量能力检索  
- 多行采购 / 销售单 Handler  
- 业务能力门面（Product / Inventory / Purchase）包装技术码  
