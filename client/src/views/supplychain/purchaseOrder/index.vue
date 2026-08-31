<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="采购单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option v-for="item in PurchaseOrderStatusOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="供应商" prop="supplierId">
          <el-select v-model="queryParams.supplierId" placeholder="全部" clearable filterable style="width: 180px">
            <el-option v-for="item in supplierOptions" :key="item.value" :value="item.value" :label="item.label" />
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
        <el-button type="success" icon="plus" @click="handleOpenCreate('material')">新建物料采购单</el-button>
        <el-button type="primary" icon="plus" @click="handleOpenCreate('product')">新建成品采购单</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="orderNo" label="采购单号" width="160" />
        <el-table-column label="类型" width="100">
          <template #default="scope">
            {{ getCategoryLabel(scope.row.purchaseCategory) }}
          </template>
        </el-table-column>
        <el-table-column label="供应商" min-width="140">
          <template #default="scope">{{ supplierMap[scope.row.supplierId] ?? scope.row.supplierId }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="scope">
            <el-tag>{{ getStatusLabel(PurchaseOrderStatusOptions, scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="orderDate" label="订单日期" width="170" />
        <el-table-column prop="totalAmount" label="总金额" width="110" />
        <el-table-column label="操作" fixed="right" width="220">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleView(scope.row.id!)">详情</el-button>
            <el-button
              v-if="scope.row.status === PurchaseOrderStatus.Draft"
              type="warning"
              link
              size="small"
              @click="handleView(scope.row.id!, true)"
            >
              维护
            </el-button>
            <el-button
              v-if="scope.row.status === PurchaseOrderStatus.Draft"
              type="success"
              link
              size="small"
              @click="handleConfirm(scope.row.id!)"
            >
              确认
            </el-button>
            <el-button
              v-if="canCancelOrder(scope.row)"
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

    <!-- 新建 -->
    <el-dialog
      v-model="createDialog.visible"
      :title="createMode === 'material' ? '新建物料采购单' : '新建成品采购单'"
      width="900px"
      @closed="resetCreateForm"
    >
      <el-alert
        :title="createMode === 'material' ? '采购主板、传感器等物料，入库增加物料库存' : '采购摄像头、充电器等外购成品，入库增加成品库存'"
        type="info"
        :closable="false"
        show-icon
        class="mb-10px"
      />
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="供应商" prop="supplierId">
              <el-select v-model="createForm.supplierId" placeholder="请选择供应商" clearable filterable style="width: 100%">
                <el-option v-for="item in supplierOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="预计到货" prop="expectedDate">
              <el-date-picker v-model="createForm.expectedDate" type="date" value-format="YYYY-MM-DDTHH:mm:ss" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="备注" prop="remark">
              <el-input v-model="createForm.remark" type="textarea" :rows="2" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <div class="mb-10px">
        <el-button type="primary" icon="plus" size="small" @click="addCreateLine">添加明细</el-button>
      </div>
      <el-table :data="createForm.lines" border size="small">
        <el-table-column v-if="createMode === 'material'" label="物料" min-width="180">
          <template #default="scope">
            <el-select v-model="scope.row.materialId" placeholder="请选择物料" clearable filterable style="width: 100%">
              <el-option v-for="item in materialOptions" :key="item.value" :value="item.value" :label="item.label" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column v-else label="成品" min-width="180">
          <template #default="scope">
            <el-select v-model="scope.row.productId" placeholder="请选择成品" clearable filterable style="width: 100%">
              <el-option v-for="item in purchasableProductOptions" :key="item.value" :value="item.value" :label="item.label" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="数量" width="120">
          <template #default="scope">
            <el-input-number v-model="scope.row.qty" :min="0.0001" :precision="4" controls-position="right" style="width: 100%" />
          </template>
        </el-table-column>
        <el-table-column label="单位" width="140">
          <template #default="scope">
            <el-select v-model="scope.row.uomId" placeholder="请选择单位" clearable filterable style="width: 100%">
              <el-option v-for="item in unitOptions" :key="item.value" :value="item.value" :label="item.label" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="单价" width="120">
          <template #default="scope">
            <el-input-number v-model="scope.row.unitPrice" :min="0" :precision="4" controls-position="right" style="width: 100%" />
          </template>
        </el-table-column>
        <el-table-column label="操作" width="80">
          <template #default="scope">
            <el-button type="danger" link @click="createForm.lines.splice(scope.$index, 1)">删</el-button>
          </template>
        </el-table-column>
      </el-table>

      <template #footer>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmitCreate">保存草稿</el-button>
        <el-button @click="createDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- 详情 / 草稿维护 -->
    <el-drawer v-model="detailDrawer.visible" :title="detailDrawer.editable ? '维护采购单（草稿）' : '采购单详情'" size="720px">
      <template v-if="detailData">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="单号">{{ detailData.orderNo }}</el-descriptions-item>
          <el-descriptions-item label="类型">{{ getCategoryLabel(detailData.purchaseCategory) }}</el-descriptions-item>
          <el-descriptions-item label="状态">{{ getStatusLabel(PurchaseOrderStatusOptions, detailData.status) }}</el-descriptions-item>
          <el-descriptions-item label="供应商">{{ supplierMap[detailData.supplierId] }}</el-descriptions-item>
          <el-descriptions-item label="总金额">{{ detailData.totalAmount ?? "-" }}</el-descriptions-item>
          <el-descriptions-item label="备注" :span="2">{{ detailData.remark || "-" }}</el-descriptions-item>
        </el-descriptions>

        <div v-if="detailDrawer.editable" class="mt-16px flex-gap">
          <el-button type="primary" icon="plus" size="small" @click="openAddLineDialog">追加明细</el-button>
          <el-button type="success" size="small" @click="handleConfirm(detailData.id!)">确认采购单</el-button>
          <el-button type="danger" size="small" @click="handleCancel(detailData.id!)">作废</el-button>
        </div>

        <el-table class="mt-16px" :data="detailData.lines" border size="small">
          <el-table-column prop="lineNo" label="行号" width="60" />
          <el-table-column label="类型" width="80">
            <template #default="scope">{{ scope.row.lineType === 1 ? "物料" : "成品" }}</template>
          </el-table-column>
          <el-table-column label="物料/成品" min-width="140">
            <template #default="scope">
              {{ scope.row.lineType === 1 ? materialMap[scope.row.materialId!] : productMap[scope.row.productId!] }}
            </template>
          </el-table-column>
          <el-table-column prop="qty" label="订购" width="90" />
          <el-table-column prop="receivedQty" label="已收" width="90" />
          <el-table-column label="单位" width="100">
            <template #default="scope">{{ unitMap[scope.row.uomId] }}</template>
          </el-table-column>
          <el-table-column v-if="detailDrawer.editable" label="操作" width="80" fixed="right">
            <template #default="scope">
              <el-button
                v-if="canRemoveLine(scope.row)"
                type="danger"
                link
                size="small"
                @click="handleRemoveLine(scope.row.id!)"
              >
                删除
              </el-button>
            </template>
          </el-table-column>
        </el-table>

        <div v-if="detailData.status === PurchaseOrderStatus.Confirmed && canCancelOrder(detailData)" class="mt-16px">
          <el-button type="danger" size="small" @click="handleCancel(detailData.id!)">作废采购单</el-button>
        </div>
      </template>
    </el-drawer>

    <!-- 追加明细 -->
    <el-dialog v-model="addLineDialog.visible" title="追加采购明细" width="520px">
      <el-form ref="addLineFormRef" :model="addLineForm" :rules="addLineRules" label-width="80px">
        <el-form-item v-if="detailData?.purchaseCategory === PurchaseCategory.Material" label="物料" prop="materialId">
          <el-select v-model="addLineForm.materialId" placeholder="请选择物料" filterable style="width: 100%">
            <el-option v-for="item in materialOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item v-else label="成品" prop="productId">
          <el-select v-model="addLineForm.productId" placeholder="请选择成品" filterable style="width: 100%">
            <el-option v-for="item in purchasableProductOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="数量" prop="qty">
          <el-input-number v-model="addLineForm.qty" :min="0.0001" :precision="4" controls-position="right" style="width: 100%" />
        </el-form-item>
        <el-form-item label="单位" prop="uomId">
          <el-select v-model="addLineForm.uomId" placeholder="请选择单位" filterable style="width: 100%">
            <el-option v-for="item in unitOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="单价">
          <el-input-number v-model="addLineForm.unitPrice" :min="0" :precision="4" controls-position="right" style="width: 100%" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="addLineForm.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="addLineDialog.loading" @click="submitAddLine">保存</el-button>
        <el-button @click="addLineDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "SupplyChainPurchaseOrder", inheritAttrs: false });

import SupplierAPI from "@/api/masterdata/supplier";
import MaterialAPI from "@/api/masterdata/material";
import UnitAPI from "@/api/masterdata/unit";
import ProductAPI from "@/api/product/product";
import { loadOptions } from "@/api/masterdata/common";
import {
  PurchaseOrderAPI,
  PurchaseCategory,
  PurchaseCategoryOptions,
  PurchaseOrderStatus,
  PurchaseOrderStatusOptions,
  PurchaseOrderLineType,
  getStatusLabel,
  newIdempotencyKey,
  type MaterialPurchaseOrderForm,
  type ProductPurchaseOrderForm,
  type PurchaseOrderDto,
  type PurchaseOrderLineDto,
  type PurchaseOrderLineForm,
  type PurchaseOrderSearch,
} from "@/api/supplychain/types";

type CreateMode = "material" | "product";

const queryFormRef = ref();
const createFormRef = ref();
const addLineFormRef = ref();
const loading = ref(false);
const submitLoading = ref(false);
const total = ref(0);
const pageData = ref<PurchaseOrderDto[]>([]);
const createMode = ref<CreateMode>("material");

const supplierOptions = ref<{ value: number; label: string }[]>([]);
const materialOptions = ref<{ value: number; label: string }[]>([]);
const purchasableProductOptions = ref<{ value: number; label: string }[]>([]);
const unitOptions = ref<{ value: number; label: string }[]>([]);
const supplierMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const unitMap = ref<Record<number, string>>({});
const productMap = ref<Record<number, string>>({});

const queryParams = reactive<PurchaseOrderSearch>({ pageIndex: 1, pageSize: 10, keywords: "" });
const createDialog = reactive({ visible: false });
const detailDrawer = reactive({ visible: false, editable: false });
const addLineDialog = reactive({ visible: false, loading: false });
const detailData = ref<PurchaseOrderDto | null>(null);

const addLineForm = reactive({
  materialId: undefined as number | undefined,
  productId: undefined as number | undefined,
  qty: 1,
  uomId: undefined as number | undefined,
  unitPrice: undefined as number | undefined,
  remark: "",
});

const addLineRules = {
  qty: [{ required: true, message: "请输入数量", trigger: "blur" }],
  uomId: [{ required: true, message: "请选择单位", trigger: "change" }],
};

const defaultMaterialLine = () => ({
  idempotencyKey: newIdempotencyKey(),
  materialId: undefined as number | undefined,
  qty: 1,
  uomId: undefined as number | undefined,
  unitPrice: undefined as number | undefined,
  remark: "",
});

const defaultProductLine = () => ({
  idempotencyKey: newIdempotencyKey(),
  productId: undefined as number | undefined,
  qty: 1,
  uomId: undefined as number | undefined,
  unitPrice: undefined as number | undefined,
  remark: "",
});

const createForm = reactive<{
  idempotencyKey: string;
  supplierId: number | undefined;
  expectedDate: string | null;
  remark: string;
  lines: Record<string, unknown>[];
}>({
  idempotencyKey: newIdempotencyKey(),
  supplierId: undefined,
  expectedDate: null,
  remark: "",
  lines: [defaultMaterialLine()],
});

const createRules = {
  supplierId: [{ required: true, message: "请选择供应商", trigger: "change" }],
};

function getCategoryLabel(category?: number) {
  return PurchaseCategoryOptions.find((x) => x.value === category)?.label ?? "-";
}

function canCancelOrder(order: PurchaseOrderDto) {
  if (order.status === PurchaseOrderStatus.Draft) return true;
  if (order.status !== PurchaseOrderStatus.Confirmed) return false;
  return !(order.lines ?? []).some((line) => (line.receivedQty ?? 0) > 0);
}

function canRemoveLine(line: PurchaseOrderLineDto) {
  return (line.receivedQty ?? 0) === 0;
}

async function reloadDetail(id: number) {
  detailData.value = await PurchaseOrderAPI.getById(id);
  detailDrawer.editable = detailData.value?.status === PurchaseOrderStatus.Draft;
}

async function loadReferenceOptions() {
  const [suppliers, materials, units, productPage] = await Promise.all([
    loadOptions(SupplierAPI),
    loadOptions(MaterialAPI),
    loadOptions(UnitAPI),
    ProductAPI.getPage({ pageIndex: 1, pageSize: 500 }),
  ]);
  supplierOptions.value = suppliers;
  materialOptions.value = materials;
  unitOptions.value = units;
  supplierMap.value = Object.fromEntries(suppliers.map((i) => [i.value, i.label]));
  materialMap.value = Object.fromEntries(materials.map((i) => [i.value, i.label]));
  unitMap.value = Object.fromEntries(units.map((i) => [i.value, i.label]));

  const allProducts = productPage.list.map((item) => ({
    value: item.id!,
    label: `${item.code} - ${item.name}`,
  }));
  productMap.value = Object.fromEntries(allProducts.map((i) => [i.value, i.label]));
  purchasableProductOptions.value = productPage.list
    .filter((item) => item.isPurchasable && item.status)
    .map((item) => ({ value: item.id!, label: `${item.code} - ${item.name}` }));
}

function handleQuery() {
  loading.value = true;
  PurchaseOrderAPI.getPage(queryParams)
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

async function handleOpenCreate(mode: CreateMode) {
  createMode.value = mode;
  await loadReferenceOptions();
  resetCreateForm();
  createDialog.visible = true;
}

function addCreateLine() {
  createForm.lines.push(createMode.value === "material" ? defaultMaterialLine() : defaultProductLine());
}

function resetCreateForm() {
  createForm.idempotencyKey = newIdempotencyKey();
  createForm.supplierId = undefined;
  createForm.expectedDate = null;
  createForm.remark = "";
  createForm.lines = [createMode.value === "material" ? defaultMaterialLine() : defaultProductLine()];
}

function validateLines() {
  if (createForm.lines.length === 0) {
    ElMessage.warning("请添加采购明细");
    return false;
  }
  for (const line of createForm.lines) {
    if (createMode.value === "material") {
      if (!line.materialId || !line.uomId || !line.qty) {
        ElMessage.warning("请完整填写物料、数量、单位");
        return false;
      }
    } else if (!line.productId || !line.uomId || !line.qty) {
      ElMessage.warning("请完整填写成品、数量、单位");
      return false;
    }
  }
  return true;
}

function handleSubmitCreate() {
  createFormRef.value.validate((valid: boolean) => {
    if (!valid || !validateLines()) return;

    submitLoading.value = true;
    const request =
      createMode.value === "material"
        ? PurchaseOrderAPI.createMaterial(createForm as unknown as MaterialPurchaseOrderForm)
        : PurchaseOrderAPI.createProduct(createForm as unknown as ProductPurchaseOrderForm);

    request
      .then(() => {
        ElMessage.success("采购单已创建（草稿）");
        createDialog.visible = false;
        handleQuery();
      })
      .finally(() => {
        submitLoading.value = false;
      });
  });
}

async function handleView(id: number, editable = false) {
  await loadReferenceOptions();
  detailData.value = await PurchaseOrderAPI.getById(id);
  detailDrawer.editable = editable && detailData.value?.status === PurchaseOrderStatus.Draft;
  detailDrawer.visible = true;
}

function openAddLineDialog() {
  if (!detailData.value) return;
  addLineForm.materialId = undefined;
  addLineForm.productId = undefined;
  addLineForm.qty = 1;
  addLineForm.uomId = undefined;
  addLineForm.unitPrice = undefined;
  addLineForm.remark = "";
  addLineDialog.visible = true;
}

function submitAddLine() {
  if (!detailData.value?.id) return;
  addLineFormRef.value.validate((valid: boolean) => {
    if (!valid) return;

    const isMaterial = detailData.value!.purchaseCategory === PurchaseCategory.Material;
    if (isMaterial && !addLineForm.materialId) {
      ElMessage.warning("请选择物料");
      return;
    }
    if (!isMaterial && !addLineForm.productId) {
      ElMessage.warning("请选择成品");
      return;
    }

    const payload: PurchaseOrderLineForm = {
      lineType: isMaterial ? PurchaseOrderLineType.Material : PurchaseOrderLineType.Product,
      idempotencyKey: newIdempotencyKey(),
      qty: addLineForm.qty,
      uomId: addLineForm.uomId!,
      unitPrice: addLineForm.unitPrice,
      remark: addLineForm.remark,
      ...(isMaterial ? { materialId: addLineForm.materialId! } : { productId: addLineForm.productId! }),
    };

    addLineDialog.loading = true;
    PurchaseOrderAPI.addLine(detailData.value!.id!, payload)
      .then(async () => {
        ElMessage.success("明细已追加");
        addLineDialog.visible = false;
        await reloadDetail(detailData.value!.id!);
        handleQuery();
      })
      .finally(() => {
        addLineDialog.loading = false;
      });
  });
}

async function handleRemoveLine(lineId: number) {
  if (!detailData.value?.id) return;
  await ElMessageBox.confirm("确定删除该明细行?", "删除明细", { type: "warning" });
  await PurchaseOrderAPI.removeLine(detailData.value.id, lineId);
  ElMessage.success("明细已删除");
  await reloadDetail(detailData.value.id);
  handleQuery();
}

function handleConfirm(id: number) {
  ElMessageBox.confirm("确认后将不可修改明细，是否继续?", "确认采购单", { type: "warning" }).then(async () => {
    await PurchaseOrderAPI.confirm(id);
    ElMessage.success("已确认");
    if (detailDrawer.visible && detailData.value?.id === id) {
      await reloadDetail(id);
      detailDrawer.editable = false;
    }
    handleQuery();
  });
}

function handleCancel(id: number) {
  ElMessageBox.confirm("作废后不可恢复，是否继续?", "作废采购单", { type: "warning" }).then(async () => {
    await PurchaseOrderAPI.cancel(id);
    ElMessage.success("已作废");
    if (detailDrawer.visible && detailData.value?.id === id) {
      await reloadDetail(id);
      detailDrawer.editable = false;
    }
    handleQuery();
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
.flex-gap {
  display: flex;
  gap: 8px;
  align-items: center;
  flex-wrap: wrap;
}
</style>
