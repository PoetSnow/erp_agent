<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="关键字" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="编码/名称" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
          <el-button icon="refresh" @click="handleResetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <div class="mb-10px">
        <el-button v-hasPerm="['customer-create']" type="success" icon="plus" @click="handleOpenDialog()">新增</el-button>
        <el-button v-hasPerm="['customer-delete']" type="danger" :disabled="selectIds.length === 0" icon="delete" @click="handleDelete()">
          删除
        </el-button>
      </div>

      <el-table v-loading="loading" :data="pageData" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" align="center" />
        <el-table-column prop="code" label="编码" width="130" />
        <el-table-column prop="name" label="名称" min-width="140" />
        <el-table-column label="客户大类" width="90">
          <template #default="scope">
            {{ getOptionLabel(CustomerTypeOptions, scope.row.customerType) }}
          </template>
        </el-table-column>
        <el-table-column label="客户细分" width="90">
          <template #default="scope">
            {{ getOptionLabel(CustomerKindOptions, scope.row.customerKind) }}
          </template>
        </el-table-column>
        <el-table-column label="能力" width="180">
          <template #default="scope">
            <el-tag v-if="scope.row.isCustomized" size="small" class="mr-4px">定制</el-tag>
            <el-tag v-if="scope.row.isPrivateDeploy" size="small" type="warning" class="mr-4px">私有化</el-tag>
            <el-tag v-if="scope.row.openApiEnabled" size="small" type="success" class="mr-4px">API</el-tag>
            <el-tag v-if="scope.row.adminEnabled" size="small" type="info">客户后台</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="contactName" label="联系人" width="100" />
        <el-table-column prop="mobile" label="手机号" width="130" />
        <el-table-column label="状态" width="90">
          <template #default="scope">
            <el-tag :type="scope.row.customerStatus === CustomerStatus.Active ? 'success' : 'info'">
              {{ getOptionLabel(CustomerStatusOptions, scope.row.customerStatus) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="360">
          <template #default="scope">
            <el-button
              v-if="scope.row.isCustomized || scope.row.adminEnabled"
              type="primary"
              link
              size="small"
              @click="goRegulationStrategy(scope.row.id)"
            >
              推荐方案
            </el-button>
            <el-button
              v-if="scope.row.isCustomized || scope.row.adminEnabled"
              type="primary"
              link
              size="small"
              @click="goOutputChannels(scope.row.id)"
            >
              输出维度
            </el-button>
            <el-button
              v-if="scope.row.isCustomized || scope.row.adminEnabled"
              type="primary"
              link
              size="small"
              @click="goEntitlementOrder(scope.row.id)"
            >
              权益订单
            </el-button>
            <el-button v-hasPerm="['customer-update']" type="primary" link size="small" icon="edit" @click="handleOpenDialog(scope.row.id)">
              编辑
            </el-button>
            <el-button v-hasPerm="['customer-delete']" type="danger" link size="small" icon="delete" @click="handleDelete(scope.row.id)">
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <pagination
        v-if="total > 0"
        v-model:total="total"
        v-model:page="queryParams.pageIndex"
        v-model:limit="queryParams.pageSize"
        @pagination="handleQuery"
      />
    </el-card>

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="860px" @closed="handleCloseDialog">
      <el-tabs v-model="activeTab">
        <el-tab-pane label="基本信息" name="basic">
          <el-form ref="formRef" :model="formData" :rules="rules" label-width="110px">
            <el-row :gutter="16">
              <el-col :span="12">
                <el-form-item label="编码" prop="code">
                  <el-input v-model="formData.code" placeholder="请输入编码" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="名称" prop="name">
                  <el-input v-model="formData.name" placeholder="请输入名称" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="客户大类" prop="customerType">
                  <el-select v-model="formData.customerType" style="width: 100%">
                    <el-option v-for="item in CustomerTypeOptions" :key="item.value" :value="item.value" :label="item.label" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="客户细分" prop="customerKind">
                  <el-select v-model="formData.customerKind" style="width: 100%">
                    <el-option v-for="item in CustomerKindOptions" :key="item.value" :value="item.value" :label="item.label" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="上级客户" prop="parentCustomerId">
                  <el-select v-model="formData.parentCustomerId" placeholder="可选" clearable filterable style="width: 100%">
                    <el-option
                      v-for="item in customerOptions"
                      :key="item.value"
                      :value="item.value"
                      :label="item.label"
                      :disabled="item.value === formData.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="客户状态" prop="customerStatus">
                  <el-select v-model="formData.customerStatus" style="width: 100%">
                    <el-option v-for="item in CustomerStatusOptions" :key="item.value" :value="item.value" :label="item.label" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="24">
                <el-form-item label="能力开关">
                  <el-checkbox v-model="formData.isCustomized">定制客户</el-checkbox>
                  <el-checkbox v-model="formData.isPrivateDeploy">私有化部署</el-checkbox>
                  <el-checkbox v-model="formData.openApiEnabled">开放 API</el-checkbox>
                  <el-checkbox v-model="formData.adminEnabled">客户管理后台</el-checkbox>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="联系人" prop="contactName">
                  <el-input v-model="formData.contactName" placeholder="联系人" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="手机号" prop="mobile">
                  <el-input v-model="formData.mobile" placeholder="手机号" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="邮箱" prop="email">
                  <el-input v-model="formData.email" placeholder="邮箱" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="档案来源" prop="sourceType">
                  <el-select v-model="formData.sourceType" style="width: 100%">
                    <el-option v-for="item in CustomerSourceTypeOptions" :key="item.value" :value="item.value" :label="item.label" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="省市区编码" prop="regionCode">
                  <el-input v-model="formData.regionCode" placeholder="行政区划编码" />
                </el-form-item>
              </el-col>
              <el-col :span="24">
                <el-form-item label="地址" prop="address">
                  <el-input v-model="formData.address" placeholder="详细地址" />
                </el-form-item>
              </el-col>
              <el-col :span="24">
                <el-form-item label="备注" prop="remark">
                  <el-input v-model="formData.remark" type="textarea" :rows="2" placeholder="备注" />
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </el-tab-pane>

        <el-tab-pane v-if="formData.id && formData.isPrivateDeploy" label="私有化" name="private">
          <el-form :model="privateDeploy" label-width="120px">
            <el-form-item label="业务 API 地址">
              <el-input v-model="privateDeploy.apiBaseUrl" placeholder="https://..." />
            </el-form-item>
            <el-form-item label="服务器主机">
              <el-input v-model="privateDeploy.serverHost" />
            </el-form-item>
            <el-form-item label="端口">
              <el-input-number v-model="privateDeploy.serverPort" :min="1" :max="65535" controls-position="right" />
            </el-form-item>
            <el-form-item label="DB 密钥引用">
              <el-input v-model="privateDeploy.dbSecretRef" placeholder="非明文密钥引用" />
            </el-form-item>
            <el-form-item label="备注">
              <el-input v-model="privateDeploy.remark" type="textarea" :rows="2" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="savePrivateDeploy">保存私有化配置</el-button>
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <el-tab-pane v-if="formData.id && formData.openApiEnabled" label="API" name="api">
          <div class="mb-10px">
            <el-button type="primary" size="small" @click="handleCreateApiKey">签发密钥</el-button>
          </div>
          <el-table :data="apiKeys" size="small" border>
            <el-table-column prop="keyPrefix" label="前缀" width="100" />
            <el-table-column prop="dailyLimit" label="日限额" width="90" />
            <el-table-column prop="status" label="状态" width="80">
              <template #default="{ row }">
                <el-tag :type="row.status === 1 ? 'success' : 'info'" size="small">{{ row.status === 1 ? "启用" : "停用" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="remark" label="备注" min-width="120" />
            <el-table-column label="操作" width="90">
              <template #default="{ row }">
                <el-button v-if="row.status === 1" link type="danger" size="small" @click="handleDisableApiKey(row.id)">停用</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-tab-pane>

        <el-tab-pane v-if="formData.id && formData.openApiEnabled" label="计费" name="billing">
          <el-form :model="billingAccount" label-width="100px" class="mb-16px">
            <el-row :gutter="16">
              <el-col :span="12">
                <el-form-item label="计费模式">
                  <el-select v-model="billingAccount.billingModeId" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="m in billingModes" :key="m.id" :label="m.name" :value="m.id" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="当前余额">
                  <el-input :model-value="String(billingAccount.balance ?? 0)" disabled />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="信用额度">
                  <el-input-number v-model="billingAccount.creditLimit" :min="0" :precision="2" style="width: 100%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button type="primary" @click="saveBillingAccount">保存计费账户</el-button>
            </el-form-item>
          </el-form>
          <el-divider content-position="left">充值</el-divider>
          <el-form inline>
            <el-form-item label="金额">
              <el-input-number v-model="topUpAmount" :min="0.01" :precision="2" />
            </el-form-item>
            <el-form-item label="备注">
              <el-input v-model="topUpRemark" placeholder="可选" />
            </el-form-item>
            <el-form-item>
              <el-button type="success" @click="handleTopUp">充值</el-button>
            </el-form-item>
          </el-form>
        </el-tab-pane>
      </el-tabs>

      <template #footer>
        <el-button v-if="activeTab === 'basic'" type="primary" @click="handleSubmit">保存基本信息</el-button>
        <el-button @click="handleCloseDialog">关 闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "CustomerManage", inheritAttrs: false });

import CustomerAPI, { type CustomerDto } from "@/api/customer/customer";
import {
  CustomerExtensionAPI,
  type CustomerApiKeyDto,
  type CustomerBillingAccountDto,
  type CustomerBillingModeDto,
  type CustomerPrivateDeploySaveDto,
} from "@/api/customer/customer-extensions";
import { loadCustomerOptions } from "@/api/customer/common";
import {
  CustomerKind,
  CustomerKindOptions,
  CustomerSourceType,
  CustomerSourceTypeOptions,
  CustomerStatus,
  CustomerStatusOptions,
  CustomerType,
  CustomerTypeOptions,
  type PageQuery,
} from "@/api/customer/types";

const router = useRouter();

function goRegulationStrategy(customerId: number) {
  router.push({ path: "/customer/regulation-strategy", query: { customerId: String(customerId) } });
}

function goOutputChannels(customerId: number) {
  router.push({ path: "/customer/regulation-output-channel", query: { customerId: String(customerId) } });
}

function goEntitlementOrder(customerId: number) {
  router.push({ path: "/customer/regulation-entitlement-order", query: { customerId: String(customerId), tab: "grants" } });
}

const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const selectIds = ref<number[]>([]);
const total = ref(0);
const pageData = ref<CustomerDto[]>([]);
const customerOptions = ref<{ value: number; label: string }[]>([]);
const activeTab = ref("basic");
const apiKeys = ref<CustomerApiKeyDto[]>([]);
const billingModes = ref<CustomerBillingModeDto[]>([]);
const billingAccount = reactive<CustomerBillingAccountDto>({
  customerId: 0,
  balance: 0,
  currency: "CNY",
  creditLimit: 0,
  status: 1,
});
const topUpAmount = ref<number>(100);
const topUpRemark = ref("");
const privateDeploy = reactive<CustomerPrivateDeploySaveDto>({
  apiBaseUrl: "",
  serverHost: "",
  serverPort: null,
  dbSecretRef: "",
  remark: "",
});

const queryParams = reactive<PageQuery>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
});

const dialog = reactive({ title: "", visible: false });

const defaultForm = (): CustomerDto => ({
  code: "",
  name: "",
  customerType: CustomerType.Business,
  customerKind: CustomerKind.Store,
  parentCustomerId: null,
  mobile: "",
  contactName: "",
  email: "",
  regionCode: "",
  address: "",
  customerStatus: CustomerStatus.Active,
  sourceType: CustomerSourceType.Manual,
  sourceRef: "",
  remark: "",
  isCustomized: false,
  isPrivateDeploy: false,
  openApiEnabled: false,
  adminEnabled: false,
});

const formData = reactive<CustomerDto>(defaultForm());

const rules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
};

function getOptionLabel<T extends number>(options: { value: T; label: string }[], value: T) {
  return options.find((item) => item.value === value)?.label ?? "-";
}

async function refreshCustomerOptions() {
  customerOptions.value = await loadCustomerOptions();
}

async function loadExtensionData(customerId: number) {
  if (formData.isPrivateDeploy) {
    try {
      const pd = await CustomerExtensionAPI.getPrivateDeploy(customerId);
      Object.assign(privateDeploy, {
        apiBaseUrl: pd.apiBaseUrl,
        serverHost: pd.serverHost,
        serverPort: pd.serverPort,
        dbSecretRef: pd.dbSecretRef,
        configJson: pd.configJson,
        remark: pd.remark,
      });
    } catch {
      Object.assign(privateDeploy, { apiBaseUrl: "", serverHost: "", serverPort: null, dbSecretRef: "", remark: "" });
    }
  }
  if (formData.openApiEnabled) {
    billingModes.value = await CustomerExtensionAPI.listBillingModes();
    apiKeys.value = await CustomerExtensionAPI.listApiKeys(customerId);
    const acct = await CustomerExtensionAPI.getBillingAccount(customerId);
    Object.assign(billingAccount, acct);
  }
}

function handleQuery() {
  loading.value = true;
  CustomerAPI.getPage(queryParams)
    .then((data) => {
      pageData.value = data.list;
      total.value = data.total;
    })
    .finally(() => {
      loading.value = false;
    });
}

function handleResetQuery() {
  queryFormRef.value?.resetFields();
  queryParams.pageIndex = 1;
  handleQuery();
}

function handleSelectionChange(selection: CustomerDto[]) {
  selectIds.value = selection.map((item) => item.id!);
}

async function handleOpenDialog(id?: number) {
  await refreshCustomerOptions();
  activeTab.value = "basic";
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑客户";
    const data = await CustomerAPI.getFormData(id);
    Object.assign(formData, data);
    await loadExtensionData(id);
  } else {
    dialog.title = "新增客户";
    Object.assign(formData, defaultForm());
  }
}

function handleSubmit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    loading.value = true;
    const request = formData.id ? CustomerAPI.update(formData.id, formData) : CustomerAPI.add(formData);
    request
      .then(async (res: any) => {
        ElMessage.success(formData.id ? "修改成功" : "新增成功");
        if (!formData.id && res?.id) {
          formData.id = res.id;
          dialog.title = "编辑客户";
        }
        handleQuery();
        refreshCustomerOptions();
        if (formData.id) {
          await loadExtensionData(formData.id);
        }
      })
      .finally(() => {
        loading.value = false;
      });
  });
}

async function savePrivateDeploy() {
  if (!formData.id) return;
  await CustomerExtensionAPI.savePrivateDeploy(formData.id, privateDeploy);
  ElMessage.success("私有化配置已保存");
}

async function handleCreateApiKey() {
  if (!formData.id) return;
  const created = await CustomerExtensionAPI.createApiKey(formData.id, { dailyLimit: 0, remark: "" });
  ElMessageBox.alert(`请妥善保存密钥（仅显示一次）：\n${created.plainKey}`, "API 密钥已签发", { type: "warning" });
  apiKeys.value = await CustomerExtensionAPI.listApiKeys(formData.id);
}

async function handleDisableApiKey(keyId: number) {
  if (!formData.id) return;
  await CustomerExtensionAPI.disableApiKey(formData.id, keyId);
  ElMessage.success("已停用");
  apiKeys.value = await CustomerExtensionAPI.listApiKeys(formData.id);
}

async function saveBillingAccount() {
  if (!formData.id) return;
  await CustomerExtensionAPI.saveBillingAccount(formData.id, {
    billingModeId: billingAccount.billingModeId,
    creditLimit: billingAccount.creditLimit,
    status: billingAccount.status,
  });
  ElMessage.success("计费账户已保存");
}

async function handleTopUp() {
  if (!formData.id || topUpAmount.value <= 0) return;
  await CustomerExtensionAPI.topUp(formData.id, { amount: topUpAmount.value, remark: topUpRemark.value });
  ElMessage.success("充值成功");
  const acct = await CustomerExtensionAPI.getBillingAccount(formData.id);
  Object.assign(billingAccount, acct);
}

function handleDelete(id?: number) {
  const ids = id ? [id] : selectIds.value;
  if (ids.length === 0) {
    ElMessage.warning("请勾选删除项");
    return;
  }
  ElMessageBox.confirm("确认删除已选中的数据项?", "警告", { type: "warning" }).then(() => {
    loading.value = true;
    CustomerAPI.deleteByIds(ids)
      .then(() => {
        ElMessage.success("删除成功");
        handleQuery();
        refreshCustomerOptions();
      })
      .finally(() => {
        loading.value = false;
      });
  });
}

function handleCloseDialog() {
  dialog.visible = false;
  formRef.value?.resetFields();
  Object.assign(formData, defaultForm());
  formData.id = undefined;
  apiKeys.value = [];
}

onMounted(handleQuery);
</script>
