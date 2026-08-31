<template>
  <div class="app-container">
    <el-alert
      title="Console 手动创建权益订单（无需在线支付），支付状态直接记为已生效，并写入 reg_entitlement_grant。未付费客户运行时仍走平台默认方案。"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px"
    />
    <el-tabs v-model="activeTab">
      <el-tab-pane label="权益订单" name="orders">
        <div class="search-bar">
          <el-form :inline="true">
            <el-form-item label="客户">
              <el-select v-model="orderQuery.customerId" placeholder="全部" filterable clearable style="width: 220px">
                <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
              </el-select>
            </el-form-item>
            <el-form-item label="订单号">
              <el-input v-model="orderQuery.keywords" placeholder="REO..." clearable @keyup.enter="loadOrders" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" icon="search" @click="loadOrders">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <el-card shadow="never">
          <div class="mb-10px">
            <el-button v-hasPerm="['regulation-ent-order-create']" type="success" icon="plus" @click="openCreateDialog">手动开单</el-button>
          </div>
          <el-table v-loading="orderLoading" :data="orderList">
            <el-table-column prop="orderNo" label="订单号" width="150" />
            <el-table-column prop="customerName" label="客户" min-width="140" show-overflow-tooltip />
            <el-table-column prop="totalAmount" label="金额" width="90" />
            <el-table-column label="状态" width="90">
              <template #default="{ row }">
                <el-tag type="success">{{ orderStatusLabel(row.status) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="paidTime" label="生效时间" width="170" />
            <el-table-column prop="remark" label="备注" min-width="120" show-overflow-tooltip />
            <el-table-column label="操作" width="90" fixed="right">
              <template #default="{ row }">
                <el-button type="primary" link size="small" @click="openOrderDetail(row.id)">详情</el-button>
              </template>
            </el-table-column>
          </el-table>
          <pagination
            v-if="orderTotal > 0"
            v-model:total="orderTotal"
            v-model:page="orderQuery.pageIndex!"
            v-model:limit="orderQuery.pageSize!"
            @pagination="loadOrders"
          />
        </el-card>
      </el-tab-pane>
      <el-tab-pane label="权益授予" name="grants">
        <div class="search-bar">
          <el-form :inline="true">
            <el-form-item label="客户">
              <el-select v-model="grantQuery.customerId" placeholder="全部" filterable clearable style="width: 220px" @change="onGrantCustomerChange">
                <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
              </el-select>
            </el-form-item>
            <el-form-item label="状态">
              <el-select v-model="grantQuery.status" placeholder="全部" clearable style="width: 110px">
                <el-option v-for="o in RegulationEntitlementGrantStatusOptions" :key="o.value" :value="o.value" :label="o.label" />
              </el-select>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" icon="search" @click="loadGrants">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <el-card v-if="effectiveInfo" shadow="never" class="mb-12px">
          <template #header>当前有效权益（合并）</template>
          <el-descriptions :column="3" border size="small">
            <el-descriptions-item label="是否付费">
              <el-tag :type="effectiveInfo.hasPaidEntitlement ? 'success' : 'info'">
                {{ effectiveInfo.hasPaidEntitlement ? "是" : "否（走平台默认）" }}
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="池上限/格">{{ effectiveInfo.entitlementSpec.maxPoolSizePerCell }}</el-descriptions-item>
            <el-descriptions-item label="随机上限">{{ effectiveInfo.entitlementSpec.maxPickCount }}</el-descriptions-item>
            <el-descriptions-item label="抽样模式">{{ (effectiveInfo.entitlementSpec.allowedPickModes || []).join("、") }}</el-descriptions-item>
            <el-descriptions-item label="权重">{{ effectiveInfo.entitlementSpec.allowWeight ? "允许" : "不允许" }}</el-descriptions-item>
            <el-descriptions-item label="最晚过期">{{ effectiveInfo.latestExpireAt || "—" }}</el-descriptions-item>
          </el-descriptions>
        </el-card>
        <el-card shadow="never">
          <el-table v-loading="grantLoading" :data="grantList">
            <el-table-column prop="customerName" label="客户" min-width="120" show-overflow-tooltip />
            <el-table-column prop="skuName" label="收费包" width="120" />
            <el-table-column prop="orderNo" label="订单号" width="150" />
            <el-table-column label="池/随机" width="90">
              <template #default="{ row }">{{ row.entitlementSpec?.maxPoolSizePerCell }}/{{ row.entitlementSpec?.maxPickCount }}</template>
            </el-table-column>
            <el-table-column prop="effectiveFrom" label="生效" width="170" />
            <el-table-column prop="expireAt" label="过期" width="170">
              <template #default="{ row }">{{ row.expireAt || "永久" }}</template>
            </el-table-column>
            <el-table-column label="状态" width="90">
              <template #default="{ row }">
                <el-tag :type="row.status === RegulationEntitlementGrantStatus.Active ? 'success' : 'info'">
                  {{ grantStatusLabel(row.status) }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="90" fixed="right">
              <template #default="{ row }">
                <el-button
                  v-if="row.status === RegulationEntitlementGrantStatus.Active"
                  v-hasPerm="['regulation-ent-grant-revoke']"
                  type="danger"
                  link
                  size="small"
                  @click="handleRevoke(row.id)"
                >
                  撤销
                </el-button>
              </template>
            </el-table-column>
          </el-table>
          <pagination
            v-if="grantTotal > 0"
            v-model:total="grantTotal"
            v-model:page="grantQuery.pageIndex!"
            v-model:limit="grantQuery.pageSize!"
            @pagination="loadGrants"
          />
        </el-card>
      </el-tab-pane>
    </el-tabs>

    <el-dialog v-model="createDialog.visible" title="手动创建权益订单" width="560px" @closed="resetCreateForm">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-form-item label="客户" prop="customerId">
          <el-select v-model="createForm.customerId" placeholder="选择客户" filterable style="width: 100%">
            <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="收费包" prop="skuId">
          <el-select v-model="createForm.skuId" placeholder="选择 SKU" filterable style="width: 100%">
            <el-option v-for="s in skuOptions" :key="s.id" :value="s.id!" :label="`${s.code} - ${s.name}`" />
          </el-select>
        </el-form-item>
        <el-form-item label="数量" prop="quantity">
          <el-input-number v-model="createForm.quantity" :min="1" />
          <span class="field-hint">周期倍数（如 2 = 有效天数 ×2）</span>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="createForm.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createDialog.visible = false">取消</el-button>
        <el-button type="primary" :loading="createDialog.submitting" @click="submitCreate">确认开单</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="detailDrawer.visible" title="订单详情" size="520px">
      <template v-if="detailDrawer.data">
        <el-descriptions :column="1" border size="small" class="mb-12px">
          <el-descriptions-item label="订单号">{{ detailDrawer.data.orderNo }}</el-descriptions-item>
          <el-descriptions-item label="客户">{{ detailDrawer.data.customerName }}</el-descriptions-item>
          <el-descriptions-item label="金额">{{ detailDrawer.data.totalAmount }} {{ detailDrawer.data.currency }}</el-descriptions-item>
          <el-descriptions-item label="备注">{{ detailDrawer.data.remark || "—" }}</el-descriptions-item>
        </el-descriptions>
        <h4>明细</h4>
        <el-table :data="detailDrawer.data.lines" size="small" class="mb-12px">
          <el-table-column prop="skuName" label="SKU" />
          <el-table-column prop="quantity" label="数量" width="60" />
          <el-table-column prop="amount" label="金额" width="80" />
        </el-table>
        <h4>产生的权益</h4>
        <el-table :data="detailDrawer.data.grants" size="small">
          <el-table-column prop="skuName" label="SKU" />
          <el-table-column prop="expireAt" label="过期" />
        </el-table>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import { useRoute } from "vue-router";
import { ElMessage, ElMessageBox } from "element-plus";
import { loadCustomerOptions } from "@/api/customer/common";
import RegulationEntitlementOrderAPI from "@/api/customer/regulationEntitlementOrder";
import RegulationEntitlementGrantAPI from "@/api/customer/regulationEntitlementGrant";
import RegulationEntitlementSkuAPI from "@/api/customer/regulationEntitlementSku";
import {
  RegulationEntitlementGrantStatus,
  RegulationEntitlementGrantStatusOptions,
  RegulationEntitlementOrderStatus,
  RegulationEntitlementOrderStatusOptions,
  type RegulationEntitlementEffectiveDto,
  type RegulationEntitlementGrantDto,
  type RegulationEntitlementOrderDto,
  type RegulationEntitlementSkuDto,
} from "@/api/customer/types";

const route = useRoute();
const activeTab = ref("orders");
const customerOptions = ref<{ value: number; label: string }[]>([]);
const skuOptions = ref<RegulationEntitlementSkuDto[]>([]);

const orderLoading = ref(false);
const orderList = ref<RegulationEntitlementOrderDto[]>([]);
const orderTotal = ref(0);
const orderQuery = reactive({ pageIndex: 1, pageSize: 10, keywords: "", customerId: undefined as number | undefined });

const grantLoading = ref(false);
const grantList = ref<RegulationEntitlementGrantDto[]>([]);
const grantTotal = ref(0);
const grantQuery = reactive({
  pageIndex: 1,
  pageSize: 10,
  customerId: undefined as number | undefined,
  status: undefined as RegulationEntitlementGrantStatus | undefined,
});
const effectiveInfo = ref<RegulationEntitlementEffectiveDto | null>(null);

const createDialog = reactive({ visible: false, submitting: false });
const createFormRef = ref();
const createForm = reactive({
  customerId: undefined as number | undefined,
  skuId: undefined as number | string | undefined,
  quantity: 1,
  remark: "",
});
const createRules = {
  customerId: [{ required: true, message: "请选择客户", trigger: "change" }],
  skuId: [{ required: true, message: "请选择收费包", trigger: "change" }],
  quantity: [{ required: true, message: "请输入数量", trigger: "blur" }],
};

const detailDrawer = reactive<{ visible: boolean; data: RegulationEntitlementOrderDto | null }>({
  visible: false,
  data: null,
});

function orderStatusLabel(v: RegulationEntitlementOrderStatus) {
  return RegulationEntitlementOrderStatusOptions.find((o) => o.value === v)?.label ?? String(v);
}
function grantStatusLabel(v: RegulationEntitlementGrantStatus) {
  return RegulationEntitlementGrantStatusOptions.find((o) => o.value === v)?.label ?? String(v);
}

function loadOrders() {
  orderLoading.value = true;
  RegulationEntitlementOrderAPI.getPage({ ...orderQuery })
    .then((data) => {
      orderList.value = data.list;
      orderTotal.value = data.total;
    })
    .finally(() => {
      orderLoading.value = false;
    });
}

async function loadEffective(customerId?: number) {
  if (!customerId) {
    effectiveInfo.value = null;
    return;
  }
  effectiveInfo.value = await RegulationEntitlementGrantAPI.getEffective(customerId);
}

function loadGrants() {
  grantLoading.value = true;
  RegulationEntitlementGrantAPI.getPage({ ...grantQuery })
    .then((data) => {
      grantList.value = data.list;
      grantTotal.value = data.total;
    })
    .finally(() => {
      grantLoading.value = false;
    });
  loadEffective(grantQuery.customerId);
}

function onGrantCustomerChange() {
  loadGrants();
}

async function openCreateDialog() {
  skuOptions.value = await RegulationEntitlementSkuAPI.listEnabledForCustomer();
  if (!skuOptions.value.length) {
    ElMessage.warning("请先在「收费包」页面上架客户售卖 SKU");
    return;
  }
  createDialog.visible = true;
}

function submitCreate() {
  createFormRef.value.validate((valid: boolean) => {
    if (!valid || !createForm.customerId || !createForm.skuId) return;
    createDialog.submitting = true;
    RegulationEntitlementOrderAPI.createManual({
      customerId: createForm.customerId,
      remark: createForm.remark,
      lines: [{ skuId: createForm.skuId, quantity: createForm.quantity }],
    })
      .then(() => {
        ElMessage.success("开单成功，权益已生效");
        createDialog.visible = false;
        loadOrders();
        if (grantQuery.customerId === createForm.customerId) loadGrants();
      })
      .finally(() => {
        createDialog.submitting = false;
      });
  });
}

function resetCreateForm() {
  createForm.customerId = undefined;
  createForm.skuId = undefined;
  createForm.quantity = 1;
  createForm.remark = "";
}

function openOrderDetail(id: number | string) {
  RegulationEntitlementOrderAPI.getDetail(id).then((data) => {
    detailDrawer.data = data;
    detailDrawer.visible = true;
  });
}

function handleRevoke(id: number | string) {
  ElMessageBox.prompt("撤销后该权益立即失效，客户将回退平台默认（若无其他有效权益）", "撤销权益", {
    type: "warning",
    inputPlaceholder: "备注（可选）",
  }).then(({ value }) => {
    RegulationEntitlementGrantAPI.revoke(id, value).then(() => {
      ElMessage.success("已撤销");
      loadGrants();
    });
  });
}

onMounted(async () => {
  customerOptions.value = await loadCustomerOptions();
  const qCustomerId = route.query.customerId ? Number(route.query.customerId) : undefined;
  if (qCustomerId) {
    orderQuery.customerId = qCustomerId;
    grantQuery.customerId = qCustomerId;
    activeTab.value = route.query.tab === "grants" ? "grants" : "orders";
  }
  loadOrders();
  loadGrants();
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
  margin-left: 8px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
</style>
