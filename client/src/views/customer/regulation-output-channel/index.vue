<template>
  <div class="app-container">
    <el-alert
      title="平台在此维护输出维度（矩阵列）。支持「平台默认」与「指定客户」两套配置；推荐方案页只读取、不维护列。"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px"
    />
    <el-alert
      v-if="lockedCustomer"
      :title="`正在为「${lockedCustomer.label}」配置输出维度`"
      type="warning"
      :closable="false"
      show-icon
      class="mb-12px"
    />
    <div class="search-bar">
      <el-form :inline="true">
        <el-form-item v-if="!lockedCustomerId" label="配置范围">
          <el-radio-group v-model="scopeMode" @change="onScopeChange">
            <el-radio-button value="platform">平台默认</el-radio-button>
            <el-radio-button value="customer">指定客户</el-radio-button>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="scopeMode === 'customer' && !lockedCustomerId" label="客户">
          <el-select
            v-model="scopeCustomerId"
            placeholder="选择客户"
            filterable
            clearable
            style="width: 220px"
            @change="handleQuery"
          >
            <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="关键字">
          <el-input v-model="queryParams.keywords" placeholder="编码/名称" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
        </el-form-item>
      </el-form>
    </div>
    <el-card shadow="never">
      <div class="mb-10px">
        <el-button v-hasPerm="['regulation-output-channel-create']" type="success" icon="plus" @click="openDialog()">新增</el-button>
        <el-button
          v-if="canCloneFromPlatform"
          v-hasPerm="['regulation-output-channel-create']"
          type="primary"
          icon="CopyDocument"
          :loading="cloning"
          @click="cloneFromPlatformDefault"
        >
          从平台默认复制
        </el-button>
        <el-button v-hasPerm="['regulation-output-channel-delete']" type="danger" :disabled="!selectIds.length" icon="delete" @click="handleDelete()">删除</el-button>
      </div>
      <el-table v-loading="loading" :data="pageData" @selection-change="(rows) => (selectIds = rows.map((r) => r.id!))">
        <el-table-column type="selection" width="55" />
        <el-table-column v-if="showCustomerColumn" label="所属" width="120" show-overflow-tooltip>
          <template #default="{ row }">{{ formatCustomerName(row.customerId) }}</template>
        </el-table-column>
        <el-table-column prop="code" label="编码" width="160" />
        <el-table-column prop="name" label="显示名称（矩阵列）" min-width="140" />
        <el-table-column label="输出类型" width="120">
          <template #default="{ row }">{{ itemTypeLabel(row.itemType) }}</template>
        </el-table-column>
        <el-table-column prop="sortNo" label="排序" width="72" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status !== false ? 'success' : 'info'">{{ row.status !== false ? "启用" : "禁用" }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="120" show-overflow-tooltip />
        <el-table-column label="操作" width="140" fixed="right">
          <template #default="{ row }">
            <el-button v-hasPerm="['regulation-output-channel-update']" type="primary" link size="small" @click="openDialog(row.id)">编辑</el-button>
            <el-button v-hasPerm="['regulation-output-channel-delete']" type="danger" link size="small" @click="handleDelete(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <pagination v-if="total > 0" v-model:total="total" v-model:page="queryParams.pageIndex!" v-model:limit="queryParams.pageSize!" @pagination="handleQuery" />
    </el-card>

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="520px" @closed="closeDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="100px">
        <el-form-item v-if="!formData.id" label="配置范围">
          <el-tag v-if="effectiveScopeCustomerId">{{ formatCustomerName(effectiveScopeCustomerId) }}</el-tag>
          <el-tag v-else type="info">平台默认</el-tag>
          <p class="field-hint">新建记录将绑定当前筛选范围；编辑时不可改所属客户</p>
        </el-form-item>
        <el-form-item label="编码" prop="code">
          <el-input v-model="formData.code" :disabled="!!formData.id" placeholder="如 physical_therapy" />
        </el-form-item>
        <el-form-item label="显示名称" prop="name">
          <el-input v-model="formData.name" placeholder="客户看到的列名，如 理疗" />
        </el-form-item>
        <el-form-item label="输出类型" prop="itemType">
          <el-select v-model="formData.itemType" style="width: 100%" :disabled="!!formData.id">
            <el-option v-for="o in RegulationTemplateItemTypeOptions" :key="o.value" :value="o.value" :label="o.label" />
          </el-select>
          <p class="field-hint">创建后不可改类型（与规则引擎 itemType 绑定）</p>
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="formData.sortNo" :min="0" />
        </el-form-item>
        <el-form-item label="启用">
          <el-switch v-model="formData.status" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="formData.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="submit">确 定</el-button>
        <el-button @click="closeDialog">取 消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "RegulationOutputChannelManage", inheritAttrs: false });

import RegulationOutputChannelAPI from "@/api/customer/regulationOutputChannel";
import { loadCustomerOptions } from "@/api/customer/common";
import type { RegulationOutputChannelDto, RegulationOutputChannelSearchQuery } from "@/api/customer/types";
import { RegulationTemplateItemType, RegulationTemplateItemTypeOptions } from "@/api/customer/types";

const route = useRoute();

const loading = ref(false);
const cloning = ref(false);
const total = ref(0);
const selectIds = ref<Array<number | string>>([]);
const pageData = ref<RegulationOutputChannelDto[]>([]);
const formRef = ref();
const customerOptions = ref<{ value: number; label: string }[]>([]);
const scopeMode = ref<"platform" | "customer">("platform");
const scopeCustomerId = ref<number | null>(null);

const queryParams = reactive<RegulationOutputChannelSearchQuery>({
  pageIndex: 1,
  pageSize: 50,
  keywords: "",
  platformDefaultOnly: true,
  customerId: undefined,
});

const dialog = reactive({ visible: false, title: "" });

const lockedCustomerId = computed(() => {
  const raw = route.query.customerId;
  const id = typeof raw === "string" ? Number(raw) : Array.isArray(raw) ? Number(raw[0]) : NaN;
  return Number.isFinite(id) && id > 0 ? id : null;
});

const lockedCustomer = computed(() => {
  if (!lockedCustomerId.value) return null;
  return customerOptions.value.find((c) => c.value === lockedCustomerId.value) ?? null;
});

const effectiveScopeCustomerId = computed(() => {
  if (lockedCustomerId.value) return lockedCustomerId.value;
  if (scopeMode.value === "customer") return scopeCustomerId.value;
  return null;
});

const showCustomerColumn = computed(() => !!lockedCustomerId.value || scopeMode.value === "customer");

const canCloneFromPlatform = computed(() => !!effectiveScopeCustomerId.value);

const defaultForm = (): RegulationOutputChannelDto => ({
  code: "",
  name: "",
  itemType: RegulationTemplateItemType.Product,
  customerId: null,
  sortNo: 10,
  status: true,
  remark: "",
});

const formData = reactive<RegulationOutputChannelDto>(defaultForm());

const rules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
  itemType: [{ required: true, message: "请选择输出类型", trigger: "change" }],
};

function itemTypeLabel(itemType?: RegulationTemplateItemType) {
  return RegulationTemplateItemTypeOptions.find((o) => o.value === itemType)?.label ?? String(itemType ?? "-");
}

function formatCustomerName(customerId?: number | null) {
  if (!customerId) return "平台默认";
  return customerOptions.value.find((c) => c.value === customerId)?.label ?? `#${customerId}`;
}

function applyScopeToQuery() {
  if (lockedCustomerId.value) {
    scopeMode.value = "customer";
    scopeCustomerId.value = lockedCustomerId.value;
    queryParams.platformDefaultOnly = false;
    queryParams.customerId = lockedCustomerId.value;
    return;
  }
  if (scopeMode.value === "platform") {
    queryParams.platformDefaultOnly = true;
    queryParams.customerId = undefined;
  } else {
    queryParams.platformDefaultOnly = false;
    queryParams.customerId = scopeCustomerId.value ?? undefined;
  }
}

function onScopeChange() {
  if (scopeMode.value === "platform") scopeCustomerId.value = null;
  queryParams.pageIndex = 1;
  handleQuery();
}

function handleQuery() {
  applyScopeToQuery();
  if (scopeMode.value === "customer" && !lockedCustomerId.value && !scopeCustomerId.value) {
    pageData.value = [];
    total.value = 0;
    return;
  }
  loading.value = true;
  RegulationOutputChannelAPI.getPage(queryParams)
    .then((data) => {
      pageData.value = data.list;
      total.value = data.total;
    })
    .finally(() => (loading.value = false));
}

function openDialog(id?: number | string) {
  if (!id && scopeMode.value === "customer" && !effectiveScopeCustomerId.value) {
    ElMessage.warning("请先选择客户");
    return;
  }
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑输出维度";
    RegulationOutputChannelAPI.getFormData(id).then((data) => Object.assign(formData, data));
  } else {
    dialog.title = effectiveScopeCustomerId.value ? "新增客户输出维度" : "新增平台默认输出维度";
    Object.assign(formData, defaultForm());
    formData.id = undefined;
    formData.customerId = effectiveScopeCustomerId.value;
  }
}

function submit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const payload = { ...formData, customerId: formData.customerId ?? null };
    const req = formData.id
      ? RegulationOutputChannelAPI.update(formData.id, payload)
      : RegulationOutputChannelAPI.add(payload);
    req.then(() => {
      ElMessage.success("保存成功");
      closeDialog();
      handleQuery();
    });
  });
}

function handleDelete(id?: number | string) {
  const ids = id ? [id] : selectIds.value;
  ElMessageBox.confirm("确认删除? 已发布方案中对应列内容仍保留在规则里。", "警告", { type: "warning" }).then(() => {
    RegulationOutputChannelAPI.deleteByIds(ids).then(() => {
      ElMessage.success("删除成功");
      handleQuery();
    });
  });
}

async function cloneFromPlatformDefault() {
  const customerId = effectiveScopeCustomerId.value;
  if (!customerId) {
    ElMessage.warning("请先选择客户");
    return;
  }
  const platform = await RegulationOutputChannelAPI.getPage({
    pageIndex: 1,
    pageSize: 100,
    platformDefaultOnly: true,
  });
  if (!platform.list.length) {
    ElMessage.warning("平台默认尚未配置，请先在「平台默认」下维护");
    return;
  }
  const existingCodes = new Set(pageData.value.map((r) => r.code));
  const toCopy = platform.list.filter((r) => !existingCodes.has(r.code));
  if (!toCopy.length) {
    ElMessage.info("当前客户已包含平台默认的全部维度编码");
    return;
  }
  await ElMessageBox.confirm(
    `将把 ${toCopy.length} 条平台默认维度复制到「${formatCustomerName(customerId)}」，复制后可单独调整名称/排序/启用状态。`,
    "从平台默认复制",
    { type: "info" }
  );
  cloning.value = true;
  try {
    for (const row of toCopy) {
      await RegulationOutputChannelAPI.add({
        code: row.code,
        name: row.name,
        itemType: row.itemType,
        customerId,
        sortNo: row.sortNo,
        status: row.status,
        remark: row.remark,
      });
    }
    ElMessage.success(`已复制 ${toCopy.length} 条输出维度`);
    handleQuery();
  } finally {
    cloning.value = false;
  }
}

function closeDialog() {
  dialog.visible = false;
  Object.assign(formData, defaultForm());
  formData.id = undefined;
}

onMounted(async () => {
  customerOptions.value = await loadCustomerOptions();
  if (lockedCustomerId.value) {
    scopeMode.value = "customer";
    scopeCustomerId.value = lockedCustomerId.value;
  }
  handleQuery();
});
</script>

<style scoped>
.mb-12px {
  margin-bottom: 12px;
}
.mb-10px {
  margin-bottom: 10px;
}
.field-hint {
  margin: 6px 0 0;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
</style>
