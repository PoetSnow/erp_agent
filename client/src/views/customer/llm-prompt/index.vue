<template>
  <div class="app-container">
    <el-alert
      title="按营业域维护 LLM 提示词。平台默认兜底；客户绑定后，发布调理快照时会打入 Payload.LlmPrompt，供 AI 大脑调用。"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px"
    />

    <el-card shadow="never" class="mb-12px">
      <template #header><span>平台默认提示词</span></template>
      <el-form :inline="true">
        <el-form-item label="启用提示词">
          <el-select
            v-model="platformDefault.defaultPromptId"
            filterable
            clearable
            placeholder="选择提示词"
            style="width: 360px"
            :loading="platformLoading"
          >
            <el-option
              v-for="p in enabledPrompts"
              :key="p.id"
              :value="p.id"
              :label="`${p.name}（${p.code} · ${p.businessDomain || '—'}）`"
            />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button v-hasPerm="['llm-prompt-update']" type="primary" :loading="platformSaving" @click="savePlatformDefault">
            保存平台默认
          </el-button>
        </el-form-item>
      </el-form>
      <el-descriptions v-if="platformDefault.defaultPromptId" :column="3" size="small" border>
        <el-descriptions-item label="当前">{{ platformDefault.promptName || "—" }}</el-descriptions-item>
        <el-descriptions-item label="编码">{{ platformDefault.promptCode || "—" }}</el-descriptions-item>
        <el-descriptions-item label="营业域">{{ platformDefault.businessDomain || "—" }}</el-descriptions-item>
      </el-descriptions>
      <el-alert
        v-else
        type="warning"
        :closable="false"
        show-icon
        title="尚未配置平台默认提示词；未单独绑定的客户发布快照时可能没有 LlmPrompt。"
      />
    </el-card>

    <el-tabs v-model="activeTab">
      <el-tab-pane label="提示词目录" name="prompts">
        <div class="search-bar">
          <el-form :inline="true">
            <el-form-item label="关键字">
              <el-input v-model="queryParams.keywords" placeholder="编码/名称/营业域" clearable @keyup.enter="handleQuery" />
            </el-form-item>
            <el-form-item label="营业域">
              <el-input v-model="queryParams.businessDomain" placeholder="如 clinic" clearable style="width: 140px" />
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
            <el-button v-hasPerm="['llm-prompt-create']" type="success" icon="plus" @click="openDialog()">新增</el-button>
            <el-button v-hasPerm="['llm-prompt-delete']" type="danger" :disabled="!selectIds.length" icon="delete" @click="handleDelete()">
              删除
            </el-button>
          </div>
          <el-table v-loading="loading" :data="pageData" @selection-change="(rows) => (selectIds = rows.map((r) => r.id!))">
            <el-table-column type="selection" width="55" />
            <el-table-column prop="code" label="编码" width="150" />
            <el-table-column prop="name" label="名称" min-width="140" />
            <el-table-column prop="businessDomain" label="营业域" width="120" />
            <el-table-column prop="sortNo" label="排序" width="70" />
            <el-table-column label="平台默认" width="90">
              <template #default="{ row }">
                <el-tag v-if="String(row.id) === String(platformDefault.defaultPromptId)" type="primary" size="small">默认</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="状态" width="80">
              <template #default="{ row }">
                <el-tag :type="row.status !== false ? 'success' : 'info'">{{ row.status !== false ? "启用" : "停用" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="140" fixed="right">
              <template #default="{ row }">
                <el-button v-hasPerm="['llm-prompt-update']" type="primary" link size="small" @click="openDialog(row.id)">编辑</el-button>
                <el-button v-hasPerm="['llm-prompt-delete']" type="danger" link size="small" @click="handleDelete(row.id)">删除</el-button>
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
              <el-button v-hasPerm="['llm-prompt-bind']" type="success" icon="plus" @click="openBindDialog">绑定客户</el-button>
            </el-form-item>
          </el-form>
        </div>
        <el-card shadow="never">
          <el-table v-loading="bindingLoading" :data="bindingData">
            <el-table-column prop="customerName" label="客户" min-width="140" show-overflow-tooltip />
            <el-table-column prop="promptName" label="提示词" min-width="140" />
            <el-table-column prop="promptCode" label="编码" width="140" />
            <el-table-column prop="businessDomain" label="营业域" width="110" />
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
                  v-hasPerm="['llm-prompt-bind']"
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="760px" @closed="closeDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="120px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="formData.code" :disabled="!!formData.id" placeholder="如 ClinicPrompt" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="formData.name" placeholder="展示名称" />
        </el-form-item>
        <el-form-item label="营业域" prop="businessDomain">
          <el-input v-model="formData.businessDomain" placeholder="clinic / pharmacy / wellness" />
        </el-form-item>
        <el-form-item label="系统提示词" prop="systemPrompt">
          <el-input v-model="formData.systemPrompt" type="textarea" :rows="5" placeholder="System Prompt" />
        </el-form-item>
        <el-form-item label="用户提示模板" prop="userPromptTemplate">
          <el-input
            v-model="formData.userPromptTemplate"
            type="textarea"
            :rows="6"
            placeholder="可含 {{pulse}} / {{facts}} 占位"
          />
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

    <el-dialog v-model="bindDialog.visible" title="绑定客户提示词" width="480px" destroy-on-close>
      <el-form label-width="88px">
        <el-form-item label="客户" required>
          <el-select v-model="bindForm.customerId" filterable style="width: 100%">
            <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="提示词" required>
          <el-select v-model="bindForm.promptId" filterable style="width: 100%">
            <el-option
              v-for="p in enabledPrompts"
              :key="p.id"
              :value="p.id"
              :label="`${p.name}（${p.code} · ${p.businessDomain}）`"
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
defineOptions({ name: "LlmPromptManage", inheritAttrs: false });

import LlmPromptAPI from "@/api/customer/llmPrompt";
import { loadCustomerOptions } from "@/api/customer/common";
import type { LlmPromptCustomerBindingDto, LlmPromptDto, LlmPromptPlatformDefaultDto } from "@/api/customer/types";
import { ElMessage, ElMessageBox } from "element-plus";

const activeTab = ref("prompts");
const loading = ref(false);
const saving = ref(false);
const platformLoading = ref(false);
const platformSaving = ref(false);
const bindingLoading = ref(false);
const bindSaving = ref(false);
const selectIds = ref<Array<number | string>>([]);
const total = ref(0);
const pageData = ref<LlmPromptDto[]>([]);
const enabledPrompts = ref<LlmPromptDto[]>([]);
const customerOptions = ref<{ value: number; label: string }[]>([]);
const bindingTotal = ref(0);
const bindingData = ref<LlmPromptCustomerBindingDto[]>([]);
const platformDefault = reactive<LlmPromptPlatformDefaultDto>({});

const queryParams = reactive({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
  businessDomain: "",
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
const defaultForm = (): LlmPromptDto => ({
  code: "",
  name: "",
  businessDomain: "clinic",
  systemPrompt: "",
  userPromptTemplate: "脉象事实：{{pulse}}\n其它字段：{{facts}}\n请给出一个体质衍生标签。",
  sortNo: 10,
  status: true,
  remark: "",
});
const formData = reactive<LlmPromptDto>(defaultForm());
const bindForm = reactive({
  customerId: undefined as number | undefined,
  promptId: undefined as number | string | undefined,
  remark: "",
});

const rules = {
  code: [{ required: true, message: "请输入编码", trigger: "blur" }],
  name: [{ required: true, message: "请输入名称", trigger: "blur" }],
  businessDomain: [{ required: true, message: "请输入营业域", trigger: "blur" }],
  systemPrompt: [{ required: true, message: "请输入系统提示词", trigger: "blur" }],
  userPromptTemplate: [{ required: true, message: "请输入用户提示模板", trigger: "blur" }],
};

async function loadPlatformDefault() {
  platformLoading.value = true;
  try {
    Object.assign(platformDefault, await LlmPromptAPI.getPlatformDefault());
  } finally {
    platformLoading.value = false;
  }
}

async function loadEnabled() {
  enabledPrompts.value = await LlmPromptAPI.listEnabled();
}

async function savePlatformDefault() {
  if (!platformDefault.defaultPromptId) {
    ElMessage.warning("请选择提示词");
    return;
  }
  platformSaving.value = true;
  try {
    await LlmPromptAPI.setPlatformDefault(platformDefault.defaultPromptId);
    ElMessage.success("平台默认已保存");
    await loadPlatformDefault();
  } finally {
    platformSaving.value = false;
  }
}

async function handleQuery() {
  loading.value = true;
  try {
    const res = await LlmPromptAPI.getPage(queryParams);
    pageData.value = res.list || [];
    total.value = res.totalCount || 0;
  } finally {
    loading.value = false;
  }
}

async function handleBindingQuery() {
  bindingLoading.value = true;
  try {
    const res = await LlmPromptAPI.getBindings(bindingQuery);
    bindingData.value = res.list || [];
    bindingTotal.value = res.totalCount || 0;
  } finally {
    bindingLoading.value = false;
  }
}

function openDialog(id?: number | string) {
  dialog.title = id ? "编辑提示词" : "新增提示词";
  dialog.visible = true;
  if (id) {
    LlmPromptAPI.getFormData(id).then((data) => Object.assign(formData, data));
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
        await LlmPromptAPI.update(formData.id, formData);
      } else {
        await LlmPromptAPI.add(formData);
      }
      ElMessage.success("保存成功");
      dialog.visible = false;
      await Promise.all([handleQuery(), loadEnabled(), loadPlatformDefault()]);
    } finally {
      saving.value = false;
    }
  });
}

function handleDelete(id?: number | string) {
  const ids = id ? [id] : selectIds.value;
  if (!ids.length) return ElMessage.warning("请勾选删除项");
  ElMessageBox.confirm("确认删除所选提示词？", "警告", { type: "warning" }).then(async () => {
    await LlmPromptAPI.deleteByIds(ids);
    ElMessage.success("删除成功");
    handleQuery();
    loadEnabled();
  });
}

function openBindDialog() {
  bindForm.customerId = undefined;
  bindForm.promptId = undefined;
  bindForm.remark = "";
  bindDialog.visible = true;
}

async function submitBind() {
  if (!bindForm.customerId || !bindForm.promptId) {
    ElMessage.warning("请选择客户和提示词");
    return;
  }
  bindSaving.value = true;
  try {
    await LlmPromptAPI.bindCustomer({
      customerId: bindForm.customerId,
      promptId: bindForm.promptId,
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
  ElMessageBox.confirm("确认撤销该客户的提示词绑定？撤销后将回退到平台默认。", "提示", { type: "warning" }).then(async () => {
    await LlmPromptAPI.revokeBinding(id);
    ElMessage.success("已撤销");
    handleBindingQuery();
  });
}

onMounted(async () => {
  customerOptions.value = await loadCustomerOptions();
  await Promise.all([loadEnabled(), loadPlatformDefault(), handleQuery(), handleBindingQuery()]);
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
