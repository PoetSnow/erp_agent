<template>
  <div class="agent-float">
    <transition name="agent-float-panel">
      <div v-show="open" class="agent-float__panel">
        <div class="agent-float__header">
          <span>智能助手</span>
          <div class="ops">
            <el-button link type="primary" @click="goFullPage">完整页</el-button>
            <el-button link @click="open = false">收起</el-button>
          </div>
        </div>
        <div class="agent-float__body">
          <AgentChatPanel compact />
        </div>
      </div>
    </transition>

    <el-badge is-dot :hidden="!open" class="agent-float__fab-wrap">
      <el-button
        class="agent-float__fab"
        type="primary"
        circle
        size="large"
        :title="open ? '收起助手' : '打开智能助手'"
        @click="open = !open"
      >
        <el-icon :size="22"><ChatDotRound /></el-icon>
      </el-button>
    </el-badge>
  </div>
</template>

<script setup lang="ts">
import { ChatDotRound } from "@element-plus/icons-vue";
import AgentChatPanel from "@/components/AgentChatPanel/index.vue";

const open = ref(false);
const router = useRouter();

function goFullPage() {
  open.value = false;
  router.push("/agent/agent-chat").catch(() => {
    ElMessage.warning("请先执行 docs/sql/agent_console_menu.mysql.sql 并重新登录以加载菜单");
  });
}
</script>

<style lang="scss" scoped>
.agent-float {
  position: fixed;
  right: 24px;
  bottom: 24px;
  z-index: 2000;
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 12px;
  pointer-events: none;

  &__panel,
  &__fab-wrap {
    pointer-events: auto;
  }

  &__panel {
    width: min(420px, calc(100vw - 32px));
    height: min(560px, calc(100vh - 120px));
    display: flex;
    flex-direction: column;
    background: var(--el-bg-color);
    border: 1px solid var(--el-border-color);
    border-radius: 12px;
    box-shadow: 0 8px 28px rgba(0, 0, 0, 0.12);
    overflow: hidden;
  }

  &__header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 10px 14px;
    border-bottom: 1px solid var(--el-border-color-lighter);
    font-weight: 600;
    font-size: 14px;

    .ops {
      display: flex;
      gap: 4px;
    }
  }

  &__body {
    flex: 1;
    min-height: 0;
  }

  &__fab {
    width: 52px;
    height: 52px;
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.18);
  }
}

.agent-float-panel-enter-active,
.agent-float-panel-leave-active {
  transition:
    opacity 0.18s ease,
    transform 0.18s ease;
}

.agent-float-panel-enter-from,
.agent-float-panel-leave-to {
  opacity: 0;
  transform: translateY(12px) scale(0.98);
}
</style>
