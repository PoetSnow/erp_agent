/** Agent 对话请求 */
export interface AgentChatRequest {
  sessionId?: string | null;
  message: string;
  userId?: string | null;
  tenantId?: string | null;
  roles?: string[] | null;
  permissionCodes?: string[] | null;
  accessToken?: string | null;
  confirmed?: boolean;
}

export interface AgentToolCallLog {
  toolName: string;
  success: boolean;
  summary?: string | null;
  elapsedMs: number;
}

export interface AgentAnalysisStep {
  kind: string;
  name: string;
  elapsedMs: number;
  detail?: string | null;
  success?: boolean | null;
}

export interface AgentLlmUsage {
  callId: string;
  profile?: string | null;
  model?: string | null;
  promptTokens: number;
  completionTokens: number;
  totalTokens: number;
  elapsedMs: number;
}

export interface AgentTurnAnalysis {
  totalElapsedMs: number;
  lane?: string | null;
  laneReason?: string | null;
  phase?: string | null;
  promptTokens: number;
  completionTokens: number;
  totalTokens: number;
  steps: AgentAnalysisStep[];
  llmCalls: AgentLlmUsage[];
}

export interface AgentChatResponse {
  sessionId: string;
  reply: string;
  intent?: string | null;
  intentConfidence?: number | null;
  needsClarification: boolean;
  needsApproval: boolean;
  missingSlots: string[];
  toolCalls: AgentToolCallLog[];
  traceId: string;
  tenantId?: string | null;
  userId?: string | null;
  analysis?: AgentTurnAnalysis | null;
}

export interface AgentAuditRecord {
  traceId: string;
  sessionId: string;
  userId?: string | null;
  tenantId?: string | null;
  intent?: string | null;
  userMessage: string;
  assistantReply: string;
  toolCalls: AgentToolCallLog[];
  permissionDenied: boolean;
  approvalRequired: boolean;
  at: string;
}

export interface AgentKnowledgeStatus {
  enabled: boolean;
  provider: string;
  topK: number;
  minSimilarity: number;
  hasConnectionString: boolean;
  embedding?: {
    enabled: boolean;
    endpoint?: string;
    model?: string;
    dimensions?: number;
  };
  counts?: {
    documents: number;
    chunks: number;
    error?: string;
  };
  documents?: AgentKnowledgeDocument[];
}

export interface AgentKnowledgeDocument {
  id: string;
  title: string;
  domain: string;
  sourceName?: string;
  status?: string;
  createdAt?: string;
}

export interface AgentKnowledgeSearchResult {
  query: string;
  provider: string;
  count: number;
  hits: Array<{
    title?: string;
    content?: string;
    domain?: string;
    score?: number;
    documentId?: string;
  }>;
}

export interface AgentLlmStatus {
  enabled: boolean;
  confidenceThreshold?: number;
  fallbackToRules?: boolean;
  active?: {
    profileCode?: string;
    name?: string;
    providerCode?: string;
    endpoint?: string;
    modelName?: string;
    hasApiKey?: boolean;
    temperature?: number;
    ready?: boolean;
  };
}

export interface AgentLlmProfileView {
  code: string;
  name?: string;
  providerCode?: string;
  endpoint?: string;
  modelName?: string;
  isActive?: boolean;
}
