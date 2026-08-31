<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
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
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
          <el-button icon="refresh" @click="handleResetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <el-table v-loading="loading" :data="pageData">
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
        <el-table-column prop="qtyOnHand" label="现存量" width="120" align="right" />
        <el-table-column prop="qtyReserved" label="预留量" width="120" align="right" />
        <el-table-column label="可用量" width="120" align="right">
          <template #default="scope">{{ formatAvailable(scope.row) }}</template>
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
  </div>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import MaterialAPI from "@/api/masterdata/material";
import WarehouseAPI from "@/api/masterdata/warehouse";
import ProductAPI from "@/api/product/product";
import { loadOptions as loadMasterOptions } from "@/api/masterdata/common";
import { loadOptions as loadProductOptions } from "@/api/product/common";
import { InventoryBalanceAPI, type InventoryBalanceDto, type InventoryBalanceSearch } from "@/api/supplychain/inventory";

const queryFormRef = ref();
const loading = ref(false);
const total = ref(0);
const pageData = ref<InventoryBalanceDto[]>([]);

const warehouseOptions = ref<{ value: number; label: string }[]>([]);
const materialOptions = ref<{ value: number; label: string }[]>([]);
const productOptions = ref<{ value: number; label: string }[]>([]);
const warehouseMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const productMap = ref<Record<number, string>>({});

const queryParams = reactive<InventoryBalanceSearch>({
  pageIndex: 1,
  pageSize: 10,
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

function formatAvailable(row: InventoryBalanceDto) {
  return Number((row.qtyOnHand - row.qtyReserved).toFixed(4));
}

async function handleQuery() {
  loading.value = true;
  try {
    const page = await InventoryBalanceAPI.getPage(queryParams);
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
  queryParams.pageIndex = 1;
  handleQuery();
}

onMounted(async () => {
  await loadLookups();
  await handleQuery();
});
</script>
