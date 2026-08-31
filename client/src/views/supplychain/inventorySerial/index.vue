<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="序列号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="SN 前缀" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="仓库">
          <el-select v-model="queryParams.warehouseId" placeholder="全部" clearable filterable style="width: 180px">
            <el-option v-for="item in warehouseOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="物料">
          <el-select v-model="queryParams.materialId" placeholder="全部" clearable filterable style="width: 200px">
            <el-option v-for="item in materialOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="成品">
          <el-select v-model="queryParams.productId" placeholder="全部" clearable filterable style="width: 200px">
            <el-option v-for="item in productOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 130px">
            <el-option
              v-for="item in InventorySerialStatusOptions"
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
        <el-table-column prop="serialNo" label="序列号" min-width="160" />
        <el-table-column label="状态" width="110">
          <template #default="scope">
            <el-tag>{{ getSerialStatusLabel(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="仓库" min-width="140">
          <template #default="scope">{{ warehouseMap[scope.row.warehouseId] ?? scope.row.warehouseId }}</template>
        </el-table-column>
        <el-table-column label="物料" min-width="160">
          <template #default="scope">
            <span v-if="scope.row.materialId">{{ materialMap[scope.row.materialId] ?? scope.row.materialId }}</span>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="成品" min-width="160">
          <template #default="scope">
            <span v-if="scope.row.productId">{{ productMap[scope.row.productId] ?? scope.row.productId }}</span>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column prop="workOrderId" label="工单 ID" width="100" />
        <el-table-column prop="productUnitId" label="Unit ID" width="100" />
        <el-table-column prop="stockInboundId" label="入库单 ID" width="110" />
        <el-table-column prop="remark" label="备注" min-width="120" show-overflow-tooltip />
      </el-table>

      <pagination
        v-if="total > 0"
        v-model:total="total"
        v-model:page="queryParams.pageIndex!"
        v-model:limit="queryParams.pageSize!"
        @pagination="handleQuery"
      />
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import MaterialAPI from "@/api/masterdata/material";
import WarehouseAPI from "@/api/masterdata/warehouse";
import ProductAPI from "@/api/product/product";
import { loadOptions as loadMasterOptions } from "@/api/masterdata/common";
import { loadOptions as loadProductOptions } from "@/api/product/common";
import {
  InventorySerialAPI,
  InventorySerialStatusOptions,
  getSerialStatusLabel,
  type InventorySerialDto,
  type InventorySerialSearch,
} from "@/api/supplychain/inventory";

const queryFormRef = ref();
const loading = ref(false);
const total = ref(0);
const pageData = ref<InventorySerialDto[]>([]);

const warehouseOptions = ref<{ value: number; label: string }[]>([]);
const materialOptions = ref<{ value: number; label: string }[]>([]);
const productOptions = ref<{ value: number; label: string }[]>([]);
const warehouseMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const productMap = ref<Record<number, string>>({});

const queryParams = reactive<InventorySerialSearch>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
});

async function loadLookups() {
  const [warehouses, materials, products] = await Promise.all([
    loadMasterOptions(WarehouseAPI),
    loadMasterOptions(MaterialAPI),
    loadProductOptions(ProductAPI),
  ]);
  warehouseOptions.value = warehouses;
  materialOptions.value = materials;
  productOptions.value = products;
  warehouseMap.value = Object.fromEntries(warehouses.map((x) => [x.value, x.label]));
  materialMap.value = Object.fromEntries(materials.map((x) => [x.value, x.label]));
  productMap.value = Object.fromEntries(products.map((x) => [x.value, x.label]));
}

async function handleQuery() {
  loading.value = true;
  try {
    const page = await InventorySerialAPI.getPage(queryParams);
    pageData.value = page.list;
    total.value = page.total;
  } finally {
    loading.value = false;
  }
}

function handleResetQuery() {
  queryFormRef.value?.resetFields?.();
  queryParams.warehouseId = undefined;
  queryParams.materialId = undefined;
  queryParams.productId = undefined;
  queryParams.status = undefined;
  queryParams.keywords = "";
  queryParams.pageIndex = 1;
  handleQuery();
}

onMounted(async () => {
  await loadLookups();
  await handleQuery();
});
</script>
