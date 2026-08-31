<template>
  <div class="app-container">
    <el-alert
      title="平台维护标准词表（脉象、体质、苔色等），每条字典必须归属舌诊/面诊/脉诊之一。推荐类型绑定字典后，矩阵行直接读取此处字典项。"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px"
    />

    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="关键字" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="编码/名称" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="诊测类型">
          <el-select v-model="queryParams.modality" clearable placeholder="全部" style="width: 120px">
            <el-option v-for="o in MODALITY_OPTIONS" :key="o.code" :value="o.code" :label="o.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="queryParams.status" clearable placeholder="全部" style="width: 100px">
            <el-option :value="true" label="启用" />
            <el-option :value="false" label="禁用" />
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
        <el-button v-hasPerm="['medical-dict-create']" type="success" icon="plus" @click="openDialog()">新增</el-button>
        <el-button v-hasPerm="['medical-dict-delete']" type="danger" :disabled="!selectIds.length" icon="delete" @click="handleDelete()">删除</el-button>
      </div>

      <el-table
        v-loading="loading"
        :data="pageData"
        row-key="id"
        @selection-change="(rows) => (selectIds = rows.map((r) => r.id!))"
      >
        <el-table-column type="selection" width="55" />
        <el-table-column prop="code" label="编码" width="140" />
        <el-table-column prop="name" label="名称" min-width="140" />
        <el-table-column label="诊测类型" width="96">
          <template #default="{ row }">{{ modalityLabel(row.modality) }}</template>
        </el-table-column>
        <el-table-column label="可多值" width="80">
          <template #default="{ row }">{{ row.cardinality === 2 ? "是" : "否" }}</template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status ? 'success' : 'info'">{{ row.status ? "启用" : "禁用" }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="120" show-overflow-tooltip />
        <el-table-column label="操作" width="220" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="openItemDrawer(row)">管理字典项</el-button>
            <el-button v-hasPerm="['medical-dict-update']" type="primary" link size="small" @click="openDialog(row.id)">编辑</el-button>
            <el-button v-hasPerm="['medical-dict-delete']" type="danger" link size="small" @click="handleDelete(row.id)">删除</el-button>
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="560px" @closed="closeDialog">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="100px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="formData.code" :disabled="!!formData.id" placeholder="如 pulse_pattern" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="formData.name" placeholder="如 脉象、体质" />
        </el-form-item>
        <el-form-item label="诊测类型" prop="modality">
          <el-select v-model="formData.modality" placeholder="必选" style="width: 100%" :disabled="!!formData.id">
            <el-option v-for="o in MODALITY_OPTIONS" :key="o.code" :value="o.code" :label="o.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="可多值">
          <el-switch :model-value="formData.cardinality === 2" @change="(v: boolean) => (formData.cardinality = v ? 2 : 1)" />
          <span class="field-hint">如脉象可同时有多个</span>
        </el-form-item>
        <el-form-item label="启用"><el-switch v-model="formData.status" /></el-form-item>
        <el-form-item label="备注"><el-input v-model="formData.remark" type="textarea" :rows="2" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="submit">确 定</el-button>
        <el-button @click="closeDialog">取 消</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="itemDrawer.visible" :title="itemDrawer.title" size="720px" destroy-on-close @closed="closeItemDrawer">
      <div class="item-drawer-toolbar mb-10px">
        <el-button v-hasPerm="['medical-dict-item-create']" type="success" icon="plus" @click="openItemDialog()">新增字典项</el-button>
        <el-button v-hasPerm="['medical-dict-item-delete']" type="danger" :disabled="!itemSelectIds.length" icon="delete" @click="handleDeleteItem()">删除</el-button>
      </div>

      <el-table v-loading="itemLoading" :data="itemPageData" @selection-change="(rows) => (itemSelectIds = rows.map((r) => r.id!))">
        <el-table-column type="selection" width="55" />
        <el-table-column prop="label" label="标签" min-width="120" />
        <el-table-column prop="value" label="值（矩阵行键）" min-width="140" />
        <el-table-column prop="tagType" label="标签类型" width="100" />
        <el-table-column prop="ordinal" label="排序" width="80" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status ? 'success' : 'info'">{{ row.status ? "启用" : "禁用" }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="140" fixed="right">
          <template #default="{ row }">
            <el-button v-hasPerm="['medical-dict-item-update']" type="primary" link size="small" @click="openItemDialog(row)">编辑</el-button>
            <el-button v-hasPerm="['medical-dict-item-delete']" type="danger" link size="small" @click="handleDeleteItem(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <pagination
        v-if="itemTotal > 0"
        v-model:total="itemTotal"
        v-model:page="itemQuery.pageIndex!"
        v-model:limit="itemQuery.pageSize!"
        class="mt-12px"
        @pagination="loadItems"
      />
    </el-drawer>

    <el-dialog v-model="itemDialog.visible" :title="itemDialog.title" width="560px" append-to-body @closed="closeItemDialog">
      <el-form ref="itemFormRef" :model="itemFormData" :rules="itemRules" label-width="90px">
        <el-form-item label="标签" prop="label"><el-input v-model="itemFormData.label" /></el-form-item>
        <el-form-item label="值" prop="value"><el-input v-model="itemFormData.value" placeholder="与算法结论文案对齐" /></el-form-item>
        <el-form-item label="标签类型"><el-input v-model="itemFormData.tagType" placeholder="如 success" /></el-form-item>
        <el-form-item label="排序"><el-input-number v-model="itemFormData.ordinal" :min="0" /></el-form-item>
        <el-form-item label="启用"><el-switch v-model="itemFormData.status" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="submitItem">确 定</el-button>
        <el-button @click="closeItemDialog">取 消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "MedicalDictManage", inheritAttrs: false });

import MedicalDictAPI, { type MedicalDictDto } from "@/api/customer/medicalDict";
import MedicalDictItemAPI, { type MedicalDictItemDto } from "@/api/customer/medicalDictItem";
import type { MedicalDictItemPageQuery, MedicalDictSearchQuery } from "@/api/customer/types";
import { MODALITY_OPTIONS, type ModalityCode } from "@/views/customer/regulation-strategy/constants/strategyConfig";

const queryFormRef = ref();
const loading = ref(false);
const itemLoading = ref(false);
const total = ref(0);
const itemTotal = ref(0);
const selectIds = ref<number[]>([]);
const itemSelectIds = ref<number[]>([]);
const pageData = ref<MedicalDictDto[]>([]);
const itemPageData = ref<MedicalDictItemDto[]>([]);
const activeDict = ref<MedicalDictDto | null>(null);

const formRef = ref();
const itemFormRef = ref();

const queryParams = reactive<MedicalDictSearchQuery>({
  pageIndex: 1,
  pageSize: 20,
  keywords: "",
  modality: undefined,
  status: undefined,
});

const itemQuery = reactive<MedicalDictItemPageQuery>({
  pageIndex: 1,
  pageSize: 50,
  dictCode: "",
});

const dialog = reactive({ visible: false, title: "" });
const itemDialog = reactive({ visible: false, title: "" });
const itemDrawer = reactive({ visible: false, title: "" });

const defaultForm = (): MedicalDictDto => ({
  code: "",
  name: "",
  modality: (queryParams.modality as ModalityCode) || "tongue",
  cardinality: 1,
  remark: "",
  status: true,
});

const defaultItemForm = (): MedicalDictItemDto => ({
  dictCode: "",
  label: "",
  value: "",
  tagType: "",
  ordinal: 0,
  status: true,
});

const formData = reactive<MedicalDictDto>(defaultForm());
const itemFormData = reactive<MedicalDictItemDto>(defaultItemForm());

const rules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
  modality: [{ required: true, message: "请选择诊测类型", trigger: "change" }],
};

const itemRules = {
  label: [{ required: true, message: "标签不能为空", trigger: "blur" }],
  value: [{ required: true, message: "值不能为空", trigger: "blur" }],
};

function modalityLabel(modality?: string) {
  return MODALITY_OPTIONS.find((o) => o.code === modality)?.label ?? modality ?? "-";
}

function handleQuery() {
  loading.value = true;
  MedicalDictAPI.getPage(queryParams)
    .then((data) => {
      pageData.value = data.list;
      total.value = data.total;
    })
    .finally(() => (loading.value = false));
}

function handleResetQuery() {
  queryFormRef.value?.resetFields();
  queryParams.pageIndex = 1;
  queryParams.modality = undefined;
  queryParams.status = undefined;
  handleQuery();
}

function openDialog(id?: number) {
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑医疗字典";
    MedicalDictAPI.getFormData(id).then((data) => Object.assign(formData, data));
  } else {
    dialog.title = "新增医疗字典";
    Object.assign(formData, defaultForm());
    formData.id = undefined;
  }
}

function submit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const req = formData.id ? MedicalDictAPI.update(formData.id, formData) : MedicalDictAPI.add(formData);
    req.then(() => {
      ElMessage.success("保存成功");
      closeDialog();
      handleQuery();
    });
  });
}

function handleDelete(id?: number) {
  const ids = id ? [id] : selectIds.value;
  ElMessageBox.confirm("确认删除?", "警告", { type: "warning" }).then(() => {
    MedicalDictAPI.deleteByIds(ids).then(() => {
      ElMessage.success("删除成功");
      handleQuery();
    });
  });
}

function closeDialog() {
  dialog.visible = false;
  Object.assign(formData, defaultForm());
  formData.id = undefined;
}

function openItemDrawer(row: MedicalDictDto) {
  activeDict.value = row;
  itemQuery.dictCode = row.code;
  itemQuery.pageIndex = 1;
  itemDrawer.title = `字典项 · ${modalityLabel(row.modality)} · ${row.code} - ${row.name}`;
  itemDrawer.visible = true;
  loadItems();
}

function closeItemDrawer() {
  itemDrawer.visible = false;
  activeDict.value = null;
  itemQuery.dictCode = "";
  itemPageData.value = [];
  itemSelectIds.value = [];
  itemTotal.value = 0;
}

function loadItems() {
  if (!itemQuery.dictCode) return;
  itemLoading.value = true;
  MedicalDictItemAPI.getPage(itemQuery)
    .then((data) => {
      itemPageData.value = data.list;
      itemTotal.value = data.total;
    })
    .finally(() => (itemLoading.value = false));
}

function openItemDialog(row?: MedicalDictItemDto) {
  const dictCode = activeDict.value?.code || itemQuery.dictCode;
  if (!dictCode) {
    ElMessage.warning("请先选择字典");
    return;
  }
  itemDialog.visible = true;
  itemFormRef.value?.clearValidate();
  if (row?.id != null) {
    itemDialog.title = "编辑字典项";
    Object.assign(itemFormData, defaultItemForm(), row, { dictCode: row.dictCode || dictCode });
  } else {
    itemDialog.title = "新增字典项";
    Object.assign(itemFormData, defaultItemForm(), { dictCode });
  }
}

function submitItem() {
  itemFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const isEdit = itemFormData.id != null;
    const payload = { ...itemFormData, dictCode: itemFormData.dictCode || activeDict.value?.code || itemQuery.dictCode };
    const req = isEdit ? MedicalDictItemAPI.update(itemFormData.id!, payload) : MedicalDictItemAPI.add(payload);
    req.then(() => {
      ElMessage.success(isEdit ? "修改成功" : "新增成功");
      closeItemDialog();
      loadItems();
    });
  });
}

function handleDeleteItem(id?: number) {
  const ids = id ? [id] : itemSelectIds.value;
  ElMessageBox.confirm("确认删除?", "警告", { type: "warning" }).then(() => {
    MedicalDictItemAPI.deleteByIds(ids).then(() => {
      ElMessage.success("删除成功");
      loadItems();
    });
  });
}

function closeItemDialog() {
  itemDialog.visible = false;
  itemFormRef.value?.resetFields();
  Object.assign(itemFormData, defaultItemForm());
  itemFormData.id = undefined;
}

onMounted(handleQuery);
</script>

<style scoped>
.field-hint {
  margin-left: 8px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.mb-12px {
  margin-bottom: 12px;
}
.mb-10px {
  margin-bottom: 10px;
}
.mt-12px {
  margin-top: 12px;
}
.item-drawer-toolbar {
  display: flex;
  gap: 8px;
}
</style>
