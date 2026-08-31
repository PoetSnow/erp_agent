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
        <el-table-column prop="code" label="编码" width="140" />
        <el-table-column prop="name" label="名称" min-width="160" />
        <el-table-column label="上级分类" width="160">
          <template #default="scope">
            {{ getCategoryName(scope.row.parentId) }}
          </template>
        </el-table-column>
        <el-table-column prop="level" label="层级" width="80" />
        <el-table-column label="物料类型" width="120">
          <template #default="scope">
            {{ getMaterialTypeLabel(scope.row.materialType) }}
          </template>
        </el-table-column>
        <el-table-column prop="ordinal" label="排序" width="80" />
        <el-table-column prop="status" label="状态" width="100">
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="560px" @closed="handleCloseDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="90px">
        <el-form-item label="上级分类" prop="parentId">
          <el-select v-model="formData.parentId" placeholder="顶级分类选 0" filterable clearable style="width: 100%">
            <el-option :value="0" label="顶级分类" />
            <el-option
              v-for="item in categoryOptions"
              :key="item.value"
              :value="item.value"
              :label="item.label"
              :disabled="item.value === formData.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="编码" prop="code">
          <el-input v-model="formData.code" placeholder="请输入编码" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="formData.name" placeholder="请输入名称" />
        </el-form-item>
        <el-form-item label="层级" prop="level">
          <el-input-number v-model="formData.level" :min="1" controls-position="right" />
        </el-form-item>
        <el-form-item label="物料类型" prop="materialType">
          <el-select v-model="formData.materialType" placeholder="可选" clearable style="width: 100%">
            <el-option
              v-for="item in MaterialTypeOptions"
              :key="item.value"
              :value="item.value"
              :label="item.label"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="排序" prop="ordinal">
          <el-input-number v-model="formData.ordinal" :min="0" controls-position="right" />
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="formData.status">
            <el-radio :value="true">启用</el-radio>
            <el-radio :value="false">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="handleSubmit">确 定</el-button>
        <el-button @click="handleCloseDialog">取 消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "MasterDataMaterialCategory", inheritAttrs: false });

import MaterialCategoryAPI, { type MaterialCategoryDto } from "@/api/masterdata/materialCategory";
import { loadOptions } from "@/api/masterdata/common";
import {
  MaterialTypeOptions,
  type MaterialType,
  type PageQuery,
} from "@/api/masterdata/types";

const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const selectIds = ref<number[]>([]);
const total = ref(0);
const pageData = ref<MaterialCategoryDto[]>([]);
const categoryOptions = ref<{ value: number; label: string }[]>([]);
const categoryMap = ref<Record<number, string>>({});

const queryParams = reactive<PageQuery>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
});

const dialog = reactive({ title: "", visible: false });

const defaultForm = (): MaterialCategoryDto => ({
  parentId: 0,
  code: "",
  name: "",
  level: 1,
  materialType: null,
  ordinal: 0,
  status: true,
});

const formData = reactive<MaterialCategoryDto>(defaultForm());

const rules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
  level: [{ required: true, message: "层级不能为空", trigger: "blur" }],
};

function getMaterialTypeLabel(value?: MaterialType | null) {
  return MaterialTypeOptions.find((item) => item.value === value)?.label ?? "-";
}

function getCategoryName(parentId: number) {
  if (!parentId) return "顶级分类";
  return categoryMap.value[parentId] ?? String(parentId);
}

function toCategoryLabel(item: MaterialCategoryDto) {
  return item.code ? `${item.code} - ${item.name}` : item.name;
}

function syncCategoryMapFromList(list: MaterialCategoryDto[]) {
  list.forEach((item) => {
    if (item.id) {
      categoryMap.value[item.id] = toCategoryLabel(item);
    }
  });
}

async function loadCategoryOptions() {
  const options = await loadOptions(MaterialCategoryAPI);
  categoryOptions.value = options;
  categoryMap.value = {
    ...categoryMap.value,
    ...Object.fromEntries(options.map((item) => [item.value, item.label])),
  };
}

function handleQuery() {
  loading.value = true;
  MaterialCategoryAPI.getPage(queryParams)
    .then((data) => {
      pageData.value = data.list;
      total.value = data.total;
      syncCategoryMapFromList(data.list);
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

function handleSelectionChange(selection: MaterialCategoryDto[]) {
  selectIds.value = selection.map((item) => item.id!);
}

async function handleOpenDialog(id?: number) {
  await loadCategoryOptions();
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑物料分类";
    MaterialCategoryAPI.getFormData(id).then((data) => Object.assign(formData, data));
  } else {
    dialog.title = "新增物料分类";
    Object.assign(formData, defaultForm());
  }
}

function handleSubmit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    loading.value = true;
    const request = formData.id
      ? MaterialCategoryAPI.update(formData.id, formData)
      : MaterialCategoryAPI.add(formData);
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
    MaterialCategoryAPI.deleteByIds(ids)
      .then(() => {
        ElMessage.success("删除成功");
        selectIds.value = [];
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
