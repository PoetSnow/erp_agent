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
        <el-button type="success" icon="plus" @click="handleOpenCreate">新建服务区域</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="code" label="编码" width="100" />
        <el-table-column prop="name" label="名称" min-width="120" />
        <el-table-column prop="apiBaseUrl" label="API Host" min-width="180" show-overflow-tooltip />
        <el-table-column label="默认" width="70" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isDefault" type="success" size="small">是</el-tag>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="scope">
            <el-tag :type="scope.row.status ? 'success' : 'info'">{{ scope.row.status ? "启用" : "停用" }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="140">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleOpenEdit(scope.row.id!)">编辑</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(scope.row.id!)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <pagination
        v-if="total > 0"
        v-model:total="total"
        v-model:page="queryParams.pageIndex!"
        v-model:limit="queryParams.pageSize!"
        @pagination="handleQuery"
      />
    </el-card>

    <el-dialog v-model="formDialog.visible" :title="formDialog.editingId ? '编辑服务区域' : '新建服务区域'" width="640px" @closed="resetForm">
      <el-form ref="formRef" :model="formModel" :rules="formRules" label-width="110px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="formModel.code" maxlength="16" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="formModel.name" maxlength="64" />
        </el-form-item>
        <el-form-item label="API Host">
          <el-input v-model="formModel.apiBaseUrl" placeholder="https://api.example.com" maxlength="256" />
        </el-form-item>
        <el-form-item label="Portal Host">
          <el-input v-model="formModel.portalBaseUrl" placeholder="H5/门户域名" maxlength="256" />
        </el-form-item>
        <el-form-item label="App UI 配置">
          <el-input v-model="formModel.appUiProfile" type="textarea" :rows="3" placeholder='JSON，如 {"locale":"zh-CN"}' />
        </el-form-item>
        <el-form-item label="默认区域">
          <el-switch v-model="formModel.isDefault" />
        </el-form-item>
        <el-form-item label="启用">
          <el-switch v-model="formModel.status" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="formModel.remark" type="textarea" :rows="2" maxlength="512" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">保存</el-button>
        <el-button @click="formDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "ServiceRegion", inheritAttrs: false });

import ServiceRegionAPI, { type ServiceRegionDto } from "@/api/masterdata/serviceRegion";
import type { PageQuery } from "@/api/masterdata/types";

const queryFormRef = ref();
const formRef = ref();
const loading = ref(false);
const submitLoading = ref(false);
const total = ref(0);
const pageData = ref<ServiceRegionDto[]>([]);

const queryParams = reactive<PageQuery>({ pageIndex: 1, pageSize: 10, keywords: "" });
const formDialog = reactive({ visible: false, editingId: 0 });
const formModel = reactive<ServiceRegionDto>({
  code: "",
  name: "",
  apiBaseUrl: "",
  portalBaseUrl: "",
  appUiProfile: "{}",
  isDefault: false,
  status: true,
  remark: "",
});

const formRules = {
  code: [{ required: true, message: "请输入编码", trigger: "blur" }],
  name: [{ required: true, message: "请输入名称", trigger: "blur" }],
};

function handleQuery() {
  loading.value = true;
  ServiceRegionAPI.getPage(queryParams)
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

function resetForm() {
  formModel.code = "";
  formModel.name = "";
  formModel.apiBaseUrl = "";
  formModel.portalBaseUrl = "";
  formModel.appUiProfile = "{}";
  formModel.isDefault = false;
  formModel.status = true;
  formModel.remark = "";
}

function handleOpenCreate() {
  resetForm();
  formDialog.editingId = 0;
  formDialog.visible = true;
}

async function handleOpenEdit(id: number) {
  resetForm();
  const data = await ServiceRegionAPI.getFormData(id);
  Object.assign(formModel, data);
  formDialog.editingId = id;
  formDialog.visible = true;
}

function handleSubmit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    submitLoading.value = true;
    const promise = formDialog.editingId
      ? ServiceRegionAPI.update(formDialog.editingId, formModel)
      : ServiceRegionAPI.add(formModel);
    promise
      .then(() => {
        ElMessage.success("已保存");
        formDialog.visible = false;
        handleQuery();
      })
      .finally(() => {
        submitLoading.value = false;
      });
  });
}

function handleDelete(id: number) {
  ElMessageBox.confirm("确认删除该服务区域?", "提示", { type: "warning" }).then(() => {
    ServiceRegionAPI.deleteByIds([id]).then(() => {
      ElMessage.success("已删除");
      handleQuery();
    });
  });
}

onMounted(handleQuery);
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}
</style>
