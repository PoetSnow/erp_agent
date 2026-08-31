<template>
  <div class="app-container agent-chat-page">
    <el-alert
      class="mb-12px"
      type="info"
      :closable="false"
      show-icon
      title="采购写入需人工确认：Agent 只会创建草稿采购单。右侧可看链路、耗时与 Token。"
    />
    <div class="agent-chat-page__layout">
      <el-card shadow="never" class="agent-chat-page__card" body-class="agent-chat-page__body">
        <template #header>
          <div class="hdr">
            <span>智能对话</span>
            <el-tag v-if="sessionId" size="small" type="info">会话 {{ sessionId }}</el-tag>
          </div>
        </template>
        <AgentChatPanel
          @session-change="(id) => (sessionId = id)"
          @response="onResponse"
        />
      </el-card>

      <el-card shadow="never" class="agent-chat-page__log" body-class="agent-chat-page__log-body">
        <template #header>
          <div class="hdr">
            <span>分析日志</span>
            <el-button v-if="analysis" link type="primary" size="small" @click="analysis = null">
              清空
            </el-button>
          </div>
        </template>
        <div v-if="!analysis" class="log-empty">发送消息后，这里显示本轮车道、工具、耗时与 Token。</div>
        <div v-else class="log">
          <div class="log-summary">
            <div><b>总耗时</b> {{ analysis.totalElapsedMs }} ms</div>
            <div><b>车道</b> {{ analysis.lane || "-" }} <span v-if="analysis.laneReason" class="muted">({{ analysis.laneReason }})</span></div>
            <div><b>相位</b> {{ analysis.phase || "-" }}</div>
            <div>
              <b>Token</b>
              合计 {{ analysis.totalTokens }}
              （prompt {{ analysis.promptTokens }} / completion {{ analysis.completionTokens }}）
            </div>
            <div v-if="lastTraceId" class="muted">trace {{ lastTraceId }}</div>
          </div>

          <div class="log-section">
            <div class="log-title">链路步骤</div>
            <div v-if="!analysis.steps?.length" class="muted">无</div>
            <div v-for="(s, i) in analysis.steps" :key="i" class="log-row">
              <span class="kind">{{ s.kind }}</span>
              <span class="name">{{ s.name }}</span>
              <span class="ms">{{ s.elapsedMs }}ms</span>
              <span v-if="s.success === false" class="fail">失败</span>
              <div v-if="s.detail" class="detail">{{ s.detail }}</div>
            </div>
          </div>

          <div class="log-section">
            <div class="log-title">LLM 调用</div>
            <div v-if="!analysis.llmCalls?.length" class="muted">无（本轮未调模型或未返回 usage）</div>
            <div v-for="(c, i) in analysis.llmCalls" :key="i" class="log-row">
              <span class="name">{{ c.profile || c.callId }}</span>
              <span class="ms">{{ c.elapsedMs }}ms</span>
              <div class="detail">
                model={{ c.model || "-" }} · tokens={{ c.totalTokens }}
                (p={{ c.promptTokens }}/c={{ c.completionTokens }})
              </div>
            </div>
          </div>
        </div>
      </el-card>
    </div>
  </div>
</template>

<script setup lang="ts">
import AgentChatPanel from "@/components/AgentChatPanel/index.vue";
import type { AgentChatResponse, AgentTurnAnalysis } from "@/api/agent/types";

defineOptions({ name: "AgentChat" });

const sessionId = ref("");
const analysis = ref<AgentTurnAnalysis | null>(null);
const lastTraceId = ref("");

function onResponse(res: AgentChatResponse) {
  lastTraceId.value = res.traceId || "";
  analysis.value = res.analysis ?? null;
}
</script>

<style lang="scss" scoped>
.agent-chat-page {
  height: calc(100vh - 120px);
  display: flex;
  flex-direction: column;

  &__layout {
    flex: 1;
    min-height: 0;
    display: grid;
    grid-template-columns: minmax(0, 1fr) 340px;
    gap: 12px;
  }

  &__card,
  &__log {
    min-height: 0;
    display: flex;
    flex-direction: column;

    :deep(.el-card__body) {
      flex: 1;
      min-height: 0;
      padding: 0;
      display: flex;
      flex-direction: column;
    }
  }

  &__card {
    :deep(.agent-chat-panel) {
      border: none;
      border-radius: 0;
      flex: 1;
    }
  }

  &__log-body {
    padding: 12px !important;
    overflow: auto;
  }

  .hdr {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
  }

  .log-empty {
    color: var(--el-text-color-secondary);
    font-size: 13px;
    line-height: 1.6;
    padding: 8px 2px;
  }

  .log-summary {
    font-size: 13px;
    line-height: 1.7;
    margin-bottom: 12px;
    padding-bottom: 10px;
    border-bottom: 1px solid var(--el-border-color-lighter);
  }

  .log-section {
    margin-bottom: 14px;
  }

  .log-title {
    font-size: 12px;
    font-weight: 600;
    margin-bottom: 6px;
    color: var(--el-text-color-regular);
  }

  .log-row {
    font-size: 12px;
    line-height: 1.5;
    padding: 6px 0;
    border-bottom: 1px dashed var(--el-border-color-extra-light);

    .kind {
      display: inline-block;
      min-width: 42px;
      color: var(--el-color-primary);
      margin-right: 6px;
    }

    .name {
      font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
    }

    .ms {
      float: right;
      color: var(--el-text-color-secondary);
    }

    .fail {
      color: var(--el-color-danger);
      margin-left: 6px;
    }

    .detail {
      clear: both;
      margin-top: 4px;
      color: var(--el-text-color-secondary);
      word-break: break-word;
      white-space: pre-wrap;
    }
  }

  .muted {
    color: var(--el-text-color-secondary);
    font-size: 12px;
  }
}

@media (max-width: 1100px) {
  .agent-chat-page__layout {
    grid-template-columns: 1fr;
  }
}
</style>
