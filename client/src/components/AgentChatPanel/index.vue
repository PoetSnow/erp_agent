<template>
  <div class="agent-chat-panel" :class="{ 'is-compact': compact }">
    <div ref="listRef" class="agent-chat-panel__list">
      <div v-if="!messages.length" class="agent-chat-panel__empty">
        <p>企业智能助手</p>
        <p class="tip">可问售后/政策，或让我查库存、订单等业务数据（需已授权）。</p>
        <div class="chips">
          <el-tag
            v-for="s in suggestions"
            :key="s"
            class="chip"
            effect="plain"
            @click="useSuggestion(s)"
          >
            {{ s }}
          </el-tag>
        </div>
      </div>
      <div v-for="(m, i) in messages" :key="i" class="msg" :class="m.role">
        <div class="bubble">
          <div class="text">{{ m.content }}</div>
          <div v-if="m.meta" class="meta">{{ m.meta }}</div>
        </div>
      </div>
      <div v-if="sending" class="msg assistant">
        <div class="bubble tip">思考中…</div>
      </div>
    </div>

    <div v-if="pendingApproval" class="agent-chat-panel__approve">
      <span>该操作需要确认后继续</span>
      <el-button type="primary" size="small" :loading="sending" @click="confirmPending">
        确认执行
      </el-button>
      <el-button size="small" :disabled="sending" @click="cancelPending">取消</el-button>
    </div>

    <div class="agent-chat-panel__input">
      <el-input
        v-model="draft"
        type="textarea"
        :rows="compact ? 2 : 3"
        resize="none"
        placeholder="输入消息，Enter 发送，Shift+Enter 换行"
        :disabled="sending"
        @keydown="onKeydown"
      />
      <div class="actions">
        <el-button size="small" :disabled="sending || !messages.length" @click="resetSession">
          新会话
        </el-button>
        <el-button type="primary" :loading="sending" :disabled="!draft.trim()" @click="send()">
          发送
        </el-button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import AgentAPI from "@/api/agent";
import type { AgentChatResponse } from "@/api/agent/types";
import { getAccessToken } from "@/utils/auth";
import { useUserStore } from "@/store";

const props = withDefaults(
  defineProps<{
    /** 紧凑模式（悬浮窗） */
    compact?: boolean;
    /** 外部指定会话；空则组件内自管 */
    sessionId?: string | null;
  }>(),
  { compact: false, sessionId: null }
);

const emit = defineEmits<{
  (e: "session-change", id: string): void;
  (e: "response", res: AgentChatResponse): void;
}>();

interface UiMessage {
  role: "user" | "assistant";
  content: string;
  meta?: string;
}

const userStore = useUserStore();
const messages = ref<UiMessage[]>([]);
const draft = ref("");
const sending = ref(false);
const innerSessionId = ref<string | null>(null);
const listRef = ref<HTMLElement | null>(null);
const pendingApproval = ref(false);
const pendingMessage = ref("");

const suggestions = [
  "设备进水怎么办？",
  "查一下库存",
  "四诊仪各供应商采购价比一下",
  "帮我创建物料采购单",
];

const activeSessionId = computed(
  () => props.sessionId || innerSessionId.value || undefined
);

watch(
  () => props.sessionId,
  (v) => {
    if (v) innerSessionId.value = v;
  }
);

function useSuggestion(s: string) {
  draft.value = s;
  send();
}

function onKeydown(e: KeyboardEvent) {
  if (e.key === "Enter" && !e.shiftKey) {
    e.preventDefault();
    send();
  }
}

async function scrollBottom() {
  await nextTick();
  const el = listRef.value;
  if (el) el.scrollTop = el.scrollHeight;
}

function resetSession() {
  innerSessionId.value = null;
  messages.value = [];
  pendingApproval.value = false;
  pendingMessage.value = "";
  draft.value = "";
}

async function send(confirmed = false) {
  const text = confirmed ? pendingMessage.value : draft.value.trim();
  if (!text || sending.value) return;

  if (!confirmed) {
    messages.value.push({ role: "user", content: text });
    draft.value = "";
  }

  sending.value = true;
  pendingApproval.value = false;
  await scrollBottom();

  try {
    const info = userStore.userInfo;
    const res = await AgentAPI.chat({
      sessionId: activeSessionId.value,
      message: text,
      confirmed,
      roles: info?.roles?.length ? info.roles : undefined,
      permissionCodes: info?.perms?.length ? info.perms : undefined,
      accessToken: getAccessToken() || undefined,
      userId: info?.id != null ? String(info.id) : undefined,
    });

    if (res.sessionId) {
      innerSessionId.value = res.sessionId;
      emit("session-change", res.sessionId);
    }

    const metaParts: string[] = [];
    if (res.intent) metaParts.push(`意图: ${res.intent}`);
    if (res.toolCalls?.length) {
      metaParts.push(
        `工具: ${res.toolCalls.map((t) => `${t.toolName}${t.success ? "✓" : "✗"}`).join(", ")}`
      );
    }
    if (res.needsClarification) metaParts.push("需补充信息");

    messages.value.push({
      role: "assistant",
      content: res.reply || "(空回复)",
      meta: metaParts.join(" · ") || undefined,
    });

    emit("response", res);

    if (res.needsApproval) {
      pendingApproval.value = true;
      pendingMessage.value = text;
      ElMessage.info("请确认后再继续执行该操作");
    }
  } catch {
    messages.value.push({
      role: "assistant",
      content: "请求失败，请检查 Agent 服务是否已启动。",
    });
  } finally {
    sending.value = false;
    await scrollBottom();
  }
}

function confirmPending() {
  send(true);
}

function cancelPending() {
  pendingApproval.value = false;
  pendingMessage.value = "";
}

defineExpose({ resetSession, activeSessionId });
</script>

<style lang="scss" scoped>
.agent-chat-panel {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 360px;
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  overflow: hidden;

  &.is-compact {
    min-height: 0;
    border: none;
    border-radius: 0;
  }

  &__list {
    flex: 1;
    overflow-y: auto;
    padding: 12px 14px;
  }

  &__empty {
    color: var(--el-text-color-secondary);
    font-size: 13px;
    line-height: 1.6;
    padding: 12px 4px;

    p {
      margin: 0 0 6px;
    }

    .tip {
      font-size: 12px;
    }

    .chips {
      display: flex;
      flex-wrap: wrap;
      gap: 8px;
      margin-top: 12px;
    }

    .chip {
      cursor: pointer;
    }
  }

  .msg {
    display: flex;
    margin-bottom: 10px;

    &.user {
      justify-content: flex-end;

      .bubble {
        background: var(--el-color-primary-light-9);
        border-color: var(--el-color-primary-light-7);
      }
    }

    &.assistant {
      justify-content: flex-start;
    }

    .bubble {
      max-width: 88%;
      padding: 8px 12px;
      border: 1px solid var(--el-border-color-lighter);
      border-radius: 10px;
      background: var(--el-fill-color-blank);
      font-size: 13px;
      line-height: 1.55;
      white-space: pre-wrap;
      word-break: break-word;
    }

    .meta {
      margin-top: 6px;
      font-size: 11px;
      color: var(--el-text-color-secondary);
    }

    .tip {
      color: var(--el-text-color-secondary);
    }
  }

  &__approve {
    display: flex;
    align-items: center;
    gap: 8px;
    padding: 8px 12px;
    border-top: 1px solid var(--el-border-color-lighter);
    background: var(--el-color-warning-light-9);
    font-size: 12px;
  }

  &__input {
    border-top: 1px solid var(--el-border-color-lighter);
    padding: 10px 12px;

    .actions {
      display: flex;
      justify-content: flex-end;
      gap: 8px;
      margin-top: 8px;
    }
  }
}
</style>
