<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="退货单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="退货单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option v-for="item in ReturnDocStatusOptions" :key="item.value" :value="item.value" :label="item.label" />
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
        <el-button type="success" icon="plus" @click="handleOpenCreate">新建采购退货</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="returnNo" label="退货单号" width="160" />
        <el-table-column prop="purchaseOrderId" label="采购单" width="100" />
        <el-table-column label="仓库" min-width="120">
          <template #default="scope">{{ warehouseMap[scope.row.warehouseId] ?? scope.row.warehouseId }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="scope">
            <el-tag>{{ getDocStatusLabel(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="160">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleView(scope.row.id!)">详情</el-button>
            <el-button
              v-if="scope.row.status === ReturnDocStatus.Draft"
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

    <el-dialog v-model="createDialog.visible" title="新建采购退货" width="880px" @closed="resetCreateForm">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="采购单" prop="purchaseOrderId">
              <el-select
                v-model="createForm.purchaseOrderId"
                placeholder="请选择"
                clearable
                filterable
                style="width: 100%"
                @change="handlePoChange"
              >
                <el-option v-for="item in poOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="退货仓库" prop="warehouseId">
              <el-select v-model="createForm.warehouseId" placeholder="请选择" clearable filterable style="width: 100%">
                <el-option v-for="item in warehouseOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <el-table :data="createForm.lines" border size="small">
        <el-table-column label="品项" min-width="140">
          <template #default="scope">
            <template v-if="scope.row.materialId">{{ materialMap[scope.row.materialId] ?? scope.row.materialId }}</template>
            <template v-else>{{ productMap[scope.row.productId!] ?? scope.row.productId }}</template>
          </template>
        </el-table-column>
        <el-table-column prop="receivedQty" label="已收数量" width="90" />
        <el-table-column label="退货数量" width="120">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.qty"
              :min="0"
              :max="scope.row.receivedQty"
              :precision="4"
              :disabled="scope.row.isSerialManaged"
              controls-position="right"
              style="width: 100%"
              @change="() => syncSerialFromText(scope.row)"
            />
          </template>
        </el-table-column>
        <el-table-column label="序列号" min-width="180">
          <template #default="scope">
            <el-input
              v-if="scope.row.isSerialManaged"
              v-model="scope.row.serialText"
              type="textarea"
              :rows="2"
              placeholder="每行一个 SN"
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

    <el-drawer v-model="detailDrawer.visible" title="退货单详情" size="520px">
      <template v-if="detailData">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="单号">{{ detailData.returnNo }}</el-descriptions-item>
          <el-descriptions-item label="状态">{{ getDocStatusLabel(detailData.status) }}</el-descriptions-item>
        </el-descriptions>
        <el-table class="mt-16px" :data="detailData.lines" border size="small">
          <el-table-column prop="lineNo" label="行" width="50" />
          <el-table-column prop="qty" label="数量" width="80" />
        </el-table>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "SupplyChainPurchaseReturn", inheritAttrs: false });

import WarehouseAPI from "@/api/masterdata/warehouse";
import MaterialAPI from "@/api/masterdata/material";
import ProductAPI from "@/api/product/product";
import { loadOptions } from "@/api/masterdata/common";
import {
  PurchaseOrderAPI,
  PurchaseOrderLineType,
  PurchaseOrderStatus,
} from "@/api/supplychain/types";
import {
  PurchaseReturnAPI,
  ReturnDocStatus,
  ReturnDocStatusOptions,
  type PurchaseReturnDto,
  type PurchaseReturnForm,
  type PurchaseReturnSearch,
} from "@/api/supplychain/returns";
import { parseSerialNos, validateSerialQty } from "@/api/supplychain/serialUtils";
import type { MaterialDto } from "@/api/masterdata/types";

const queryFormRef = ref();
const createFormRef = ref();
const loading = ref(false);
const submitLoading = ref(false);
const total = ref(0);
const pageData = ref<PurchaseReturnDto[]>([]);

const warehouseOptions = ref<{ value: number; label: string }[]>([]);
const poOptions = ref<{ value: number; label: string }[]>([]);
const warehouseMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const materialSerialMap = ref<Record<number, boolean>>({});
const productMap = ref<Record<number, string>>({});

const queryParams = reactive<PurchaseReturnSearch>({ pageIndex: 1, pageSize: 10, keywords: "" });
const createDialog = reactive({ visible: false });
const detailDrawer = reactive({ visible: false });
const detailData = ref<PurchaseReturnDto | null>(null);

type CreateLine = PurchaseReturnForm["lines"][number] & {
  materialId?: number;
  productId?: number;
  receivedQty?: number;
  isSerialManaged?: boolean;
  serialText?: string;
};

const createForm = reactive<PurchaseReturnForm & { lines: CreateLine[]; purchaseOrderId?: number; warehouseId?: number }>({
  purchaseOrderId: undefined,
  warehouseId: undefined,
  remark: "",
  lines: [],
});

const createRules = {
  purchaseOrderId: [{ required: true, message: "请选择采购单", trigger: "change" }],
  warehouseId: [{ required: true, message: "请选择仓库", trigger: "change" }],
};

function getDocStatusLabel(status?: ReturnDocStatus) {
  return ReturnDocStatusOptions.find((x) => x.value === status)?.label ?? "-";
}

async function loadReferenceOptions() {
  const [warehouses, materialPage, products] = await Promise.all([
    loadOptions(WarehouseAPI),
    MaterialAPI.getPage({ pageIndex: 1, pageSize: 500 }),
    loadOptions(ProductAPI),
  ]);
  warehouseOptions.value = warehouses;
  warehouseMap.value = Object.fromEntries(warehouses.map((i) => [i.value, i.label]));
  materialSerialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, !!m.isSerialManaged])
  );
  materialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, m.code ? `${m.code} - ${m.name}` : m.name])
  );
  productMap.value = Object.fromEntries(products.map((i) => [i.value, i.label]));

  const poPage = await PurchaseOrderAPI.getPage({ pageIndex: 1, pageSize: 200 });
  poOptions.value = poPage.list
    .filter((po) =>
      [PurchaseOrderStatus.PartialReceived, PurchaseOrderStatus.Completed].includes(po.status as PurchaseOrderStatus)
    )
    .map((po) => ({ value: po.id!, label: `${po.orderNo} (${po.id})` }));
}

async function handlePoChange(purchaseOrderId?: number) {
  if (!purchaseOrderId) {
    createForm.lines = [];
    return;
  }
  const po = await PurchaseOrderAPI.getById(purchaseOrderId);
  createForm.lines = (po.lines ?? [])
    .filter((line) => Number(line.receivedQty ?? 0) > 0)
    .map((line) => {
      const materialId = line.materialId ?? undefined;
      const isSerialManaged =
        line.lineType === PurchaseOrderLineType.Material && materialId != null && !!materialSerialMap.value[materialId];
      return {
        purchaseOrderLineId: line.id!,
        materialId,
        productId: line.productId ?? undefined,
        receivedQty: Number(line.receivedQty ?? 0),
        isSerialManaged,
        qty: 0,
        serialText: "",
        serialNos: [] as string[],
        remark: "",
      };
    });
}

function syncSerialFromText(line: CreateLine) {
  if (!line.isSerialManaged) return;
  line.serialNos = parseSerialNos(line.serialText ?? "");
  if (line.serialNos.length > 0) line.qty = line.serialNos.length;
}

function handleQuery() {
  loading.value = true;
  PurchaseReturnAPI.getPage(queryParams)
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
  createForm.purchaseOrderId = undefined;
  createForm.warehouseId = undefined;
  createForm.remark = "";
  createForm.lines = [];
}

function handleSubmitCreate() {
  createFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const lines = createForm.lines.filter((l) => l.qty > 0);
    if (lines.length === 0) {
      ElMessage.warning("请填写退货数量");
      return;
    }
    for (const line of lines) {
      if (line.isSerialManaged) {
        syncSerialFromText(line);
        const err = validateSerialQty(line.qty, line.serialNos ?? []);
        if (err) {
          ElMessage.warning(err);
          return;
        }
      }
    }
    submitLoading.value = true;
    PurchaseReturnAPI.create({
      purchaseOrderId: createForm.purchaseOrderId!,
      warehouseId: createForm.warehouseId!,
      remark: createForm.remark,
      lines: lines.map(({ purchaseOrderLineId, qty, remark, serialNos, isSerialManaged }) => ({
        purchaseOrderLineId,
        qty,
        remark,
        serialNos: isSerialManaged ? serialNos : undefined,
      })),
    })
      .then(() => {
        ElMessage.success("退货单已创建");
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
  detailData.value = await PurchaseReturnAPI.getById(id);
  detailDrawer.visible = true;
}

function handlePost(id: number) {
  ElMessageBox.confirm("过账后将扣减库存并退回供应商，是否继续?", "退货过账", { type: "warning" }).then(() => {
    PurchaseReturnAPI.post(id).then(() => {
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
