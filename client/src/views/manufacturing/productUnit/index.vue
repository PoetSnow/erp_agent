<template>
  <div class="app-container">
    <el-alert
      title="产线流程：创建 Unit → 功能测试 → 测试通过后绑定主板/传感器 SN → 封盖（系统生成产品 SN）→ 批量成品入库"
      type="info"
      :closable="false"
      show-icon
      class="mb-10px"
    />

    <div class="search-bar">
      <el-form ref="queryFormRef" :model="queryParams" :inline="true">
        <el-form-item label="产品 SN" prop="keywords">
          <el-input v-model="queryParams.keywords" placeholder="产品 SN 前缀" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="工单" prop="workOrderId">
          <el-select v-model="filterWorkOrderId" placeholder="全部" clearable filterable style="width: 200px" @change="handleQuery">
            <el-option v-for="item in workOrderOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" icon="search" @click="handleQuery">搜索</el-button>
          <el-button icon="refresh" @click="handleResetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-card shadow="never">
      <div class="mb-10px flex-gap">
        <el-button type="success" icon="plus" @click="handleOpenCreate">新建 Unit</el-button>
        <el-button
          type="primary"
          :disabled="selectedSealedIds.length === 0"
          @click="handleBatchInbound"
        >
          批量成品入库 ({{ selectedSealedIds.length }})
        </el-button>
      </div>

      <el-table v-loading="loading" :data="displayData" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="48" :selectable="rowSelectable" />
        <el-table-column prop="id" label="Unit Id" width="100" />
        <el-table-column label="工单" width="100">
          <template #default="scope">{{ scope.row.workOrderId }}</template>
        </el-table-column>
        <el-table-column label="成品" min-width="120">
          <template #default="scope">{{ productMap[scope.row.productId] ?? scope.row.productId }}</template>
        </el-table-column>
        <el-table-column prop="productSn" label="产品 SN" width="160">
          <template #default="scope">{{ scope.row.productSn ?? "—" }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="scope">
            <el-tag>{{ getLifecycleLabel(scope.row.lifecycleStatus) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="260">
          <template #default="scope">
            <el-button
              v-if="canBind(scope.row.lifecycleStatus)"
              type="warning"
              link
              size="small"
              @click="openBindDialog(scope.row)"
            >
              绑件
            </el-button>
            <el-button
              v-if="canTest(scope.row.lifecycleStatus)"
              type="primary"
              link
              size="small"
              @click="openTestDialog(scope.row)"
            >
              测试
            </el-button>
            <el-button
              v-if="scope.row.lifecycleStatus === ProductUnitLifecycleStatus.TestPassed"
              type="success"
              link
              size="small"
              @click="handleSeal(scope.row.id!)"
            >
              封盖
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <pagination
        v-if="filteredTotal > 0"
        v-model:total="filteredTotal"
        v-model:page="queryParams.pageIndex"
        v-model:limit="queryParams.pageSize"
        @pagination="handleQuery"
      />
    </el-card>

    <!-- 新建 Unit -->
    <el-dialog v-model="createDialog.visible" title="新建生产 Unit" width="480px">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="80px">
        <el-form-item label="工单" prop="workOrderId">
          <el-select v-model="createForm.workOrderId" placeholder="请选择" filterable style="width: 100%">
            <el-option v-for="item in workOrderOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="createForm.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="createDialog.loading" @click="submitCreate">创建</el-button>
        <el-button @click="createDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- 绑件（按 BOM 序列号物料固定行，仅录入 SN） -->
    <el-dialog v-model="bindDialog.visible" title="绑定关键件" width="720px">
      <el-alert
        title="按生产工艺 BOM 绑定：序列号管理物料须全部录入 SN，不可增删行"
        type="info"
        :closable="false"
        show-icon
        class="mb-10px"
      />
      <el-table v-loading="bindDialog.loadingLines" :data="bindRows" border size="small">
        <el-table-column type="index" label="#" width="48" />
        <el-table-column label="BOM 物料" min-width="220">
          <template #default="scope">
            <div>{{ scope.row.materialLabel }}</div>
            <div class="text-secondary">用量 {{ scope.row.qty }}{{ scope.row.uomSymbol ? ` ${scope.row.uomSymbol}` : "" }}</div>
          </template>
        </el-table-column>
        <el-table-column label="物料 SN" min-width="200">
          <template #default="scope">
            <el-input v-model="scope.row.componentSn" placeholder="扫描或输入 SN" />
          </template>
        </el-table-column>
      </el-table>
      <el-empty v-if="!bindDialog.loadingLines && bindRows.length === 0" description="当前 BOM 无需要绑定的序列号物料" />

      <el-divider content-position="left">硬件能力（必填，是/否 单选）</el-divider>
      <el-form label-width="100px">
        <el-form-item label="麦克风" required>
          <el-radio-group v-model="bindHardware.mic">
            <el-radio :value="true">是</el-radio>
            <el-radio :value="false">否</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="扬声器" required>
          <el-radio-group v-model="bindHardware.speaker">
            <el-radio :value="true">是</el-radio>
            <el-radio :value="false">否</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="电量监控" required>
          <el-radio-group v-model="bindHardware.batteryMonitor">
            <el-radio :value="true">是</el-radio>
            <el-radio :value="false">否</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button
          type="primary"
          :loading="bindDialog.loading"
          :disabled="bindDialog.loadingLines || bindRows.length === 0"
          @click="submitBind"
        >
          确认绑定
        </el-button>
        <el-button @click="bindDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- 测试 -->
    <el-dialog v-model="testDialog.visible" title="记录测试" width="440px">
      <el-form :model="testForm" label-width="80px">
        <el-form-item label="结果">
          <el-radio-group v-model="testForm.passed">
            <el-radio :value="true">通过</el-radio>
            <el-radio :value="false">失败</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="!testForm.passed" label="原因">
          <el-input v-model="testForm.failReason" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="testDialog.loading" @click="submitTest">提交</el-button>
        <el-button @click="testDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "ManufacturingProductUnit", inheritAttrs: false });

import { useRoute } from "vue-router";
import ProductUnitAPI from "@/api/manufacturing/productUnit";
import WorkOrderAPI from "@/api/manufacturing/workOrder";
import MaterialAPI from "@/api/masterdata/material";
import ProductAPI from "@/api/product/product";
import BomLineAPI from "@/api/product/bomLine";
import { loadOptions as loadProductOptions } from "@/api/product/common";
import {
  ProductUnitLifecycleStatus,
  ProductUnitLifecycleStatusOptions,
  WorkOrderStatus,
  type ProductUnitDto,
} from "@/api/manufacturing/types";
import { BomLineType, type BomLineDto } from "@/api/product/types";
import type { MaterialDto } from "@/api/masterdata/types";

interface BindHardwareForm {
  mic?: boolean;
  speaker?: boolean;
  batteryMonitor?: boolean;
}

interface BindRow {
  bomLineId: number;
  materialId: number;
  materialLabel: string;
  qty: number;
  uomSymbol: string;
  componentSn: string;
}

const route = useRoute();
const queryFormRef = ref();
const createFormRef = ref();
const loading = ref(false);
const pageData = ref<ProductUnitDto[]>([]);
const filteredTotal = ref(0);
const filterWorkOrderId = ref<number | undefined>();
const selectedRows = ref<ProductUnitDto[]>([]);

const workOrderOptions = ref<{ value: number; label: string }[]>([]);
const serialMaterialIdSet = ref<Set<number>>(new Set());
const productMap = ref<Record<number, string>>({});

const queryParams = reactive({ pageIndex: 1, pageSize: 10, keywords: "" });

const createDialog = reactive({ visible: false, loading: false });
const createForm = reactive({ workOrderId: undefined as number | undefined, remark: "" });
const createRules = {
  workOrderId: [{ required: true, message: "请选择工单", trigger: "change" }],
};

const bindDialog = reactive({ visible: false, loading: false, loadingLines: false, unitId: 0 });
const bindRows = ref<BindRow[]>([]);
const bindHardware = reactive<BindHardwareForm>({
  mic: undefined,
  speaker: undefined,
  batteryMonitor: undefined,
});

const testDialog = reactive({ visible: false, loading: false, unitId: 0 });
const testForm = reactive({ passed: true, failReason: "" });

const displayData = computed(() => {
  if (!filterWorkOrderId.value) return pageData.value;
  return pageData.value.filter((u) => u.workOrderId === filterWorkOrderId.value);
});

const selectedSealedIds = computed(() =>
  selectedRows.value
    .filter((r) => r.lifecycleStatus === ProductUnitLifecycleStatus.Sealed && r.id)
    .map((r) => r.id!)
);

function getLifecycleLabel(status: ProductUnitLifecycleStatus) {
  return ProductUnitLifecycleStatusOptions.find((x) => x.value === status)?.label ?? status;
}

function canBind(status: ProductUnitLifecycleStatus) {
  return status === ProductUnitLifecycleStatus.TestPassed;
}

function canTest(status: ProductUnitLifecycleStatus) {
  return (
    status === ProductUnitLifecycleStatus.Assembling ||
    status === ProductUnitLifecycleStatus.Testing ||
    status === ProductUnitLifecycleStatus.TestFailed
  );
}

function rowSelectable(row: ProductUnitDto) {
  return row.lifecycleStatus === ProductUnitLifecycleStatus.Sealed;
}

function handleSelectionChange(rows: ProductUnitDto[]) {
  selectedRows.value = rows;
}

function formatBomLineMaterialLabel(line: BomLineDto, material?: MaterialDto) {
  if (line.materialCode || line.materialName) {
    return line.materialCode ? `${line.materialCode} - ${line.materialName}` : line.materialName!;
  }
  if (material?.code) {
    return `${material.code} - ${material.name}`;
  }
  return material?.name ?? String(line.materialId);
}

async function loadBindRowsFromBom(bomId: number): Promise<BindRow[]> {
  const linePage = await BomLineAPI.getPage({ pageIndex: 1, pageSize: 500, keywords: String(bomId) });
  const materialMap = new Map<number, MaterialDto>();
  const materialPage = await MaterialAPI.getPage({ pageIndex: 1, pageSize: 500 });
  materialPage.list.forEach((m: MaterialDto) => {
    if (m.id != null) materialMap.set(m.id, m);
  });

  return linePage.list
    .filter(
      (line) =>
        line.bomId === bomId &&
        line.lineType === BomLineType.Material &&
        line.materialId != null &&
        !line.isOptional &&
        serialMaterialIdSet.value.has(line.materialId)
    )
    .sort((a, b) => a.sortNo - b.sortNo)
    .map((line) => {
      const material = materialMap.get(line.materialId!);
      return {
        bomLineId: line.id!,
        materialId: line.materialId!,
        materialLabel: formatBomLineMaterialLabel(line, material),
        qty: line.qty,
        uomSymbol: line.uomSymbol ?? "",
        componentSn: "",
      };
    });
}

function parseHardwareFlag(value: unknown): boolean | undefined {
  if (typeof value === "boolean") return value;
  return undefined;
}

function buildHardwareJson() {
  return JSON.stringify({
    microphone: bindHardware.mic,
    speaker: bindHardware.speaker,
    batteryMonitor: bindHardware.batteryMonitor,
  });
}

function validateHardware(): string | null {
  if (bindHardware.mic === undefined) {
    return "请选择是否配置麦克风";
  }
  if (bindHardware.speaker === undefined) {
    return "请选择是否配置扬声器";
  }
  if (bindHardware.batteryMonitor === undefined) {
    return "请选择是否配置电量监控";
  }
  return null;
}

function validateBindRows(): string | null {
  if (bindRows.value.length === 0) {
    return "当前 BOM 无需要绑定的序列号物料";
  }

  for (let i = 0; i < bindRows.value.length; i++) {
    const row = bindRows.value[i];
    if (!row.componentSn.trim()) {
      return `「${row.materialLabel}」须录入物料 SN`;
    }
  }

  const sns = bindRows.value.map((r) => r.componentSn.trim().toLowerCase());
  if (new Set(sns).size !== sns.length) {
    return "物料 SN 不能重复";
  }

  return null;
}

async function loadReferences() {
  const [woPage, materialPage, products] = await Promise.all([
    WorkOrderAPI.getPage({ pageIndex: 1, pageSize: 200 }),
    MaterialAPI.getPage({ pageIndex: 1, pageSize: 500 }),
    loadProductOptions(ProductAPI),
  ]);
  workOrderOptions.value = woPage.list
    .filter((wo) => [WorkOrderStatus.Released, WorkOrderStatus.InProgress].includes(wo.status))
    .map((wo) => ({ value: wo.id!, label: `${wo.workOrderNo} (${wo.id})` }));
  serialMaterialIdSet.value = new Set(
    materialPage.list.filter((m: MaterialDto) => m.isSerialManaged && m.id != null).map((m: MaterialDto) => m.id!)
  );
  productMap.value = Object.fromEntries(products.map((p) => [p.value, p.label]));
}

function handleQuery() {
  loading.value = true;
  ProductUnitAPI.getPage({ ...queryParams, pageSize: 500 })
    .then((data) => {
      let list = data.list;
      if (filterWorkOrderId.value) {
        list = list.filter((u) => u.workOrderId === filterWorkOrderId.value);
      }
      filteredTotal.value = list.length;
      const start = ((queryParams.pageIndex ?? 1) - 1) * (queryParams.pageSize ?? 10);
      pageData.value = list.slice(start, start + (queryParams.pageSize ?? 10));
    })
    .finally(() => {
      loading.value = false;
    });
}

function handleResetQuery() {
  queryFormRef.value?.resetFields();
  filterWorkOrderId.value = undefined;
  queryParams.pageIndex = 1;
  handleQuery();
}

function handleOpenCreate() {
  createForm.workOrderId = filterWorkOrderId.value;
  createForm.remark = "";
  createDialog.visible = true;
}

function submitCreate() {
  createFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    createDialog.loading = true;
    ProductUnitAPI.create({ workOrderId: createForm.workOrderId!, remark: createForm.remark })
      .then(() => {
        ElMessage.success("Unit 已创建");
        createDialog.visible = false;
        handleQuery();
      })
      .finally(() => {
        createDialog.loading = false;
      });
  });
}

async function openBindDialog(row: ProductUnitDto) {
  bindDialog.unitId = row.id!;
  bindDialog.loadingLines = true;
  bindDialog.visible = true;
  bindRows.value = [];
  bindHardware.mic = undefined;
  bindHardware.speaker = undefined;
  bindHardware.batteryMonitor = undefined;

  try {
    bindRows.value = await loadBindRowsFromBom(row.bomId);
  } finally {
    bindDialog.loadingLines = false;
  }

  if (row.hardwareProfileJson) {
    try {
      const p = JSON.parse(row.hardwareProfileJson);
      bindHardware.mic = parseHardwareFlag(p.microphone);
      bindHardware.speaker = parseHardwareFlag(p.speaker);
      bindHardware.batteryMonitor = parseHardwareFlag(p.batteryMonitor ?? p.battery);
    } catch {
      /* ignore */
    }
  }
}

function submitBind() {
  const hardwareError = validateHardware();
  if (hardwareError) {
    ElMessage.warning(hardwareError);
    return;
  }

  const error = validateBindRows();
  if (error) {
    ElMessage.warning(error);
    return;
  }

  bindDialog.loading = true;
  ProductUnitAPI.bindComponents(bindDialog.unitId, {
    components: bindRows.value.map((row) => ({
      bomLineId: row.bomLineId,
      materialId: row.materialId,
      componentSn: row.componentSn.trim(),
    })),
    hardwareProfileJson: buildHardwareJson(),
  })
    .then(() => {
      ElMessage.success(`已成功绑定 ${bindRows.value.length} 个关键件`);
      bindDialog.visible = false;
      handleQuery();
    })
    .finally(() => {
      bindDialog.loading = false;
    });
}

function openTestDialog(row: ProductUnitDto) {
  testDialog.unitId = row.id!;
  testForm.passed = true;
  testForm.failReason = "";
  testDialog.visible = true;
}

function submitTest() {
  testDialog.loading = true;
  ProductUnitAPI.recordTest(testDialog.unitId, {
    passed: testForm.passed,
    failReason: testForm.failReason,
  })
    .then(() => {
      ElMessage.success("测试记录已保存");
      testDialog.visible = false;
      handleQuery();
    })
    .finally(() => {
      testDialog.loading = false;
    });
}

async function handleSeal(unitId: number) {
  await ElMessageBox.confirm("封盖后系统将生成产品 SN，是否继续?", "封盖", { type: "warning" });
  const unit = await ProductUnitAPI.seal(unitId);
  ElMessage.success(`封盖成功，产品 SN：${unit.productSn ?? ""}`);
  handleQuery();
}

async function handleBatchInbound() {
  if (selectedSealedIds.value.length === 0) return;
  await ElMessageBox.confirm(`将为 ${selectedSealedIds.value.length} 台已封盖 Unit 创建成品入库单并过账?`, "批量入库", {
    type: "warning",
  });
  await ProductUnitAPI.createProductionInbound({ productUnitIds: selectedSealedIds.value });
  ElMessage.success("成品入库成功");
  handleQuery();
}

onMounted(async () => {
  await loadReferences();
  const woId = route.query.workOrderId;
  if (woId) {
    filterWorkOrderId.value = Number(woId);
  }
  handleQuery();
});
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}
.mt-10px {
  margin-top: 10px;
}
.flex-gap {
  display: flex;
  gap: 8px;
  align-items: center;
}
.text-secondary {
  font-size: 12px;
  color: var(--el-text-color-secondary);
  margin-top: 2px;
}
</style>
