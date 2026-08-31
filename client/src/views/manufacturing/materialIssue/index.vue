<template>
  <div class="app-container">
    <el-alert
      title="领料单由用户手动创建；支持多次部分领料与单据追溯；序列号物料请扫码录入，一行一个 SN。"
      type="info"
      :closable="false"
      show-icon
      class="mb-10px"
    />

    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="领料单号" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="领料单号" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="工单" prop="workOrderId">
          <el-select
            v-model="queryParams.workOrderId"
            placeholder="全部"
            clearable
            filterable
            style="width: 200px"
          >
            <el-option v-for="item in workOrderOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-select v-model="queryParams.status" placeholder="全部" clearable style="width: 120px">
            <el-option
              v-for="item in WorkOrderIssueStatusOptions"
              :key="item.value"
              :value="item.value"
              :label="item.label"
            />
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
        <el-button type="success" icon="plus" @click="handleOpenCreate">新建领料单</el-button>
      </div>

      <el-table v-loading="loading" :data="pageData">
        <el-table-column prop="issueNo" label="领料单号" width="160" />
        <el-table-column label="生产工单" min-width="160">
          <template #default="scope">
            {{ scope.row.workOrderNo || scope.row.workOrderId }}
          </template>
        </el-table-column>
        <el-table-column label="发料仓库" min-width="120">
          <template #default="scope">{{ warehouseMap[scope.row.warehouseId] ?? scope.row.warehouseId }}</template>
        </el-table-column>
        <el-table-column label="领料日期" width="110">
          <template #default="scope">{{ formatDate(scope.row.issueDate) }}</template>
        </el-table-column>
        <el-table-column label="状态" width="90">
          <template #default="scope">
            <el-tag>{{ getIssueStatusLabel(scope.row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="过账时间" width="160">
          <template #default="scope">{{ scope.row.postedTime ? formatDateTime(scope.row.postedTime) : "—" }}</template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="220">
          <template #default="scope">
            <el-button type="primary" link size="small" @click="handleOpenDetail(scope.row.id)">详情</el-button>
            <el-button
              v-if="scope.row.status === WorkOrderIssueStatus.Draft"
              type="warning"
              link
              size="small"
              @click="handleOpenEdit(scope.row.id)"
            >
              编辑过账
            </el-button>
            <el-button
              v-if="scope.row.status === WorkOrderIssueStatus.Draft"
              type="danger"
              link
              size="small"
              @click="handleCancel(scope.row.id)"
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

    <el-dialog v-model="createDialog.visible" title="新建领料单" width="480px" @closed="resetCreateForm">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="90px">
        <el-form-item label="生产工单" prop="workOrderId">
          <el-select v-model="createForm.workOrderId" placeholder="请选择工单" clearable filterable style="width: 100%">
            <el-option v-for="item in workOrderOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="createForm.remark" type="textarea" :rows="2" placeholder="可选" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="createDialog.loading" @click="handleSubmitCreate">创建草稿</el-button>
        <el-button @click="createDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <el-dialog
      v-model="postDialog.visible"
      title="领料过账"
      width="920px"
      top="5vh"
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      destroy-on-close
      @closed="resetPostDialog"
      @opened="focusFirstScanInput"
    >
      <div v-if="postForm" class="post-dialog-body">
        <el-descriptions :column="2" border class="mb-10px">
          <el-descriptions-item label="领料单号">{{ postForm.issueNo }}</el-descriptions-item>
          <el-descriptions-item label="工单">{{ postForm.workOrderNo || postForm.workOrderId }}</el-descriptions-item>
          <el-descriptions-item label="仓库">
            {{ warehouseMap[postForm.warehouseId] ?? postForm.warehouseId }}
          </el-descriptions-item>
          <el-descriptions-item label="状态">{{ getIssueStatusLabel(postForm.status) }}</el-descriptions-item>
        </el-descriptions>

        <el-alert
          type="info"
          :closable="false"
          show-icon
          title="可调整本次领料数量（部分领料）；序列号物料扫码后回车，一行一个 SN"
          class="mb-10px"
        />

        <el-table :data="postForm.lines" border size="small" class="mb-10px">
          <el-table-column prop="lineNo" label="行" width="50" />
          <el-table-column label="物料" min-width="140">
            <template #default="scope">{{ materialMap[scope.row.materialId] ?? scope.row.materialId }}</template>
          </el-table-column>
          <el-table-column prop="requiredQty" label="工单需求" width="90" />
          <el-table-column prop="postedQty" label="已过账" width="80" />
          <el-table-column prop="remainingQty" label="可领余量" width="90" />
          <el-table-column label="本次领料" width="110">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.issuedQty"
                :min="0"
                :max="scope.row.remainingQty"
                :disabled="isSerialMaterial(scope.row.materialId)"
                controls-position="right"
                size="small"
                style="width: 100%"
                @change="() => syncSerialQtyFromIssue(scope.row)"
              />
            </template>
          </el-table-column>
          <el-table-column label="SN" width="70">
            <template #default="scope">
              <el-tag v-if="isSerialMaterial(scope.row.materialId)" type="warning" size="small">序列号</el-tag>
              <span v-else>—</span>
            </template>
          </el-table-column>
        </el-table>

        <div v-for="(line, lineIndex) in serialPostLines" :key="line.id" class="sn-block">
          <div class="sn-block-title">
            {{ materialMap[line.materialId] }} — 已扫 {{ line.serialNos.length }} / 可领 {{ line.remainingQty }}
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
      </div>
      <template #footer>
        <el-button type="primary" :loading="postDialog.loading" @click="handlePost">确认过账</el-button>
        <el-button :loading="postDialog.saving" @click="handleSaveDraft">保存草稿</el-button>
        <el-button @click="postDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="detailDrawer.visible" title="领料单详情" size="720px" @closed="resetDetailDrawer">
      <template v-if="detailForm">
        <el-descriptions :column="2" border class="mb-10px">
          <el-descriptions-item label="领料单号">{{ detailForm.issueNo }}</el-descriptions-item>
          <el-descriptions-item label="工单">{{ detailForm.workOrderNo || detailForm.workOrderId }}</el-descriptions-item>
          <el-descriptions-item label="仓库">
            {{ warehouseMap[detailForm.warehouseId] ?? detailForm.warehouseId }}
          </el-descriptions-item>
          <el-descriptions-item label="状态">{{ getIssueStatusLabel(detailForm.status) }}</el-descriptions-item>
        </el-descriptions>

        <el-table :data="detailForm.lines" border size="small" class="mb-10px">
          <el-table-column prop="lineNo" label="行" width="50" />
          <el-table-column label="物料" min-width="140">
            <template #default="scope">{{ materialMap[scope.row.materialId] ?? scope.row.materialId }}</template>
          </el-table-column>
          <el-table-column prop="requiredQty" label="工单需求" width="90" />
          <el-table-column prop="postedQty" label="已过账" width="80" />
          <el-table-column prop="remainingQty" label="可领余量" width="90" />
          <el-table-column prop="issuedQty" label="本次领料" width="90" />
          <el-table-column label="SN" width="70">
            <template #default="scope">
              <el-tag v-if="isSerialMaterial(scope.row.materialId)" type="warning" size="small">序列号</el-tag>
              <span v-else>—</span>
            </template>
          </el-table-column>
        </el-table>

        <div v-for="line in serialDetailLines" :key="line.id" class="sn-block">
          <div class="sn-block-title">{{ materialMap[line.materialId] }} — {{ line.serialNos.length }} 个 SN</div>
          <el-table
            :data="line.serialNos.map((sn, index) => ({ index: index + 1, sn }))"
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
import { useRoute } from "vue-router";
import MaterialIssueAPI, { parseCreatedId } from "@/api/manufacturing/materialIssue";
import WorkOrderAPI from "@/api/manufacturing/workOrder";
import {
  WorkOrderIssueStatus,
  WorkOrderIssueStatusOptions,
  WorkOrderStatus,
  type WorkOrderIssueDto,
  type WorkOrderIssueSearch,
} from "@/api/manufacturing/types";
import WarehouseAPI from "@/api/masterdata/warehouse";
import MaterialAPI from "@/api/masterdata/material";
import { loadOptions } from "@/api/masterdata/common";
import { validateSerialQty } from "@/api/supplychain/serialUtils";
import type { MaterialDto } from "@/api/masterdata/types";

interface EditLineForm {
  id: number;
  lineNo: number;
  materialId: number;
  requiredQty: number;
  postedQty: number;
  remainingQty: number;
  issuedQty: number;
  serialNos: string[];
  scanInput: string;
}

defineOptions({ name: "ManufacturingMaterialIssue", inheritAttrs: false });

const route = useRoute();

const queryFormRef = ref();
const createFormRef = ref();
const loading = ref(false);
const total = ref(0);
const pageData = ref<WorkOrderIssueDto[]>([]);

const warehouseMap = ref<Record<number, string>>({});
const materialMap = ref<Record<number, string>>({});
const materialSerialMap = ref<Record<number, boolean>>({});
const workOrderOptions = ref<{ value: number; label: string }[]>([]);

const queryParams = reactive<WorkOrderIssueSearch>({ pageIndex: 1, pageSize: 10, keywords: "" });
const createDialog = reactive({ visible: false, loading: false });
const createForm = reactive({ workOrderId: undefined as number | undefined, remark: "" });
const createRules = {
  workOrderId: [{ required: true, message: "请选择工单", trigger: "change" }],
};

const postDialog = reactive({ visible: false, loading: false, saving: false, issueId: 0 });
const detailDrawer = reactive({ visible: false, issueId: 0 });
const postForm = ref<(WorkOrderIssueDto & { lines: EditLineForm[] }) | null>(null);
const detailForm = ref<(WorkOrderIssueDto & { lines: EditLineForm[] }) | null>(null);
const scanInputRefs = ref<Array<{ focus?: () => void } | null>>([]);

const serialPostLines = computed(() =>
  (postForm.value?.lines ?? []).filter((line) => isSerialMaterial(line.materialId))
);

const serialDetailLines = computed(() =>
  (detailForm.value?.lines ?? []).filter((line) => isSerialMaterial(line.materialId) && line.serialNos.length > 0)
);

function getIssueStatusLabel(status?: WorkOrderIssueStatus) {
  return WorkOrderIssueStatusOptions.find((x) => x.value === status)?.label ?? "-";
}

function isSerialMaterial(materialId?: number) {
  return materialId != null && !!materialSerialMap.value[materialId];
}

function formatDate(value?: string) {
  if (!value) return "—";
  return value.slice(0, 10);
}

function formatDateTime(value?: string) {
  if (!value) return "—";
  return value.replace("T", " ").slice(0, 19);
}

function setScanInputRef(index: number, el: unknown) {
  scanInputRefs.value[index] = el as { focus?: () => void } | null;
}

function focusFirstScanInput() {
  nextTick(() => {
    scanInputRefs.value[0]?.focus?.();
  });
}

function syncSerialQtyFromIssue(line: EditLineForm) {
  if (!isSerialMaterial(line.materialId)) return;
  const qty = Math.round(line.issuedQty);
  if (line.serialNos.length > qty) {
    line.serialNos = line.serialNos.slice(0, qty);
  }
  line.issuedQty = qty;
}

function addScannedSn(line: EditLineForm) {
  const sn = line.scanInput.trim();
  if (!sn) return;

  const max = Math.round(line.remainingQty);
  if (max <= 0) {
    ElMessage.warning("该行无可领余量");
    line.scanInput = "";
    return;
  }
  if (line.serialNos.length >= max) {
    ElMessage.warning(`该物料最多可领 ${max} 个 SN`);
    line.scanInput = "";
    return;
  }
  if (line.serialNos.includes(sn)) {
    ElMessage.warning(`SN 重复：${sn}`);
    line.scanInput = "";
    return;
  }

  line.serialNos.push(sn);
  line.scanInput = "";
  line.issuedQty = line.serialNos.length;

  if (line.serialNos.length >= max) {
    ElMessage.success("该物料 SN 已录满");
  }
}

function removeScannedSn(line: EditLineForm, index: number) {
  line.serialNos.splice(index, 1);
  if (isSerialMaterial(line.materialId)) {
    line.issuedQty = line.serialNos.length;
  }
}

async function loadReferenceOptions() {
  const [warehouses, materialPage, woPage] = await Promise.all([
    loadOptions(WarehouseAPI),
    MaterialAPI.getPage({ pageIndex: 1, pageSize: 500 }),
    WorkOrderAPI.getPage({ pageIndex: 1, pageSize: 200 }),
  ]);
  warehouseMap.value = Object.fromEntries(warehouses.map((i) => [i.value, i.label]));
  materialSerialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, !!m.isSerialManaged])
  );
  materialMap.value = Object.fromEntries(
    materialPage.list.map((m: MaterialDto) => [m.id!, m.code ? `${m.code} - ${m.name}` : m.name])
  );
  workOrderOptions.value = woPage.list
    .filter((wo) => [WorkOrderStatus.Released, WorkOrderStatus.InProgress].includes(wo.status))
    .map((wo) => ({ value: wo.id!, label: `${wo.workOrderNo} (${wo.id})` }));
}

function mapToEditForm(data: WorkOrderIssueDto): WorkOrderIssueDto & { lines: EditLineForm[] } {
  return {
    ...data,
    lines: data.lines.map((line) => {
      const serialNos = [...(line.serialNos ?? [])];
      const isSerial = !!materialSerialMap.value[line.materialId];
      return {
        id: line.id,
        lineNo: line.lineNo,
        materialId: line.materialId,
        requiredQty: line.requiredQty,
        postedQty: line.postedQty,
        remainingQty: line.remainingQty,
        issuedQty: isSerial && serialNos.length > 0 ? serialNos.length : line.issuedQty,
        serialNos,
        scanInput: "",
      };
    }),
  };
}

function handleQuery() {
  loading.value = true;
  return MaterialIssueAPI.getPage(queryParams)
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
  queryParams.workOrderId = undefined;
  queryParams.status = undefined;
  handleQuery();
}

async function handleOpenCreate() {
  await loadReferenceOptions();
  createForm.workOrderId = queryParams.workOrderId;
  createDialog.visible = true;
}

function resetCreateForm() {
  createForm.workOrderId = undefined;
  createForm.remark = "";
}

async function handleSubmitCreate() {
  createFormRef.value.validate(async (valid: boolean) => {
    if (!valid || !createForm.workOrderId) return;
    createDialog.loading = true;
    try {
      const result = await MaterialIssueAPI.create(createForm.workOrderId, createForm.remark);
      const issueId = parseCreatedId(result);
      if (!issueId) {
        ElMessage.error("创建领料单失败");
        return;
      }
      ElMessage.success("领料单草稿已创建");
      createDialog.visible = false;
      handleQuery();
      await handleOpenEdit(issueId);
    } finally {
      createDialog.loading = false;
    }
  });
}

async function handleOpenEdit(issueId: number) {
  await loadReferenceOptions();
  const data = await MaterialIssueAPI.getById(issueId);
  postForm.value = mapToEditForm(data);
  postDialog.issueId = issueId;
  scanInputRefs.value = [];
  postDialog.visible = true;
}

async function handleOpenDetail(issueId: number) {
  await loadReferenceOptions();
  const data = await MaterialIssueAPI.getById(issueId);
  detailForm.value = mapToEditForm(data);
  detailDrawer.issueId = issueId;
  detailDrawer.visible = true;
}

function resetPostDialog() {
  postForm.value = null;
  postDialog.issueId = 0;
  scanInputRefs.value = [];
}

function resetDetailDrawer() {
  detailForm.value = null;
  detailDrawer.issueId = 0;
}

function buildUpdatePayload() {
  return postForm.value!.lines.map((line) => ({
    issueLineId: line.id,
    issuedQty: isSerialMaterial(line.materialId) ? line.serialNos.length : line.issuedQty,
    serialNos: isSerialMaterial(line.materialId) ? [...line.serialNos] : [],
  }));
}

function buildPostPayload() {
  return postForm.value!.lines
    .map((line) => {
      const issuedQty = isSerialMaterial(line.materialId) ? line.serialNos.length : line.issuedQty;
      return {
        issueLineId: line.id,
        issuedQty,
        serialNos: isSerialMaterial(line.materialId) ? [...line.serialNos] : [],
      };
    })
    .filter((line) => line.issuedQty > 0);
}

function validateBeforeSubmit() {
  const activeLines = postForm.value!.lines.filter((line) => {
    const qty = isSerialMaterial(line.materialId) ? line.serialNos.length : line.issuedQty;
    return qty > 0;
  });
  if (activeLines.length === 0) {
    ElMessage.warning("请至少录入一行领料数量");
    return false;
  }
  for (const line of activeLines) {
    const issuedQty = isSerialMaterial(line.materialId) ? line.serialNos.length : line.issuedQty;
    if (issuedQty > line.remainingQty) {
      const label = materialMap.value[line.materialId] ?? `行 ${line.lineNo}`;
      ElMessage.warning(`${label}：本次领料不能超过可领余量 ${line.remainingQty}`);
      return false;
    }
    if (isSerialMaterial(line.materialId)) {
      const err = validateSerialQty(issuedQty, line.serialNos);
      if (err) {
        const label = materialMap.value[line.materialId] ?? `行 ${line.lineNo}`;
        ElMessage.warning(`${label}：${err}`);
        return false;
      }
    }
  }
  return true;
}

async function handleSaveDraft() {
  if (!postForm.value) return;
  const hasActiveLine = postForm.value.lines.some((line) => {
    const qty = isSerialMaterial(line.materialId) ? line.serialNos.length : line.issuedQty;
    return qty > 0;
  });
  if (hasActiveLine && !validateBeforeSubmit()) return;

  postDialog.saving = true;
  try {
    await MaterialIssueAPI.update(postDialog.issueId, {
      remark: postForm.value.remark,
      lines: buildUpdatePayload(),
    });
    ElMessage.success("草稿已保存");
    handleQuery();
  } finally {
    postDialog.saving = false;
  }
}

async function handlePost() {
  if (!postForm.value || !validateBeforeSubmit()) return;

  postDialog.loading = true;
  try {
    await MaterialIssueAPI.post(postDialog.issueId, { lines: buildPostPayload() });
    ElMessage.success("领料过账成功");
    postDialog.visible = false;
    handleQuery();
  } finally {
    postDialog.loading = false;
  }
}

function handleCancel(issueId: number) {
  ElMessageBox.confirm("作废后不可恢复，是否继续?", "作废领料单", { type: "warning" }).then(() => {
    MaterialIssueAPI.cancel(issueId).then(() => {
      ElMessage.success("领料单已作废");
      handleQuery();
    });
  });
}

onMounted(async () => {
  await loadReferenceOptions();
  const woId = route.query.workOrderId;
  if (woId) {
    queryParams.workOrderId = Number(woId);
    createForm.workOrderId = Number(woId);
  }
  handleQuery();
});
</script>

<style scoped>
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
.post-dialog-body {
  max-height: 70vh;
  overflow-y: auto;
  padding-right: 4px;
}
</style>
