<template>
  <div class="app-container">
    <el-alert
      title="支持部分入库：每次收货创建一张独立入库单（草稿→过账）。仅序列号管理的物料/成品须扫码或录入 SN，一行一个。"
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
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option v-for="item in StockInboundStatusOptions" :key="item.value" :value="item.value" :label="item.label" />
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
        <el-button type="success" icon="plus" @click="handleOpenCreate">采购入库</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="inboundNo" label="入库单号" width="160" />
        <el-table-column label="仓库" min-width="120">
          <template #default="scope">{{ warehouseMap[scope.row.warehouseId] ?? scope.row.warehouseId }}</template>
        </el-table-column>
        <el-table-column prop="purchaseOrderId" label="采购单Id" width="120" />
        <el-table-column label="状态" width="100">
          <template #default="scope">
            <el-tag>{{ getStatusLabel(StockInboundStatusOptions, scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="inboundDate" label="入库日期" width="170" />
        <el-table-column label="操作" fixed="right" width="160">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleView(scope.row.id!)">详情</el-button>
            <el-button
              v-if="scope.row.status === StockInboundStatus.Draft"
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

    <el-dialog
      v-model="createDialog.visible"
      title="创建采购入库单"
      width="920px"
      top="5vh"
      destroy-on-close
      @closed="resetCreateForm"
      @opened="focusFirstScanInput"
    >
      <el-alert
        type="info"
        :closable="false"
        show-icon
        title="本次仅入部分数量即可；过账后仍可对同一采购单再次建单。草稿占用可收余量，请先过账或作废多余草稿。"
        class="mb-10px"
      />

      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="采购单" prop="purchaseOrderId">
              <el-select
                v-model="createForm.purchaseOrderId"
                placeholder="请选择采购单"
                clearable
                filterable
                style="width: 100%"
                @change="handlePoChange"
              >
                <el-option
                  v-for="item in poOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="仓库" prop="warehouseId">
              <el-select v-model="createForm.warehouseId" placeholder="请选择仓库" clearable filterable style="width: 100%">
                <el-option v-for="item in warehouseOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="备注" prop="remark">
              <el-input v-model="createForm.remark" type="textarea" :rows="2" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <el-table v-loading="createDialog.loadingLines" :data="createForm.lines" border size="small" class="mb-10px">
        <el-table-column label="类型" width="70">
          <template #default="scope">
            {{ scope.row.lineType === PurchaseOrderLineType.Product ? "成品" : "物料" }}
          </template>
        </el-table-column>
        <el-table-column label="品项" min-width="140">
          <template #default="scope">
            <template v-if="scope.row.lineType === PurchaseOrderLineType.Product">
              {{ productMap[scope.row.productId!] ?? scope.row.productId }}
            </template>
            <template v-else>
              {{ materialMap[scope.row.materialId!] ?? scope.row.materialId }}
            </template>
          </template>
        </el-table-column>
        <el-table-column prop="orderedQty" label="订购" width="80" />
        <el-table-column prop="receivedQty" label="已收" width="80" />
        <el-table-column prop="pendingDraftQty" label="草稿占用" width="90" />
        <el-table-column prop="remainingQty" label="可收" width="80" />
        <el-table-column label="本次入库" width="110">
          <template #default="scope">
            <el-input-number
              v-if="!scope.row.isSerialManaged"
              v-model="scope.row.qty"
              :min="0"
              :max="scope.row.remainingQty"
              :precision="4"
              controls-position="right"
              size="small"
              style="width: 100%"
            />
            <span v-else>{{ scope.row.qty }}</span>
          </template>
        </el-table-column>
        <el-table-column label="SN" width="70">
          <template #default="scope">
            <el-tag v-if="scope.row.isSerialManaged" type="warning" size="small">序列号</el-tag>
            <span v-else class="text-muted">—</span>
          </template>
        </el-table-column>
      </el-table>

      <div v-for="(line, lineIndex) in serialCreateLines" :key="line.purchaseOrderLineId" class="sn-block">
        <div class="sn-block-title">
          {{ getLineItemLabel(line) }} — 已录 {{ line.serialNos.length }} / 可收 {{ line.remainingQty }}
        </div>
        <div class="sn-scan-row">
          <el-input
            :ref="(el) => setScanInputRef(lineIndex, el)"
            v-model="line.scanInput"
            clearable
            placeholder="扫描条形码或输入 SN，回车录入"
            @keyup.enter="addScannedSn(line)"
          >
            <template #prepend>SN</template>
          </el-input>
          <el-button type="primary" @click="addScannedSn(line)">添加</el-button>
        </div>
        <el-input
          v-model="line.serialText"
          type="textarea"
          :rows="2"
          class="mb-8px"
          placeholder="也可批量粘贴，每行一个 SN"
          @blur="syncSerialFromText(line)"
        />
        <el-table
          :data="line.serialNos.map((sn, index) => ({ index: index + 1, sn }))"
          border
          size="small"
          max-height="160"
        >
          <el-table-column prop="index" label="#" width="50" />
          <el-table-column prop="sn" label="序列号" min-width="200" />
          <el-table-column label="操作" width="70" align="center">
            <template #default="scope">
              <el-button type="danger" link size="small" @click="removeScannedSn(line, scope.$index)">删</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <template #footer>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmitCreate">创建草稿</el-button>
        <el-button @click="createDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="detailDrawer.visible" title="入库单详情" size="640px">
      <template v-if="detailData">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="单号">{{ detailData.inboundNo }}</el-descriptions-item>
          <el-descriptions-item label="状态">{{ getStatusLabel(StockInboundStatusOptions, detailData.status) }}</el-descriptions-item>
          <el-descriptions-item label="仓库">{{ warehouseMap[detailData.warehouseId] }}</el-descriptions-item>
          <el-descriptions-item label="采购单">{{ detailData.purchaseOrderId }}</el-descriptions-item>
        </el-descriptions>
        <el-table class="mt-16px" :data="detailData.lines" border size="small">
          <el-table-column prop="lineNo" label="行号" width="60" />
          <el-table-column label="类型" width="70">
            <template #default="scope">
              {{ scope.row.lineType === PurchaseOrderLineType.Product ? "成品" : "物料" }}
            </template>
          </el-table-column>
          <el-table-column label="品项" min-width="140">
            <template #default="scope">
              <template v-if="scope.row.lineType === PurchaseOrderLineType.Product">
                {{ productMap[scope.row.productId!] ?? scope.row.productId }}
              </template>
              <template v-else>
                {{ materialMap[scope.row.materialId!] ?? scope.row.materialId }}
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="qty" label="数量" width="90" />
        </el-table>

        <div v-for="line in serialDetailLines" :key="line.id" class="sn-block mt-16px">
          <div class="sn-block-title">
            {{ getDetailLineLabel(line) }} — {{ line.serialNos?.length ?? 0 }} 个 SN
          </div>
          <el-table
            :data="(line.serialNos ?? []).map((sn, index) => ({ index: index + 1, sn }))"
            border
            size="small"
            max-height="180"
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
defineOptions({ name: "SupplyChainStockInbound", inheritAttrs: false });

import WarehouseAPI from "@/api/masterdata/warehouse";
import MaterialAPI from "@/api/masterdata/material";
import ProductAPI from "@/api/product/product";
import type { ProductDto } from "@/api/product/types";
import { loadOptions } from "@/api/masterdata/common";
import {
  PurchaseOrderAPI,
  StockInboundAPI,
  StockInboundType,
  PurchaseOrderStatus,
  PurchaseOrderLineType,
  StockInboundStatus,
  StockInboundStatusOptions,
  getStatusLabel,
  type PurchaseInboundForm,
  type StockInboundDto,
  type StockInboundLineDto,
  type StockInboundSearch,
} from "@/api/supplychain/types";
import { parseSerialNos, validateSerialQty } from "@/api/supplychain/serialUtils";
import type { MaterialDto } from "@/api/masterdata/types";

const queryFormRef = ref();
const createFormRef = ref();
const loading = ref(false);
const submitLoading = ref(false);
const total = ref(0);
const pageData = ref<StockInboundDto[]>([]);

const warehouseOptions = ref<{ value: number; label: string }[]>([]);
const poOptions = ref<{ value: number; label: string }[]>([]);
const warehouseMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const materialSerialMap = ref<Record<number, boolean>>({});
const productSerialMap = ref<Record<number, boolean>>({});
const productMap = ref<Record<number, string>>({});
const scanInputRefs = ref<Array<{ focus?: () => void } | null>>([]);

const queryParams = reactive<StockInboundSearch>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
  inboundType: StockInboundType.Purchase,
});
const createDialog = reactive({ visible: false, loadingLines: false });
const detailDrawer = reactive({ visible: false });
const detailData = ref<StockInboundDto | null>(null);

type CreateLine = PurchaseInboundForm["lines"][number] & {
  lineType?: PurchaseOrderLineType;
  materialId?: number;
  productId?: number;
  orderedQty?: number;
  receivedQty?: number;
  pendingDraftQty?: number;
  remainingQty?: number;
  isSerialManaged?: boolean;
  serialText?: string;
  serialNos?: string[];
  scanInput?: string;
};

const createForm = reactive<PurchaseInboundForm & { lines: CreateLine[]; purchaseOrderId?: number; warehouseId?: number }>({
  purchaseOrderId: undefined,
  warehouseId: undefined,
  remark: "",
  lines: [],
});

const createRules = {
  purchaseOrderId: [{ required: true, message: "请选择采购单", trigger: "change" }],
  warehouseId: [{ required: true, message: "请选择仓库", trigger: "change" }],
};

const serialCreateLines = computed(() =>
  createForm.lines.filter((line) => line.isSerialManaged && (line.remainingQty ?? 0) > 0)
);

const serialDetailLines = computed(() =>
  (detailData.value?.lines ?? []).filter((line) => (line.serialNos?.length ?? 0) > 0)
);

function isSerialMaterial(materialId?: number) {
  return materialId != null && !!materialSerialMap.value[materialId];
}

function isSerialProduct(productId?: number) {
  return productId != null && !!productSerialMap.value[productId];
}

function getLineItemLabel(line: Pick<CreateLine, "lineType" | "materialId" | "productId">) {
  if (line.lineType === PurchaseOrderLineType.Product) {
    return productMap.value[line.productId!] ?? line.productId;
  }
  return materialMap.value[line.materialId!] ?? line.materialId;
}

function getDetailLineLabel(line: StockInboundLineDto) {
  if (line.lineType === PurchaseOrderLineType.Product) {
    return productMap.value[line.productId!] ?? line.productId;
  }
  return materialMap.value[line.materialId!] ?? line.materialId;
}

function setScanInputRef(index: number, el: unknown) {
  scanInputRefs.value[index] = el as { focus?: () => void } | null;
}

function focusFirstScanInput() {
  nextTick(() => {
    scanInputRefs.value[0]?.focus?.();
  });
}

async function loadPendingDraftQty(purchaseOrderId: number): Promise<Record<number, number>> {
  const pending: Record<number, number> = {};
  const page = await StockInboundAPI.getPage({
    purchaseOrderId,
    status: StockInboundStatus.Draft,
    inboundType: StockInboundType.Purchase,
    pageIndex: 1,
    pageSize: 100,
  });
  if (page.list.length === 0) {
    return pending;
  }

  const details = await Promise.all(page.list.map((doc) => StockInboundAPI.getById(doc.id!)));
  for (const detail of details) {
    for (const line of detail.lines ?? []) {
      const poLineId = line.sourcePurchaseOrderLineId;
      if (poLineId) {
        pending[poLineId] = (pending[poLineId] ?? 0) + Number(line.qty);
      }
    }
  }
  return pending;
}

async function loadReferenceOptions() {
  const [warehouses, materialPage, productPage] = await Promise.all([
    loadOptions(WarehouseAPI),
    MaterialAPI.getPage({ pageIndex: 1, pageSize: 500 }),
    ProductAPI.getPage({ pageIndex: 1, pageSize: 500 }),
  ]);
  warehouseOptions.value = warehouses;
  warehouseMap.value = Object.fromEntries(warehouses.map((i) => [i.value, i.label]));
  materialSerialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, !!m.isSerialManaged])
  );
  materialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, m.code ? `${m.code} - ${m.name}` : m.name])
  );
  productSerialMap.value = Object.fromEntries(
    productPage.list.map((p: ProductDto) => [p.id!, !!p.isSerialManaged])
  );
  productMap.value = Object.fromEntries(
    productPage.list.map((p: ProductDto) => [p.id!, p.code ? `${p.code} - ${p.name}` : p.name])
  );

  const poPage = await PurchaseOrderAPI.getPage({ pageIndex: 1, pageSize: 200 });
  poOptions.value = poPage.list
    .filter((po) => po.status === PurchaseOrderStatus.Confirmed || po.status === PurchaseOrderStatus.PartialReceived)
    .map((po) => ({ value: po.id!, label: `${po.orderNo} (${po.id})` }));
}

async function handlePoChange(purchaseOrderId?: number) {
  if (!purchaseOrderId) {
    createForm.lines = [];
    return;
  }

  createDialog.loadingLines = true;
  try {
    const [po, pendingByLine] = await Promise.all([
      PurchaseOrderAPI.getById(purchaseOrderId),
      loadPendingDraftQty(purchaseOrderId),
    ]);

    createForm.lines = (po.lines ?? [])
      .filter(
        (line) =>
          line.lineType === PurchaseOrderLineType.Material ||
          line.lineType === PurchaseOrderLineType.Product
      )
      .map((line) => {
        const orderedQty = Number(line.qty);
        const receivedQty = Number(line.receivedQty ?? 0);
        const pendingDraftQty = pendingByLine[line.id!] ?? 0;
        const remainingQty = orderedQty - receivedQty - pendingDraftQty;
        const materialId = line.materialId ?? undefined;
        const productId = line.productId ?? undefined;
        const isSerialManaged =
          (line.lineType === PurchaseOrderLineType.Material &&
            materialId != null &&
            isSerialMaterial(materialId)) ||
          (line.lineType === PurchaseOrderLineType.Product &&
            productId != null &&
            isSerialProduct(productId));

        return {
          purchaseOrderLineId: line.id!,
          lineType: line.lineType,
          materialId,
          productId,
          orderedQty,
          receivedQty,
          pendingDraftQty,
          remainingQty: remainingQty > 0 ? remainingQty : 0,
          isSerialManaged,
          qty: 0,
          serialText: "",
          serialNos: [] as string[],
          scanInput: "",
          remark: "",
        };
      })
      .filter((line) => line.remainingQty! > 0);

    if (createForm.lines.length === 0) {
      ElMessage.warning("该采购单无可收明细（可能已全部收货或草稿已占满）");
    }
  } finally {
    createDialog.loadingLines = false;
  }
}

function syncSerialFromText(line: CreateLine) {
  if (!line.isSerialManaged) return;
  const parsed = parseSerialNos(line.serialText ?? "");
  const max = Math.round(line.remainingQty ?? 0);
  line.serialNos = parsed.slice(0, max);
  line.qty = line.serialNos.length;
  if (parsed.length > max) {
    ElMessage.warning(`最多可收 ${max} 个，已截断多余 SN`);
  }
}

function addScannedSn(line: CreateLine) {
  const sn = (line.scanInput ?? "").trim();
  if (!sn) return;

  const max = Math.round(line.remainingQty ?? 0);
  if (max <= 0) {
    ElMessage.warning("该行无可收数量");
    line.scanInput = "";
    return;
  }
  if ((line.serialNos?.length ?? 0) >= max) {
    ElMessage.warning(`最多可收 ${max} 个 SN`);
    line.scanInput = "";
    return;
  }
  if (line.serialNos?.includes(sn)) {
    ElMessage.warning(`SN 重复：${sn}`);
    line.scanInput = "";
    return;
  }

  line.serialNos = [...(line.serialNos ?? []), sn];
  line.qty = line.serialNos.length;
  line.scanInput = "";
  line.serialText = line.serialNos.join("\n");

  if (line.serialNos.length >= max) {
    ElMessage.success("该行 SN 已录满");
  }
}

function removeScannedSn(line: CreateLine, index: number) {
  line.serialNos?.splice(index, 1);
  line.qty = line.serialNos?.length ?? 0;
  line.serialText = (line.serialNos ?? []).join("\n");
}

function handleQuery() {
  loading.value = true;
  StockInboundAPI.getPage(queryParams)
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
  queryParams.inboundType = StockInboundType.Purchase;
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
  scanInputRefs.value = [];
}

function validateBeforeSubmit(lines: CreateLine[]) {
  for (const line of lines) {
    if (line.qty > (line.remainingQty ?? 0)) {
      ElMessage.warning(`${getLineItemLabel(line)}：本次入库不能超过可收数量 ${line.remainingQty}`);
      return false;
    }
    if (line.isSerialManaged) {
      syncSerialFromText(line);
      const err = validateSerialQty(line.qty, line.serialNos ?? []);
      if (err) {
        ElMessage.warning(`${getLineItemLabel(line)}：${err}`);
        return false;
      }
    }
  }
  return true;
}

function handleSubmitCreate() {
  createFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const lines = createForm.lines.filter((line) => line.qty > 0);
    if (lines.length === 0) {
      ElMessage.warning("请填写本次入库数量或录入 SN");
      return;
    }
    if (!validateBeforeSubmit(lines)) return;

    submitLoading.value = true;
    StockInboundAPI.createPurchase({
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
        ElMessage.success("入库单已创建（草稿），过账后更新库存与采购已收数量");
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
  detailData.value = await StockInboundAPI.getById(id);
  detailDrawer.visible = true;
}

function handlePost(id: number) {
  ElMessageBox.confirm("过账后将更新库存与采购收货数量，是否继续?", "入库过账", { type: "warning" }).then(() => {
    StockInboundAPI.post(id).then(() => {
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
.mb-8px {
  margin-bottom: 8px;
}
.mt-16px {
  margin-top: 16px;
}
.text-muted {
  color: var(--el-text-color-secondary);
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
.sn-scan-row {
  display: flex;
  gap: 8px;
  margin-bottom: 8px;
}
.sn-scan-row .el-input {
  flex: 1;
}
</style>
