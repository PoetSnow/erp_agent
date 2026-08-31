<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="退料单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="退料单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option
              v-for="item in MaterialReturnStatusOptions"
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
      <div class="mb-10px">
        <el-button type="success" icon="plus" @click="handleOpenCreate">新建生产退料</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="returnNo" label="退料单号" width="160" />
        <el-table-column prop="workOrderId" label="工单" width="100" />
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
              v-if="scope.row.status === MaterialReturnStatus.Draft"
              type="warning"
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

    <el-dialog v-model="createDialog.visible" title="新建生产退料" width="760px" @closed="resetCreateForm">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="工单" prop="workOrderId">
              <el-select
                v-model="createForm.workOrderId"
                placeholder="请选择工单"
                clearable
                filterable
                style="width: 100%"
              >
                <el-option v-for="item in workOrderOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="退入仓库" prop="warehouseId">
              <el-select v-model="createForm.warehouseId" placeholder="请选择" clearable filterable style="width: 100%">
                <el-option v-for="item in warehouseOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <div class="mb-10px">
        <el-button type="primary" link icon="plus" @click="addLine">添加退料行</el-button>
      </div>
      <el-table :data="createForm.lines" border size="small">
        <el-table-column label="物料" min-width="160">
          <template #default="scope">
            <el-select v-model="scope.row.materialId" placeholder="物料" filterable style="width: 100%">
              <el-option
                v-for="item in serialMaterialOptions"
                :key="item.value"
                :value="item.value"
                :label="item.label"
              />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="数量" width="100">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.qty"
              :min="1"
              :disabled="isSerialMaterial(scope.row.materialId)"
              controls-position="right"
              style="width: 100%"
              @change="() => syncSerialFromText(scope.row)"
            />
          </template>
        </el-table-column>
        <el-table-column label="序列号" min-width="180">
          <template #default="scope">
            <el-input
              v-if="isSerialMaterial(scope.row.materialId)"
              v-model="scope.row.serialText"
              type="textarea"
              :rows="2"
              placeholder="每行一个 SN"
              @blur="() => syncSerialFromText(scope.row)"
            />
            <span v-else class="text-muted">非序列号物料可不填</span>
          </template>
        </el-table-column>
        <el-table-column label="" width="60">
          <template #default="scope">
            <el-button type="danger" link @click="createForm.lines.splice(scope.$index, 1)">删</el-button>
          </template>
        </el-table-column>
      </el-table>

      <template #footer>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmitCreate">创建草稿</el-button>
        <el-button @click="createDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="detailDrawer.visible" title="退料单详情" size="520px">
      <template v-if="detailData">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="单号">{{ detailData.returnNo }}</el-descriptions-item>
          <el-descriptions-item label="工单">{{ detailData.workOrderId }}</el-descriptions-item>
        </el-descriptions>
        <el-table class="mt-16px" :data="detailData.lines" border size="small">
          <el-table-column label="物料" min-width="140">
            <template #default="scope">{{ materialMap[scope.row.materialId] ?? scope.row.materialId }}</template>
          </el-table-column>
          <el-table-column prop="qty" label="数量" width="80" />
        </el-table>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "ManufacturingMaterialReturn", inheritAttrs: false });

import WarehouseAPI from "@/api/masterdata/warehouse";
import MaterialAPI from "@/api/masterdata/material";
import WorkOrderAPI from "@/api/manufacturing/workOrder";
import { WorkOrderStatus } from "@/api/manufacturing/types";
import MaterialReturnAPI, {
  MaterialReturnStatus,
  MaterialReturnStatusOptions,
  type MaterialReturnDto,
  type MaterialReturnForm,
  type MaterialReturnSearch,
} from "@/api/manufacturing/materialReturn";
import { loadOptions } from "@/api/masterdata/common";
import { parseSerialNos, validateSerialQty } from "@/api/supplychain/serialUtils";
import type { MaterialDto } from "@/api/masterdata/types";

const queryFormRef = ref();
const createFormRef = ref();
const loading = ref(false);
const submitLoading = ref(false);
const total = ref(0);
const pageData = ref<MaterialReturnDto[]>([]);

const warehouseOptions = ref<{ value: number; label: string }[]>([]);
const workOrderOptions = ref<{ value: number; label: string }[]>([]);
const serialMaterialOptions = ref<{ value: number; label: string }[]>([]);
const warehouseMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const materialSerialMap = ref<Record<number, boolean>>({});

const queryParams = reactive<MaterialReturnSearch>({ pageIndex: 1, pageSize: 10, keywords: "" });
const createDialog = reactive({ visible: false });
const detailDrawer = reactive({ visible: false });
const detailData = ref<MaterialReturnDto | null>(null);

type CreateLine = MaterialReturnForm["lines"][number] & { serialText?: string };

const createForm = reactive<MaterialReturnForm & { lines: CreateLine[]; workOrderId?: number; warehouseId?: number }>({
  workOrderId: undefined,
  warehouseId: undefined,
  remark: "",
  lines: [],
});

const createRules = {
  workOrderId: [{ required: true, message: "请选择工单", trigger: "change" }],
  warehouseId: [{ required: true, message: "请选择仓库", trigger: "change" }],
};

function getStatusLabel(status?: MaterialReturnStatus) {
  return MaterialReturnStatusOptions.find((x) => x.value === status)?.label ?? "-";
}

function isSerialMaterial(materialId?: number) {
  return materialId != null && !!materialSerialMap.value[materialId];
}

async function loadReferenceOptions() {
  const [warehouses, materialPage, woPage] = await Promise.all([
    loadOptions(WarehouseAPI),
    MaterialAPI.getPage({ pageIndex: 1, pageSize: 500 }),
    WorkOrderAPI.getPage({ pageIndex: 1, pageSize: 200 }),
  ]);
  warehouseOptions.value = warehouses;
  warehouseMap.value = Object.fromEntries(warehouses.map((i) => [i.value, i.label]));
  materialSerialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, !!m.isSerialManaged])
  );
  materialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, m.code ? `${m.code} - ${m.name}` : m.name])
  );
  serialMaterialOptions.value = materialPage.list
    .filter((m: MaterialDto) => m.isSerialManaged)
    .map((m: MaterialDto) => ({ value: m.id!, label: materialMap.value[m.id!] }));
  workOrderOptions.value = woPage.list
    .filter((wo) => [WorkOrderStatus.Released, WorkOrderStatus.InProgress].includes(wo.status))
    .map((wo) => ({ value: wo.id!, label: `${wo.workOrderNo} (${wo.id})` }));
}

function addLine() {
  createForm.lines.push({ materialId: undefined as unknown as number, qty: 1, serialText: "", serialNos: [] });
}

function syncSerialFromText(line: CreateLine) {
  if (!isSerialMaterial(line.materialId)) return;
  line.serialNos = parseSerialNos(line.serialText ?? "");
  if (line.serialNos.length > 0) line.qty = line.serialNos.length;
}

function handleQuery() {
  loading.value = true;
  MaterialReturnAPI.getPage(queryParams)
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
}

function resetCreateForm() {
  createForm.workOrderId = undefined;
  createForm.warehouseId = undefined;
  createForm.remark = "";
  createForm.lines = [];
}

function handleSubmitCreate() {
  createFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const lines = createForm.lines.filter((l) => l.materialId && l.qty > 0);
    if (lines.length === 0) {
      ElMessage.warning("请添加退料明细");
      return;
    }
    for (const line of lines) {
      if (isSerialMaterial(line.materialId)) {
        syncSerialFromText(line);
        const err = validateSerialQty(line.qty, line.serialNos ?? []);
        if (err) {
          ElMessage.warning(err);
          return;
        }
      }
    }
    submitLoading.value = true;
    MaterialReturnAPI.create({
      workOrderId: createForm.workOrderId!,
      warehouseId: createForm.warehouseId!,
      remark: createForm.remark,
      lines: lines.map(({ materialId, qty, remark, serialNos }) => ({
        materialId,
        qty,
        remark,
        serialNos: isSerialMaterial(materialId) ? serialNos : undefined,
      })),
    })
      .then(() => {
        ElMessage.success("退料单已创建");
        createDialog.visible = false;
        handleQuery();
      })
      .finally(() => {
        submitLoading.value = false;
      });
  });
}

async function handleView(id: number) {
  await loadReferenceOptions();
  detailData.value = await MaterialReturnAPI.getById(id);
  detailDrawer.visible = true;
}

function handlePost(id: number) {
  ElMessageBox.confirm("过账后物料将退回仓库，是否继续?", "退料过账", { type: "warning" }).then(() => {
    MaterialReturnAPI.post(id).then(() => {
      ElMessage.success("过账成功");
      handleQuery();
    });
  });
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
.mt-16px {
  margin-top: 16px;
}
.text-muted {
  color: var(--el-text-color-secondary);
}
</style>
