<template>
  <div class="app-container">
    <el-alert
      class="mb-12px"
      type="info"
      :closable="false"
      show-icon
      title="Agent 运行时 LLM（与客户中心「LLM 模型」目录不同：此处热切换 Agent Host 当前使用的对话模型）。"
    />

    <el-card shadow="never" class="mb-12px" v-loading="loading">
      <template #header>
        <div class="hdr">
          <span>当前激活</span>
          <div>
            <el-button size="small" @click="refresh">刷新</el-button>
            <el-button
              v-hasPerm="['agent-llm-manage']"
              size="small"
              type="primary"
              :loading="probing"
              @click="probe"
            >
              探测连通
            </el-button>
          </div>
        </div>
      </template>
      <el-descriptions v-if="status?.active" :column="2" border size="small">
        <el-descriptions-item label="启用">{{ status.enabled ? "是" : "否" }}</el-descriptions-item>
        <el-descriptions-item label="就绪">
          {{ status.active.ready ? "是" : "否" }}
        </el-descriptions-item>
        <el-descriptions-item label="Profile">{{ status.active.profileCode }}</el-descriptions-item>
        <el-descriptions-item label="名称">{{ status.active.name }}</el-descriptions-item>
        <el-descriptions-item label="模型">{{ status.active.modelName }}</el-descriptions-item>
        <el-descriptions-item label="端点">{{ status.active.endpoint }}</el-descriptions-item>
      </el-descriptions>
    </el-card>

    <el-card shadow="never">
      <template #header>切换 Profile</template>
      <el-table :data="profiles" size="small" v-loading="loading">
        <el-table-column prop="code" label="编码" width="140" />
        <el-table-column prop="name" label="名称" min-width="120" />
        <el-table-column prop="providerCode" label="提供商" width="120" />
        <el-table-column prop="modelName" label="模型" width="160" />
        <el-table-column prop="endpoint" label="端点" min-width="200" show-overflow-tooltip />
        <el-table-column label="操作" width="120" fixed="right">
          <template #default="{ row }">
            <el-button
              v-hasPerm="['agent-llm-manage']"
              link
              type="primary"
              :disabled="row.code === status?.active?.profileCode"
              @click="activate(row.code)"
            >
              启用
            </el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="mt-12px">
        <el-button v-hasPerm="['agent-llm-manage']" @click="clearOverride">清除运行时覆盖</el-button>
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import AgentAPI from "@/api/agent";
import type { AgentLlmProfileView, AgentLlmStatus } from "@/api/agent/types";

defineOptions({ name: "AgentLlmRuntime" });

const loading = ref(false);
const probing = ref(false);
const status = ref<AgentLlmStatus | null>(null);
const profiles = ref<AgentLlmProfileView[]>([]);

async function refresh() {
  loading.value = true;
  try {
    const [s, p] = await Promise.all([AgentAPI.llmStatus(), AgentAPI.llmProfiles()]);
    status.value = s;
    profiles.value = p || [];
  } catch {
    status.value = null;
    profiles.value = [];
  } finally {
    loading.value = false;
  }
}

async function activate(code: string) {
  await AgentAPI.llmActivate({ profileCode: code });
  ElMessage.success(`已切换到 ${code}`);
  await refresh();
}

async function clearOverride() {
  await AgentAPI.llmClearOverride();
  ElMessage.success("已清除覆盖");
  await refresh();
}

async function probe() {
  probing.value = true;
  try {
    const r = await AgentAPI.llmProbe();
    if (r?.ok) {
      ElMessage.success(`连通正常${r.latencyMs != null ? `（${r.latencyMs}ms）` : ""}`);
    } else {
      ElMessage.warning(r?.message || "探测未通过");
    }
  } finally {
    probing.value = false;
  }
}

onMounted(refresh);
</script>

<style lang="scss" scoped>
.hdr {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.mb-12px {
  margin-bottom: 12px;
}
.mt-12px {
  margin-top: 12px;
}
</style>
