<template>
  <div class="app-container">
    <el-alert
      title="推荐流程：下达（仅变更工单状态）→ 在「生产领料」页手动建单领料 → 产线 Unit → 成品入库。"
      type="info"
      :closable="false"
      show-icon
      class="mb-10px"
    />

    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="工单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="工单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
          <el-button icon="refresh" @click="handleResetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <div class="mb-10px">
        <el-button type="success" icon="plus" @click="handleOpenDialog()">新建生产工单</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="workOrderNo" label="工单号" width="150" />
        <el-table-column label="生产成品" min-width="160">
          <template #default="scope">{{ productMap[scope.row.finishedProductId] ?? "-" }}</template>
        </el-table-column>
        <el-table-column label="生产配方" min-width="160">
          <template #default="scope">{{ bomMap[scope.row.bomId] ?? "-" }}</template>
        </el-table-column>
        <el-table-column label="计划/完工" width="120">
          <template #default="scope">{{ scope.row.completedQty }} / {{ scope.row.plannedQty }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="scope">
            <el-tag>{{ getStatusLabel(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="220">
          <template #default="scope">
            <el-button
              v-if="scope.row.status === WorkOrderStatus.Draft"
              type="warning"
              link
              size="small"
              @click="handleOpenDialog(scope.row.id!)"
            >
              编辑
            </el-button>
            <el-button
              v-if="scope.row.status === WorkOrderStatus.Draft"
              type="success"
              link
              size="small"
              @click="handleRelease(scope.row.id!)"
            >
              下达
            </el-button>
            <el-button
              v-if="canCancelWorkOrder(scope.row)"
              type="danger"
              link
              size="small"
              @click="handleCancel(scope.row.id!)"
            >
              作废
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="720px" @closed="handleCloseDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="110px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="工单号">
              <el-input v-model="formData.workOrderNo" placeholder="留空自动生成" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="计划产量" prop="plannedQty">
              <el-input-number v-model="formData.plannedQty" :min="1" controls-position="right" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="生产成品" prop="finishedProductId">
              <el-select v-model="formData.finishedProductId" placeholder="请选择生产成品" clearable filterable style="width: 100%" @change="handleProductChange">
                <el-option v-for="item in productOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="生产配方" prop="bomId">
              <el-select v-model="formData.bomId" placeholder="请选择生产配方" clearable filterable style="width: 100%">
                <el-option v-for="item in bomOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="领料仓库" prop="issueWarehouseId">
              <el-select v-model="formData.issueWarehouseId" placeholder="请选择领料仓库" clearable filterable style="width: 100%">
                <el-option v-for="item in warehouseOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="成品入库仓" prop="receiptWarehouseId">
              <el-select v-model="formData.receiptWarehouseId" placeholder="请选择成品入库仓" clearable filterable style="width: 100%">
                <el-option v-for="item in warehouseOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="备注">
              <el-input v-model="formData.remark" type="textarea" :rows="2" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="handleSubmit">保 存</el-button>
        <el-button @click="dialog.visible = false">取 消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import WorkOrderAPI from "@/api/manufacturing/workOrder";
import { WorkOrderStatus, WorkOrderStatusOptions, type WorkOrderDto } from "@/api/manufacturing/types";
import ProductAPI from "@/api/product/product";
import BomAPI from "@/api/product/bom";
import WarehouseAPI from "@/api/masterdata/warehouse";
import { loadOptions as loadMasterOptions } from "@/api/masterdata/common";
import { loadOptions as loadProductOptions } from "@/api/product/common";
import { BomType } from "@/api/product/types";

defineOptions({ name: "ManufacturingWorkOrder", inheritAttrs: false });

const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const total = ref(0);
const pageData = ref<WorkOrderDto[]>([]);
const productOptions = ref<{ value: number; label: string }[]>([]);
const bomOptions = ref<{ value: number; label: string }[]>([]);
const allBoms = ref<{ value: number; label: string; outputProductId?: number | null }[]>([]);
const warehouseOptions = ref<{ value: number; label: string }[]>([]);
const productMap = ref<Record<number, string>>({});
const bomMap = ref<Record<number, string>>({});

const queryParams = reactive({ pageIndex: 1, pageSize: 10, keywords: "" });
const dialog = reactive({ visible: false, title: "" });

const defaultForm = (): WorkOrderDto => ({
  workOrderNo: "",
  status: WorkOrderStatus.Draft,
  finishedProductId: undefined as unknown as number,
  bomId: undefined as unknown as number,
  plannedQty: 1,
  completedQty: 0,
  issueWarehouseId: undefined as unknown as number,
  receiptWarehouseId: undefined as unknown as number,
  remark: "",
});

const formData = reactive<WorkOrderDto>(defaultForm());

const rules = {
  finishedProductId: [{ required: true, message: "请选择生产成品", trigger: "change" }],
  bomId: [{ required: true, message: "请选择生产配方", trigger: "change" }],
  plannedQty: [{ required: true, message: "请输入计划产量", trigger: "blur" }],
  issueWarehouseId: [{ required: true, message: "请选择领料仓库", trigger: "change" }],
  receiptWarehouseId: [{ required: true, message: "请选择成品入库仓", trigger: "change" }],
};

function getStatusLabel(status: WorkOrderStatus) {
  return WorkOrderStatusOptions.find((x) => x.value === status)?.label ?? status;
}

function canCancelWorkOrder(row: WorkOrderDto) {
  return row.status === WorkOrderStatus.Draft || row.status === WorkOrderStatus.Released;
}

function handleRelease(id: number) {
  ElMessageBox.confirm("下达后可创建领料单，草稿状态下不可再修改，是否继续?", "下达生产工单", {
    type: "warning",
  }).then(async () => {
    loading.value = true;
    try {
      await WorkOrderAPI.release(id);
      ElMessage.success("下达成功");
      handleQuery();
    } finally {
      loading.value = false;
    }
  });
}

function handleCancel(id: number) {
  ElMessageBox.confirm("作废后不可恢复，是否继续?", "作废生产工单", { type: "warning" }).then(async () => {
    loading.value = true;
    try {
      await WorkOrderAPI.cancel(id);
      ElMessage.success("作废成功");
      handleQuery();
    } finally {
      loading.value = false;
    }
  });
}

async function loadListDisplayMaps() {
  const [products, boms] = await Promise.all([
    loadProductOptions(ProductAPI),
    BomAPI.getPageByType(BomType.Manufacturing, { pageIndex: 1, pageSize: 500 }),
  ]);
  productMap.value = Object.fromEntries(products.map((x) => [x.value, x.label]));
  allBoms.value = boms.list.map((x) => ({
    value: x.id!,
    label: `${x.code} - ${x.name}`,
    outputProductId: x.outputProductId,
  }));
  bomMap.value = Object.fromEntries(allBoms.value.map((x) => [x.value, x.label]));
}

async function loadReferences() {
  const [products, boms, warehouses] = await Promise.all([
    loadProductOptions(ProductAPI),
    BomAPI.getPageByType(BomType.Manufacturing, { pageIndex: 1, pageSize: 500 }),
    loadMasterOptions(WarehouseAPI),
  ]);
  productOptions.value = products;
  warehouseOptions.value = warehouses;
  productMap.value = Object.fromEntries(products.map((x) => [x.value, x.label]));
  allBoms.value = boms.list.map((x) => ({
    value: x.id!,
    label: `${x.code} - ${x.name}`,
    outputProductId: x.outputProductId,
  }));
  bomMap.value = Object.fromEntries(allBoms.value.map((x) => [x.value, x.label]));
  filterBomOptions(formData.finishedProductId);
}

function filterBomOptions(productId?: number) {
  bomOptions.value = productId
    ? allBoms.value.filter((x) => x.outputProductId === productId)
    : allBoms.value;
}

function handleProductChange(productId?: number) {
  filterBomOptions(productId);
  if (!bomOptions.value.some((x) => x.value === formData.bomId)) {
    formData.bomId = undefined as unknown as number;
  }
}

function handleQuery() {
  loading.value = true;
  WorkOrderAPI.getPage(queryParams)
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

async function handleOpenDialog(id?: number) {
  await loadReferences();
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑生产工单";
    const data = await WorkOrderAPI.getFormData(id);
    Object.assign(formData, data);
    filterBomOptions(formData.finishedProductId);
  } else {
    dialog.title = "新建生产工单";
    Object.assign(formData, defaultForm());
    filterBomOptions(undefined);
  }
}

function handleSubmit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    loading.value = true;
    const req = formData.id ? WorkOrderAPI.update(formData.id, formData) : WorkOrderAPI.add(formData);
    req
      .then(() => {
        ElMessage.success(formData.id ? "修改成功" : "创建成功");
        dialog.visible = false;
        handleQuery();
      })
      .finally(() => {
        loading.value = false;
      });
  });
}

function handleCloseDialog() {
  formRef.value?.resetFields();
  Object.assign(formData, defaultForm());
  formData.id = undefined;
}

onMounted(async () => {
  await loadListDisplayMaps();
  handleQuery();
});
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}
.text-muted {
  color: var(--el-text-color-secondary);
}
</style>
