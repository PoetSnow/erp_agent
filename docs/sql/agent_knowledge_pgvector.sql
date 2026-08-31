-- Enterprise Agent · 知识库（pgvector）
-- 前置：PostgreSQL 15+，安装扩展 CREATE EXTENSION vector;
-- 维数必须与 Agent:Knowledge:Embedding:Dimensions / 模型输出一致（默认 1024）。

CREATE EXTENSION IF NOT EXISTS vector;

CREATE TABLE IF NOT EXISTS agent_knowledge_document (
    id              text PRIMARY KEY,
    title           text NOT NULL,
    domain          text NOT NULL DEFAULT 'general',
    source_name     text NOT NULL,
    content_type    text NOT NULL DEFAULT 'application/octet-stream',
    storage_path    text NULL,
    byte_size       bigint NOT NULL DEFAULT 0,
    status          text NOT NULL DEFAULT 'ready', -- pending | ready | failed
    error_message   text NULL,
    created_at      timestamptz NOT NULL DEFAULT now(),
    updated_at      timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS agent_knowledge_chunk (
    id              text PRIMARY KEY,
    document_id     text NOT NULL REFERENCES agent_knowledge_document(id) ON DELETE CASCADE,
    chunk_index     int NOT NULL,
    domain          text NOT NULL DEFAULT 'general',
    title           text NOT NULL,
    source_name     text NOT NULL,
    content         text NOT NULL,
    token_estimate  int NOT NULL DEFAULT 0,
    embedding       vector(1024) NOT NULL,
    created_at      timestamptz NOT NULL DEFAULT now(),
    UNIQUE (document_id, chunk_index)
);

CREATE INDEX IF NOT EXISTS ix_agent_knowledge_chunk_document
    ON agent_knowledge_chunk (document_id);

CREATE INDEX IF NOT EXISTS ix_agent_knowledge_chunk_domain
    ON agent_knowledge_chunk (domain);

-- 数据量上来后再建；小数据可先注释掉
-- CREATE INDEX IF NOT EXISTS ix_agent_knowledge_chunk_embedding_hnsw
--     ON agent_knowledge_chunk USING hnsw (embedding vector_cosine_ops);

COMMENT ON TABLE agent_knowledge_document IS '上传的原始文档元数据';
COMMENT ON TABLE agent_knowledge_chunk IS '切块 + 向量；检索只看本表 content';
