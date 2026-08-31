<template>
  <div class="app-container">
    <el-alert
      class="mb-12px"
      type="info"
      :closable="false"
      show-icon
      title="知识库供助手「知识车道」检索。需配置 Agent PostgreSQL（pgvector）并启动 Agent Host。"
    />

    <el-row :gutter="12" class="mb-12px">
      <el-col :span="16">
        <el-card shadow="never" v-loading="statusLoading">
          <template #header>
            <div class="hdr">
              <span>知识库状态</span>
              <el-button size="small" @click="loadStatus">刷新</el-button>
            </div>
          </template>
          <el-descriptions v-if="status" :column="2" border size="small">
            <el-descriptions-item label="启用">{{ status.enabled ? "是" : "否" }}</el-descriptions-item>
            <el-descriptions-item label="提供方">{{ status.provider }}</el-descriptions-item>
            <el-descriptions-item label="连接串">
              {{ status.hasConnectionString ? "已配置" : "未配置" }}
            </el-descriptions-item>
            <el-descriptions-item label="文档 / 切块">
              {{ status.counts?.documents ?? 0 }} / {{ status.counts?.chunks ?? 0 }}
            </el-descriptions-item>
            <el-descriptions-item label="Embedding">
              {{ status.embedding?.model || "—" }}（{{ status.embedding?.dimensions || "-" }} 维）
            </el-descriptions-item>
            <el-descriptions-item label="端点">{{ status.embedding?.endpoint || "—" }}</el-descriptions-item>
          </el-descriptions>
          <el-alert
            v-if="status?.counts?.error"
            class="mt-12px"
            type="error"
            :closable="false"
            :title="status.counts.error"
          />
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="never">
          <template #header>上传文档</template>
          <el-form label-width="64px" size="small">
            <el-form-item label="域名">
              <el-input v-model="uploadDomain" placeholder="如 aftersales / policy" />
            </el-form-item>
            <el-form-item label="标题">
              <el-input v-model="uploadTitle" placeholder="可选" />
            </el-form-item>
            <el-form-item label="文件">
              <el-upload
                :auto-upload="false"
                :limit="1"
                :on-change="onFileChange"
                :on-remove="() => (uploadFile = null)"
              >
                <el-button type="primary" plain>选择文件</el-button>
              </el-upload>
            </el-form-item>
            <el-button
              v-hasPerm="['agent-knowledge-upload']"
              type="primary"
              :loading="uploading"
              :disabled="!uploadFile"
              @click="doUpload"
            >
              上传入库
            </el-button>
          </el-form>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="never" class="mb-12px">
      <template #header>粘贴文本入库</template>
      <el-input
        v-model="pasteText"
        type="textarea"
        :rows="5"
        placeholder="粘贴 Markdown / 纯文本"
      />
      <div class="mt-10px">
        <el-button
          v-hasPerm="['agent-knowledge-upload']"
          type="success"
          :loading="pasting"
          :disabled="!pasteText.trim()"
          @click="doPaste"
        >
          提交文本
        </el-button>
      </div>
    </el-card>

    <el-card shadow="never" class="mb-12px">
      <template #header>调试检索</template>
      <el-form :inline="true" @submit.prevent>
        <el-form-item label="问句">
          <el-input v-model="searchQ" style="width: 360px" clearable @keyup.enter="doSearch" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="searching" @click="doSearch">检索</el-button>
        </el-form-item>
      </el-form>
      <el-table v-if="hits.length" :data="hits" size="small" max-height="320">
        <el-table-column prop="title" label="标题" width="160" />
        <el-table-column prop="domain" label="域" width="100" />
        <el-table-column prop="score" label="分数" width="90" />
        <el-table-column prop="content" label="内容" min-width="280" show-overflow-tooltip />
      </el-table>
    </el-card>

    <el-card shadow="never">
      <template #header>最近文档</template>
      <el-table :data="status?.documents || []" size="small" v-loading="statusLoading">
        <el-table-column prop="id" label="Id" min-width="160" show-overflow-tooltip />
        <el-table-column prop="title" label="标题" min-width="140" />
        <el-table-column prop="domain" label="域" width="120" />
        <el-table-column prop="status" label="状态" width="90" />
        <el-table-column label="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-button
              v-hasPerm="['agent-knowledge-delete']"
              link
              type="danger"
              @click="doDelete(row.id)"
            >
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import type { UploadFile } from "element-plus";
import AgentAPI from "@/api/agent";
import type { AgentKnowledgeStatus } from "@/api/agent/types";

defineOptions({ name: "AgentKnowledge" });

const status = ref<AgentKnowledgeStatus | null>(null);
const statusLoading = ref(false);
const uploadDomain = ref("general");
const uploadTitle = ref("");
const uploadFile = ref<File | null>(null);
const uploading = ref(false);
const pasteText = ref("");
const pasting = ref(false);
const searchQ = ref("");
const searching = ref(false);
const hits = ref<any[]>([]);

async function loadStatus() {
  statusLoading.value = true;
  try {
    status.value = await AgentAPI.knowledgeStatus();
  } catch {
    status.value = null;
  } finally {
    statusLoading.value = false;
  }
}

function onFileChange(file: UploadFile) {
  uploadFile.value = (file.raw as File) || null;
}

async function doUpload() {
  if (!uploadFile.value) return;
  uploading.value = true;
  try {
    await AgentAPI.knowledgeUpload(uploadFile.value, {
      domain: uploadDomain.value || "general",
      title: uploadTitle.value || undefined,
    });
    ElMessage.success("上传成功");
    uploadFile.value = null;
    uploadTitle.value = "";
    await loadStatus();
  } finally {
    uploading.value = false;
  }
}

async function doPaste() {
  pasting.value = true;
  try {
    await AgentAPI.knowledgeIngestText({
      text: pasteText.value,
      domain: uploadDomain.value || "general",
      title: uploadTitle.value || undefined,
    });
    ElMessage.success("入库成功");
    pasteText.value = "";
    await loadStatus();
  } finally {
    pasting.value = false;
  }
}

async function doSearch() {
  if (!searchQ.value.trim()) return;
  searching.value = true;
  try {
    const res = await AgentAPI.knowledgeSearch(searchQ.value.trim());
    hits.value = res.hits || [];
  } finally {
    searching.value = false;
  }
}

async function doDelete(id: string) {
  await ElMessageBox.confirm("确认删除该文档及其切块？", "提示", { type: "warning" });
  await AgentAPI.knowledgeDelete(id);
  ElMessage.success("已删除");
  await loadStatus();
}

onMounted(loadStatus);
</script>

<style lang="scss" scoped>
.hdr {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.mt-10px {
  margin-top: 10px;
}
.mt-12px {
  margin-top: 12px;
}
.mb-12px {
  margin-bottom: 12px;
}
</style>
