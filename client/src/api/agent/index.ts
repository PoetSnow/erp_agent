import agentRequest from "@/utils/agentRequest";
import type {
  AgentAuditRecord,
  AgentChatRequest,
  AgentChatResponse,
  AgentKnowledgeSearchResult,
  AgentKnowledgeStatus,
  AgentLlmProfileView,
  AgentLlmStatus,
} from "./types";

const AgentAPI = {
  chat(data: AgentChatRequest) {
    return agentRequest<any, AgentChatResponse>({
      url: "/api/agent/chat",
      method: "post",
      data,
    });
  },

  listAudit(sessionId: string) {
    return agentRequest<any, AgentAuditRecord[]>({
      url: `/api/agent/sessions/${encodeURIComponent(sessionId)}/audit`,
      method: "get",
    });
  },

  knowledgeStatus() {
    return agentRequest<any, AgentKnowledgeStatus>({
      url: "/api/agent/knowledge",
      method: "get",
    });
  },

  knowledgeSearch(q: string, topK = 5) {
    return agentRequest<any, AgentKnowledgeSearchResult>({
      url: "/api/agent/knowledge/search",
      method: "get",
      params: { q, topK },
    });
  },

  knowledgeUpload(file: File, opts?: { domain?: string; title?: string }) {
    const form = new FormData();
    form.append("file", file);
    if (opts?.domain) form.append("domain", opts.domain);
    if (opts?.title) form.append("title", opts.title);
    return agentRequest<any, any>({
      url: "/api/agent/knowledge/upload",
      method: "post",
      data: form,
      timeout: 300000,
    });
  },

  knowledgeIngestText(body: {
    text: string;
    domain?: string;
    title?: string;
    fileName?: string;
  }) {
    return agentRequest<any, any>({
      url: "/api/agent/knowledge/ingest-text",
      method: "post",
      data: body,
      timeout: 300000,
    });
  },

  knowledgeDelete(documentId: string) {
    return agentRequest({
      url: `/api/agent/knowledge/${encodeURIComponent(documentId)}`,
      method: "delete",
    });
  },

  llmStatus() {
    return agentRequest<any, AgentLlmStatus>({
      url: "/api/agent/llm",
      method: "get",
    });
  },

  llmProfiles() {
    return agentRequest<any, AgentLlmProfileView[]>({
      url: "/api/agent/llm/profiles",
      method: "get",
    });
  },

  llmActivate(body: { profileCode?: string; override?: Record<string, unknown> }) {
    return agentRequest<any, AgentLlmStatus>({
      url: "/api/agent/llm/active",
      method: "put",
      data: body,
    });
  },

  llmClearOverride() {
    return agentRequest<any, AgentLlmStatus>({
      url: "/api/agent/llm/override",
      method: "delete",
    });
  },

  llmProbe() {
    return agentRequest<any, { ok?: boolean; message?: string; latencyMs?: number }>({
      url: "/api/agent/llm/probe",
      method: "post",
    });
  },
};

export default AgentAPI;
