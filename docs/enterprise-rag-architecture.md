# 企业级 RAG：理论要点与落地架构

> 状态：架构/理论共识稿（指导演进，不绑定具体实现代码）  
> 相关：[enterprise-agent.md](./enterprise-agent.md)、[enterprise-agent-org-collaboration.md](./enterprise-agent-org-collaboration.md)  
> 现状对照：当前 Agent 为「切块 + 向量 TopK + 灌 Prompt」的 MVP；本文描述 **达到企业可用** 所需的能力与分层。

---

## 1. 为什么「能搜到」不等于「企业级」

RAG 的目标不是「向量近邻好看」，而是：

> **在正确的权限与版本约束下，把足够少、足够准的证据交给模型，并能量化是否可靠。**

| 层级 | 解决的问题 | 缺了会怎样 |
|------|------------|------------|
| 基础 MVP | 有知识可答 | 混搜、幻觉、无法审计 |
| **中级（进企业门槛）** | 找得准、噪点少、可评测 | 政策答错、串岗知识、无法改进 |
| **高级（知识治理）** | 对人、对时、对版 | v1/v2 混用、过期政策被引用 |

**与组织架构的关系：** Conversation → Knowledge 通道下，检索必须服从岗位 `knowledgeDomains`、租户与文档 ACL；Flow/Worker 不替代知识治理，但消费其结果。

---

## 2. 企业级 RAG 总览（推荐流水线）

```
用户问句
   ↓
① Query Understanding（改写 / 多查询 / 意图侧写）
   ↓
② 检索约束（Metadata / ACL / 有效版本 / 域）
   ↓
③ 召回 Candidate（Hybrid：向量 + 词法/关键词）
   ↓
④ Rerank（精排，缩小到证据集）
   ↓
⑤ Context Assembly（去重、按文档聚合、引用标注）
   ↓
⑥ Generation（严格依据证据；未覆盖则说未说明）
   ↓
⑦ Evaluation & Feedback（自动指标 + 人工纠错 → 反哺）
```

入库侧另有一条治理链（见 §5），与在线检索正交但必须同时设计。

---

## 3. 中级能力：理论 + 企业如何实现

### 3.1 Chunk 策略（Chunking）

**理论**

- 检索粒度：太碎 → 丢上下文；太大 → 噪声多、小模型 context 爆。
- 好的 chunk = **自包含的最小可回答单元**（尤其 FAQ：问+答应同块或强关联）。
- 常见策略：按标题/段落、滑动窗口+重叠、语义切分、父子索引（Parent-Child：检索小块、注入父块）。

**企业实现要点**

| 做法 | 说明 |
|------|------|
| 按文档类型选策略 | 政策制度：按章节；FAQ：一问一答一块；表格：整表或行级+表头 |
| 保留结构 metadata | `heading_path`、`section`、`doc_type=faq\|policy` |
| 重叠（overlap） | 避免句子被拦腰切断 |
| 与 Embedding 对齐 | 尽量按 **token** 估长度，与模型上下文一致 |
| 禁止只靠「固定 700 字」打天下 | 可配置多策略，按 `doc_type` / `domain` 选择 |

**验收：** 「进水是否保修」类问题，命中块内必须能独立读出结论，不依赖模型脑补相邻块。

---

### 3.2 Metadata 过滤（Constrained Retrieval）

**理论**

向量相似 ≠ 业务可引用。必须先（或同时）用结构化条件缩小宇宙，再算相似度。

典型过滤维度：

- **域 / 岗位**：`domain ∈ Role.knowledgeDomains`
- **租户**：`tenant_id`
- **权限**：用户可见的 `acl` / 密级
- **生命周期**：仅 `published` 且在有效期内
- **版本**：仅 `is_current` 或指定 `version`
- **类型**：`faq` / `policy` / `manual`

**企业实现要点**

```
Search(query, filters={
  domains, tenant_id, status=published,
  effective_at=now, acl ⊇ user
})
→ 再在子集上做向量 / Hybrid
```

- 过滤应在 **SQL/引擎侧** 完成，而不是召回后再丢（浪费、易泄漏）。
- 组织架构中：Conversation/Knowledge 从岗位 RoleCard 注入 `domains`，禁止「全库裸搜」作为默认。

**验收：** 销售岗默认打不到仅售后内部密级文档；过期政策默认不可见。

---

### 3.3 Hybrid Search（混合检索）

**理论**

- **稠密向量**：语义相近（「进水」≈「液体进入机身」）。
- **稀疏/词法**（BM25、关键词、pg_trgm 等）：专有名词、型号、政策条文编号更稳。
- 融合：加权分数、RRF（Reciprocal Rank Fusion）等。

**企业实现要点**

| 通道 | 用途 |
|------|------|
| 向量 | 同义、口语化问法 |
| 词法 | SKU、条款号、「保修12个月」字面 |
| 融合 | TopN 各取若干 → RRF/加权 → 交 Rerank |

不要用「关掉向量改回纯词法」冒充 Hybrid；两条通道应 **并行召回再融合**。

**验收：** 既有「口语故障描述」能命中，也有「精确条款编号」能命中。

---

### 3.4 Rerank（精排）

**理论**

召回保证 **高召回**；精排保证 **高精确**。Cross-Encoder / 专用 Rerank 模型对 (query, passage) 打分，通常显著优于「只按向量距离取 TopK」。

**企业实现要点**

```
Hybrid 召回 Top 50～100
  → Rerank 模型打分
  → 取 Top 3～8 作为证据
  → 再注入 Prompt
```

- 可远程调用 Rerank API，或本地小模型。
- 阈值：`min_rerank_score`；过低则走「知识未命中」而不是硬答。
- 与小上下文模型搭配：精排比「多灌碎片」更重要。

**验收：** 同召回集合下，人工看 Top3 相关率明显高于「纯向量 Top3」。

---

### 3.5 Query Rewrite（查询改写）

**理论**

用户原句常短、指代多、缺领域词。改写用于：

- 补全域词（「进水」→「设备进水 人为损坏 保修」）
- 多查询（原始 + 改写 + 关键词抽取）分别召回再融合
- 指代消解（结合会话：上轮「主机」）

**企业实现要点**

| 模式 | 适用 |
|------|------|
| 规则/词典 | 产品别名、故障同义词（稳、可控） |
| LLM 改写 | 复杂口语（需限制：只扩查询，不编造政策） |
| HyDE 等 | 先假想答案再 Embed（可选，成本高） |

改写结果 **只用于检索**，最终回答仍只依据召回证据（防二次幻觉）。

**验收：** 「设备进水」在无 FAQ 字面时，仍能靠同义扩展命中「人为损坏含进水」块；有 FAQ 时优先命中 FAQ 块。

---

### 3.6 Evaluation（评测）

**理论**

没有评测就没有企业级：无法证明变好还是变坏。

常用层次：

| 层 | 指标/方法 |
|----|-----------|
| 检索 | Recall@K、MRR、nDCG；「应命中文档是否进入 TopK」 |
| 生成 | 忠实度（是否脱离证据）、拒答率（该拒时拒）、引用正确率 |
| 业务 | 人工抽检、工单回访、错误案例库 |
| 回归 | 黄金集（Golden Set）每次改 Chunk/模型必跑 |

**企业实现要点**

1. 建 **黄金问答集**（按 domain：售后 50 条、产品 50 条…），标注应引用的 `document_id`/段落。  
2. 流水线改动必须出报告：命中率、幻觉抽检。  
3. 线上：**点赞/点踩、纠错工单** → 进入案例库（接治理反馈环）。  
4. 与 Agent Trace 关联：`trace_id` + 召回 chunk ids + 最终回答，便于复盘。

**验收：** 任意一次 Embedding/Chunk/Prompt 变更，能说出对黄金集的 Δ，而不是「感觉好多了」。

---

## 4. 中级能力在流水线上的位置（小结）

```
Query Rewrite ──┐
                ├→ Hybrid 召回 ─→ Rerank ─→ 证据组装 ─→ 生成
Metadata 过滤 ──┘                ↑
                         Evaluation 监控全链路
```

达到「能进企业」的最低组合建议：

1. **Metadata 过滤真正生效**（域 + 发布状态）  
2. **Hybrid + Rerank**（或至少 Rerank）  
3. **黄金集 Evaluation**  
4. Chunk 按文档类型分化 + FAQ 成对  

Query Rewrite 可紧随其后；没有 1～3，只堆 Rewrite 意义有限。

---

## 5. 高级：企业知识治理（理论 + 实现）

检索质量解决「找得准」；治理解决「找的是不是 **当前有权看的有效知识**」。

### 5.1 治理链

```
知识来源（Source）
    ↓
权限与密级（Permission / ACL）
    ↓
版本（Version）
    ↓
生命周期（Lifecycle：draft → published → retired）
    ↓
反馈优化（Feedback → 修订新版本）
```

### 5.2 各环节理论与落地

#### （1）知识来源（Source）

- 来源类型：制度公文、FAQ、手册、工单沉淀、外部法规摘录。  
- 必须可追溯：`source_system`、`source_uri`、上传人、原始文件哈希。  
- 实现：文档元数据 + 对象存储原文；禁止「只有向量、不知出处」。

#### （2）权限（Permission）

- 文档/域级 ACL：角色、部门、租户。  
- 检索过滤器强制带 ACL；生成侧也不应暴露无权限命中摘要。  
- 与岗位 RoleCard、Gateway 身份一致。

#### （3）版本（Version）— 政策场景核心

**理论：** 逻辑文档（Document）与版本（Version）分离；检索默认只打 **当前有效版本**。

```
Document: 售后服务规范（逻辑实体）
  ├─ Version v1  published  effective: 2024-01-01 ~ 2025-12-31  retired
  └─ Version v2  published  effective: 2026-01-01 ~ ∞          current
         ↓
      Chunks 挂在 Version 上（不是只挂 Document）
```

Agent 必须知道的是：**当前有效版本 = v2**，而不是「库里随便哪次上传」。

**企业实现要点**

| 规则 | 说明 |
|------|------|
| 新政策入库 | 新增 Version，不直接物理删旧版（审计需要） |
| 切换 current | 发布动作：v2=`published+current`，v1=`retired` |
| 检索默认 | `version.is_current AND lifecycle=published AND now ∈ effective` |
| 历史问答 | 可选「按业务发生日」检索当时有效版（客诉溯源） |
| 禁止 | 静默覆盖同一行向量导致无法审计「当时依据哪版」 |

**验收：** 政策更新后，同一问句答案随 v2 变；审计能指出引用了 `doc/售后#v2`。

#### （4）生命周期（Lifecycle）

| 状态 | 含义 | 是否可被默认检索 |
|------|------|------------------|
| `draft` | 编辑中 | 否（除预览角色） |
| `in_review` | 审核中 | 否 |
| `published` | 已发布 | 是（且满足有效期/current） |
| `retired` | 已废止 | 否（除非显式历史查询） |

配合：生效日、废止日、定时发布。

#### （5）反馈优化（Feedback）

```
用户点踩 / 坐席纠错 / Evaluation 失败案例
    ↓
案例库（query、错误回答、期望依据）
    ↓
分析：召回失败 | 精排失败 | 证据不足 | 模型幻觉 | 版本错误
    ↓
动作：补 FAQ Chunk、改同义词、调阈值、发新 Version、改 Prompt
    ↓
回归黄金集
```

没有反馈环，治理与中级能力都会停在「上线一次」。

---

## 6. 推荐数据概念模型（逻辑，非表字段定稿）

```
KnowledgeSource          一次导入/一篇来源
KnowledgeDocument        逻辑知识对象（如「售后规范」）
KnowledgeVersion         某文档的一个版本（v1/v2）
KnowledgeChunk           挂 version_id；含 embedding + 文本 + 结构 metadata
KnowledgeAcl             谁可读
KnowledgeRelease         发布记录（谁在何时把谁标为 current）
KnowledgeFeedback        反馈与纠错
```

在线检索伪条件：

```
chunks
  JOIN versions ON published AND (current OR as_of 有效)
  JOIN acl ON user 可见
  JOIN domain ON 岗位域
WHERE hybrid/vector …
ORDER BY rerank
LIMIT K
```

---

## 7. 与当前 NXAI Agent 的差距（对照）

| 能力 | 当前 | 企业目标 |
|------|------|----------|
| Chunk | 标题/段/定长+重叠 | 分类型策略 + 结构 metadata + FAQ 成对 |
| Metadata 过滤 | domain 有字段，检索常全库 | 强制域/租户/ACL/版本/生命周期 |
| Hybrid | 无 | 向量 + 词法 + 融合 |
| Rerank | 无 | 召回后精排 |
| Query Rewrite | 无 | 检索用改写，生成仍看证据 |
| Evaluation | 无 | 黄金集 + 线上反馈 |
| 版本治理 | 覆盖写 | Document/Version 分离 + current |
| 权限 | 工具级粗权限 | 文档级 ACL + 检索强制 |

**演进顺序建议（与组织架构并行）：**

1. **P0** 检索强制 Metadata（domain + published）  
2. **P1** Document/Version/current + 有效期（政策可上正式）  
3. **P2** Hybrid + Rerank  
4. **P3** Query Rewrite + 黄金集 Evaluation  
5. **P4** Feedback 闭环与坐席纠错台  

详见下文 §11（演进节奏）与 §12（是否独立成知识服务）。

---

## 8. 生成侧原则（与检索配套）

再好的检索，若生成不约束仍会企业翻车：

1. **只依据证据**；证据未点名场景 → 「文档未说明 / 请人工确认」。  
2. **输出引用**：文档名、版本号、章节（可审计）。  
3. **低分 / 空召回 → 拒答通路**，不要用 LLM 常识补政策。  
4. 小上下文模型：宁可 **少而准**（Rerank Top3），不要灌 Top20。

---

## 9. 一句话

> **企业级 RAG = 受治理约束的检索（对人、对域、对版） + 中级检索栈（改写/混合/精排/评测） + 忠实生成。**  
> 向量库只是底座；**版本与权限是企业与玩具的分水岭。**

---

## 10. 文档状态

- **已定：** 中级六件套理论与企业实现要点；高级治理链与版本模型；演进顺序；独立服务边界原则。  
- **未定：** 具体表结构 DDL、Rerank/Embedding 厂商选型、黄金集题库内容（另文/专项）。

---

## 11. RAG 后续如何演进（节奏）

建议按 **「先约束、再准度、后治理闭环」**，与 [组织协作目标架构](./enterprise-agent-org-collaboration.md) 并行，而不是等组织架构全做完再动知识。

| 阶段 | 目标 | 主要交付 | 可并行的组织侧 |
|------|------|----------|----------------|
| **现在** | MVP 可用 | Knowledge 车道 + 向量入库/检索 | Lane / Conversation 分流 |
| **E1** | 不串域、可上正式政策 | 检索强制 domain（+ 岗位域）；published 语义 | RoleCard.knowledgeDomains |
| **E2** | 政策可换版 | Document / Version / current / 有效期 | 售后岗只读 current |
| **E3** | 找得准 | Hybrid + Rerank；证据引用进回复 | Worker 内 Knowledge 通道统一走知识 API |
| **E4** | 可改进 | Query Rewrite + 黄金集评测 + 点踩反馈 | 坐席/业务改知识，不改 Agent 代码 |
| **E5** | 平台化 | 多租户 ACL、审核发布台、多消费者 | Portal / 多 Agent / 人工客服共用同一知识服务 |

**原则：**

- 每一阶段都要有 **可演示的验收**（例如 E2：v2 发布后同问句答案变、审计能指出版本号）。  
- 不要在 E1 未完成时上复杂 Rerank 集群——**过滤错误比精排更致命**（搜到不该看的/过期的）。  
- Agent 侧生成约束（拒答、引用）可与 E1 同步加强，成本低、收益高。

---

## 12. 站在系统架构：RAG 要不要独立出去？

### 12.1 结论（先给判断）

| 问题 | 建议 |
|------|------|
| **知识能力要不要产品化独立？** | **要**——逻辑上应是「企业知识服务」，不是 Agent 私有细节 |
| **要不要马上拆成独立部署进程？** | **先不必**——先在进程内收敛清晰边界（模块/接口），消费者变多或治理变重再拆服务 |

一句话：

> **边界上独立，部署上可先内嵌；当「第二个消费者」或「治理台」出现时再物理拆分。**

### 12.2 为什么逻辑上应该独立

组织目标架构里，Knowledge 挂在 Conversation 下，但企业里知识会被多方使用：

```
                    ┌─ Conversation Agent（问答）
企业知识服务 ───────┼─ 各岗位 Worker（售前/售后话术）
 (检索 + 治理)      ├─ 人工坐席辅助（未来）
                    ├─ 门户/制度查阅（未来）
                    └─ 评测/运营台
```

若 RAG 永远写死在 `NXAI.Agent` 编排里：

- 换一个入口就要复制一套切块/权限/版本逻辑；  
- 知识运营（发版、废止）与对话研发耦合；  
- 无法单独扩缩 Embedding/Rerank 与 Chat。

因此架构上应视作：

```
Agent Gateway / Conversation / Workers
        ↓  只调用「检索 / 获取证据」
Enterprise Knowledge Service
        ↓
  入库 · 治理 · 检索栈 · 评测
        ↓
  PG Vector / 对象存储 / Rerank / Embedding
```

Agent **负责**：何时检索、如何把证据写成用户话、拒答策略。  
知识服务 **负责**：能否命中、命中哪一版、谁有权看、检索好不好。

### 12.3 什么时候物理拆服务（独立 Host）

出现以下 **任一** 信号，再拆独立进程/仓库更划算：

1. **第二个正式消费者**（例如客服工作台、制度门户）要直连检索，不愿依赖 Agent.Host。  
2. **知识治理台**成为专职产品（审核、发版、ACL、反馈），发布节奏与 Agent 解耦。  
3. **资源形态不同**：Embedding/Rerank GPU 或重 CPU，需与 Chat 分离扩缩。  
4. **合规要求**知识审计与对话审计分域存放。  

未出现前：保持 **同一解决方案内的 Knowledge 模块 + 稳定 API（IKnowledgeRetriever / Ingest / Admin）** 即可，避免过早微服务。

### 12.4 推荐边界（无论是否拆进程）

知识服务对外只暴露稳定能力，例如：

| API 能力 | 含义 |
|----------|------|
| `Search(query, filters)` | 改写→过滤→Hybrid→Rerank 后的证据列表（含 version、引用） |
| `Ingest / Publish / Retire` | 治理动作（权限校验在服务内） |
| `GetDocument/Version` | 查阅与审计 |
| `Feedback` | 点踩与纠错 |

Agent **不要**再直接拼 SQL、不要各 Worker 私自 Embed；一律走上述契约。  
这样明天拆成 `NXAI.Knowledge.Host` 时，Conversation 只改 DI/HttpClient，不改业务语义。

### 12.5 与「组织协作架构」如何摆放

```
用户 → Gateway → Conversation
                    ├─ Knowledge  ──→ 【企业知识服务】← 治理台/评测
                    └─ Flow Router → Workers
                                      └─ 也可调用知识服务（话术/规范）
```

- **不要**为每个部门做一个物理向量库进程；在知识服务内用 **domain + ACL + version** 隔离。  
- **不要**把 Flow/Task/企微通知塞进知识服务；那是协作总线，与 RAG 分家。

### 12.6 演进与拆分的合成路线

```
E1～E2（模块内把过滤+版本做对）
    ↓
E3～E4（检索栈变重，API 形态先稳定）
    ↓
出现第二消费者或治理台  →  拆 NXAI.Knowledge（独立 Host）
    ↓
E5 多租户与运营平台化
```

**反模式：** 今天向量还全库裸搜，就先拆三个知识微服务——边界没清，运维先炸。

---

## 13. 决策摘要

| 决策点 | 共识 |
|--------|------|
| RAG 怎么演进 | 约束 → 版本 → Hybrid/Rerank → 改写/评测 → 反馈 |
| 逻辑上是否独立 | **是**，企业知识服务，多消费者 |
| 物理上何时独立 | **第二消费者或治理台出现时**；此前模块+稳定接口 |
| 与 Agent 关系 | Agent 编排与生成；知识服务检索与治理 |
| 与组织架构关系 | Conversation/Worker 调用知识服务；不按部门拆库 |
