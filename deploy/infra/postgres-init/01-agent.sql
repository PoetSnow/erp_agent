-- Agent 知识库 + 审计（容器首次初始化时执行）
CREATE EXTENSION IF NOT EXISTS vector;

CREATE TABLE IF NOT EXISTS agent_knowledge_document (
    id              text PRIMARY KEY,
    title           text NOT NULL,
    domain          text NOT NULL DEFAULT 'general',
    source_name     text NOT NULL,
    content_type    text NOT NULL DEFAULT 'application/octet-stream',
    storage_path    text NULL,
    byte_size       bigint NOT NULL DEFAULT 0,
    status          text NOT NULL DEFAULT 'ready',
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

CREATE TABLE IF NOT EXISTS agent_audit_record (
    id                  bigserial PRIMARY KEY,
    trace_id            text NOT NULL,
    session_id          text NOT NULL,
    user_id             text NULL,
    tenant_id           text NULL,
    intent              text NULL,
    user_message        text NOT NULL,
    assistant_reply     text NOT NULL,
    tool_calls          jsonb NOT NULL DEFAULT '[]'::jsonb,
    permission_denied   boolean NOT NULL DEFAULT false,
    approval_required   boolean NOT NULL DEFAULT false,
    created_at          timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_agent_audit_session_created
    ON agent_audit_record (session_id, created_at);
