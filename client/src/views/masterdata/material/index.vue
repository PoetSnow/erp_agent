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
        <el-button type="success" icon="plus" @click="handleOpenDialog()">新增</el-button>
        <el-button type="danger" :disabled="selectIds.length === 0" icon="delete" @click="handleDelete()">
          删除
        </el-button>
      </div>

      <el-table v-loading="loading" :data="pageData" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" align="center" />
        <el-table-column prop="code" label="编码" width="130" />
        <el-table-column prop="name" label="名称" min-width="140" />
        <el-table-column prop="shortName" label="简称" width="100" />
        <el-table-column label="物料类型" width="100">
          <template #default="scope">
            {{ getMaterialTypeLabel(scope.row.materialType) }}
          </template>
        </el-table-column>
        <el-table-column label="分类" width="140">
          <template #default="scope">
            {{ getCategoryName(scope.row.categoryId) }}
          </template>
        </el-table-column>
        <el-table-column prop="spec" label="规格" width="120" show-overflow-tooltip />
        <el-table-column prop="brand" label="品牌" width="100" />
        <el-table-column label="基本单位" width="120">
          <template #default="scope">
            {{ getUnitName(scope.row.baseUomId) }}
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
            <el-button type="primary" link size="small" icon="edit" @click="handleOpenDialog(scope.row.id)">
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="760px" @closed="handleCloseDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="100px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="编码" prop="code">
              <el-input v-model="formData.code" placeholder="请输入编码" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="名称" prop="name">
              <el-input v-model="formData.name" placeholder="请输入名称" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="简称" prop="shortName">
              <el-input v-model="formData.shortName" placeholder="简称" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="物料分类" prop="categoryId">
              <el-select
                v-model="formData.categoryId"
                placeholder="请选择分类"
                clearable
                filterable
                style="width: 100%"
                @change="handleCategoryChange"
              >
                <el-option v-for="item in categoryOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="物料类型">
              <el-input
                v-if="resolvedMaterialTypeLabel"
                :model-value="resolvedMaterialTypeLabel"
                disabled
              />
              <el-select
                v-else
                v-model="formData.materialType"
                placeholder="该分类未限定类型，请手动选择"
                style="width: 100%"
              >
                <el-option v-for="item in MaterialTypeOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col v-if="formData.materialType === MaterialType.DeviceModel" :span="24">
            <el-alert
              title="「设备型号」为历史类型。四诊仪等可销售成品请在「产品管理」中维护，物料仅用于主板、传感器等零件。"
              type="warning"
              :closable="false"
              show-icon
            />
          </el-col>
          <el-col :span="12">
            <el-form-item label="基本单位" prop="baseUomId">
              <el-select v-model="formData.baseUomId" placeholder="请选择单位" clearable filterable style="width: 100%">
                <el-option v-for="item in unitOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="规格" prop="spec">
              <el-input v-model="formData.spec" placeholder="规格型号" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="品牌" prop="brand">
              <el-input v-model="formData.brand" placeholder="品牌" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="默认供应商" prop="defaultSupplierId">
              <el-select v-model="formData.defaultSupplierId" placeholder="可选" clearable filterable style="width: 100%">
                <el-option v-for="item in supplierOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="保质期(天)" prop="shelfLifeDays">
              <el-input-number v-model="formData.shelfLifeDays" :min="0" controls-position="right" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="安全库存" prop="safetyStockQty">
              <el-input-number v-model="formData.safetyStockQty" :min="0" :precision="2" controls-position="right" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="业务属性">
              <el-checkbox v-model="formData.isBatchManaged">批次管理</el-checkbox>
              <el-checkbox v-model="formData.isSerialManaged">序列号管理</el-checkbox>
              <el-checkbox v-model="formData.isPurchasable">可采购</el-checkbox>
              <el-checkbox v-model="formData.isProducible">可生产</el-checkbox>
              <el-checkbox v-model="formData.isStockable">可库存</el-checkbox>
              <el-checkbox v-model="formData.isSaleable">可销售</el-checkbox>
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="备注" prop="remark">
              <el-input v-model="formData.remark" type="textarea" :rows="2" placeholder="备注" />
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
      <template #footer>
        <el-button type="primary" @click="handleSubmit">确 定</el-button>
        <el-button @click="handleCloseDialog">取 消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "MasterDataMaterial", inheritAttrs: false });

import MaterialAPI, { type MaterialDto } from "@/api/masterdata/material";
import MaterialCategoryAPI, { type MaterialCategoryDto } from "@/api/masterdata/materialCategory";
import UnitAPI from "@/api/masterdata/unit";
import SupplierAPI from "@/api/masterdata/supplier";
import { loadOptions } from "@/api/masterdata/common";
import {
  MaterialType,
  MaterialTypeOptions,
  type MaterialType as MaterialTypeEnum,
  type PageQuery,
} from "@/api/masterdata/types";

const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const selectIds = ref<number[]>([]);
const total = ref(0);
const pageData = ref<MaterialDto[]>([]);

const categoryOptions = ref<{ value: number; label: string }[]>([]);
const categoryMap = ref<Record<number, MaterialCategoryDto>>({});

const queryParams = reactive<PageQuery>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
});

const dialog = reactive({ title: "", visible: false });

const defaultForm = (): MaterialDto => ({
  code: "",
  name: "",
  shortName: "",
  materialType: MaterialType.RawMaterial,
  categoryId: undefined as unknown as number,
  spec: "",
  brand: "",
  baseUomId: undefined as unknown as number,
  isBatchManaged: false,
  isSerialManaged: false,
  isPurchasable: true,
  isProducible: false,
  isStockable: true,
  isSaleable: false,
  defaultSupplierId: null,
  shelfLifeDays: null,
  safetyStockQty: null,
  status: true,
  remark: "",
});

const unitOptions = ref<{ value: number; label: string }[]>([]);
const supplierOptions = ref<{ value: number; label: string }[]>([]);
const unitMap = ref<Record<number, string>>({});

const formData = reactive<MaterialDto>(defaultForm());

const resolvedMaterialTypeLabel = computed(() => {
  const category = categoryMap.value[formData.categoryId];
  if (category?.materialType != null) {
    return getMaterialTypeLabel(category.materialType);
  }
  return "";
});

const rules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
  categoryId: [
    { required: true, message: "请选择物料分类", trigger: "change" },
    {
      validator: (_rule: unknown, value: number, callback: (err?: Error) => void) => {
        if (!value) {
          callback(new Error("请选择物料分类"));
          return;
        }
        const category = categoryMap.value[value];
        if (category?.materialType == null && !formData.materialType) {
          callback(new Error("该分类未限定类型，请选择物料类型"));
          return;
        }
        callback();
      },
      trigger: "change",
    },
  ],
  baseUomId: [{ required: true, message: "请选择基本单位", trigger: "change" }],
};

function getMaterialTypeLabel(value: MaterialTypeEnum) {
  return MaterialTypeOptions.find((item) => item.value === value)?.label ?? "-";
}

function getCategoryName(id: number) {
  const category = categoryMap.value[id];
  return category ? `${category.code} - ${category.name}` : (id || "-");
}

function handleCategoryChange(categoryId?: number) {
  if (!categoryId) return;
  const category = categoryMap.value[categoryId];
  if (category?.materialType != null) {
    formData.materialType = category.materialType;
  }
}

async function loadReferenceOptions() {
  const [categoryPage, units, suppliers] = await Promise.all([
    MaterialCategoryAPI.getPage({ pageIndex: 1, pageSize: 500 }),
    loadOptions(UnitAPI),
    loadOptions(SupplierAPI),
  ]);
  const categories = categoryPage.list;
  categoryOptions.value = categories.map((item) => ({
    value: item.id!,
    label: item.code ? `${item.code} - ${item.name}` : item.name,
  }));
  categoryMap.value = Object.fromEntries(categories.map((item) => [item.id!, item]));
  unitOptions.value = units;
  supplierOptions.value = suppliers;
  unitMap.value = Object.fromEntries(units.map((item) => [item.value, item.label]));
}

function getUnitName(id: number) {
  return unitMap.value[id] ?? (id || "-");
}

function handleQuery() {
  loading.value = true;
  MaterialAPI.getPage(queryParams)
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

function handleSelectionChange(selection: MaterialDto[]) {
  selectIds.value = selection.map((item) => item.id!);
}

async function handleOpenDialog(id?: number) {
  await loadReferenceOptions();
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑物料";
    MaterialAPI.getFormData(id).then((data) => Object.assign(formData, data));
  } else {
    dialog.title = "新增物料";
    Object.assign(formData, defaultForm());
  }
}

function handleSubmit() {
  handleCategoryChange(formData.categoryId);
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    loading.value = true;
    const request = formData.id
      ? MaterialAPI.update(formData.id, formData)
      : MaterialAPI.add(formData);
    request
      .then(() => {
        ElMessage.success(formData.id ? "修改成功" : "新增成功");
        handleCloseDialog();
        handleQuery();
      })
      .finally(() => {
        loading.value = false;
      });
  });
}

function handleDelete(id?: number) {
  const ids = id ? [id] : selectIds.value;
  if (ids.length === 0) {
    ElMessage.warning("请勾选删除项");
    return;
  }
  ElMessageBox.confirm("确认删除已选中的数据项?", "警告", { type: "warning" }).then(() => {
    loading.value = true;
    MaterialAPI.deleteByIds(ids)
      .then(() => {
        ElMessage.success("删除成功");
        handleQuery();
      })
      .finally(() => {
        loading.value = false;
      });
  });
}

function handleCloseDialog() {
  dialog.visible = false;
  formRef.value?.resetFields();
  Object.assign(formData, defaultForm());
  formData.id = undefined;
}

onMounted(async () => {
  await loadReferenceOptions();
  handleQuery();
});
</script>
