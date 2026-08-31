<template>
  <div class="app-container">
    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="关键字" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="编码/名称" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
          <el-button icon="refresh" @click="handleResetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <div class="mb-10px">
        <el-button type="success" icon="plus" @click="handleOpenEditor()">新增</el-button>
        <el-button type="danger" :disabled="selectIds.length === 0" icon="delete" @click="handleDelete()">
          删除
        </el-button>
      </div>

      <el-table v-loading="loading" :data="pageData" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" align="center" />
        <el-table-column prop="code" label="编码" width="130" />
        <el-table-column prop="name" :label="isManufacturingBom ? '名称' : '套装名称'" min-width="160" />
        <el-table-column prop="version" label="版本" width="90" />
        <el-table-column :label="isManufacturingBom ? '生产成品' : '主品（可选）'" min-width="160">
          <template #default="scope">
            {{
              formatProductLabel(scope.row.outputProductCode, scope.row.outputProductName, scope.row.outputProductId)
            }}
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="90">
          <template #default="scope">
            <el-tag v-if="scope.row.status" type="success">启用</el-tag>
            <el-tag v-else type="info">禁用</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="160">
          <template #default="scope">
            <el-button type="primary" link size="small" icon="edit" @click="handleOpenEditor(scope.row.id)">
              编辑
            </el-button>
            <el-button type="danger" link size="small" icon="delete" @click="handleDelete(scope.row.id)">
              删除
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

    <!-- 一页式编辑：头信息 + 组成明细 -->
    <el-drawer
      v-model="editor.visible"
      :title="editor.title"
      size="820px"
      destroy-on-close
      @closed="handleCloseEditor"
    >
      <el-alert :title="editorHint" type="info" :closable="false" show-icon class="mb-10px" />

      <el-form ref="formRef" :model="formData" :rules="rules" label-width="100px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="编码" prop="code">
              <el-input v-model="formData.code" placeholder="如 BOM-SZ-001" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item :label="isManufacturingBom ? '名称' : '套装名称'" prop="name">
              <el-input
                v-model="formData.name"
                :placeholder="isManufacturingBom ? '如 四诊仪生产配方' : '如 四诊仪+打印机+摄像头'"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="版本" prop="version">
              <el-input v-model="formData.version" placeholder="V1.0" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item
              :label="isManufacturingBom ? '生产成品' : '主品（可选）'"
              :prop="isManufacturingBom ? 'outputProductId' : undefined"
            >
              <el-select
                v-model="formData.outputProductId"
                filterable
                clearable
                :placeholder="isManufacturingBom ? '选择要生产的成品，如四诊仪' : '可不选，套装以下方明细为准'"
                style="width: 100%"
              >
                <el-option v-for="item in productOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="备注">
              <el-input v-model="formData.remark" type="textarea" :rows="2" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="状态">
              <el-radio-group v-model="formData.status">
                <el-radio :value="true">启用</el-radio>
                <el-radio :value="false">禁用</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <el-divider content-position="left">
        {{ isManufacturingBom ? "用料清单（物料 → 组装生产）" : "套装组成（仅成品，组合销售）" }}
      </el-divider>

      <el-table v-loading="lineLoading" :data="lineData" border size="small" class="mb-10px">
        <el-table-column type="index" label="#" width="50" />
        <el-table-column label="子件" min-width="180">
          <template #default="scope">
            {{ formatLineItemLabel(scope.row) }}
          </template>
        </el-table-column>
        <el-table-column prop="qty" label="数量" width="80" />
        <el-table-column label="单位" width="100">
          <template #default="scope">
            {{ scope.row.uomSymbol || scope.row.uomName || unitMap[scope.row.uomId] || scope.row.uomId }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120" fixed="right">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleEditLine(scope.$index)">改</el-button>
            <el-button type="danger" link size="small" @click="handleRemoveLine(scope.$index)">删</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-card shadow="never" class="line-add-card">
        <template #header>
          <span>{{ editingLineIndex >= 0 ? "修改子件" : isManufacturingBom ? "添加物料" : "添加成品" }}</span>
        </template>
        <el-form ref="lineFormRef" :model="lineForm" :rules="lineRules" label-width="80px">
          <el-row :gutter="12">
            <el-col :span="12">
              <el-form-item v-if="isManufacturingBom" label="物料" prop="materialId">
                <el-select v-model="lineForm.materialId" filterable clearable placeholder="主板、传感器、线束、电池…" style="width: 100%">
                  <el-option v-for="item in materialOptions" :key="item.value" :value="item.value" :label="item.label" />
                </el-select>
              </el-form-item>
              <el-form-item v-else label="成品" prop="productId">
                <el-select v-model="lineForm.productId" filterable clearable placeholder="四诊仪、打印机、摄像头…" style="width: 100%">
                  <el-option v-for="item in productOptions" :key="item.value" :value="item.value" :label="item.label" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="数量" prop="qty">
                <el-input-number
                  v-model="lineForm.qty"
                  :min="0"
                  :precision="4"
                  controls-position="right"
                  style="width: 100%"
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="单位" prop="uomId">
                <el-select v-model="lineForm.uomId" placeholder="请选择单位" clearable filterable style="width: 100%">
                  <el-option v-for="item in unitOptions" :key="item.value" :value="item.value" :label="item.label" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <div class="line-add-actions">
            <el-button type="primary" @click="handleConfirmLine">
              {{ editingLineIndex >= 0 ? "更新到列表" : "加入列表" }}
            </el-button>
            <el-button v-if="editingLineIndex >= 0" @click="resetLineForm">取消修改</el-button>
          </div>
        </el-form>
      </el-card>

      <template #footer>
        <el-button type="primary" :loading="saving" @click="handleSaveAll">保 存</el-button>
        <el-button @click="editor.visible = false">取 消</el-button>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
import BomAPI from "@/api/product/bom";
import BomLineAPI from "@/api/product/bomLine";
import ProductAPI from "@/api/product/product";
import MaterialAPI from "@/api/masterdata/material";
import UnitAPI from "@/api/masterdata/unit";
import { loadOptions as loadMasterOptions } from "@/api/masterdata/common";
import { loadOptions as loadProductOptions } from "@/api/product/common";
import {
  BomLineType,
  BomType,
  type BomDto,
  type BomLineDto,
  type PageQuery,
} from "@/api/product/types";

function formatProductLabel(code?: string, name?: string, id?: number | null) {
  if (code && name) return `${code} - ${name}`;
  if (code) return code;
  if (name) return name;
  if (id) return String(id);
  return "-";
}

function formatLineItemLabel(row: BomLineDto) {
  if (row.lineType === BomLineType.Material || row.materialId) {
    if (row.materialCode || row.materialName) {
      return formatProductLabel(row.materialCode, row.materialName, row.materialId ?? undefined);
    }
    if (row.materialId && materialMap.value[row.materialId]) {
      return materialMap.value[row.materialId];
    }
    return row.materialId ? String(row.materialId) : "-";
  }
  if (row.productCode || row.productName) {
    return formatProductLabel(row.productCode, row.productName, row.productId ?? undefined);
  }
  if (row.productId && productMap.value[row.productId]) {
    return productMap.value[row.productId];
  }
  return row.productId ? String(row.productId) : "-";
}

function enrichLineDisplayFields(line: BomLineDto): BomLineDto {
  const enriched = { ...line };
  if (enriched.materialId) {
    const label = materialMap.value[enriched.materialId];
    if (label && !enriched.materialCode && !enriched.materialName) {
      const sep = label.indexOf(" - ");
      if (sep > 0) {
        enriched.materialCode = label.slice(0, sep);
        enriched.materialName = label.slice(sep + 3);
      } else {
        enriched.materialName = label;
      }
    }
  }
  if (enriched.productId) {
    const label = productMap.value[enriched.productId];
    if (label && !enriched.productCode && !enriched.productName) {
      const sep = label.indexOf(" - ");
      if (sep > 0) {
        enriched.productCode = label.slice(0, sep);
        enriched.productName = label.slice(sep + 3);
      } else {
        enriched.productName = label;
      }
    }
  }
  if (enriched.uomId) {
    const unitLabel = unitMap.value[enriched.uomId];
    if (unitLabel && !enriched.uomName && !enriched.uomSymbol) {
      enriched.uomName = unitLabel;
    }
  }
  return enriched;
}

const props = defineProps<{
  bomType: BomType;
  bomLabel: string;
}>();

defineOptions({ inheritAttrs: false });

const isManufacturingBom = computed(() => props.bomType === BomType.Manufacturing);

const editorHint = computed(() =>
  isManufacturingBom.value
    ? "生产：四诊仪等成品只能由物料组装生产。选「生产成品」，下方添加主板、传感器、线束、电池等物料清单。"
    : "销售：把多个成品组合卖出去（不生产、不领料）。如 四诊仪+打印机+摄像头，下方每行选一个成品及数量。"
);

const queryFormRef = ref();
const formRef = ref();
const lineFormRef = ref();
const loading = ref(false);
const lineLoading = ref(false);
const saving = ref(false);
const selectIds = ref<number[]>([]);
const total = ref(0);
const pageData = ref<BomDto[]>([]);
const lineData = ref<BomLineDto[]>([]);
const deletedLineIds = ref<number[]>([]);
const editingLineIndex = ref(-1);

const productOptions = ref<{ value: number; label: string }[]>([]);
const materialOptions = ref<{ value: number; label: string }[]>([]);
const unitOptions = ref<{ value: number; label: string }[]>([]);
const productMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const unitMap = ref<Record<number, string>>({});

const queryParams = reactive<PageQuery>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
});

const editor = reactive({ title: "", visible: false });

const defaultForm = (): BomDto => ({
  code: "",
  name: "",
  version: "V1.0",
  bomType: props.bomType,
  outputProductId: null,
  isDefault: false,
  effectiveFrom: null,
  effectiveTo: null,
  status: true,
  remark: "",
});

const formData = reactive<BomDto>(defaultForm());

const defaultLineForm = (): BomLineDto => ({
  bomId: 0,
  lineType: BomLineType.Material,
  materialId: null,
  productId: null,
  qty: 1,
  uomId: undefined as unknown as number,
  lossRate: 0,
  isOptional: false,
  sortNo: 1,
});

const lineForm = reactive<BomLineDto>(defaultLineForm());

const rules = computed(() => ({
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
  ...(isManufacturingBom.value
    ? {
        outputProductId: [{ required: true, message: "请选择生产成品", trigger: "change" }],
      }
    : {}),
}));

const lineRules = computed(() => {
  const base = {
    qty: [{ required: true, message: "请输入数量", trigger: "blur" }],
    uomId: [{ required: true, message: "请选择单位", trigger: "change" }],
  };
  if (isManufacturingBom.value) {
    return { ...base, materialId: [{ required: true, message: "请选择物料", trigger: "change" }] };
  }
  return { ...base, productId: [{ required: true, message: "请选择成品", trigger: "change" }] };
});

async function loadReferenceOptions() {
  const [products, materials, units] = await Promise.all([
    loadProductOptions(ProductAPI),
    loadMasterOptions(MaterialAPI),
    loadMasterOptions(UnitAPI),
  ]);
  productOptions.value = products;
  materialOptions.value = materials;
  unitOptions.value = units;
  productMap.value = Object.fromEntries(products.map((item) => [item.value, item.label]));
  materialMap.value = Object.fromEntries(materials.map((item) => [item.value, item.label]));
  unitMap.value = Object.fromEntries(units.map((item) => [item.value, item.label]));
}

function handleQuery() {
  loading.value = true;
  BomAPI.getPageByType(props.bomType, queryParams)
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

function handleSelectionChange(selection: BomDto[]) {
  selectIds.value = selection.map((item) => item.id!);
}

async function loadLines(bomId: number) {
  lineLoading.value = true;
  try {
    const data = await BomLineAPI.getPage({ pageIndex: 1, pageSize: 500, keywords: String(bomId) });
    lineData.value = data.list
      .filter((line) => line.bomId === bomId)
      .sort((a, b) => (a.sortNo ?? 0) - (b.sortNo ?? 0))
      .map((line) => enrichLineDisplayFields(line));
  } finally {
    lineLoading.value = false;
  }
}

async function handleOpenEditor(id?: number) {
  await loadReferenceOptions();
  editor.visible = true;
  deletedLineIds.value = [];
  editingLineIndex.value = -1;
  resetLineForm();

  if (id) {
    editor.title = `编辑${props.bomLabel}`;
    const data = await BomAPI.getFormData(id);
    Object.assign(formData, { ...data, bomType: props.bomType });
    await loadLines(id);
  } else {
    editor.title = `新增${props.bomLabel}`;
    Object.assign(formData, defaultForm());
    lineData.value = [];
  }
}

function normalizeLine(line: BomLineDto, sortNo: number): BomLineDto {
  const normalized: BomLineDto = {
    ...line,
    sortNo,
    lossRate: line.lossRate ?? 0,
    isOptional: line.isOptional ?? false,
  };
  if (isManufacturingBom.value) {
    normalized.lineType = BomLineType.Material;
    normalized.productId = null;
  } else {
    normalized.lineType = BomLineType.Product;
    normalized.materialId = null;
  }
  return normalized;
}

function handleConfirmLine() {
  lineFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const row = enrichLineDisplayFields(
      normalizeLine({ ...lineForm }, editingLineIndex.value >= 0 ? lineForm.sortNo! : lineData.value.length + 1)
    );
    if (editingLineIndex.value >= 0) {
      lineData.value[editingLineIndex.value] = row;
      editingLineIndex.value = -1;
    } else {
      lineData.value.push(row);
    }
    resetLineForm();
  });
}

function handleEditLine(index: number) {
  editingLineIndex.value = index;
  Object.assign(lineForm, { ...lineData.value[index] });
}

function handleRemoveLine(index: number) {
  const row = lineData.value[index];
  if (row.id) {
    deletedLineIds.value.push(row.id);
  }
  lineData.value.splice(index, 1);
  if (editingLineIndex.value === index) {
    resetLineForm();
  } else if (editingLineIndex.value > index) {
    editingLineIndex.value -= 1;
  }
}

function resetLineForm() {
  editingLineIndex.value = -1;
  lineFormRef.value?.resetFields();
  Object.assign(lineForm, defaultLineForm(), {
    lineType: isManufacturingBom.value ? BomLineType.Material : BomLineType.Product,
    sortNo: lineData.value.length + 1,
  });
  lineForm.id = undefined;
}

async function handleSaveAll() {
  const headerValid = await formRef.value?.validate().catch(() => false);
  if (!headerValid) return;

  if (lineData.value.length === 0) {
    ElMessage.warning(isManufacturingBom.value ? "请至少添加一条物料" : "请至少添加一个成品");
    return;
  }

  saving.value = true;
  formData.bomType = props.bomType;

  try {
    if (!formData.id) {
      const created = (await BomAPI.addByType(props.bomType, formData)) as { id?: number };
      formData.id = created?.id;
      if (!formData.id) {
        throw new Error("创建 BOM 失败");
      }
    } else {
      await BomAPI.update(formData.id, formData);
    }

    const bomId = formData.id!;

    if (deletedLineIds.value.length > 0) {
      await BomLineAPI.deleteByIds(deletedLineIds.value);
    }

    for (let i = 0; i < lineData.value.length; i++) {
      const line = normalizeLine({ ...lineData.value[i], bomId }, i + 1);
      if (line.id) {
        await BomLineAPI.update(line.id, line);
      } else {
        const created = (await BomLineAPI.add(line)) as { id?: number };
        line.id = created?.id;
      }
      lineData.value[i] = line;
    }

    deletedLineIds.value = [];
    ElMessage.success("保存成功");
    editor.visible = false;
    handleQuery();
  } finally {
    saving.value = false;
  }
}

function handleDelete(id?: number) {
  const ids = id ? [id] : selectIds.value;
  if (ids.length === 0) {
    ElMessage.warning("请勾选删除项");
    return;
  }
  ElMessageBox.confirm("确认删除已选中的 BOM?", "警告", { type: "warning" }).then(() => {
    loading.value = true;
    BomAPI.deleteByIds(ids)
      .then(() => {
        ElMessage.success("删除成功");
        handleQuery();
      })
      .finally(() => {
        loading.value = false;
      });
  });
}

function handleCloseEditor() {
  formRef.value?.resetFields();
  Object.assign(formData, defaultForm());
  formData.id = undefined;
  lineData.value = [];
  deletedLineIds.value = [];
  resetLineForm();
}

onMounted(handleQuery);
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}

.line-add-card {
  margin-bottom: 16px;
}

.line-add-actions {
  display: flex;
  gap: 8px;
  justify-content: flex-end;
}
</style>
