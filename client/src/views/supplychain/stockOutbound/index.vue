<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="出库单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="出库单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option v-for="item in StockOutboundStatusOptions" :key="item.value" :value="item.value" :label="item.label" />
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
        <el-button type="success" icon="plus" @click="handleOpenCreate">销售出库</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="outboundNo" label="出库单号" width="160" />
        <el-table-column prop="salesOrderNo" label="销售单号" width="140" />
        <el-table-column label="收货人" min-width="100">
          <template #default="scope">
            <span v-if="scope.row.deliveryMode === SalesOrderDeliveryMode.Express">{{ scope.row.consigneeName }}</span>
            <span v-else class="text-muted">非快递</span>
          </template>
        </el-table-column>
        <el-table-column label="仓库" min-width="120">
          <template #default="scope">{{ warehouseMap[scope.row.warehouseId] ?? scope.row.warehouseId }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="scope">
            <el-tag>{{ getStatusLabel(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="160">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleView(scope.row.id!)">详情</el-button>
            <el-button
              v-if="scope.row.status === StockOutboundStatus.Draft"
              type="danger"
              link
              size="small"
              @click="handleVoid(scope.row.id!)"
            >
              作废
            </el-button>
            <el-button
              v-if="scope.row.status === StockOutboundStatus.Draft"
              type="success"
              link
              size="small"
              @click="handlePost(scope.row.id!)"
            >
              过账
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

    <el-dialog v-model="createDialog.visible" title="创建销售出库" width="880px" @closed="resetCreateForm">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="销售单" prop="salesOrderId">
              <el-select
                v-model="createForm.salesOrderId"
                placeholder="请选择"
                clearable
                filterable
                style="width: 100%"
                @change="handleSoChange"
              >
                <el-option v-for="item in soOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="出库仓库" prop="warehouseId">
              <el-select v-model="createForm.warehouseId" placeholder="请选择" clearable filterable style="width: 100%">
                <el-option v-for="item in warehouseOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <el-alert
        type="info"
        :closable="false"
        show-icon
        title="下方为出库打包明细；BOM 列同套装合并，每行产品独立。管 SN 的产品须录入 SN。"
        class="mb-10px"
      />

      <el-table
        v-if="sortedCreateLines.length"
        :data="sortedCreateLines"
        border
        size="small"
        :span-method="createBomSpanMethod"
      >
        <el-table-column label="销售套装 / BOM" min-width="140">
          <template #default="scope">
            <span class="bom-cell">{{ formatBomCell(scope.row) }}</span>
          </template>
        </el-table-column>
        <el-table-column label="产品名称" min-width="140">
          <template #default="scope">{{ scope.row.productName || "—" }}</template>
        </el-table-column>
        <el-table-column prop="productCode" label="产品编码" width="110" />
        <el-table-column prop="remainingQty" label="待出库" width="72" align="center" />
        <el-table-column label="单位" width="56" align="center">
          <template #default="scope">{{ scope.row.uomSymbol || "—" }}</template>
        </el-table-column>
        <el-table-column label="本次数量" width="108">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.qty"
              :min="0"
              :max="scope.row.remainingQty"
              controls-position="right"
              style="width: 100%"
              @change="() => syncSerialFromText(scope.row)"
            />
          </template>
        </el-table-column>
        <el-table-column label="产品 SN" min-width="180">
          <template #default="scope">
            <el-input
              v-if="scope.row.isSerialManaged"
              v-model="scope.row.serialText"
              type="textarea"
              :rows="2"
              placeholder="每行一个 SN，数量须一致"
              @blur="() => syncSerialFromText(scope.row)"
            />
            <span v-else class="text-muted">—</span>
          </template>
        </el-table-column>
      </el-table>

      <template #footer>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmitCreate">创建草稿</el-button>
        <el-button @click="createDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="detailDrawer.visible" title="出库单详情" size="720px">
      <template v-if="detailData">
        <el-descriptions :column="2" border size="small">
          <el-descriptions-item label="出库单号">{{ detailData.outboundNo }}</el-descriptions-item>
          <el-descriptions-item label="状态">{{ getStatusLabel(detailData.status) }}</el-descriptions-item>
          <el-descriptions-item label="仓库">
            {{ warehouseMap[detailData.warehouseId] ?? detailData.warehouseId }}
          </el-descriptions-item>
          <el-descriptions-item label="配送方式">{{ getDeliveryModeLabel(detailData.deliveryMode) }}</el-descriptions-item>
          <template v-if="detailData.deliveryMode === SalesOrderDeliveryMode.Express">
            <el-descriptions-item label="收货人">{{ detailData.consigneeName }}</el-descriptions-item>
            <el-descriptions-item label="手机">{{ detailData.consigneeMobile }}</el-descriptions-item>
            <el-descriptions-item label="地址" :span="2">{{ detailData.consigneeAddress }}</el-descriptions-item>
          </template>
        </el-descriptions>

        <div class="section-title mt-16px">出库打包明细</div>
        <el-table
          :data="sortedDetailLines"
          border
          size="small"
          class="mt-8px"
          :span-method="detailBomSpanMethod"
        >
          <el-table-column label="销售套装 / BOM" min-width="140">
            <template #default="scope">
              <span class="bom-cell">{{ formatBomCell(scope.row) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="产品名称" min-width="140">
            <template #default="scope">{{ scope.row.productName || "—" }}</template>
          </el-table-column>
          <el-table-column prop="productCode" label="产品编码" width="110" />
          <el-table-column label="数量" width="88" align="center">
            <template #default="scope">{{ scope.row.qty }} {{ scope.row.uomSymbol }}</template>
          </el-table-column>
          <el-table-column label="产品 SN" min-width="160">
            <template #default="scope">
              <template v-if="scope.row.isSerialManaged">
                <div v-for="sn in scope.row.productSerialNos ?? []" :key="sn" class="text-xs">{{ sn }}</div>
                <span
                  v-if="!(scope.row.productSerialNos?.length) && detailData.status === StockOutboundStatus.Draft"
                  class="text-warning text-xs"
                >
                  待录入
                </span>
              </template>
              <span v-else class="text-muted">—</span>
            </template>
          </el-table-column>
        </el-table>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "SupplyChainStockOutbound", inheritAttrs: false });

import { useRoute } from "vue-router";
import WarehouseAPI from "@/api/masterdata/warehouse";
import { loadOptions } from "@/api/masterdata/common";
import { SalesOrderAPI, SalesOrderDeliveryMode, SalesOrderDeliveryModeOptions, SalesOrderStatus } from "@/api/sales/orders";
import {
  StockOutboundAPI,
  StockOutboundStatus,
  StockOutboundStatusOptions,
  type SalesOutboundForm,
  type StockOutboundDto,
  type StockOutboundSearch,
} from "@/api/supplychain/outbound";
import {
  computeBomColumnSpans,
  createBomSpanMethod as buildBomSpanMethod,
  formatBomCell,
  sortOutboundPackLines,
} from "@/api/supplychain/outboundLineTable";
import { parseSerialNos, validateSerialQty } from "@/api/supplychain/serialUtils";

const route = useRoute();
const queryFormRef = ref();
const createFormRef = ref();
const loading = ref(false);
const submitLoading = ref(false);
const total = ref(0);
const pageData = ref<StockOutboundDto[]>([]);

const warehouseOptions = ref<{ value: number; label: string }[]>([]);
const soOptions = ref<{ value: number; label: string }[]>([]);
const warehouseMap = ref<Record<number, string>>({});

const queryParams = reactive<StockOutboundSearch>({ pageIndex: 1, pageSize: 10, keywords: "" });
const createDialog = reactive({ visible: false });
const detailDrawer = reactive({ visible: false });
const detailData = ref<StockOutboundDto | null>(null);

type CreateLine = SalesOutboundForm["lines"][number] & {
  remainingQty?: number;
  serialText?: string;
  salesOrderKitId?: number;
  salesKitBomCode?: string;
  salesKitBomName?: string;
  kitQty?: number;
  productCode?: string;
  productName?: string;
  uomSymbol?: string;
  isSerialManaged?: boolean;
};

const createForm = reactive<SalesOutboundForm & { lines: CreateLine[]; salesOrderId?: number; warehouseId?: number }>({
  salesOrderId: undefined,
  warehouseId: undefined,
  remark: "",
  lines: [],
});

const createRules = {
  salesOrderId: [{ required: true, message: "请选择销售单", trigger: "change" }],
  warehouseId: [{ required: true, message: "请选择仓库", trigger: "change" }],
};

const sortedCreateLines = computed(() => sortOutboundPackLines(createForm.lines));
const createBomSpans = computed(() => computeBomColumnSpans(sortedCreateLines.value));
const createBomSpanMethod = computed(() => buildBomSpanMethod(createBomSpans.value));

const sortedDetailLines = computed(() => sortOutboundPackLines(detailData.value?.lines ?? []));
const detailBomSpans = computed(() => computeBomColumnSpans(sortedDetailLines.value));
const detailBomSpanMethod = computed(() => buildBomSpanMethod(detailBomSpans.value));

function getStatusLabel(status?: StockOutboundStatus) {
  return StockOutboundStatusOptions.find((x) => x.value === status)?.label ?? "-";
}

function getDeliveryModeLabel(mode?: SalesOrderDeliveryMode) {
  return SalesOrderDeliveryModeOptions.find((x) => x.value === mode)?.label ?? "-";
}

async function loadReferenceOptions() {
  const [warehouses, soPage] = await Promise.all([
    loadOptions(WarehouseAPI),
    SalesOrderAPI.getPage({ pageIndex: 1, pageSize: 200 }),
  ]);
  warehouseOptions.value = warehouses;
  warehouseMap.value = Object.fromEntries(warehouses.map((i) => [i.value, i.label]));
  soOptions.value = soPage.list
    .filter((so) =>
      [SalesOrderStatus.Confirmed, SalesOrderStatus.PartialShipped].includes(so.status as SalesOrderStatus)
    )
    .map((so) => ({ value: so.id!, label: so.orderNo }));
}

async function handleSoChange(salesOrderId?: number) {
  if (!salesOrderId) {
    createForm.lines = [];
    return;
  }
  const fulfillment = await StockOutboundAPI.getFulfillment(salesOrderId);
  createForm.lines = (fulfillment.lines ?? [])
    .map((line) => {
      const remaining = Number(line.qty) - Number(line.shippedQty ?? 0);
      return {
        salesOrderLineId: line.salesOrderLineId,
        salesOrderKitId: line.salesOrderKitId,
        salesKitBomCode: line.salesKitBomCode ?? "",
        salesKitBomName: line.salesKitBomName ?? "",
        kitQty: line.kitQty ?? 0,
        productId: line.productId,
        productCode: line.productCode ?? "",
        productName: line.productName ?? "",
        uomId: line.uomId,
        uomSymbol: line.uomSymbol ?? "",
        isSerialManaged: !!line.isSerialManaged,
        remainingQty: remaining,
        qty: remaining > 0 ? remaining : 0,
        serialText: "",
        productSerialNos: [] as string[],
        remark: "",
        lineNo: line.salesOrderLineId,
      };
    })
    .filter((line) => line.remainingQty! > 0);
}

function syncSerialFromText(line: CreateLine) {
  if (!line.isSerialManaged) {
    line.productSerialNos = [];
    return;
  }
  line.productSerialNos = parseSerialNos(line.serialText ?? "");
  if (line.productSerialNos.length > 0) {
    line.qty = line.productSerialNos.length;
  }
}

function handleQuery() {
  loading.value = true;
  StockOutboundAPI.getPage(queryParams)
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
  resetCreateForm();
  createDialog.visible = true;
  const soId = route.query.salesOrderId;
  if (soId) {
    createForm.salesOrderId = Number(soId);
    await handleSoChange(createForm.salesOrderId);
  }
}

function resetCreateForm() {
  createForm.salesOrderId = undefined;
  createForm.warehouseId = undefined;
  createForm.remark = "";
  createForm.lines = [];
}

function handleSubmitCreate() {
  createFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const lines = createForm.lines.filter((l) => l.qty > 0);
    if (lines.length === 0) {
      ElMessage.warning("请填写出库数量");
      return;
    }
    for (const line of lines) {
      syncSerialFromText(line);
      const err = validateSerialQty(line.qty, line.productSerialNos ?? [], !!line.isSerialManaged);
      if (err) {
        ElMessage.warning(err);
        return;
      }
    }
    submitLoading.value = true;
    StockOutboundAPI.createSales({
      salesOrderId: createForm.salesOrderId!,
      warehouseId: createForm.warehouseId!,
      remark: createForm.remark,
      lines: lines.map(({ salesOrderLineId, productId, qty, uomId, productSerialNos, remark }) => ({
        salesOrderLineId,
        productId,
        qty,
        uomId,
        productSerialNos,
        remark,
      })),
    })
      .then(() => {
        ElMessage.success("出库单已创建");
        createDialog.visible = false;
        handleQuery();
      })
      .finally(() => {
        submitLoading.value = false;
      });
  });
}

async function handleView(id: number) {
  if (Object.keys(warehouseMap.value).length === 0) {
    warehouseOptions.value = await loadOptions(WarehouseAPI);
    warehouseMap.value = Object.fromEntries(warehouseOptions.value.map((i) => [i.value, i.label]));
  }
  detailData.value = await StockOutboundAPI.getById(id);
  detailDrawer.visible = true;
}

function handlePost(id: number) {
  ElMessageBox.confirm("过账后将扣减成品库存并标记 SN 已售，是否继续?", "出库过账", { type: "warning" }).then(() => {
    StockOutboundAPI.post(id).then(() => {
      ElMessage.success("过账成功");
      handleQuery();
    });
  });
}

function handleVoid(id: number) {
  ElMessageBox.confirm("作废后可在销售订单中修改单价或收货信息，是否继续?", "作废出库单", { type: "warning" }).then(() => {
    StockOutboundAPI.void(id).then(() => {
      ElMessage.success("已作废");
      handleQuery();
    });
  });
}

onMounted(() => {
  loadReferenceOptions();
  handleQuery();
  if (route.query.salesOrderId) {
    handleOpenCreate();
  }
});
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}
.mt-16px {
  margin-top: 16px;
}
.text-muted {
  color: var(--el-text-color-secondary);
}
.text-warning {
  color: var(--el-color-warning);
}
.text-xs {
  font-size: 12px;
}
.bom-cell {
  white-space: pre-line;
  line-height: 1.45;
}
.section-title {
  font-weight: 600;
  font-size: 14px;
}
.mt-8px {
  margin-top: 8px;
}
</style>
