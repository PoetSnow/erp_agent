<template>
  <div class="app-container regulation-strategy-page">
    <el-tabs v-model="activeTab">
      <el-tab-pane label="推荐方案" name="strategy">
        <el-alert
          v-if="lockedCustomer"
          :title="`正在为「${lockedCustomer.label}」配置推荐方案（平台代运营）`"
          type="info"
          :closable="false"
          show-icon
          class="mb-10px"
        />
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
            <el-button v-hasPerm="['regulation-strategy-create']" type="success" icon="plus" @click="openWizard()">
              新建推荐方案
            </el-button>
            <el-button
              v-hasPerm="['regulation-strategy-delete']"
              type="danger"
              :disabled="selectIds.length === 0"
              icon="delete"
              @click="handleDelete()"
            >
              删除
            </el-button>
          </div>
          <el-table
            v-loading="loading"
            :data="pageData"
            highlight-current-row
            @current-change="handleStrategySelect"
            @selection-change="handleSelectionChange"
          >
            <el-table-column type="selection" width="55" align="center" />
            <el-table-column prop="code" label="编码" width="130" />
            <el-table-column prop="name" label="名称" min-width="140" />
            <el-table-column v-if="!lockedCustomerId" label="专属客户" width="120" show-overflow-tooltip>
              <template #default="scope">
                {{ formatCustomerName(scope.row.customerId) }}
              </template>
            </el-table-column>
            <el-table-column label="诊测配置" min-width="160" show-overflow-tooltip>
              <template #default="scope">
                {{ formatSlotSummaryFromStrategy(scope.row) }}
              </template>
            </el-table-column>
            <el-table-column label="启用" width="80" align="center">
              <template #default="scope">
                <el-tag :type="scope.row.isActive ? 'success' : 'info'">{{ scope.row.isActive ? "是" : "否" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="240">
              <template #default="{ row }">
                <el-button type="primary" link size="small" @click.stop="handleOpenRecommend(row as RegulationStrategyDto)">配置推荐</el-button>
                <el-button
                  v-hasPerm="['regulation-strategy-update']"
                  type="primary"
                  link
                  size="small"
                  @click.stop="openWizard((row as RegulationStrategyDto).id)"
                >
                  编辑
                </el-button>
                <el-button
                  v-hasPerm="['regulation-strategy-publish']"
                  type="warning"
                  link
                  size="small"
                  :disabled="!(row as RegulationStrategyDto).isActive"
                  @click.stop="handlePublish((row as RegulationStrategyDto).id!)"
                >
                  发布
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
      </el-tab-pane>

      <el-tab-pane label="配置推荐" name="recommend">
        <el-alert
          v-if="!selectedStrategy?.id"
          title="请先在「推荐方案」页选中一条方案，或点击「配置推荐」。"
          type="info"
          :closable="false"
          show-icon
          class="mb-10px"
        />
        <RecommendationMatrixPanel
          v-else
          :strategy="selectedStrategy"
          :tables="matrixTables"
          :combinations="matrixCombinations"
          :dimension-list="dimensionList"
          :dimension-items-map="dimensionItemsMap"
          :dimension-item-id-map="dimensionItemIdMap"
          :output-channels="outputChannels"
          :entitlement-effective="entitlementEffective"
          :can-maintain-types="canMaintainTypes"
          :show-combination="showCombinationPanel"
          :saving="bundleSaving"
          @update:tables="onMatrixTablesUpdate"
          @update:combinations="matrixCombinations = $event"
          @update:is-active="onStrategyActiveChange"
          @save="saveMatrixBundle"
          @publish="handlePublish(selectedStrategy.id!)"
          @maintain-types="goMaintainTypes"
          @maintain-output-channels="goMaintainOutputChannels"
        />
      </el-tab-pane>

      <!-- 高级规则已下线：与「配置推荐」矩阵模型不一致（一格一行诊断结果 vs 引擎条件多选）。
           运行时仍读同一套 bundle；规则只由配置推荐 matrixToBundle 写入。 -->
    </el-tabs>

    <!-- 分步向导：模态 → 基础信息 → 确认 -->
    <el-drawer
      v-model="wizard.visible"
      :title="wizard.title"
      size="720px"
      destroy-on-close
      @closed="resetWizard"
    >
      <el-steps :active="wizard.step" finish-status="success" align-center class="wizard-steps">
        <el-step title="诊测能力" description="舌/面/脉怎么用" />
        <el-step title="方案信息" description="名称与客户" />
        <el-step title="完成" description="去填推荐内容" />
      </el-steps>

      <div class="wizard-body">
        <!-- Step 0: 槽位三态 -->
        <div v-show="wizard.step === 0">
          <el-alert
            title="为每种诊测选择用法：不使用 / 单独出推荐 / 参与组合（至少两种诊测才能组合）。"
            type="info"
            :closable="false"
            show-icon
            class="mb-12px"
          />
          <el-table :data="MODALITY_OPTIONS" border class="slot-table">
            <el-table-column prop="label" label="诊测" width="100" />
            <el-table-column label="配置方式" min-width="360">
              <template #default="{ row }">
                <el-radio-group
                  :model-value="wizardSlots[row.code as ModalityCode]"
                  @update:model-value="setSlotMode(row.code as ModalityCode, $event as SlotMode)"
                >
                  <el-radio v-for="opt in SLOT_MODE_OPTIONS" :key="opt.value" :value="opt.value">
                    {{ opt.label }}
                  </el-radio>
                </el-radio-group>
              </template>
            </el-table-column>
            <el-table-column label="说明" min-width="180">
              <template #default="{ row }">
                <span class="slot-hint">{{ slotModeHint(wizardSlots[row.code as ModalityCode]) }}</span>
              </template>
            </el-table-column>
          </el-table>
          <p v-if="slotValidationError" class="wizard-tip wizard-tip--warn">{{ slotValidationError }}</p>
          <p v-else class="wizard-tip">已配置：{{ formatSlotSummary(wizardSlots) || "无" }}</p>
        </div>

        <!-- Step 1: 基础信息 -->
        <el-form v-show="wizard.step === 1" ref="wizardFormRef" :model="formData" :rules="wizardRules" label-width="108px">
          <el-alert
            :title="`诊测：${formatSlotSummary(wizardSlots)}`"
            type="success"
            :closable="false"
            show-icon
            class="mb-12px"
          />
          <el-row :gutter="16">
            <el-col :span="12">
              <el-form-item label="编码" prop="code">
                <el-input v-model="formData.code" placeholder="如 STR-TONGUE-01" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="名称" prop="name">
                <el-input v-model="formData.name" placeholder="如 门店舌诊推荐方案" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="作用域" prop="scopeType">
                <el-select v-model="formData.scopeType" style="width: 100%" :disabled="!!lockedCustomerId">
                  <el-option v-for="o in RegulationTemplateScopeTypeOptions" :key="o.value" :value="o.value" :label="o.label" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col v-if="formData.scopeType === RegulationTemplateScopeType.Customer" :span="12">
              <el-form-item label="专属客户" prop="customerId">
                <el-select v-model="formData.customerId" filterable style="width: 100%" :disabled="!!lockedCustomerId">
                  <el-option v-for="c in customerOptions" :key="c.value" :value="c.value" :label="c.label" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="24">
              <el-form-item label="启用方案">
                <el-switch v-model="formData.isActive" />
                <span class="inline-hint">同一客户仅一条启用方案；启用后可发布到 AI 快照</span>
              </el-form-item>
            </el-col>
            <el-col :span="24">
              <el-form-item label="备注"><el-input v-model="formData.remark" type="textarea" :rows="2" /></el-form-item>
            </el-col>
          </el-row>
        </el-form>

        <div v-show="wizard.step === 2">
          <el-form label-width="120px">
            <el-form-item label="诊测配置">
              <span>{{ formatSlotSummary(wizardSlots) }}</span>
            </el-form-item>
            <el-form-item label="方案名称">{{ formData.name }}</el-form-item>
            <el-form-item label="专属客户">
              {{ lockedCustomer?.label || formatCustomerName(formData.customerId) || "平台默认" }}
            </el-form-item>
            <el-form-item label="下一步">
              保存后进入「配置推荐」：选「按体质/苔色等」→ 填诊断结果对应的理疗、食疗、产品。
            </el-form-item>
          </el-form>
        </div>
      </div>

      <template #footer>
        <el-button v-if="wizard.step > 0" @click="wizard.step -= 1">上一步</el-button>
        <el-button
          v-if="wizard.step < 2"
          type="primary"
          :disabled="!canGoNextWizardStep"
          @click="nextWizardStep"
        >
          下一步
        </el-button>
        <el-button v-if="wizard.step === 2" type="primary" :loading="loading" @click="submitWizard">保存方案</el-button>
        <el-button @click="wizard.visible = false">取消</el-button>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "RegulationStrategyManage", inheritAttrs: false });

import DiagnosisMatchDimensionAPI from "@/api/customer/diagnosisMatchDimension";
import MedicalDictItemAPI from "@/api/customer/medicalDictItem";
import RegulationOutputChannelAPI from "@/api/customer/regulationOutputChannel";
import RegulationStrategyAPI from "@/api/customer/regulationStrategy";
import RegulationEntitlementGrantAPI from "@/api/customer/regulationEntitlementGrant";
import { loadCustomerOptions } from "@/api/customer/common";
import { useUserStore } from "@/store";
import type {
  DiagnosisMatchDimensionDto,
  MedicalDictItemDto,
  RegulationMatchConditionDto,
  RegulationMatchRuleBundleSaveDto,
  RegulationEntitlementEffectiveDto,
  RegulationStrategyDto,
  RegulationStrategySearchQuery,
} from "@/api/customer/types";
import {
  ModalityCombinationMode,
  PulseHandScope,
  RegulationConditionOperator,
  RegulationPipelineType,
  RegulationTemplateScopeType,
  RegulationTemplateScopeTypeOptions,
} from "@/api/customer/types";
import RecommendationMatrixPanel from "./components/RecommendationMatrixPanel.vue";
import {
  applyInferredPipeline,
  bundleToMatrix,
  createTable,
  getDimensionsForModality,
  matrixToBundle,
  type CombinationRecommendation,
  type OutputChannelConfig,
  type RecommendationTable,
} from "./constants/recommendationMatrix";
import {
  applySlotsToCapability,
  compositeModalities,
  defaultSlots,
  formatSlotSummary,
  SLOT_MODE_OPTIONS,
  slotsFromCapability,
  validateSlots,
  type ModalitySlots,
  type SlotMode,
} from "./constants/schemeConfig";
import {
  MODALITY_OPTIONS,
  ensureValidPipeline,
  formatModalityList,
  normalizeModalities,
  type ModalityCode,
} from "./constants/strategyConfig";

const route = useRoute();
const router = useRouter();
const activeTab = ref("strategy");
const userStore = useUserStore();

const lockedCustomerId = computed(() => {
  const raw = route.query.customerId;
  const id = typeof raw === "string" ? Number(raw) : Array.isArray(raw) ? Number(raw[0]) : NaN;
  return Number.isFinite(id) && id > 0 ? id : null;
});

const lockedCustomer = computed(() => {
  if (!lockedCustomerId.value) return null;
  return customerOptions.value.find((c) => c.value === lockedCustomerId.value) ?? null;
});

const wizardSlots = reactive<ModalitySlots>(defaultSlots());

const slotValidationError = computed(() => validateSlots(wizardSlots));

const showCombinationPanel = computed(() => {
  if (selectedStrategy.value?.capabilityConfig) {
    return compositeModalities(slotsFromCapability(selectedStrategy.value.capabilityConfig)).length >= 2;
  }
  return compositeModalities(wizardSlots).length >= 2;
});

function goMaintainTypes() {
  router.push("/customer/diagnosis-match-dimension");
}

function goMaintainOutputChannels() {
  const customerId = selectedStrategy.value?.customerId ?? lockedCustomerId.value;
  router.push({
    path: "/customer/regulation-output-channel",
    query: customerId ? { customerId: String(customerId) } : undefined,
  });
}

const queryFormRef = ref();
const wizardFormRef = ref();

const canMaintainTypes = computed(() => {
  const { roles = [], perms = [] } = userStore.userInfo ?? {};
  if (roles.includes("ROOT")) return true;
  return perms.includes("diagnosis-dimension-create") || perms.includes("diagnosis-dimension-update");
});

const loading = ref(false);
const bundleSaving = ref(false);
const selectIds = ref<number[]>([]);
const total = ref(0);
const pageData = ref<RegulationStrategyDto[]>([]);
const selectedStrategy = ref<RegulationStrategyDto | null>(null);
const customerOptions = ref<{ value: number; label: string }[]>([]);
const dimensionList = ref<DiagnosisMatchDimensionDto[]>([]);
const dimensionItemsMap = ref<Record<string, string[]>>({});
const dimensionItemIdMap = ref<Record<string, Record<string, number>>>({});
const outputChannels = ref<OutputChannelConfig[]>([]);
const entitlementEffective = ref<RegulationEntitlementEffectiveDto | null>(null);
const bundleRules = ref<RegulationMatchRuleBundleSaveDto[]>([]);
const matrixTables = ref<RecommendationTable[]>([]);
const matrixCombinations = ref<CombinationRecommendation[]>([]);

const queryParams = reactive<RegulationStrategySearchQuery>({
  pageIndex: 1,
  pageSize: 10,
  keywords: "",
  customerId: undefined,
  scopeType: undefined,
});
const wizard = reactive({ visible: false, title: "", step: 0 });

const defaultForm = (): RegulationStrategyDto => ({
  code: "",
  name: "",
  scopeType: lockedCustomerId.value ? RegulationTemplateScopeType.Customer : RegulationTemplateScopeType.Global,
  customerId: lockedCustomerId.value,
  deviceModelMaterialId: null,
  pipelineType: RegulationPipelineType.DirectMatch,
  capabilityConfig: {
    modalities: ["tongue"],
    combinationMode: ModalityCombinationMode.Single,
    requiredModalities: [],
    outputMode: "rule_table",
  },
  llmConfig: null,
  isActive: true,
  isDefault: false,
  version: "v1",
  status: true,
  remark: "",
});

const formData = reactive<RegulationStrategyDto>(defaultForm());

const wizardRules = {
  code: [{ required: true, message: "编码不能为空", trigger: "blur" }],
  name: [{ required: true, message: "名称不能为空", trigger: "blur" }],
};

function getOptionLabel<T extends number>(options: { value: T; label: string }[], value: T) {
  return options.find((item) => item.value === value)?.label ?? "-";
}

function formatModalities(modalities?: string[]) {
  return formatModalityList(modalities);
}

function formatCustomerName(customerId?: number | null) {
  if (!customerId) return "平台默认";
  return customerOptions.value.find((c) => c.value === customerId)?.label ?? `#${customerId}`;
}

function formatSlotSummaryFromStrategy(row: RegulationStrategyDto) {
  return formatSlotSummary(slotsFromCapability(row.capabilityConfig));
}

function slotModeHint(mode: SlotMode) {
  return SLOT_MODE_OPTIONS.find((o) => o.value === mode)?.hint ?? "";
}

function setSlotMode(modality: ModalityCode, mode: SlotMode) {
  wizardSlots[modality] = mode;
  applySlotsToCapability(wizardSlots, formData.capabilityConfig);
}

function syncWizardSlotsFromForm() {
  Object.assign(wizardSlots, slotsFromCapability(formData.capabilityConfig));
}

const selectedModalities = computed(() => normalizeModalities(formData.capabilityConfig?.modalities));

const canGoNextWizardStep = computed(() => {
  if (wizard.step === 0) return !slotValidationError.value;
  return true;
});

function defaultCondition(): RegulationMatchConditionDto {
  return {
    dimensionCode: "",
    modality: "",
    operator: RegulationConditionOperator.In,
    values: [],
    handScope: PulseHandScope.Any,
  };
}

async function loadEntitlementEffective() {
  const strategy = selectedStrategy.value;
  if (!strategy?.id) {
    entitlementEffective.value = null;
    return;
  }
  if (strategy.scopeType === RegulationTemplateScopeType.Customer) {
    const customerId = strategy.customerId ?? lockedCustomerId.value;
    if (!customerId) {
      entitlementEffective.value = null;
      return;
    }
    entitlementEffective.value = await RegulationEntitlementGrantAPI.getEffective(customerId);
    return;
  }
  if (strategy.scopeType === RegulationTemplateScopeType.Global) {
    entitlementEffective.value = await RegulationEntitlementGrantAPI.getPlatformEffective();
    return;
  }
  entitlementEffective.value = null;
}

async function loadOutputChannels() {
  const customerId =
    selectedStrategy.value?.customerId ?? lockedCustomerId.value ?? undefined;
  const list = await RegulationOutputChannelAPI.getResolvedForCustomer(customerId ?? null);
  outputChannels.value = list
    .filter((c) => c.status !== false)
    .map((c) => ({
      itemType: c.itemType,
      name: c.name,
      code: c.code,
      sortNo: c.sortNo,
    }));
}

async function loadDimensions() {
  const data = await DiagnosisMatchDimensionAPI.getPage({ pageIndex: 1, pageSize: 500 });
  dimensionList.value = data.list.filter((d) => d.status);
  const map: Record<string, string[]> = {};
  const idMap: Record<string, Record<string, number>> = {};
  for (const dim of dimensionList.value) {
    if (!dim.dictCode) continue;
    const items = await MedicalDictItemAPI.getPage({ pageIndex: 1, pageSize: 500, dictCode: dim.dictCode });
    const enabled = items.list.filter((i: MedicalDictItemDto) => i.status !== false);
    map[dim.code] = enabled.map((i) => i.value || i.label).filter(Boolean);
    idMap[dim.code] = {};
    for (const item of enabled) {
      const key = item.value || item.label;
      if (key && item.id) idMap[dim.code][key] = item.id;
    }
  }
  dimensionItemsMap.value = map;
  dimensionItemIdMap.value = idMap;
}

function syncMatrixFromRules() {
  const matrix = bundleToMatrix(
    bundleRules.value,
    dimensionList.value,
    dimensionItemsMap.value,
    dimensionItemIdMap.value,
    outputChannels.value
  );
  matrixTables.value = matrix.tables;
  matrixCombinations.value = matrix.combinations;
  ensureDefaultTables();
}

/** 矩阵子组件回写：始终用最新数组，避免异步覆盖造成产品池丢条 */
function onMatrixTablesUpdate(tables: RecommendationTable[]) {
  matrixTables.value = tables;
}

function ensureDefaultTables() {
  if (!selectedStrategy.value) return;
  const modalities = normalizeModalities(selectedStrategy.value.capabilityConfig?.modalities);
  for (const mod of modalities) {
    const hasTable = matrixTables.value.some((t) => t.modality === mod);
    if (hasTable) continue;
    const dims = getDimensionsForModality(dimensionList.value, mod);
    const preferred = dims.find((d) => d.code.includes("constitution")) || dims[0];
    if (preferred) {
      matrixTables.value.push(
        createTable(preferred, dimensionItemsMap.value, dimensionItemIdMap.value, outputChannels.value, mod)
      );
    }
  }
}

async function loadBundle(strategyId: number) {
  const bundle = await RegulationStrategyAPI.getBundle(strategyId);
  selectedStrategy.value = bundle.strategy;
  await loadEntitlementEffective();
  await loadOutputChannels();
  bundleRules.value = bundle.rules.map((r) => ({
    id: r.rule.id,
    code: r.rule.code,
    name: r.rule.name,
    priority: r.rule.priority,
    matchMode: r.rule.matchMode,
    conditions: r.rule.conditions?.length ? r.rule.conditions : [defaultCondition()],
    status: r.rule.status,
    remark: r.rule.remark,
    outputs: r.outputs?.length
      ? r.outputs.map((o) => ({
          id: o.id,
          itemType: Number(o.itemType),
          title: o.title,
          content: o.content,
          presetJson: o.presetJson,
          relatedMaterialId: o.relatedMaterialId ?? null,
          dimensionCode: o.dimensionCode ?? "",
          matchValue: o.matchValue ?? "",
          dimensionItemId: o.dimensionItemId ?? null,
          sortNo: o.sortNo,
          status: o.status,
        }))
      : [],
  }));
  syncMatrixFromRules();
}

async function saveMatrixBundle() {
  if (!selectedStrategy.value?.id) return;
  bundleSaving.value = true;
  try {
    const strategy = { ...selectedStrategy.value };
    applyInferredPipeline(strategy, { tables: matrixTables.value, combinations: matrixCombinations.value });
    const rules = matrixToBundle(
      { tables: matrixTables.value, combinations: matrixCombinations.value },
      dimensionList.value,
      outputChannels.value
    );
    await RegulationStrategyAPI.saveBundle(selectedStrategy.value.id, { strategy, rules });
    ElMessage.success("推荐配置已保存");
    await loadBundle(selectedStrategy.value.id);
  } catch (e: unknown) {
    const msg = (e as { message?: string })?.message;
    if (msg) ElMessage.error(msg);
  } finally {
    bundleSaving.value = false;
  }
}

function applyCustomerQueryFilter() {
  if (lockedCustomerId.value) {
    queryParams.customerId = lockedCustomerId.value;
    queryParams.scopeType = RegulationTemplateScopeType.Customer;
  }
}

function handleQuery() {
  applyCustomerQueryFilter();
  loading.value = true;
  RegulationStrategyAPI.getPage(queryParams)
    .then((data) => {
      pageData.value = data.list;
      total.value = data.total;
    })
    .finally(() => (loading.value = false));
}

function handleResetQuery() {
  queryFormRef.value?.resetFields();
  queryParams.pageIndex = 1;
  queryParams.keywords = "";
  applyCustomerQueryFilter();
  handleQuery();
}

async function onStrategyActiveChange(isActive: boolean) {
  if (!selectedStrategy.value?.id) return;
  selectedStrategy.value.isActive = isActive;
  await RegulationStrategyAPI.update(selectedStrategy.value.id, selectedStrategy.value);
  ElMessage.success(isActive ? "已启用本方案（同客户其他方案已自动停用）" : "已停用");
  handleQuery();
}

function handleSelectionChange(selection: RegulationStrategyDto[]) {
  selectIds.value = selection.map((item) => item.id!);
}

function handleStrategySelect(row: RegulationStrategyDto | null) {
  selectedStrategy.value = row;
}

async function handleOpenRecommend(row: RegulationStrategyDto) {
  selectedStrategy.value = row;
  activeTab.value = "recommend";
  await loadOutputChannels();
  if (row.id) await loadBundle(row.id);
}

async function openWizard(id?: number) {
  customerOptions.value = await loadCustomerOptions();
  wizard.visible = true;
  wizard.step = 0;
  if (id) {
    wizard.title = "编辑推荐方案";
    const data = await RegulationStrategyAPI.getFormData(id);
    Object.assign(formData, defaultForm(), data);
    formData.pipelineType = ensureValidPipeline(
      formData.capabilityConfig?.modalities ?? [],
      formData.pipelineType
    );
    syncWizardSlotsFromForm();
  } else {
    wizard.title = lockedCustomerId.value ? "为客户新建推荐方案" : "新建推荐方案";
    Object.assign(formData, defaultForm());
    formData.id = undefined;
    Object.assign(wizardSlots, defaultSlots());
    wizardSlots.tongue = "standalone";
    applySlotsToCapability(wizardSlots, formData.capabilityConfig);
  }
}

function nextWizardStep() {
  if (wizard.step === 0) {
    const err = validateSlots(wizardSlots);
    if (err) {
      ElMessage.warning(err);
      return;
    }
    applySlotsToCapability(wizardSlots, formData.capabilityConfig);
    formData.pipelineType = ensureValidPipeline(selectedModalities.value, formData.pipelineType);
    wizard.step += 1;
    return;
  }
  if (wizard.step === 1) {
    wizardFormRef.value?.validate((valid: boolean) => {
      if (valid) wizard.step += 1;
    });
  }
}

async function submitWizard() {
  const err = validateSlots(wizardSlots);
  if (err) {
    wizard.step = 0;
    ElMessage.warning(err);
    return;
  }
  applySlotsToCapability(wizardSlots, formData.capabilityConfig);
  formData.pipelineType = ensureValidPipeline(selectedModalities.value, RegulationPipelineType.DirectMatch);
  formData.llmConfig = null;

  wizardFormRef.value?.validate(async (valid: boolean) => {
    if (!valid) {
      wizard.step = 1;
      return;
    }
    loading.value = true;
    try {
      if (formData.id) {
        await RegulationStrategyAPI.update(formData.id, formData);
        ElMessage.success("修改成功");
      } else {
        const newId = await RegulationStrategyAPI.add(formData);
        ElMessage.success("方案已创建，请配置推荐内容");
        selectedStrategy.value = { ...formData, id: newId };
        activeTab.value = "recommend";
        await loadBundle(newId);
      }
      wizard.visible = false;
      handleQuery();
    } finally {
      loading.value = false;
    }
  });
}

function resetWizard() {
  wizard.step = 0;
  Object.assign(formData, defaultForm());
  formData.id = undefined;
  Object.assign(wizardSlots, defaultSlots());
}

function handlePublish(id: number) {
  const row = pageData.value.find((x) => x.id === id) ?? selectedStrategy.value;
  if (row && !row.isActive) {
    ElMessageBox.confirm("发布前需启用方案。是否现在启用并发布？", "发布", { type: "warning" })
      .then(async () => {
        if (selectedStrategy.value?.id === id) {
          selectedStrategy.value.isActive = true;
          await RegulationStrategyAPI.update(id, selectedStrategy.value);
        } else if (row) {
          await RegulationStrategyAPI.update(id, { ...row, isActive: true });
        }
        doPublish(id);
      })
      .catch(() => undefined);
    return;
  }
  ElMessageBox.confirm("确认发布？将生成规则快照并推送到 AI 服务，设备诊测后按本方案输出调理/产品。", "发布", {
    type: "warning",
  }).then(() => doPublish(id));
}

function doPublish(id: number) {
  RegulationStrategyAPI.publish(id)
    .then(() => {
      ElMessage.success("发布成功，快照已推送 AI 服务");
      handleQuery();
    })
    .catch(() => undefined);
}

function handleDelete(id?: number) {
  const ids = id ? [id] : selectIds.value;
  if (!ids.length) return ElMessage.warning("请勾选删除项");
  ElMessageBox.confirm("确认删除?", "警告", { type: "warning" }).then(() => {
    RegulationStrategyAPI.deleteByIds(ids).then(() => {
      ElMessage.success("删除成功");
      handleQuery();
    });
  });
}

watch(activeTab, async (tab) => {
  if (tab === "recommend" && selectedStrategy.value?.id) {
    await loadOutputChannels();
    await loadBundle(selectedStrategy.value.id);
  }
});

watch(
  () => [selectedStrategy.value?.customerId, selectedStrategy.value?.scopeType] as const,
  async () => {
    if (!selectedStrategy.value?.id) return;
    // 只刷新权益/输出维度；禁止 syncMatrixFromRules —— 异步回来时会用旧 bundleRules
    // 覆盖用户刚加进矩阵、尚未保存的产品池（表现为「配了 3 个只提交出 2 个 / 每格只剩 1 个」）
    await loadEntitlementEffective();
    await loadOutputChannels();
  }
);

watch(
  () => formData.scopeType,
  (scopeType) => {
    if (scopeType === RegulationTemplateScopeType.Global) formData.customerId = null;
    else formData.isDefault = false;
    if (scopeType === RegulationTemplateScopeType.Customer && lockedCustomerId.value) {
      formData.customerId = lockedCustomerId.value;
    }
  }
);

onMounted(async () => {
  customerOptions.value = await loadCustomerOptions();
  applyCustomerQueryFilter();
  await loadDimensions();
  handleQuery();
  if (lockedCustomerId.value && route.query.open === "new") {
    openWizard();
  }
});
</script>

<style scoped>
.slot-table {
  margin-bottom: 12px;
}
.slot-hint {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.inline-hint {
  margin-left: 8px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.mb-12px {
  margin-bottom: 12px;
}
.wizard-steps {
  margin-bottom: 24px;
}
.wizard-body {
  min-height: 420px;
}
.scenario-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
}
.modality-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 12px;
}
.modality-card {
  padding: 16px;
  cursor: pointer;
  border: 2px solid var(--el-border-color);
  border-radius: 10px;
  transition: border-color 0.2s, box-shadow 0.2s;
}
.modality-card:hover {
  border-color: var(--el-color-primary-light-5);
}
.modality-card--active {
  background: var(--el-color-primary-light-9);
  border-color: var(--el-color-primary);
}
.modality-card__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 8px;
}
.modality-card__label {
  font-size: 16px;
  font-weight: 600;
}
.modality-card__check {
  font-size: 20px;
  color: var(--el-color-primary);
}
.modality-card__desc {
  margin: 0;
  font-size: 12px;
  line-height: 1.5;
  color: var(--el-text-color-secondary);
}
.pipeline-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
}
.pipeline-card {
  padding: 14px;
  cursor: pointer;
  border: 2px solid var(--el-border-color);
  border-radius: 10px;
  transition: border-color 0.2s, box-shadow 0.2s;
}
.pipeline-card:hover {
  border-color: var(--el-color-primary-light-5);
}
.pipeline-card--active {
  border-color: var(--el-color-primary);
  box-shadow: 0 0 0 1px var(--el-color-primary-light-7);
}
.pipeline-card__title {
  margin-bottom: 4px;
  font-size: 15px;
  font-weight: 600;
}
.pipeline-card__sub {
  margin-bottom: 10px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.wizard-tip {
  margin-top: 16px;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
.wizard-tip--warn {
  color: var(--el-color-warning);
}
.mt-16px {
  margin-top: 16px;
}
.mr-8px {
  margin-right: 8px;
}
.scenario-card {
  padding: 14px;
  cursor: pointer;
  border: 2px solid var(--el-border-color);
  border-radius: 10px;
  transition: border-color 0.2s, box-shadow 0.2s;
}
.scenario-card:hover {
  border-color: var(--el-color-primary-light-5);
}
.scenario-card--active {
  border-color: var(--el-color-primary);
  box-shadow: 0 0 0 1px var(--el-color-primary-light-7);
}
.scenario-card__title {
  margin-bottom: 4px;
  font-size: 15px;
  font-weight: 600;
}
.scenario-card__sub {
  margin-bottom: 10px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.strategy-context-card__top {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  margin-bottom: 12px;
}
.strategy-context-card__title {
  margin: 0;
  font-size: 16px;
}
.strategy-context-card__sub {
  margin: 4px 0 0;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
.strategy-context-card__actions {
  display: flex;
  flex-shrink: 0;
  gap: 8px;
}
.rule-layout {
  display: flex;
  gap: 12px;
  min-height: 520px;
}
.rule-layout__aside {
  flex-shrink: 0;
  width: 280px;
  padding: 12px;
  background: var(--el-fill-color-blank);
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
}
.rule-layout__aside-head {
  margin-bottom: 10px;
  font-weight: 600;
}
.rule-layout__main {
  flex: 1;
  padding: 16px;
  background: #fff;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
}
.rule-list {
  padding: 0;
  margin: 0;
  list-style: none;
}
.rule-list__item {
  padding: 10px;
  margin-bottom: 8px;
  cursor: pointer;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
}
.rule-list__item--active {
  background: var(--el-color-primary-light-9);
  border-color: var(--el-color-primary-light-5);
}
.rule-list__name {
  margin-bottom: 6px;
  font-weight: 500;
}
.rule-list__meta {
  display: flex;
  gap: 8px;
  align-items: center;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
</style>
