<template>
  <div class="app-container">
    <el-alert
      title="维护可调用的 LLM 实例（本地多台 / 云端均可）。平台默认兜底；为客户单独绑定后，该客户走专属模型（与收费包同构）。"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px"
    />

    <el-card shadow="never" class="mb-12px">
      <template #header><span>平台默认 LLM</span></template>
      <el-form :inline="true">
        <el-form-item label="启用模型">
          <el-select
            v-model="platformConfig.defaultProfileId"
            filterable
            clearable
            placeholder="选择模型"
            style="width: 320px"
            :loading="platformLoading"
          >
            <el-option
              v-for="p in enabledProfiles"
              :key="p.id"
              :value="p.id"
              :label="`${p.name}（${p.code} · ${p.modelName || '—'}）`"
            />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button v-hasPerm="['llm-profile-update']" type="primary" :loading="platformSaving" @click="savePlatformConfig">
            保存平台默认
          </el-button>
        </el-form-item>
      </el-form>
      <el-descriptions v-if="platformConfig.defaultProfileId" :column="3" size="small" border>
        <el-descriptions-item label="当前">{{ platformConfig.defaultProfileName || "—" }}</el-descriptions-item>
        <el-descriptions-item label="模型">{{ platformConfig.modelName || "—" }}</el-descriptions-item>
        <el-descriptions-item label="端点">{{ platformConfig.endpoint || "—" }}</el-descriptions-item>
      </el-descriptions>
      <el-alert v-else type="warning" :closable="false" show-icon title="尚未配置平台默认模型；未单独绑定的客户将没有可用 LLM。" />
    </el-card>

    <el-tabs v-model="activeTab">
      <el-tab-pane label="模型目录" name="profiles">
        <div class="search-bar">
          <el-form :inline="true">
            <el-form-item label="关键字">
              <el-input v-model="queryParams.keywords" placeholder="编码/名称/模型" clearable @keyup.enter="handleQuery" />
            </el-form-item>
            <el-form-item label="状态">
              <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 100px">
                <el-option label="启用" :value="true" />
                <el-option label="停用" :value="false" />
              </el-select>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <el-card shadow="never">
          <div class="mb-10px">
            <el-button v-hasPerm="['llm-profile-create']" type="success" icon="plus" @click="openDialog()">新增</el-button>
            <el-button v-hasPerm="['llm-profile-delete']" type="danger" :disabled="!selectIds.length" icon="delete" @click="handleDelete()">
              删除
            </el-button>
          </div>
          <el-table v-loading="loading" :data="pageData" @selection-change="(rows) => (selectIds = rows.map((r) => r.id!))">
            <el-table-column type="selection" width="55" />
            <el-table-column prop="code" label="编码" width="140" />
            <el-table-column prop="name" label="名称" min-width="120" />
            <el-table-column prop="providerCode" label="提供商" width="120" />
            <el-table-column prop="modelName" label="模型名" width="140" />
            <el-table-column prop="endpoint" label="端点" min-width="180" show-overflow-tooltip />
            <el-table-column prop="sortNo" label="排序" width="70" />
            <el-table-column label="平台默认" width="90">
              <template #default="{ row }">
                <el-tag v-if="String(row.id) === String(platformConfig.defaultProfileId)" type="primary" size="small">默认</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="状态" width="80">
              <template #default="{ row }">
                <el-tag :type="row.status !== false ? 'success' : 'info'">{{ row.status !== false ? "启用" : "停用" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="140" fixed="right">
              <template #default="{ row }">
                <el-button v-hasPerm="['llm-profile-update']" type="primary" link size="small" @click="openDialog(row.id)">编辑</el-button>
                <el-button v-hasPerm="['llm-profile-delete']" type="danger" link size="small" @click="handleDelete(row.id)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <pagination
            v-if="total > 0"
            v-model:total="total"
            v-model:page="queryParams.pageIndex!"
            v-model:limit="queryParams.pageSize!"
            @pagination="handleQuery"
          />
        </el-card>
      </el-tab-pane>

      <el-tab-pane label="客户绑定" name="bindings">
        <div class="search-bar">
          <el-form :inline="true">
            <el-form-item label="客户">
              <el-select v-model="bindingQuery.customerId" filterable clearable placeholder="全部" style="width: 220px">
                <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
              </el-select>
            </el-form-item>
            <el-form-item label="状态">
              <el-select v-model="bindingQuery.status" clearable placeholder="全部" style="width: 100px">
                <el-option label="生效" :value="1" />
                <el-option label="已撤销" :value="2" />
              </el-select>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" icon="search" @click="handleBindingQuery">搜索</el-button>
              <el-button v-hasPerm="['llm-profile-bind']" type="success" icon="plus" @click="openBindDialog">绑定客户</el-button>
            </el-form-item>
          </el-form>
        </div>
        <el-card shadow="never">
          <el-table v-loading="bindingLoading" :data="bindingData">
            <el-table-column prop="customerName" label="客户" min-width="140" show-overflow-tooltip />
            <el-table-column prop="profileName" label="模型" min-width="120" />
            <el-table-column prop="profileCode" label="编码" width="130" />
            <el-table-column prop="endpoint" label="端点" min-width="160" show-overflow-tooltip />
            <el-table-column label="状态" width="90">
              <template #default="{ row }">
                <el-tag :type="row.status === 1 ? 'success' : 'info'" size="small">{{ row.status === 1 ? "生效" : "已撤销" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="effectiveFrom" label="生效" width="170" />
            <el-table-column prop="expireAt" label="过期" width="170" />
            <el-table-column label="操作" width="100" fixed="right">
              <template #default="{ row }">
                <el-button
                  v-if="row.status === 1"
                  v-hasPerm="['llm-profile-bind']"
                  type="danger"
                  link
                  size="small"
                  @click="revokeBinding(row.id)"
                >
                  撤销
                </el-button>
              </template>
            </el-table-column>
          </el-table>
          <pagination
            v-if="bindingTotal > 0"
            v-model:total="bindingTotal"
            v-model:page="bindingQuery.pageIndex!"
            v-model:limit="bindingQuery.pageSize!"
            @pagination="handleBindingQuery"
          />
        </el-card>
      </el-tab-pane>
    </el-tabs>

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="640px" @closed="closeDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="110px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="formData.code" :disabled="!!formData.id" placeholder="如 Local-A / DeepSeek" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="formData.name" placeholder="展示名称" />
        </el-form-item>
        <el-form-item label="提供商" prop="providerCode">
          <el-input v-model="formData.providerCode" placeholder="openai-compatible / azure / local" />
        </el-form-item>
        <el-form-item label="模型名" prop="modelName">
          <el-input v-model="formData.modelName" placeholder="如 gpt-4o-mini / qwen2.5" />
        </el-form-item>
        <el-form-item label="API 端点" prop="endpoint">
          <el-input v-model="formData.endpoint" placeholder="本地多实例填不同地址，如 http://10.0.0.8:8000/v1" />
        </el-form-item>
        <el-form-item label="密钥引用">
          <el-input v-model="formData.secretRef" placeholder="Vault/KMS 引用或本地密钥占位" />
        </el-form-item>
        <el-form-item label="扩展 JSON">
          <el-input v-model="formData.configJson" type="textarea" :rows="3" placeholder='{"temperature":0.3,"maxTokens":2048}' />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="formData.sortNo" :min="0" :max="9999" />
        </el-form-item>
        <el-form-item label="启用">
          <el-switch v-model="formData.status" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="formData.remark" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialog.visible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submitForm">确定</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="bindDialog.visible" title="绑定客户 LLM" width="480px" destroy-on-close>
      <el-form label-width="88px">
        <el-form-item label="客户" required>
          <el-select v-model="bindForm.customerId" filterable style="width: 100%">
            <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="模型" required>
          <el-select v-model="bindForm.profileId" filterable style="width: 100%">
            <el-option
              v-for="p in enabledProfiles"
              :key="p.id"
              :value="p.id"
              :label="`${p.name}（${p.code}）`"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="bindForm.remark" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="bindDialog.visible = false">取消</el-button>
        <el-button type="primary" :loading="bindSaving" @click="submitBind">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "LlmProfileManage", inheritAttrs: false });

import LlmProfileAPI from "@/api/customer/llmProfile";
import { loadCustomerOptions } from "@/api/customer/common";
import type { LlmCustomerBindingDto, LlmPlatformConfigDto, LlmProfileDto } from "@/api/customer/types";
import { ElMessage, ElMessageBox } from "element-plus";

const activeTab = ref("profiles");
const loading = ref(false);
const saving = ref(false);
const platformLoading = ref(false);
const platformSaving = ref(false);
const bindingLoading = ref(false);
const bindSaving = ref(false);
const selectIds = ref<Array<number | string>>([]);
const total = ref(0);
const pageData = ref<LlmProfileDto[]>([]);
const enabledProfiles = ref<LlmProfileDto[]>([]);
const customerOptions = ref<{ value: number; label: string }[]>([]);
const bindingTotal = ref(0);
const bindingData = ref<LlmCustomerBindingDto[]>([]);
const platformConfig = reactive<LlmPlatformConfigDto>({});

const queryParams = reactive({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
  status: undefined as boolean | undefined,
});

const bindingQuery = reactive({
  pageIndex: 1,
  pageSize: 10,
  customerId: undefined as number | undefined,
  status: 1 as number | undefined,
});

const dialog = reactive({ visible: false, title: "" });
const bindDialog = reactive({ visible: false });
const formRef = ref();
const defaultForm = (): LlmProfileDto => ({
  code: "",
  name: "",
  providerCode: "openai-compatible",
  modelName: "",
  endpoint: "",
  configJson: '{"temperature":0.3,"maxTokens":2048}',
  secretRef: "",
  sortNo: 10,
  status: true,
  remark: "",
});
const formData = reactive<LlmProfileDto>(defaultForm());
const bindForm = reactive({
  customerId: undefined as number | undefined,
  profileId: undefined as number | string | undefined,
  remark: "",
});

const rules = {
  code: [{ required: true, message: "请输入编码", trigger: "blur" }],
  name: [{ required: true, message: "请输入名称", trigger: "blur" }],
};

async function loadPlatformConfig() {
  platformLoading.value = true;
  try {
    Object.assign(platformConfig, await LlmProfileAPI.getPlatformConfig());
  } finally {
    platformLoading.value = false;
  }
}

async function loadEnabled() {
  enabledProfiles.value = await LlmProfileAPI.listEnabled();
}

async function savePlatformConfig() {
  if (!platformConfig.defaultProfileId) {
    ElMessage.warning("请选择模型");
    return;
  }
  platformSaving.value = true;
  try {
    await LlmProfileAPI.setPlatformConfig(platformConfig.defaultProfileId);
    ElMessage.success("平台默认已保存");
    await loadPlatformConfig();
  } finally {
    platformSaving.value = false;
  }
}

async function handleQuery() {
  loading.value = true;
  try {
    const res = await LlmProfileAPI.getPage(queryParams);
    pageData.value = res.list || [];
    total.value = res.totalCount || 0;
  } finally {
    loading.value = false;
  }
}

async function handleBindingQuery() {
  bindingLoading.value = true;
  try {
    const res = await LlmProfileAPI.getBindings(bindingQuery);
    bindingData.value = res.list || [];
    bindingTotal.value = res.totalCount || 0;
  } finally {
    bindingLoading.value = false;
  }
}

function openDialog(id?: number | string) {
  dialog.title = id ? "编辑模型" : "新增模型";
  dialog.visible = true;
  if (id) {
    LlmProfileAPI.getFormData(id).then((data) => Object.assign(formData, data));
  } else {
    Object.assign(formData, defaultForm());
  }
}

function closeDialog() {
  Object.assign(formData, defaultForm());
  formRef.value?.resetFields?.();
}

function submitForm() {
  formRef.value?.validate(async (ok: boolean) => {
    if (!ok) return;
    saving.value = true;
    try {
      if (formData.id) {
        await LlmProfileAPI.update(formData.id, formData);
      } else {
        await LlmProfileAPI.add(formData);
      }
      ElMessage.success("保存成功");
      dialog.visible = false;
      await Promise.all([handleQuery(), loadEnabled(), loadPlatformConfig()]);
    } finally {
      saving.value = false;
    }
  });
}

function handleDelete(id?: number | string) {
  const ids = id ? [id] : selectIds.value;
  if (!ids.length) return ElMessage.warning("请勾选删除项");
  ElMessageBox.confirm("确认删除所选模型？", "警告", { type: "warning" }).then(async () => {
    await LlmProfileAPI.deleteByIds(ids);
    ElMessage.success("删除成功");
    handleQuery();
    loadEnabled();
  });
}

function openBindDialog() {
  bindForm.customerId = undefined;
  bindForm.profileId = undefined;
  bindForm.remark = "";
  bindDialog.visible = true;
}

async function submitBind() {
  if (!bindForm.customerId || !bindForm.profileId) {
    ElMessage.warning("请选择客户和模型");
    return;
  }
  bindSaving.value = true;
  try {
    await LlmProfileAPI.bindCustomer({
      customerId: bindForm.customerId,
      profileId: bindForm.profileId,
      remark: bindForm.remark,
    });
    ElMessage.success("绑定成功");
    bindDialog.visible = false;
    handleBindingQuery();
  } finally {
    bindSaving.value = false;
  }
}

function revokeBinding(id: number | string) {
  ElMessageBox.confirm("确认撤销该客户的 LLM 绑定？撤销后将回退到平台默认。", "提示", { type: "warning" }).then(async () => {
    await LlmProfileAPI.revokeBinding(id);
    ElMessage.success("已撤销");
    handleBindingQuery();
  });
}

onMounted(async () => {
  customerOptions.value = await loadCustomerOptions();
  await Promise.all([loadEnabled(), loadPlatformConfig(), handleQuery(), handleBindingQuery()]);
});
</script>

<style scoped>
.mb-12px {
  margin-bottom: 12px;
}
.mb-10px {
  margin-bottom: 10px;
}
</style>
