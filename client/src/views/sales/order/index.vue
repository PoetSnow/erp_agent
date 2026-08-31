<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="订单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="销售单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option v-for="item in SalesOrderStatusOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
          <el-button icon="refresh" @click="handleResetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <div class="mb-10px">
        <el-button type="success" icon="plus" @click="handleOpenCreate">新建销售订单</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="orderNo" label="销售单号" width="160" />
        <el-table-column label="客户" min-width="120">
          <template #default="scope">{{ formatCustomerLabel(scope.row.customerId) }}</template>
        </el-table-column>
        <el-table-column label="服务区域" width="120">
          <template #default="scope">{{ serviceRegionMap[scope.row.serviceRegionId!] ?? scope.row.serviceRegionId }}</template>
        </el-table-column>
        <el-table-column label="渠道" width="90">
          <template #default="scope">{{ getChannelLabel(scope.row.channelType) }}</template>
        </el-table-column>
        <el-table-column label="状态" width="110">
          <template #default="scope">
            <el-tag>{{ getStatusLabel(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="orderDate" label="订单日期" width="170" />
        <el-table-column label="金额" width="120" align="right">
          <template #default="scope">{{ formatMoney(scope.row.totalAmount) }}</template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="260">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleView(scope.row.id!)">详情</el-button>
            <el-button
              v-if="canEdit(scope.row.status)"
              type="primary"
              link
              size="small"
              @click="handleOpenEdit(scope.row.id!)"
            >
              编辑
            </el-button>
            <el-button
              v-if="scope.row.status === SalesOrderStatus.Draft"
              type="success"
              link
              size="small"
              @click="handleConfirm(scope.row.id!)"
            >
              确认
            </el-button>
            <el-button
              v-if="canShip(scope.row.status)"
              type="warning"
              link
              size="small"
              @click="handleGoOutbound(scope.row.id!)"
            >
              出库
            </el-button>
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

    <el-dialog
      v-model="formDialog.visible"
      :title="formDialog.editingId ? '编辑销售订单' : '新建销售订单'"
      width="960px"
      @closed="resetFormDialog"
    >
      <el-alert
        v-if="isConfirmedEdit"
        type="warning"
        :closable="false"
        show-icon
        class="mb-10px"
        title="已确认订单仅可修改单价与收货信息；修改前须先在出库页作废相关出库单"
      />
      <el-alert
        v-if="!customerRequired"
        type="info"
        :closable="false"
        show-icon
        class="mb-10px"
        title="线上渠道订单无需指定客户，设备激活后将自动关联客户"
      />
      <el-form ref="formRef" :model="formModel" :rules="formRules" label-width="100px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="服务区域" prop="serviceRegionId">
              <el-select
                v-model="formModel.serviceRegionId"
                placeholder="请选择服务区域"
                filterable
                :disabled="isConfirmedEdit"
                style="width: 100%"
              >
                <el-option v-for="item in serviceRegionOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="销售渠道">
              <el-select
                v-model="formModel.channelType"
                :disabled="isConfirmedEdit"
                style="width: 100%"
                @change="handleChannelTypeChange"
              >
                <el-option v-for="item in SalesOrderChannelTypeOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="客户" prop="customerId">
              <el-select
                v-model="formModel.customerId"
                :placeholder="customerRequired ? '请选择客户' : '线上订单激活后回填'"
                clearable
                filterable
                :disabled="isConfirmedEdit || !customerRequired"
                style="width: 100%"
              >
                <el-option v-for="item in customerOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="渠道来源">
              <el-input v-model="formModel.channelSource" :disabled="isConfirmedEdit" placeholder="门店/店铺编码" maxlength="64" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="外部单号">
              <el-input v-model="formModel.externalOrderNo" :disabled="isConfirmedEdit" placeholder="平台订单号（可选）" maxlength="64" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="配送方式" prop="deliveryMode">
              <el-select v-model="formModel.deliveryMode" style="width: 100%">
                <el-option v-for="item in SalesOrderDeliveryModeOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <template v-if="formModel.deliveryMode === SalesOrderDeliveryMode.Express">
            <el-col :span="12">
              <el-form-item label="收货人" prop="consigneeName">
                <el-input v-model="formModel.consigneeName" maxlength="64" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="收货手机" prop="consigneeMobile">
                <el-input v-model="formModel.consigneeMobile" maxlength="20" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="省市区码" prop="consigneeRegionCode">
                <el-input v-model="formModel.consigneeRegionCode" placeholder="行政区划编码" maxlength="12" />
              </el-form-item>
            </el-col>
            <el-col :span="24">
              <el-form-item label="收货地址" prop="consigneeAddress">
                <el-input v-model="formModel.consigneeAddress" type="textarea" :rows="2" maxlength="256" />
              </el-form-item>
            </el-col>
          </template>
          <el-col :span="24">
            <el-form-item label="备注">
              <el-input v-model="formModel.remark" type="textarea" :rows="2" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <template v-if="!isConfirmedEdit">
        <div class="section-title">销售套装</div>
        <div class="mb-10px">
          <el-button type="primary" link icon="plus" @click="addKit">添加套装</el-button>
        </div>
        <el-table :data="formModel.kits" border size="small" class="mb-16px">
          <el-table-column label="销售套装" min-width="220">
            <template #default="scope">
              <el-select
                v-model="scope.row.salesKitBomId"
                placeholder="选择销售套装"
                filterable
                style="width: 100%"
                @change="() => handleKitBomChange(scope.$index)"
              >
                <el-option v-for="item in salesKitOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </template>
          </el-table-column>
          <el-table-column label="套数" width="120">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.kitQty"
                :min="1"
                controls-position="right"
                style="width: 100%"
                @change="() => refreshExpandedLines()"
              />
            </template>
          </el-table-column>
          <el-table-column label="" width="60">
            <template #default="scope">
              <el-button type="danger" link @click="removeKit(scope.$index)">删</el-button>
            </template>
          </el-table-column>
        </el-table>
      </template>

      <div class="section-title">出库明细（数量由套装自动计算，不可改）</div>
      <el-table :data="formModel.linePrices" border size="small">
        <el-table-column label="套装" min-width="140">
          <template #default="scope">{{ scope.row.kitLabel || "-" }}</template>
        </el-table-column>
        <el-table-column label="成品" min-width="160">
          <template #default="scope">
            {{ scope.row.productCode ? `${scope.row.productCode} - ${scope.row.productName}` : scope.row.productName }}
          </template>
        </el-table-column>
        <el-table-column label="数量" width="80" prop="qty" />
        <el-table-column label="单位" width="70" prop="uomSymbol" />
        <el-table-column label="单价" width="120">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.unitPrice"
              :min="0"
              :precision="2"
              controls-position="right"
              style="width: 100%"
            />
          </template>
        </el-table-column>
        <el-table-column label="金额" width="100" align="right">
          <template #default="scope">{{ formatMoney(calcLineAmount(scope.row.qty || 0, scope.row.unitPrice || 0)) }}</template>
        </el-table-column>
        <el-table-column v-if="isConfirmedEdit" label="已出库" width="70" prop="shippedQty" />
      </el-table>
      <div class="order-total">合计：{{ formatMoney(orderTotalAmount) }} {{ formModel.currency || "CNY" }}</div>

      <template #footer>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmitForm">保存</el-button>
        <el-button @click="formDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="detailDrawer.visible" title="销售订单详情" size="600px">
      <template v-if="detailData">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="单号">{{ detailData.orderNo }}</el-descriptions-item>
          <el-descriptions-item label="状态">{{ getStatusLabel(detailData.status) }}</el-descriptions-item>
          <el-descriptions-item label="服务区域">{{ serviceRegionMap[detailData.serviceRegionId!] ?? detailData.serviceRegionId }}</el-descriptions-item>
          <el-descriptions-item label="客户">{{ formatCustomerLabel(detailData.customerId) }}</el-descriptions-item>
          <el-descriptions-item label="渠道">{{ getChannelLabel(detailData.channelType) }}</el-descriptions-item>
          <el-descriptions-item label="金额">{{ formatMoney(detailData.totalAmount) }} {{ detailData.currency || "CNY" }}</el-descriptions-item>
          <el-descriptions-item label="配送方式">{{ getDeliveryModeLabel(detailData.deliveryMode) }}</el-descriptions-item>
          <template v-if="detailData.deliveryMode === SalesOrderDeliveryMode.Express">
            <el-descriptions-item label="收货人">{{ detailData.consigneeName }}</el-descriptions-item>
            <el-descriptions-item label="收货手机">{{ detailData.consigneeMobile }}</el-descriptions-item>
            <el-descriptions-item label="收货地址" :span="2">{{ detailData.consigneeAddress }}</el-descriptions-item>
          </template>
        </el-descriptions>

        <div class="section-title mt-16px">销售套装</div>
        <el-table :data="detailData.kits" border size="small" class="mb-16px">
          <el-table-column label="套装" min-width="180">
            <template #default="scope">
              {{ scope.row.salesKitBomCode }} - {{ scope.row.salesKitBomName }}
            </template>
          </el-table-column>
          <el-table-column prop="kitQty" label="套数" width="80" />
        </el-table>

        <div class="section-title">出库明细</div>
        <el-table :data="detailData.lines" border size="small">
          <el-table-column label="产品" min-width="160">
            <template #default="scope">
              {{ scope.row.productCode ? `${scope.row.productCode} - ${scope.row.productName}` : scope.row.productId }}
            </template>
          </el-table-column>
          <el-table-column label="单位" width="70">
            <template #default="scope">{{ scope.row.uomSymbol || scope.row.uomName }}</template>
          </el-table-column>
          <el-table-column prop="qty" label="数量" width="70" />
          <el-table-column label="单价" width="90" align="right">
            <template #default="scope">{{ formatMoney(scope.row.unitPrice) }}</template>
          </el-table-column>
          <el-table-column label="金额" width="90" align="right">
            <template #default="scope">{{ formatMoney(scope.row.lineAmount) }}</template>
          </el-table-column>
          <el-table-column prop="shippedQty" label="已出库" width="70" />
        </el-table>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "SalesOrder", inheritAttrs: false });

import { useRouter } from "vue-router";
import CustomerAPI from "@/api/customer/customer";
import { loadOptions as loadCustomerOptions } from "@/api/customer/common";
import { loadServiceRegionOptions } from "@/api/masterdata/serviceRegion";
import { SalesKitBomAPI, loadSalesKitOptions } from "@/api/product/bom";
import {
  SalesOrderAPI,
  SalesOrderChannelType,
  SalesOrderChannelTypeOptions,
  isOfflineSalesChannel,
  SalesOrderDeliveryMode,
  SalesOrderDeliveryModeOptions,
  SalesOrderStatus,
  SalesOrderStatusOptions,
  calcLineAmount,
  newIdempotencyKey,
  type SalesOrderDto,
  type SalesOrderKitForm,
  type SalesOrderLinePriceForm,
  type SalesOrderSearch,
} from "@/api/sales/orders";

const router = useRouter();
const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const submitLoading = ref(false);
const total = ref(0);
const pageData = ref<SalesOrderDto[]>([]);

const customerOptions = ref<{ value: number; label: string }[]>([]);
const customerMap = ref<Record<number, string>>({});
const serviceRegionOptions = ref<{ value: number; label: string }[]>([]);
const serviceRegionMap = ref<Record<number, string>>({});
const salesKitOptions = ref<{ value: number; label: string }[]>([]);
const salesKitLabelMap = ref<Record<number, string>>({});

const queryParams = reactive<SalesOrderSearch>({ pageIndex: 1, pageSize: 10, keywords: "" as string });
const formDialog = reactive({ visible: false, editingId: 0 as number, editingStatus: undefined as SalesOrderStatus | undefined });
const detailDrawer = reactive({ visible: false });
const detailData = ref<SalesOrderDto | null>(null);

const formModel = reactive({
  idempotencyKey: newIdempotencyKey(),
  customerId: undefined as number | undefined,
  serviceRegionId: undefined as number | undefined,
  channelType: SalesOrderChannelType.Offline,
  channelSource: "",
  externalOrderNo: "",
  deliveryMode: SalesOrderDeliveryMode.Express,
  consigneeName: "",
  consigneeMobile: "",
  consigneeRegionCode: "",
  consigneeAddress: "",
  currency: "CNY",
  remark: "",
  kits: [] as SalesOrderKitForm[],
  linePrices: [] as SalesOrderLinePriceForm[],
});

const isConfirmedEdit = computed(
  () =>
    !!formDialog.editingId &&
    formDialog.editingStatus !== undefined &&
    formDialog.editingStatus !== SalesOrderStatus.Draft
);

const orderTotalAmount = computed(() =>
  formModel.linePrices.reduce((sum, line) => sum + calcLineAmount(line.qty || 0, line.unitPrice || 0), 0)
);

const customerRequired = computed(() => isOfflineSalesChannel(formModel.channelType));

const formRules = {
  serviceRegionId: [{ required: true, message: "请选择服务区域", trigger: "change" }],
  customerId: [
    {
      validator: (_: unknown, value: number | undefined, callback: (err?: Error) => void) => {
        if (customerRequired.value && !value) {
          callback(new Error("线下订单请选择客户"));
        } else {
          callback();
        }
      },
      trigger: "change",
    },
  ],
  consigneeName: [
    {
      validator: (_: unknown, value: string, callback: (err?: Error) => void) => {
        if (formModel.deliveryMode === SalesOrderDeliveryMode.Express && !value?.trim()) {
          callback(new Error("请填写收货人"));
        } else {
          callback();
        }
      },
      trigger: "blur",
    },
  ],
  consigneeMobile: [
    {
      validator: (_: unknown, value: string, callback: (err?: Error) => void) => {
        if (formModel.deliveryMode === SalesOrderDeliveryMode.Express && !value?.trim()) {
          callback(new Error("请填写收货手机"));
        } else {
          callback();
        }
      },
      trigger: "blur",
    },
  ],
  consigneeAddress: [
    {
      validator: (_: unknown, value: string, callback: (err?: Error) => void) => {
        if (formModel.deliveryMode === SalesOrderDeliveryMode.Express && !value?.trim()) {
          callback(new Error("请填写收货地址"));
        } else {
          callback();
        }
      },
      trigger: "blur",
    },
  ],
};

function formatMoney(value?: number) {
  if (value === undefined || value === null) return "0.00";
  return Number(value).toFixed(2);
}

function getStatusLabel(status?: SalesOrderStatus) {
  return SalesOrderStatusOptions.find((x) => x.value === status)?.label ?? "-";
}

function formatCustomerLabel(customerId?: number | null) {
  if (!customerId) return "待激活回填";
  return customerMap.value[customerId] ?? String(customerId);
}

function handleChannelTypeChange() {
  if (!customerRequired.value) {
    formModel.customerId = undefined;
  }
  formRef.value?.clearValidate("customerId");
}

function getChannelLabel(channelType?: SalesOrderChannelType) {
  return SalesOrderChannelTypeOptions.find((x) => x.value === channelType)?.label ?? "-";
}

function getDeliveryModeLabel(mode?: SalesOrderDeliveryMode) {
  return SalesOrderDeliveryModeOptions.find((x) => x.value === mode)?.label ?? "-";
}

function canShip(status?: SalesOrderStatus) {
  return status === SalesOrderStatus.Confirmed || status === SalesOrderStatus.PartialShipped;
}

function canEdit(status?: SalesOrderStatus) {
  return status === SalesOrderStatus.Draft || status === SalesOrderStatus.Confirmed || status === SalesOrderStatus.PartialShipped;
}

async function loadReferenceOptions() {
  const [customers, serviceRegions, salesKits] = await Promise.all([
    loadCustomerOptions(CustomerAPI),
    loadServiceRegionOptions(),
    loadSalesKitOptions(),
  ]);
  customerOptions.value = customers;
  customerMap.value = Object.fromEntries(customers.map((i) => [i.value, i.label]));
  serviceRegionOptions.value = serviceRegions;
  serviceRegionMap.value = Object.fromEntries(serviceRegions.map((i) => [i.value, i.label]));
  salesKitOptions.value = salesKits;
  salesKitLabelMap.value = Object.fromEntries(salesKits.map((i) => [i.value, i.label]));
}

function addKit() {
  formModel.kits.push({ salesKitBomId: undefined, kitQty: 1 });
}

function removeKit(index: number) {
  formModel.kits.splice(index, 1);
  refreshExpandedLines();
}

async function handleKitBomChange(index: number) {
  const kit = formModel.kits[index];
  if (!kit.salesKitBomId) return;
  kit.kitQty = kit.kitQty || 1;
  await refreshExpandedLines();
}

async function refreshExpandedLines() {
  const priceMap = new Map<string, number>();
  for (const line of formModel.linePrices) {
    const key = `${line.salesKitBomId ?? ""}:${line.bomLineId ?? ""}:${line.id ?? ""}`;
    priceMap.set(key, line.unitPrice ?? 0);
  }

  const nextLines: SalesOrderLinePriceForm[] = [];

  for (const kit of formModel.kits) {
    if (!kit.salesKitBomId || !kit.kitQty) continue;
    const kitLabel = salesKitLabelMap.value[kit.salesKitBomId] ?? String(kit.salesKitBomId);
    const linePage = await SalesKitBomAPI.getLines(kit.salesKitBomId);
    for (const bomLine of linePage.list.filter((l) => l.productId && !l.isOptional)) {
      const qty = Number(bomLine.qty) * Number(kit.kitQty);
      const priceKey = `${kit.salesKitBomId}:${bomLine.id}`;
      nextLines.push({
        salesOrderKitId: kit.id,
        salesKitBomId: kit.salesKitBomId,
        bomLineId: bomLine.id,
        kitLabel,
        productId: bomLine.productId,
        productCode: bomLine.productCode,
        productName: bomLine.productName,
        qty,
        uomSymbol: bomLine.uomSymbol || bomLine.uomName,
        unitPrice: priceMap.get(priceKey) ?? 0,
      });
    }
  }

  formModel.linePrices = nextLines;
}

function handleQuery() {
  loading.value = true;
  SalesOrderAPI.getPage(queryParams)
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

async function handleOpenCreate() {
  await loadReferenceOptions();
  resetFormDialog();
  if (serviceRegionOptions.value.length === 1) {
    formModel.serviceRegionId = serviceRegionOptions.value[0].value;
  }
  formDialog.editingId = 0;
  formDialog.editingStatus = undefined;
  formDialog.visible = true;
}

async function handleOpenEdit(id: number) {
  await loadReferenceOptions();
  const data = await SalesOrderAPI.getById(id);
  resetFormDialog();
  formDialog.editingId = id;
  formDialog.editingStatus = data.status;
  formModel.customerId = data.customerId ?? undefined;
  formModel.serviceRegionId = data.serviceRegionId;
  formModel.channelType = data.channelType;
  formModel.channelSource = data.channelSource ?? "";
  formModel.externalOrderNo = data.externalOrderNo ?? "";
  formModel.deliveryMode = data.deliveryMode ?? SalesOrderDeliveryMode.Express;
  formModel.consigneeName = data.consigneeName ?? "";
  formModel.consigneeMobile = data.consigneeMobile ?? "";
  formModel.consigneeAddress = data.consigneeAddress ?? "";
  formModel.consigneeRegionCode = data.consigneeRegionCode ?? "";
  formModel.currency = data.currency ?? "CNY";
  formModel.remark = data.remark ?? "";

  if (data.status === SalesOrderStatus.Draft) {
    formModel.kits = (data.kits ?? []).map((k) => ({
      id: k.id,
      salesKitBomId: k.salesKitBomId,
      kitQty: k.kitQty,
      salesKitBomCode: k.salesKitBomCode,
      salesKitBomName: k.salesKitBomName,
    }));
    formModel.linePrices = (data.lines ?? []).map((line) => {
      const kit = data.kits?.find((k) => k.id === line.salesOrderKitId);
      const kitLabel = kit ? `${kit.salesKitBomCode} - ${kit.salesKitBomName}` : "";
      return {
        id: line.id,
        salesOrderKitId: line.salesOrderKitId,
        salesKitBomId: kit?.salesKitBomId,
        bomLineId: line.bomLineId,
        kitLabel,
        productId: line.productId,
        productCode: line.productCode,
        productName: line.productName,
        qty: line.qty,
        uomSymbol: line.uomSymbol || line.uomName,
        unitPrice: line.unitPrice ?? 0,
        shippedQty: line.shippedQty,
      };
    });
  } else {
    formModel.kits = [];
    formModel.linePrices = (data.lines ?? []).map((line) => ({
      id: line.id,
      productCode: line.productCode,
      productName: line.productName,
      qty: line.qty,
      uomSymbol: line.uomSymbol || line.uomName,
      unitPrice: line.unitPrice ?? 0,
      shippedQty: line.shippedQty,
    }));
  }

  formDialog.visible = true;
}

function resetFormDialog() {
  formModel.idempotencyKey = newIdempotencyKey();
  formModel.customerId = undefined;
  formModel.serviceRegionId = undefined;
  formModel.channelType = SalesOrderChannelType.Offline;
  formModel.channelSource = "";
  formModel.externalOrderNo = "";
  formModel.deliveryMode = SalesOrderDeliveryMode.Express;
  formModel.consigneeName = "";
  formModel.consigneeMobile = "";
  formModel.consigneeRegionCode = "";
  formModel.consigneeAddress = "";
  formModel.currency = "CNY";
  formModel.remark = "";
  formModel.kits = [];
  formModel.linePrices = [];
}

function buildLinePricesPayload() {
  return formModel.linePrices.map((line) => ({
    id: line.id ?? 0,
    salesOrderKitId: line.salesOrderKitId ?? 0,
    salesKitBomId: line.salesKitBomId ?? 0,
    bomLineId: line.bomLineId ?? 0,
    unitPrice: line.unitPrice ?? 0,
  }));
}

function buildConsigneePayload() {
  const isExpress = formModel.deliveryMode === SalesOrderDeliveryMode.Express;
  return {
    consigneeName: isExpress ? formModel.consigneeName : "",
    consigneeMobile: isExpress ? formModel.consigneeMobile : "",
    consigneeRegionCode: isExpress ? formModel.consigneeRegionCode : "",
    consigneeAddress: isExpress ? formModel.consigneeAddress : "",
  };
}

function handleSubmitForm() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    if (!isConfirmedEdit.value && formModel.kits.length === 0) {
      ElMessage.warning("请至少添加一个销售套装");
      return;
    }
    if (formModel.linePrices.length === 0) {
      ElMessage.warning("出库明细为空，请检查套装配置");
      return;
    }
    submitLoading.value = true;
    const consignee = buildConsigneePayload();
    const payload = {
      channelType: formModel.channelType,
      channelSource: formModel.channelSource,
      externalOrderNo: formModel.externalOrderNo,
      deliveryMode: formModel.deliveryMode,
      currency: formModel.currency,
      serviceRegionId: formModel.serviceRegionId,
      remark: formModel.remark,
      customerId: formModel.customerId ?? null,
      kits: isConfirmedEdit.value
        ? []
        : formModel.kits
            .filter((k) => k.salesKitBomId && k.kitQty > 0)
            .map((k) => ({ salesKitBomId: k.salesKitBomId!, kitQty: k.kitQty })),
      linePrices: buildLinePricesPayload(),
      ...consignee,
    };
    const promise = formDialog.editingId
      ? SalesOrderAPI.update(formDialog.editingId, payload)
      : SalesOrderAPI.create({
          idempotencyKey: formModel.idempotencyKey,
          ...payload,
        });
    promise
      .then(() => {
        ElMessage.success(formDialog.editingId ? "销售订单已更新" : "销售订单已创建");
        formDialog.visible = false;
        handleQuery();
      })
      .finally(() => {
        submitLoading.value = false;
      });
  });
}

async function handleView(id: number) {
  await loadReferenceOptions();
  detailData.value = await SalesOrderAPI.getById(id);
  detailDrawer.visible = true;
}

function handleConfirm(id: number) {
  ElMessageBox.confirm("确认后将允许按产品 SN 出库，是否继续?", "确认订单", { type: "warning" }).then(() => {
    SalesOrderAPI.confirm(id).then(() => {
      ElMessage.success("已确认");
      handleQuery();
    });
  });
}

function handleGoOutbound(salesOrderId: number) {
  router.push({ path: "/supplychain/stockOutbound", query: { salesOrderId: String(salesOrderId) } });
}

onMounted(() => {
  loadReferenceOptions();
  handleQuery();
});
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}
.mb-16px {
  margin-bottom: 16px;
}
.mt-16px {
  margin-top: 16px;
}
.section-title {
  font-weight: 600;
  margin: 12px 0 8px;
}
.order-total {
  margin-top: 12px;
  text-align: right;
  font-weight: 600;
}
</style>
