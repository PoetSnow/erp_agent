<template>
  <div class="app-container">
    <el-alert
      title="生产入库单由成品 Unit 封盖流程自动创建并过账，本页仅用于查询与追溯。"
      type="info"
      :closable="false"
      show-icon
      class="mb-10px"
    />

    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="入库单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="入库单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="工单" prop="workOrderId">
          <el-select
            v-model="queryParams.workOrderId"
            placeholder="全部"
            clearable
            filterable
            style="width: 200px"
          >
            <el-option v-for="item in workOrderOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option
              v-for="item in StockInboundStatusOptions"
              :key="item.value"
              :value="item.value"
              :label="item.label"
            />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
          <el-button icon="refresh" @click="handleResetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="inboundNo" label="入库单号" width="160" />
        <el-table-column label="仓库" min-width="120">
          <template #default="scope">{{ warehouseMap[scope.row.warehouseId] ?? scope.row.warehouseId }}</template>
        </el-table-column>
        <el-table-column label="生产工单" min-width="160">
          <template #default="scope">
            {{ workOrderMap[scope.row.workOrderId!] ?? scope.row.workOrderId ?? "—" }}
          </template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="scope">
            <el-tag>{{ getStatusLabel(StockInboundStatusOptions, scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="入库日期" width="110">
          <template #default="scope">{{ formatDate(scope.row.inboundDate) }}</template>
        </el-table-column>
        <el-table-column label="过账时间" width="160">
          <template #default="scope">{{ scope.row.postedTime ? formatDateTime(scope.row.postedTime) : "—" }}</template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="90">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleView(scope.row.id!)">详情</el-button>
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

    <el-drawer v-model="detailDrawer.visible" title="生产入库单详情" size="640px" @closed="resetDetailDrawer">
      <template v-if="detailData">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="单号">{{ detailData.inboundNo }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            {{ getStatusLabel(StockInboundStatusOptions, detailData.status) }}
          </el-descriptions-item>
          <el-descriptions-item label="仓库">{{ warehouseMap[detailData.warehouseId] ?? detailData.warehouseId }}</el-descriptions-item>
          <el-descriptions-item label="生产工单">
            {{ workOrderMap[detailData.workOrderId!] ?? detailData.workOrderId ?? "—" }}
          </el-descriptions-item>
          <el-descriptions-item label="入库日期">{{ formatDate(detailData.inboundDate) }}</el-descriptions-item>
          <el-descriptions-item label="过账时间">
            {{ detailData.postedTime ? formatDateTime(detailData.postedTime) : "—" }}
          </el-descriptions-item>
          <el-descriptions-item label="备注" :span="2">{{ detailData.remark || "—" }}</el-descriptions-item>
        </el-descriptions>

        <el-table class="mt-16px" :data="detailData.lines" border size="small">
          <el-table-column prop="lineNo" label="行号" width="60" />
          <el-table-column label="成品" min-width="140">
            <template #default="scope">
              {{ productMap[scope.row.productId!] ?? scope.row.productId ?? "—" }}
            </template>
          </el-table-column>
          <el-table-column prop="qty" label="数量" width="90" />
        </el-table>

        <div v-for="line in serialDetailLines" :key="line.id" class="sn-block mt-16px">
          <div class="sn-block-title">
            {{ productMap[line.productId!] ?? line.productId }} — {{ line.serialNos?.length ?? 0 }} 个 SN
          </div>
          <el-table
            :data="(line.serialNos ?? []).map((sn, index) => ({ index: index + 1, sn }))"
            border
            size="small"
            max-height="240"
          >
            <el-table-column prop="index" label="#" width="50" />
            <el-table-column prop="sn" label="序列号" min-width="200" />
          </el-table>
        </div>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
import { useRoute } from "vue-router";
import WorkOrderAPI from "@/api/manufacturing/workOrder";
import WarehouseAPI from "@/api/masterdata/warehouse";
import ProductAPI from "@/api/product/product";
import { loadOptions } from "@/api/masterdata/common";
import type { ProductDto } from "@/api/product/types";
import {
  StockInboundAPI,
  StockInboundType,
  StockInboundStatusOptions,
  getStatusLabel,
  type StockInboundDto,
  type StockInboundSearch,
} from "@/api/supplychain/types";

defineOptions({ name: "ManufacturingStockInbound", inheritAttrs: false });

const route = useRoute();

const queryFormRef = ref();
const loading = ref(false);
const total = ref(0);
const pageData = ref<StockInboundDto[]>([]);

const warehouseMap = ref<Record<number, string>>({});
const productMap = ref<Record<number, string>>({});
const workOrderMap = ref<Record<number, string>>({});
const workOrderOptions = ref<{ value: number; label: string }[]>([]);

const queryParams = reactive<StockInboundSearch>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
  inboundType: StockInboundType.Production,
});

const detailDrawer = reactive({ visible: false });
const detailData = ref<StockInboundDto | null>(null);

const serialDetailLines = computed(() =>
  (detailData.value?.lines ?? []).filter((line) => (line.serialNos?.length ?? 0) > 0)
);

function formatDate(value?: string) {
  if (!value) return "—";
  return value.slice(0, 10);
}

function formatDateTime(value?: string) {
  if (!value) return "—";
  return value.replace("T", " ").slice(0, 19);
}

async function loadReferenceOptions() {
  const [warehouses, productPage, woPage] = await Promise.all([
    loadOptions(WarehouseAPI),
    ProductAPI.getPage({ pageIndex: 1, pageSize: 500 }),
    WorkOrderAPI.getPage({ pageIndex: 1, pageSize: 200 }),
  ]);
  warehouseMap.value = Object.fromEntries(warehouses.map((i) => [i.value, i.label]));
  productMap.value = Object.fromEntries(
    productPage.list.map((p: ProductDto) => [p.id!, p.code ? `${p.code} - ${p.name}` : p.name])
  );
  workOrderMap.value = Object.fromEntries(
    woPage.list.map((wo) => [wo.id!, `${wo.workOrderNo} (${wo.id})`])
  );
  workOrderOptions.value = woPage.list.map((wo) => ({
    value: wo.id!,
    label: `${wo.workOrderNo} (${wo.id})`,
  }));
}

function handleQuery() {
  loading.value = true;
  return StockInboundAPI.getPage(queryParams)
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
  queryParams.inboundType = StockInboundType.Production;
  queryParams.workOrderId = undefined;
  queryParams.status = undefined;
  handleQuery();
}

async function handleView(id: number) {
  await loadReferenceOptions();
  detailData.value = await StockInboundAPI.getById(id);
  detailDrawer.visible = true;
}

function resetDetailDrawer() {
  detailData.value = null;
}

onMounted(async () => {
  await loadReferenceOptions();
  const woId = route.query.workOrderId;
  if (woId) {
    queryParams.workOrderId = Number(woId);
  }
  handleQuery();
});
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}
.mt-16px {
  margin-top: 16px;
}
.sn-block {
  margin-bottom: 16px;
  padding: 12px;
  background: var(--el-fill-color-light);
  border-radius: 4px;
}
.sn-block-title {
  margin-bottom: 8px;
  font-weight: 600;
}
</style>
