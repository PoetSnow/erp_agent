# 车道路由演进：语义归模型，规则变护栏

> 状态：演进方案（对齐当前代码）  
> 现状：`RuleBasedLaneRouter` 关键词分流；`AgentPromptOptions.LaneRouterSystem` 已写好但未接线。  
> 问题：同义词 / 故障词 / 业务词列表会随场景爆炸，且「有没有业务词」≠「要不要系统做事」。

---

## 1. 目标分工（定死）

| 层 | 职责 | 不负责 |
|----|------|--------|
| **模型（语义理解）** | 判断用户本轮要不要系统**执行业务动作** → `knowledge` / `action` / `chitchat` | 选哪个 API、答业务内容、查库 |
| **规则（安全护栏）** | 失败兜底、低置信降级、少数强制改判、写操作确认 | 维护「进水/蓝牙/库存多少」同义词大表 |
| **下游（已有）** | Knowledge→RAG；Action→能力检索+规划器；结果裁定器禁幻觉 | 再做一遍意图词典 |

一句话：

> **模型负责「像不像要办事」；规则负责「拿不准 / 高风险时不许办事」。**

---

## 2. 目标流水线

```
用户消息
    │
    ▼
① 极薄前置护栏（可选，条数极少）
    · 空消息 → chitchat
    · 纯问候短句 → chitchat（可规则，也可交给模型）
    │
    ▼
② 模型车道分类（主路径）
    · 输入：本轮话 + 最近几轮摘要
    · 输出：{"lane","confidence","reason"}
    · Prompt：已有 LaneRouterSystem（只判车道，不答业务）
    │
    ▼
③ 后置护栏（规则，稳定、可测）
    · 模型失败 / 超时 / JSON 坏 → Knowledge
    · confidence < 阈值（如 0.6）→ Knowledge
    · 命中「强制 Knowledge」护栏 → 降为 Knowledge（即使模型说 Action）
    · （可选）命中「强制 Action」护栏 → 升为 Action（极少数明确句式，慎用）
    │
    ▼
④ 进入现有 Runtime
    Knowledge → RAG → 回复
    Action    → 检索能力 → 规划 → 鉴权 → 执行 → 结果裁定
    Chitchat  → 短回复
```

**默认偏安全不变：** 不确定 → Knowledge（Action 误伤成本更高）。

---

## 3. 规则要「变瘦」，不是「搬家」

### 3.1 应删 / 停增的（现在爆炸的来源）

- `LooksLikeKnowledge` 里的故障词表：进水、摔坏、保修、蓝牙…  
- `LooksLikeAction` 里的业务同义词堆砌：还有多少货、履约进度…  
- 任何「出现业务名词就进某车道」的逻辑  

这些语义交给模型；领域词交给 **知识检索 / 能力检索**，不要塞进分流器。

### 3.2 应保留的护栏（建议 ≤ 15 条量级，按类型而非词典）

| 护栏 | 行为 | 为什么留规则 |
|------|------|----------------|
| 模型不可用 | → Knowledge | 可用性与安全 |
| 低置信 | → Knowledge | 可配置阈值，可观测 |
| 强制 Knowledge | 模型说 Action 也改回 | 挡「描述故障被当成办事」的高危误伤 |
| 写操作确认 | Action 内 Policy 已有 Confirm | 不在分流层堆词 |
| 空能力 / 无权限 | Action 内澄清或拒绝 | 已有权限与结果裁定 |

**强制 Knowledge 护栏怎么写才不爆炸：**  
不要列百个故障词。用**结构条件**，例如：

- 用户在描述状态/症状，且**没有**明确「查/建/改 + 业务对象」的祈使；或  
- 标注集里沉淀的「黄金错例」→ 少量正则/特征（条数由错例驱动，不靠拍脑袋加词）。

强制 Action 护栏原则上**少用或不用**；宁可多进 Knowledge 再澄清。

---

## 4. 分阶段落地（建议按这个做）

### 阶段 A：影子模式（1～2 天可做完）

- 实现 `LlmLaneRouter`（用已有 `LaneRouterSystem` / `CompleteJsonAsync`）。  
- `CompositeLaneRouter`：  
  - **线上仍以规则为准**；  
  - 同时跑模型，把「规则车道 vs 模型车道」打进日志/审计字段。  
- 目的：不改行为，先量化规则有多歪、模型有多稳。

**验收：** 抽 100～200 条真实/构造话术，出分歧表。

### 阶段 B：模型主路径 + 护栏（切换）

- DI：`IAgentLaneRouter` → `GuardedLlmLaneRouter`（模型主判 + 后置护栏）。  
- `RuleBasedLaneRouter` 降级为护栏组件 / 影子对照，**停止往里加词**。  
- 配置项建议：

```text
Agent:LaneRouter:Mode = llm | rules | shadow
Agent:LaneRouter:MinConfidence = 0.6
Agent:LaneRouter:DefaultLane = knowledge
```

**验收：**  
- 「设备进水怎么办」→ Knowledge  
- 「查一下 NX100 库存」→ Action  
- 模型超时 → Knowledge  
- 回归集通过率 ≥ 约定线（如 95%）

### 阶段 C：护栏由「错例」驱动，而不是由产品感觉驱动

- 建**车道黄金集**（每车道 50+；含易混句）。  
- CI：模型+护栏对黄金集跑回归（可与现有 Agent 测试并列）。  
- 线上分歧 / 用户纠正 → 只改 Prompt 或加 1 条护栏，**禁止**回到百词表时代。

### 阶段 D：（可选）小分类模型

若主模型延迟/成本不划算：用同一黄金集蒸馏/微调一个小分类器（只出三分类）。  
护栏逻辑不变。这是优化，不是架构前提。

### 阶段 E：车道变多时（组织协作）

以后若加 `Flow`（跨人流程），仍是**模型多分类 + 护栏**，不要再开一张「流程关键词表」。  
与 [enterprise-agent-org-collaboration.md](./enterprise-agent-org-collaboration.md) 对齐：不确定仍优先 Knowledge / 澄清，不误开流程。

---

## 5. 和现有组件的边界（避免重复劳动）

| 组件 | 继续做什么 | 不要让它再做 |
|------|------------|--------------|
| 车道路由器 | 只输出 Knowledge / Action / Chitchat | 细意图、槽位、选 Tool |
| 旧 `LlmIntentRouter` | Action 内细分类（若还需要）或逐步废弃 | 粗分流 |
| 能力检索 + 规划器 | Action 内选能力、编排 | 判断该不该进 Action |
| 知识检索 | Knowledge 内找依据 | 判断该不该进 Knowledge |
| 结果裁定器 | 工具失败语义 | 意图分类 |

Prompt 里已写清：「粗分流由 Lane Router 完成」——演进后要让这句话变成真的走模型，而不是规则假装分流。

---

## 6. 风险与对策

| 风险 | 对策 |
|------|------|
| 模型偶发把售后当 Action | 后置强制 Knowledge 护栏 + 低置信降级 |
| 模型偶发把「查库存」当 Knowledge | 黄金集回归；必要时极少「强制 Action」；或用户再说一次更清楚 |
| 多一次 LLM 调用的延迟/成本 | 车道分类用小模型/低温度/短 Prompt；可缓存相同句；影子期看 P95 |
| Prompt 漂移 | 黄金集 CI；改 Prompt 必须跑集 |
| 审计说不清 | 落库：`lane`、`lane_source`（llm/guardrail/default）、`reason`、`confidence` |

---

## 7. 推荐的类结构（实现时）

```
IAgentLaneRouter
  ├─ LlmLaneRouter              // 只调模型，解析 JSON
  ├─ LaneGuardrails             // 纯函数：Apply(decision, message) → decision
  ├─ GuardedLlmLaneRouter       // 模型 + 护栏（生产默认）
  ├─ RuleBasedLaneRouter        // 保留：影子对照 / Mode=rules 应急
  └─ ShadowLaneRouter           // 双跑打日志（阶段 A）
```

DI 用 `Agent:LaneRouter:Mode` 切换，避免改代码发版。

---

## 8. 当前结论（给排期）

1. **现在：** 规则分流能扛 MVP，但词表维护必然爆炸——不要再往 `LooksLike*` 加词。  
2. **下一步：** 阶段 A 影子 → 阶段 B 切换；规则只留护栏。  
3. **长期：** 黄金集 + CI；车道扩展（Flow）仍走「模型分类 + 护栏」，不走词典扩表。

**不做的事：** 用更大的规则引擎 / 上百条正则「模拟语义」——那是把技术债换种写法。
