# Enterprise Agent · RAG（向量生产骨架）

> 生产路径：**HTTP 上传 → 切块 → Embedding → pgvector → 近邻检索**。  
> **不维护词库；关闭开关 = 跳过检索，不回退词法。**

相关：[`agent-rag-mvp.md`](./agent-rag-mvp.md)（早期词法仅作历史）、SQL [`sql/agent_knowledge_pgvector.sql`](./sql/agent_knowledge_pgvector.sql)

---

## 开关（不走词库）

| 配置 | 作用 |
|------|------|
| `Knowledge:Enabled` | 总开关。`false` = Chat/检索完全不碰知识库 |
| `Knowledge:Embedding:Enabled` | Embedding 开关。`false` = 不调 `/v1/embeddings`，检索直接跳过 |
| `Knowledge:AutoRetrieve` | 是否每轮 Chat 自动检索（需上面两个都为 true） |

**默认建议（尚无 Embedding 服务时）**：`Enabled=false` 且 `Embedding.Enabled=false`，先跑 Planner/业务 Tool。  
**上线向量 RAG**：两者都改 `true`，并配好 ConnectionString + Embedding Endpoint/Model。  
**不会**在关闭向量时回退词法检索。

## 你安装数据库后要做的事

1. 安装 PostgreSQL，并装好 **pgvector** 扩展  
2. 建库后执行：`docs/sql/agent_knowledge_pgvector.sql`  
3. 改 `appsettings.json` → `Agent:Knowledge`：
   - `Enabled` / `Embedding:Enabled` → `true`
   - `Provider`: `vector`
   - `ConnectionString`: 你的 PG 连接串  
   - `Embedding:Endpoint` / `ModelName` / `Dimensions`（**维数必须与表 `vector(1024)` 一致**）  
4. 启动 Agent Host  
5. 上传文件，再 search / Chat

---

## 链路

```
POST /api/agent/knowledge/upload
        │
        ▼
  保存原件 knowledge/uploads/{docId}/
        │
        ▼
  IDocumentTextExtractor（md/txt/…；pdf/docx 预留接口）
        │
        ▼
  KnowledgeTextChunker
        │
        ▼
  IEmbeddingClient  →  POST {Endpoint}/v1/embeddings
        │
        ▼
  IKnowledgeVectorStore → agent_knowledge_document / agent_knowledge_chunk

Chat / GET .../search
        │
        ▼
  问句 Embedding → ORDER BY embedding <=> query LIMIT TopK
        │
        ▼
  {{knowledge}} → Planner / Reply
```

---

## API

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/agent/knowledge` | 状态、文档列表 |
| GET | `/api/agent/knowledge/search?q=` | 向量检索调试 |
| POST | `/api/agent/knowledge/upload` | `multipart/form-data`：`file` + 可选 `domain`/`title` |
| POST | `/api/agent/knowledge/ingest-text` | JSON 纯文本入库 |
| DELETE | `/api/agent/knowledge/{documentId}` | 删文档及 chunk |

上传示例：

```bash
curl -F "file=@政策说明.md" -F "domain=aftersales" http://localhost:5010/api/agent/knowledge/upload
```

---

## 配置要点

```json
"Knowledge": {
  "Provider": "vector",
  "ConnectionString": "Host=127.0.0.1;Port=5432;Database=nxai_agent;Username=postgres;Password=***",
  "Embedding": {
    "Endpoint": "http://your-embed-host:8099",
    "ModelName": "BAAI/bge-m3",
    "Dimensions": 1024
  }
}
```

- 换 Embedding 模型 → 改 `Dimensions` + 重建表向量列 + **全量重新上传**  
- PDF/Word：实现新的 `IDocumentTextExtractor` 注册进 DI，或先转 md/txt  

---

## 与 Agent 的关系

- 入库是**管理侧 HTTP**，不是业务 Capability  
- 对话侧仍是 `IKnowledgeRetriever` + 可选 `knowledge.search` Tool  
- 禁止把「编同义词表」当企业方案；不规则文件靠解析 + 向量语义召回
