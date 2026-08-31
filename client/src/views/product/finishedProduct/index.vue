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
        <el-table-column label="供应来源" width="110">
          <template #default="scope">
            {{ getOptionLabel(ProductSupplySourceOptions, scope.row.supplySource) }}
          </template>
        </el-table-column>
        <el-table-column label="基本单位" width="120">
          <template #default="scope">
            {{ scope.row.baseUomSymbol || scope.row.baseUomName || unitMap[scope.row.baseUomId] || scope.row.baseUomId }}
          </template>
        </el-table-column>
        <el-table-column label="业务属性" min-width="220">
          <template #default="scope">
            <el-tag v-if="scope.row.isPurchasable" size="small" class="mr-4px">可采购</el-tag>
            <el-tag v-if="scope.row.isProducible" size="small" class="mr-4px">可生产</el-tag>
            <el-tag v-if="scope.row.isStockable" size="small" class="mr-4px">可库存</el-tag>
            <el-tag v-if="scope.row.isSerialManaged" size="small" class="mr-4px" type="warning">管SN</el-tag>
            <el-tag v-if="scope.row.isSaleable" size="small">可销售</el-tag>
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="720px" @closed="handleCloseDialog">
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
            <el-form-item label="供应来源" prop="supplySource">
              <el-select v-model="formData.supplySource" style="width: 100%">
                <el-option
                  v-for="item in ProductSupplySourceOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="基本单位" prop="baseUomId">
              <el-select v-model="formData.baseUomId" placeholder="请选择单位" clearable filterable style="width: 100%">
                <el-option v-for="item in unitOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="默认供应商" prop="defaultSupplierId">
              <el-select v-model="formData.defaultSupplierId" placeholder="可选" clearable filterable style="width: 100%">
                <el-option v-for="item in supplierOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="业务属性">
              <el-checkbox v-model="formData.isPurchasable">可采购</el-checkbox>
              <el-checkbox v-model="formData.isProducible">可生产</el-checkbox>
              <el-checkbox v-model="formData.isStockable">可库存</el-checkbox>
              <el-checkbox v-model="formData.isSerialManaged">序列号管理</el-checkbox>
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
defineOptions({ name: "ProductFinishedProduct", inheritAttrs: false });

import ProductAPI from "@/api/product/product";
import UnitAPI from "@/api/masterdata/unit";
import SupplierAPI from "@/api/masterdata/supplier";
import { loadOptions as loadMasterOptions } from "@/api/masterdata/common";
import {
  ProductSupplySource,
  ProductSupplySourceOptions,
  getOptionLabel,
  type PageQuery,
  type ProductDto,
} from "@/api/product/types";

const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const selectIds = ref<number[]>([]);
const total = ref(0);
const pageData = ref<ProductDto[]>([]);

const unitOptions = ref<{ value: number; label: string }[]>([]);
const supplierOptions = ref<{ value: number; label: string }[]>([]);
const unitMap = ref<Record<number, string>>({});

const queryParams = reactive<PageQuery>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
});

const dialog = reactive({ title: "", visible: false });

const defaultForm = (): ProductDto => ({
  code: "",
  name: "",
  supplySource: ProductSupplySource.Purchased,
  baseUomId: undefined as unknown as number,
  defaultSupplierId: null,
  isPurchasable: true,
  isProducible: false,
  isStockable: true,
  isSerialManaged: false,
  isSaleable: true,
  status: true,
  remark: "",
});

const formData = reactive<ProductDto>(defaultForm());

const rules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
  supplySource: [{ required: true, message: "请选择供应来源", trigger: "change" }],
  baseUomId: [{ required: true, message: "请选择基本单位", trigger: "change" }],
};

async function loadReferenceOptions() {
  const [units, suppliers] = await Promise.all([
    loadMasterOptions(UnitAPI),
    loadMasterOptions(SupplierAPI),
  ]);
  unitOptions.value = units;
  supplierOptions.value = suppliers;
  unitMap.value = Object.fromEntries(units.map((item) => [item.value, item.label]));
}

function handleQuery() {
  loading.value = true;
  ProductAPI.getPage(queryParams)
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

function handleSelectionChange(selection: ProductDto[]) {
  selectIds.value = selection.map((item) => item.id!);
}

async function handleOpenDialog(id?: number) {
  await loadReferenceOptions();
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑成品";
    ProductAPI.getFormData(id).then((data) => Object.assign(formData, data));
  } else {
    dialog.title = "新增成品";
    Object.assign(formData, defaultForm());
  }
}

function handleSubmit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    loading.value = true;
    const request = formData.id
      ? ProductAPI.update(formData.id, formData)
      : ProductAPI.add(formData);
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
    ProductAPI.deleteByIds(ids)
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

onMounted(handleQuery);
</script>

<style scoped>
.mr-4px {
  margin-right: 4px;
}
</style>
