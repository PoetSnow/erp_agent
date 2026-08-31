<template>
  <div class="app-container">
    <el-alert
      class="mb-12px"
      type="info"
      :closable="false"
      show-icon
      title="按会话 Id 查询审计。生产请配置 PostgreSQL 并执行 docs/sql/agent_audit.postgresql.sql；未配连接串时仅为进程内内存。"
    />

    <el-card shadow="never">
      <el-form :inline="true" @submit.prevent>
        <el-form-item label="会话 Id">
          <el-input
            v-model="sessionId"
            clearable
            placeholder="对话页或悬浮窗发送后可获得"
            style="width: 360px"
            @keyup.enter="load"
          />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="loading" @click="load">查询</el-button>
        </el-form-item>
      </el-form>

      <el-table v-loading="loading" :data="rows" size="small" empty-text="暂无记录">
        <el-table-column prop="at" label="时间" width="180" />
        <el-table-column prop="intent" label="意图" width="140" />
        <el-table-column prop="userMessage" label="用户" min-width="160" show-overflow-tooltip />
        <el-table-column prop="assistantReply" label="助手" min-width="200" show-overflow-tooltip />
        <el-table-column label="工具" min-width="140">
          <template #default="{ row }">
            <span v-if="!row.toolCalls?.length">—</span>
            <el-tag
              v-for="t in row.toolCalls || []"
              :key="t.toolName + t.elapsedMs"
              size="small"
              class="mr-4px"
              :type="t.success ? 'success' : 'danger'"
            >
              {{ t.toolName }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="标记" width="120">
          <template #default="{ row }">
            <el-tag v-if="row.permissionDenied" type="danger" size="small">拒权</el-tag>
            <el-tag v-if="row.approvalRequired" type="warning" size="small">需确认</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="traceId" label="Trace" width="120" show-overflow-tooltip />
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import AgentAPI from "@/api/agent";
import type { AgentAuditRecord } from "@/api/agent/types";

defineOptions({ name: "AgentAudit" });

const route = useRoute();
const sessionId = ref(String(route.query.sessionId || ""));
const loading = ref(false);
const rows = ref<AgentAuditRecord[]>([]);

async function load() {
  if (!sessionId.value.trim()) {
    ElMessage.warning("请填写会话 Id");
    return;
  }
  loading.value = true;
  try {
    rows.value = (await AgentAPI.listAudit(sessionId.value.trim())) || [];
  } catch {
    rows.value = [];
  } finally {
    loading.value = false;
  }
}

onMounted(() => {
  if (sessionId.value) load();
});
</script>

<style lang="scss" scoped>
.mb-12px {
  margin-bottom: 12px;
}
.mr-4px {
  margin-right: 4px;
}
</style>
