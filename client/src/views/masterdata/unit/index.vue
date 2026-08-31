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
        <el-table-column prop="symbol" label="符号" width="100" />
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="520px" @closed="handleCloseDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="80px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="formData.code" placeholder="请输入编码" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="formData.name" placeholder="请输入名称" />
        </el-form-item>
        <el-form-item label="符号" prop="symbol">
          <el-input v-model="formData.symbol" placeholder="如 kg、pcs" />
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
defineOptions({ name: "MasterDataUnit", inheritAttrs: false });

import UnitAPI, { type UnitDto } from "@/api/masterdata/unit";
import type { PageQuery } from "@/api/masterdata/types";

const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const selectIds = ref<number[]>([]);
const total = ref(0);
const pageData = ref<UnitDto[]>([]);

const queryParams = reactive<PageQuery>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
});

const dialog = reactive({ title: "", visible: false });

const defaultForm = (): UnitDto => ({
  code: "",
  name: "",
  symbol: "",
  status: true,
});

const formData = reactive<UnitDto>(defaultForm());

const rules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
  symbol: [{ required: true, message: "符号不能为空", trigger: "blur" }],
};

function handleQuery() {
  loading.value = true;
  UnitAPI.getPage(queryParams)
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

function handleSelectionChange(selection: UnitDto[]) {
  selectIds.value = selection.map((item) => item.id!);
}

function handleOpenDialog(id?: number) {
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑计量单位";
    UnitAPI.getFormData(id).then((data) => Object.assign(formData, data));
  } else {
    dialog.title = "新增计量单位";
    Object.assign(formData, defaultForm());
  }
}

function handleSubmit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    loading.value = true;
    const request = formData.id
      ? UnitAPI.update(formData.id, formData)
      : UnitAPI.add(formData);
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
    UnitAPI.deleteByIds(ids)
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
