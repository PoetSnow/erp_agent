-- Enterprise Agent · 会话审计（与知识库共用同一 PostgreSQL 即可）
-- 前置：已有 Agent:Knowledge:ConnectionString 指向的库
-- 用法：psql -f docs/sql/agent_audit.postgresql.sql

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

CREATE INDEX IF NOT EXISTS ix_agent_audit_tenant_created
    ON agent_audit_record (tenant_id, created_at DESC);

CREATE INDEX IF NOT EXISTS ix_agent_audit_trace
    ON agent_audit_record (trace_id);

COMMENT ON TABLE agent_audit_record IS 'Agent 每轮对话审计；进程重启可查；GET /api/agent/sessions/{id}/audit';
