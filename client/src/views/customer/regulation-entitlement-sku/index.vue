<template>
  <div class="app-container">
    <el-alert
      title="维护调理推荐收费包（SKU）。「平台专属」仅超管配置平台默认权益，客户不可见；「客户售卖」用于权益订单/商城开单。"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px"
    />

    <el-card shadow="never" class="mb-12px">
      <template #header>
        <span>平台默认权益（推荐方案 · 平台默认作用域）</span>
      </template>
      <el-form :inline="true" class="platform-config-form">
        <el-form-item label="启用收费包">
          <el-select
            v-model="platformConfig.defaultSkuId"
            filterable
            clearable
            placeholder="选择 SKU"
            style="width: 280px"
            :loading="platformConfigLoading"
          >
            <el-option
              v-for="sku in platformSkuOptions"
              :key="sku.id"
              :value="sku.id"
              :label="`${sku.name}（${sku.entitlementSpec?.maxPoolSizePerCell}/${sku.entitlementSpec?.maxPickCount}）`"
            />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button v-hasPerm="['regulation-ent-sku-update']" type="primary" :loading="platformSaving" @click="savePlatformConfig">
            保存平台默认
          </el-button>
        </el-form-item>
      </el-form>
      <el-descriptions v-if="platformConfig.defaultSkuId" :column="4" size="small" border>
        <el-descriptions-item label="当前 SKU">{{ platformConfig.defaultSkuName || "—" }}</el-descriptions-item>
        <el-descriptions-item label="池上限/格">{{ platformConfig.entitlementSpec?.maxPoolSizePerCell ?? "—" }}</el-descriptions-item>
        <el-descriptions-item label="随机上限">{{ platformConfig.entitlementSpec?.maxPickCount ?? "—" }}</el-descriptions-item>
        <el-descriptions-item label="模式">{{ (platformConfig.entitlementSpec?.allowedPickModes || []).join("、") || "—" }}</el-descriptions-item>
      </el-descriptions>
      <el-alert v-else type="warning" :closable="false" show-icon title="尚未配置平台默认收费包，平台默认推荐方案将无法保存产品池。" />
    </el-card>
    <div class="search-bar">
      <el-form :inline="true">
        <el-form-item label="关键字">
          <el-input v-model="queryParams.keywords" placeholder="编码/名称" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="作用域">
          <el-select v-model="queryParams.skuScope" placeholder="全部" clearable style="width: 120px">
            <el-option v-for="o in RegulationEntitlementSkuScopeOptions" :key="o.value" :value="o.value" :label="o.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 100px">
            <el-option label="上架" :value="true" />
            <el-option label="下架" :value="false" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
        </el-form-item>
      </el-form>
    </div>
    <el-card shadow="never">
      <div class="mb-10px">
        <el-button v-hasPerm="['regulation-ent-sku-create']" type="success" icon="plus" @click="openDialog()">新增</el-button>
        <el-button v-hasPerm="['regulation-ent-sku-delete']" type="danger" :disabled="!selectIds.length" icon="delete" @click="handleDelete()">删除</el-button>
      </div>
      <el-table v-loading="loading" :data="pageData" @selection-change="(rows) => (selectIds = rows.map((r) => r.id!))">
        <el-table-column type="selection" width="55" />
        <el-table-column prop="code" label="编码" width="130" />
        <el-table-column prop="name" label="名称" min-width="120" />
        <el-table-column prop="price" label="标价(元)" width="90" />
        <el-table-column prop="durationDays" label="有效天数" width="90" />
        <el-table-column label="池上限/随机" width="110">
          <template #default="{ row }">{{ row.entitlementSpec?.maxPoolSizePerCell }} / {{ row.entitlementSpec?.maxPickCount }}</template>
        </el-table-column>
        <el-table-column label="叠加策略" width="100">
          <template #default="{ row }">{{ stackPolicyLabel(row.stackPolicy) }}</template>
        </el-table-column>
        <el-table-column label="作用域" width="100">
          <template #default="{ row }">
            <el-tag :type="row.skuScope === RegulationEntitlementSkuScope.Platform ? 'primary' : 'success'" size="small">
              {{ skuScopeLabel(row.skuScope) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="sortNo" label="排序" width="70" />
        <el-table-column label="平台默认" width="90">
          <template #default="{ row }">
            <el-tag v-if="String(row.id) === String(platformConfig.defaultSkuId)" type="primary" size="small">默认</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status !== false ? 'success' : 'info'">{{ row.status !== false ? "上架" : "下架" }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="120" show-overflow-tooltip />
        <el-table-column label="操作" width="140" fixed="right">
          <template #default="{ row }">
            <el-button v-hasPerm="['regulation-ent-sku-update']" type="primary" link size="small" @click="openDialog(row.id)">编辑</el-button>
            <el-button v-hasPerm="['regulation-ent-sku-delete']" type="danger" link size="small" @click="handleDelete(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <pagination v-if="total > 0" v-model:total="total" v-model:page="queryParams.pageIndex!" v-model:limit="queryParams.pageSize!" @pagination="handleQuery" />
    </el-card>

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="640px" @closed="closeDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="120px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="formData.code" :disabled="!!formData.id" placeholder="如 reg_pro" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="formData.name" placeholder="如 调理专业版" />
        </el-form-item>
        <el-form-item label="标价(元)">
          <el-input-number v-model="formData.price" :min="0" :precision="2" />
        </el-form-item>
        <el-form-item label="有效天数" prop="durationDays">
          <el-input-number v-model="formData.durationDays" :min="1" />
        </el-form-item>
        <el-form-item label="池上限/格">
          <el-input-number v-model="formData.entitlementSpec.maxPoolSizePerCell" :min="1" />
        </el-form-item>
        <el-form-item label="随机条数上限">
          <el-input-number v-model="formData.entitlementSpec.maxPickCount" :min="1" />
        </el-form-item>
        <el-form-item label="抽样模式">
          <el-checkbox-group v-model="formData.entitlementSpec.allowedPickModes">
            <el-checkbox value="random">随机</el-checkbox>
            <el-checkbox value="weighted">权重</el-checkbox>
            <el-checkbox value="rotate">轮询</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="能力开关">
          <el-checkbox v-model="formData.entitlementSpec.allowWeight">允许权重</el-checkbox>
          <el-checkbox v-model="formData.entitlementSpec.allowCustomPool">允许自配产品池</el-checkbox>
        </el-form-item>
        <el-form-item label="作用域" prop="skuScope">
          <el-radio-group v-model="formData.skuScope" :disabled="isPlatformDefaultSku">
            <el-radio v-for="o in RegulationEntitlementSkuScopeOptions" :key="o.value" :value="o.value">{{ o.label }}</el-radio>
          </el-radio-group>
          <div v-if="formData.skuScope === RegulationEntitlementSkuScope.Platform" class="field-hint">
            平台专属：仅用于平台默认权益，不会在客户开单中出现
          </div>
        </el-form-item>
        <el-form-item label="叠加策略">
          <el-select v-model="formData.stackPolicy" style="width: 100%">
            <el-option v-for="o in RegulationEntitlementStackPolicyOptions" :key="o.value" :value="o.value" :label="o.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="formData.sortNo" :min="0" />
        </el-form-item>
        <el-form-item label="上架">
          <el-switch v-model="formData.status" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="formData.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="closeDialog">取消</el-button>
        <el-button type="primary" @click="submit">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from "vue";
import { ElMessage, ElMessageBox } from "element-plus";
import RegulationEntitlementSkuAPI from "@/api/customer/regulationEntitlementSku";
import {
  RegulationEntitlementSkuScope,
  RegulationEntitlementSkuScopeOptions,
  RegulationEntitlementStackPolicy,
  RegulationEntitlementStackPolicyOptions,
  type RegulationEntitlementPlatformConfigDto,
  type RegulationEntitlementSkuDto,
} from "@/api/customer/types";

const loading = ref(false);
const platformConfigLoading = ref(false);
const platformSaving = ref(false);
const total = ref(0);
const pageData = ref<RegulationEntitlementSkuDto[]>([]);
const platformSkuOptions = ref<RegulationEntitlementSkuDto[]>([]);
const platformConfig = reactive<RegulationEntitlementPlatformConfigDto>({});
const selectIds = ref<Array<number | string>>([]);
const queryParams = reactive({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
  status: undefined as boolean | undefined,
  skuScope: undefined as RegulationEntitlementSkuScope | undefined,
});
const dialog = reactive({ visible: false, title: "" });
const formRef = ref();
const defaultSpec = () => ({
  maxPoolSizePerCell: 5,
  maxPickCount: 2,
  allowedPickModes: ["random"],
  allowWeight: false,
  allowCustomPool: true,
});
const defaultForm = (): RegulationEntitlementSkuDto => ({
  code: "",
  name: "",
  price: 0,
  durationDays: 365,
  entitlementSpec: defaultSpec(),
  stackPolicy: RegulationEntitlementStackPolicy.Extend,
  skuScope: RegulationEntitlementSkuScope.Customer,
  sortNo: 10,
  status: true,
  remark: "",
});
const formData = reactive<RegulationEntitlementSkuDto>(defaultForm());
const isPlatformDefaultSku = computed(
  () => !!formData.id && String(formData.id) === String(platformConfig.defaultSkuId)
);
const rules = {
  code: [{ required: true, message: "请输入编码", trigger: "blur" }],
  name: [{ required: true, message: "请输入名称", trigger: "blur" }],
  durationDays: [{ required: true, message: "请输入有效天数", trigger: "blur" }],
  skuScope: [{ required: true, message: "请选择作用域", trigger: "change" }],
};

function skuScopeLabel(v?: RegulationEntitlementSkuScope) {
  return RegulationEntitlementSkuScopeOptions.find((o) => o.value === v)?.label ?? "—";
}

function stackPolicyLabel(v: RegulationEntitlementStackPolicy) {
  return RegulationEntitlementStackPolicyOptions.find((o) => o.value === v)?.label ?? String(v);
}

function handleQuery() {
  loading.value = true;
  RegulationEntitlementSkuAPI.getPage({ ...queryParams })
    .then((data) => {
      pageData.value = data.list;
      total.value = data.total;
    })
    .finally(() => {
      loading.value = false;
    });
}

async function loadPlatformConfig() {
  platformConfigLoading.value = true;
  try {
    platformSkuOptions.value = await RegulationEntitlementSkuAPI.listEnabledForPlatform();
    const cfg = await RegulationEntitlementSkuAPI.getPlatformConfig();
    platformConfig.defaultSkuId = cfg.defaultSkuId ?? undefined;
    platformConfig.defaultSkuName = cfg.defaultSkuName ?? undefined;
    platformConfig.entitlementSpec = cfg.entitlementSpec;
  } finally {
    platformConfigLoading.value = false;
  }
}

function savePlatformConfig() {
  if (!platformConfig.defaultSkuId) {
    ElMessage.warning("请选择要启用的收费包 SKU");
    return;
  }
  platformSaving.value = true;
  RegulationEntitlementSkuAPI.setPlatformConfig(platformConfig.defaultSkuId)
    .then(() => {
      ElMessage.success("平台默认权益已保存");
      loadPlatformConfig();
    })
    .finally(() => (platformSaving.value = false));
}

function openDialog(id?: number | string, defaultScope?: RegulationEntitlementSkuScope) {
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑收费包";
    RegulationEntitlementSkuAPI.getFormData(id).then((data) => {
      Object.assign(formData, data);
      if (!formData.entitlementSpec) formData.entitlementSpec = defaultSpec();
      if (!formData.skuScope) formData.skuScope = RegulationEntitlementSkuScope.Customer;
    });
  } else {
    dialog.title = defaultScope === RegulationEntitlementSkuScope.Platform ? "新增平台专属收费包" : "新增客户售卖收费包";
    Object.assign(formData, defaultForm());
    if (defaultScope) formData.skuScope = defaultScope;
    formData.id = undefined;
  }
}

function submit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const req = formData.id
      ? RegulationEntitlementSkuAPI.update(formData.id, formData)
      : RegulationEntitlementSkuAPI.add(formData);
    req.then(() => {
      ElMessage.success("保存成功");
      closeDialog();
      handleQuery();
    });
  });
}

function handleDelete(id?: number | string) {
  const ids = id ? [id] : selectIds.value;
  ElMessageBox.confirm("确认删除所选收费包？", "警告", { type: "warning" }).then(() => {
    RegulationEntitlementSkuAPI.deleteByIds(ids).then(() => {
      ElMessage.success("删除成功");
      handleQuery();
    });
  });
}

function closeDialog() {
  dialog.visible = false;
  Object.assign(formData, defaultForm());
  formData.id = undefined;
}

onMounted(() => {
  handleQuery();
  loadPlatformConfig();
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
  margin-top: 4px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
</style>
