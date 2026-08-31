<template>
  <div class="app-container">
    <el-alert
      title="将舌/面/脉诊测与医疗字典绑定为「推荐类型」。矩阵行直接来自医疗字典项；客户只需在推荐方案中填写各输出维度的内容。"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px"
    />

    <div class="search-bar">
      <el-form :inline="true">
        <el-form-item label="关键字">
          <el-input v-model="queryParams.keywords" placeholder="名称" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="诊测">
          <el-select v-model="filterModality" clearable placeholder="全部" style="width: 120px">
            <el-option v-for="o in MODALITY_OPTIONS" :key="o.code" :value="o.code" :label="o.label" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <div class="mb-10px">
        <el-button v-hasPerm="['diagnosis-dimension-create']" type="success" icon="plus" @click="openDialog()">
          新增推荐类型
        </el-button>
        <el-button
          v-hasPerm="['diagnosis-dimension-delete']"
          type="danger"
          :disabled="!selectIds.length"
          icon="delete"
          @click="handleDelete()"
        >
          删除
        </el-button>
      </div>
      <el-table
        v-loading="loading"
        :data="filteredPageData"
        highlight-current-row
        @selection-change="(rows) => (selectIds = rows.map((r) => r.id!))"
      >
        <el-table-column type="selection" width="55" />
        <el-table-column label="诊测" width="88">
          <template #default="{ row }">{{ modalityLabel(row.modality) }}</template>
        </el-table-column>
        <el-table-column label="医疗字典" width="140">
          <template #default="{ row }">{{ dictName(row.dictCode) }}</template>
        </el-table-column>
        <el-table-column prop="name" label="显示名称（客户可见）" min-width="160" />
        <el-table-column label="状态" width="80">
          <template #default="scope">
            <el-tag :type="scope.row.status ? 'success' : 'info'">{{ scope.row.status ? "启用" : "禁用" }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="140" fixed="right">
          <template #default="scope">
            <el-button v-hasPerm="['diagnosis-dimension-update']" type="primary" link size="small" @click.stop="openDialog(scope.row.id)">
              编辑
            </el-button>
            <el-button v-hasPerm="['diagnosis-dimension-delete']" type="danger" link size="small" @click.stop="handleDelete(scope.row.id)">
              删除
            </el-button>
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

    <el-dialog v-model="dialog.visible" :title="dialog.title" width="520px" @closed="closeDialog">
      <el-form ref="formRef" :model="wizard" :rules="rules" label-width="112px">
        <el-form-item label="诊测类型" prop="modality">
          <el-select
            v-model="wizard.modality"
            placeholder="必选"
            style="width: 100%"
            :disabled="!!formData.id"
            @change="onModalityChange"
          >
            <el-option v-for="o in MODALITY_OPTIONS" :key="o.code" :value="o.code" :label="o.label" />
          </el-select>
        </el-form-item>
        <el-form-item v-if="formData.id" label="医疗字典">
          <el-input :model-value="dictName(formData.dictCode)" disabled />
          <p class="field-hint">创建后不可更换字典，仅可改显示名称与启用状态</p>
        </el-form-item>
        <el-form-item v-else label="医疗字典" prop="dictCode">
          <el-select v-model="wizard.dictCode" placeholder="请选择" style="width: 100%" @change="onDictChange">
            <el-option
              v-for="d in availableDictOptions"
              :key="d.code"
              :value="d.code"
              :label="`${d.name}（${modalityLabel(d.modality)}）`"
              :disabled="isDictUsed(d.code)"
            />
          </el-select>
          <p v-if="wizard.dictCode" class="field-hint">{{ dictHint(wizard.dictCode) }}</p>
        </el-form-item>
        <el-form-item label="显示名称" prop="displayName">
          <el-input v-model="wizard.displayName" placeholder="客户矩阵中看到的名称" />
        </el-form-item>
        <el-form-item label="启用">
          <el-switch v-model="formData.status" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="submit">保 存</el-button>
        <el-button @click="closeDialog">取 消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "DiagnosisMatchDimensionManage", inheritAttrs: false });

import DiagnosisMatchDimensionAPI from "@/api/customer/diagnosisMatchDimension";
import MedicalDictAPI from "@/api/customer/medicalDict";
import type { DiagnosisMatchDimensionDto, MedicalDictDto, PageQuery } from "@/api/customer/types";
import { MODALITY_OPTIONS, type ModalityCode } from "@/views/customer/regulation-strategy/constants/strategyConfig";

function isDictUsedForModality(
  dictCode: string,
  modality: string,
  dimensions: DiagnosisMatchDimensionDto[],
  excludeId?: number
) {
  return dimensions.some(
    (d) => d.dictCode === dictCode && d.modality === modality && d.id !== excludeId
  );
}

const loading = ref(false);
const total = ref(0);
const selectIds = ref<number[]>([]);
const pageData = ref<DiagnosisMatchDimensionDto[]>([]);
const medicalDictList = ref<MedicalDictDto[]>([]);
const filterModality = ref("");
const formRef = ref();
const queryParams = reactive<PageQuery>({ pageIndex: 1, pageSize: 20, keywords: "" });
const dialog = reactive({ visible: false, title: "" });

const wizard = reactive({
  modality: "tongue" as ModalityCode,
  dictCode: "",
  displayName: "",
});

const dictNameMap = computed(() => {
  const map: Record<string, string> = {};
  for (const d of medicalDictList.value) {
    if (d.code) map[d.code] = d.name || d.code;
  }
  return map;
});

const availableDictOptions = computed(() =>
  medicalDictList.value.filter(
    (d) => d.status !== false && d.code && d.modality === wizard.modality
  )
);

const filteredPageData = computed(() => {
  let list = pageData.value;
  if (filterModality.value) {
    list = list.filter((d) => d.modality === filterModality.value);
  }
  const kw = queryParams.keywords?.trim();
  if (kw) {
    list = list.filter(
      (d) =>
        d.name.includes(kw) ||
        dictName(d.dictCode).includes(kw) ||
        d.code.includes(kw)
    );
  }
  return list;
});

const rules = computed(() => ({
  modality: [{ required: true, message: "请选择诊测类型", trigger: "change" }],
  dictCode: formData.id ? [] : [{ required: true, message: "请选择医疗字典", trigger: "change" }],
  displayName: [{ required: true, message: "请填写显示名称", trigger: "blur" }],
}));

const defaultForm = (): DiagnosisMatchDimensionDto => ({
  code: "",
  name: "",
  dictCode: "",
  reportFieldKey: "",
  modality: "tongue",
  cardinality: 1,
  valueSource: 1,
  parentDimensionId: null,
  sortNo: 10,
  status: true,
  remark: "",
});

const formData = reactive<DiagnosisMatchDimensionDto>(defaultForm());

function modalityLabel(modality?: string) {
  return MODALITY_OPTIONS.find((o) => o.code === modality)?.label ?? modality ?? "-";
}

function dictName(dictCode?: string) {
  if (!dictCode) return "-";
  return dictNameMap.value[dictCode] ?? dictCode;
}

function dictHint(dictCode: string) {
  const dict = medicalDictList.value.find((d) => d.code === dictCode);
  if (dict?.cardinality === 2) return "可多值；矩阵行来自该字典下全部启用项";
  return "矩阵行来自该字典下全部启用项（与算法结论文案对齐即可）";
}

function isDictUsed(dictCode: string) {
  return isDictUsedForModality(dictCode, wizard.modality, pageData.value, formData.id);
}

function onModalityChange() {
  wizard.dictCode = "";
  wizard.displayName = "";
}

function onDictChange() {
  if (!wizard.displayName && wizard.dictCode) {
    wizard.displayName = dictName(wizard.dictCode);
  }
}

function syncWizardFromForm(data: DiagnosisMatchDimensionDto) {
  wizard.modality = (data.modality || "tongue") as ModalityCode;
  wizard.dictCode = data.dictCode || "";
  wizard.displayName = data.name;
}

async function loadMedicalDicts() {
  const data = await MedicalDictAPI.getPage({ pageIndex: 1, pageSize: 500 });
  medicalDictList.value = data.list.filter((d) => d.status !== false);
}

function handleQuery() {
  loading.value = true;
  DiagnosisMatchDimensionAPI.getPage({ ...queryParams, pageSize: 500 })
    .then((data) => {
      pageData.value = data.list;
      total.value = data.total;
    })
    .finally(() => (loading.value = false));
}

function openDialog(id?: number) {
  dialog.visible = true;
  if (id) {
    dialog.title = "编辑推荐类型";
    DiagnosisMatchDimensionAPI.getFormData(id).then((data) => {
      Object.assign(formData, defaultForm(), data);
      syncWizardFromForm(data);
    });
  } else {
    dialog.title = "新增推荐类型";
    Object.assign(formData, defaultForm());
    formData.id = undefined;
    wizard.modality = "tongue";
    wizard.dictCode = "";
    wizard.displayName = "";
  }
}

function submit() {
  formRef.value.validate((valid: boolean) => {
    if (!valid) return;
    const payload: DiagnosisMatchDimensionDto = formData.id
      ? { ...formData, name: wizard.displayName.trim() }
      : {
          ...defaultForm(),
          modality: wizard.modality,
          dictCode: wizard.dictCode,
          name: wizard.displayName.trim(),
          status: formData.status,
        };
    const req = formData.id
      ? DiagnosisMatchDimensionAPI.update(formData.id, payload)
      : DiagnosisMatchDimensionAPI.add(payload);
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
    DiagnosisMatchDimensionAPI.deleteByIds(ids).then(() => {
      ElMessage.success("删除成功");
      handleQuery();
    });
  });
}

function closeDialog() {
  dialog.visible = false;
  Object.assign(formData, defaultForm());
  formData.id = undefined;
  wizard.dictCode = "";
  wizard.displayName = "";
}

onMounted(async () => {
  await loadMedicalDicts();
  handleQuery();
});
</script>

<style scoped>
.mb-12px {
  margin-bottom: 12px;
}
.mb-10px {
  margin-bottom: 10px;
}
.field-hint {
  margin: 6px 0 0;
  font-size: 12px;
  line-height: 1.5;
  color: var(--el-text-color-secondary);
}
</style>
