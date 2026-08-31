# 企业内部 Agent 目标架构

> 状态：**架构共识**（定大图与原则，不涉及实现细节）  
> 相关：[enterprise-agent.md](./enterprise-agent.md)（当前单 Runtime）、[agent-layered-catalog-phase1.md](./agent-layered-catalog-phase1.md)

---

## 1. 我们认可以下形态

企业内部 Agent **不是**全能聊天机器人，也 **不是** 多模型自由商量下单。

正确形态是：

> **对话入口 + 知识问答与流程分流 + 流程实例 + 多岗位 Worker + 任务/通知/事件续跑**  
> 有权限边界，能落协作与单据流转，可挂起、可按信号继续。

一句话：

> **LLM 是岗内助手；流程、权限、待办、通知才是公司操作系统。**

---

## 2. 目标架构总图（定稿骨架）

```
                    用户
                     |
              Agent Gateway
                     |
              Conversation Agent
                     |
          -----------------------
          |                     |
      Knowledge             Flow Router
          |                     |
        RAG              Flow Runtime
                                |
                        Flow Instance
                                |
          --------------------------------
          |              |              |
      Sales Worker  Purchase Worker  Service Worker
          |              |              |
       Capability     Capability      Capability
          |              |              |
          API            API            API


          Task Center
          Notification
          Event Bus
          Resume Signal
```

### 2.1 层职责（只定「干什么」，不定「怎么实现」）

| 组件 | 职责 | 不负责 |
|------|------|--------|
| **Agent Gateway** | 统一入口：鉴权、租户、会话、限流、审计入口 | 业务决策、调业务 API |
| **Conversation Agent** | 理解用户意图与上下文；组织对用户的回复；决定走知识还是走流程（或简单直询） | 跨人写单据、替代审批 |
| **Knowledge** | 政策/FAQ/故障等咨询 → RAG → 回答 | 查库存、下采购、建安装单 |
| **Flow Router** | 识别「需要跨步骤/跨人协作」的办事意图 → 选择流程模板、启动或关联 Flow Instance | 岗内具体调哪个 API 的细节堆砌 |
| **Flow Runtime** | 推进流程：节点、分支、挂起、续跑 | 替代岗位权限 |
| **Flow Instance** | 一次办事的持久化状态（进行中 / 已挂起 / 已完成…） | 临时聊天记录本身 |
| **岗位 Worker**（销售/采购/售后…） | 在本岗权限内执行：读数、起草本岗允许的动作、解释结果 | 用发起人身份做其他岗的写操作 |
| **Capability → API** | 经 Integration 调 Host/业务系统（权限随执行人） | 直连库、绕过鉴权 |
| **Task Center** | 跨人待办（谁必须处理什么） | 自动用别人的权限提交单据 |
| **Notification** | 企微等触达负责人/发起人 | 「再开一个闲聊 Agent」 |
| **Event Bus + Resume Signal** | 到货、待办完成、人工点继续等信号 → 驱动流程续跑 / 提醒发起人 | 无协议的多会话拼接 |

### 2.2 三条关键边（避免误解）

1. **简单只读查询可以短路**  
   例如「NX100 还有多少库存」→ Conversation 可直接派 **Sales Worker** 一次查询，**不必**每次都建 Flow Instance。

2. **一跨人、跨权、要等待，必须进 Flow**  
   例如「缺货则安排采购，到货后再报价/通知安装」→ **Flow Router → Flow Instance**；由节点创建 Task、挂起、等信号。

3. **协作总线打回流程，而不是只发消息**  
   Event / Resume Signal 首先作用于 **Flow Instance**；Notification 通知人；人确认或自动策略后再 **Resume**。只有通知、没有实例续跑，流程会断。

---

## 3. 分流原则（Conversation 层）

| 用户意图类型 | 走向 |
|--------------|------|
| 咨询、故障、政策、FAQ、只描述异常 | **Knowledge** |
| 单岗、即时、权限内可完成的查询/本岗操作 | **可直派对应 Worker**（短路径） |
| 多步骤、跨岗位、需等待他人或外部事件 | **Flow Router → Flow Runtime** |
| 无法确定 | **优先 Knowledge**（比误进流程/误调写接口更安全） |

与当前单 Agent 的 Lane（Knowledge | Action）同构，但目标架构里 **「跨人协作」从普通 Action 提升为 Flow**。

---

## 4. 权限与协作铁律

1. **发起人愿望 ≠ 执行人权限**  
   销售 A 可以说「帮我安排采购」；系统只能给采购 B **建待办并通知**，不能用 A 的身份直接提交采购单（除非有正式委派/审批流——属后续扩展，非默认）。

2. **对用户「本轮说完」≠ 流程结束**  
   缺货转采购后：对 A **回复并结束本轮对话体验**；对系统 Flow Instance 为 **挂起（Suspended）**，等待续跑信号。

3. **岗位 Worker 只持本岗 Capability 白名单**  
   销售查库存、采购处理采购待办、售后处理安装——能力与知识域按岗隔离（知识默认 **逻辑域**，非默认一部门一物理向量库）。企业级检索与版本治理见 [enterprise-rag-architecture.md](./enterprise-rag-architecture.md)。

4. **多 Agent = 多岗位 Worker + 流程交接**  
   不是多模型群聊下单。

---

## 5. 标杆场景（用来验收架构是否说得通）

**销售 A：**「给客户张总报价；库存不足则安排采购，并通知售后安装。」

```
Gateway → Conversation Agent
  → Flow Router → 启动 Flow Instance（报价履约类模板）
       → Sales Worker：查库存（A 权限）
       → 库存不足：
            Task Center：采购待办 → 负责人 B
            Notification：企微通知 B
            Flow Instance：挂起（等待到货/待办完成）
            Conversation：回复 A「已转采购，到货后会提醒您继续」
       → （异步）入库 / B 完成待办
            Event Bus → Resume Signal → Flow Instance
            Notification：提醒 A 可继续
       → Resume 后：报价收尾节点 → 售后安装待办 → Service Worker / 通知售后
```

**验收标准（架构级）：** 全程不出现「A 的 Agent 直接开出采购单」；A 有明确挂起回复；到货后能续上，而不是让 A 从头再说一遍还丢上下文。

---

## 6. 与现状的关系

| 现状（单 Runtime） | 目标架构中的位置 |
|--------------------|------------------|
| Lane Router、Knowledge RAG、Planner、Evaluator | 收敛进 **Conversation / Knowledge / 各 Worker 内部** |
| Capability、Workflow、Integration | 仍是 Worker → Capability → API 的底盘 |
| 尚未具备 | Gateway 分层表述、Flow Runtime/Instance、Task/Notification/Event/Resume 协作总线、多岗位 Worker |

演进原则：**先定本图，再分阶段长出 Flow 与 Task；不推倒已跑通的单岗问答与单岗查询。**

---

## 7. 非目标（架构阶段明确不做）

- 实现细节：表结构、API 字段、中间件选型、是否拆微服务  
- 多 Agent 无协议自由辩论、服务账号绕过岗位权限自动采购  
- 一上来按部门拆多套物理向量库（默认逻辑域隔离即可）  

---

## 8. 阶段意图（仅方向，非排期承诺）

1. **定稿本架构**（本文）  
2. 单岗能力继续做稳（知识 / 库存等）  
3. 长出 Flow + Task + 挂起续跑（标杆：缺货转采购）  
4. 接通 Notification（企微）与 Resume  
5. 平台期：组织图、多级审批、SLA  

---

## 9. 文档状态

- **已定：** 总图分层、各层职责、分流原则、权限铁律、标杆场景验收口径。  
- **未定（后续另文）：** 具体流程模板节点清单、对象字段、接口草案、与 NXAI.Host 单据模型映射。
