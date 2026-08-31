<template>
  <div class="combo-panel">
    <div class="combo-panel__head">
      <div>
        <span class="combo-panel__title">组合推荐（可选）</span>
        <p class="combo-panel__sub">
          当<strong>同时满足</strong>多个诊断结果时使用。产品列同样用卡片添加多条（数量受收费包限制）。
        </p>
      </div>
      <el-button type="primary" link @click="addCombination">+ 添加组合推荐</el-button>
    </div>

    <el-empty v-if="!combinations.length" description="暂无组合推荐，大多数场景按单结果配置即可" :image-size="56" />

    <div v-for="(combo, index) in combinations" :key="combo.id" class="combo-card">
      <div class="combo-card__head">
        <span class="combo-card__label">{{ combo.label || `组合 ${index + 1}` }}</span>
        <div>
          <el-button type="primary" link @click="editCombination(index)">编辑条件</el-button>
          <el-button type="danger" link @click="removeCombination(index)">删除</el-button>
        </div>
      </div>

      <div class="combo-card__conds">
        <el-tag v-for="(c, ci) in combo.conditions" :key="ci" type="info" class="mr-6px mb-6px">
          {{ c.dimensionName }} = {{ c.matchValue }}
        </el-tag>
      </div>

      <el-row :gutter="12">
        <el-col
          v-for="colType in comboColumnTypes"
          :key="colType"
          :span="isProductColumn(colType) ? 24 : Math.floor(24 / Math.max(comboColumnTypes.filter((t) => !isProductColumn(t)).length, 1))"
          :class="{ 'mb-10px': isProductColumn(colType) }"
        >
          <div class="combo-col-label">{{ comboColumnLabels[colType] }}</div>
          <ProductPoolCards
            v-if="isProductColumn(colType)"
            :pool="combo.cells[colType]?.productPool ?? []"
            :max-pool-size="maxPoolSize"
            :pick-count="combo.cells[colType]?.pickPolicy?.pickCount ?? 1"
            :can-add="quotaReady && (combo.cells[colType]?.productPool?.length ?? 0) < maxPoolSize"
            :quota-ready="quotaReady"
            :quota-hint="quotaHint"
            :show-weight="allowWeight"
            @add="addProduct(index, colType)"
            @edit="(i) => editProduct(index, colType, i)"
            @remove="(i) => removeProduct(index, colType, i)"
            @edit-policy="editPickPolicy(index, colType)"
          />
          <div v-else class="combo-cell" @click="openContentCell(index, colType)">
            <div v-if="cellHasContent(combo.cells[colType])" class="combo-cell__filled">已配置</div>
            <div v-else class="combo-cell__empty">点击配置</div>
          </div>
        </el-col>
      </el-row>
    </div>

    <el-dialog v-model="editor.visible" title="组合推荐条件" width="640px" append-to-body destroy-on-close>
      <el-form label-width="88px">
        <el-form-item label="说明名称">
          <el-input v-model="editor.label" placeholder="如 气虚且细脉专属推荐" />
        </el-form-item>
        <el-divider content-position="left">同时满足以下条件</el-divider>
        <div v-for="(cond, ci) in editor.conditions" :key="ci" class="combo-cond-row">
          <el-select v-model="cond.dimensionCode" filterable placeholder="诊断类型" style="width: 180px" @change="onCondDimensionChange(cond)">
            <el-option v-for="d in allDimensions" :key="d.code" :label="`${getModalityLabel(d.modality || '')} · ${d.name}`" :value="d.code" />
          </el-select>
          <el-select v-model="cond.matchValue" filterable allow-create placeholder="诊断结果" style="width: 160px">
            <el-option v-for="v in getValues(cond.dimensionCode)" :key="v" :value="v" :label="v" />
          </el-select>
          <el-button type="danger" link :disabled="editor.conditions.length <= 2" @click="editor.conditions.splice(ci, 1)">移除</el-button>
        </div>
        <el-button type="primary" link @click="addEditorCondition">+ 再加一个条件</el-button>
      </el-form>
      <template #footer>
        <el-button @click="editor.visible = false">取消</el-button>
        <el-button type="primary" @click="saveCombinationEditor">确定</el-button>
      </template>
    </el-dialog>

    <RecommendationContentDrawer
      v-model="contentDrawer.visible"
      :title="contentDrawer.title"
      :mode="contentDrawer.mode"
      :content-title="contentDrawer.contentTitle"
      :content-html="contentDrawer.contentHtml"
      :product-item="contentDrawer.productItem"
      :pick-policy="contentDrawer.pickPolicy"
      :apply-entitlement-quota="true"
      :entitlement-scope="entitlementEffective?.scope"
      :entitlement-spec="entitlementEffective?.entitlementSpec"
      :has-paid-entitlement="entitlementEffective?.hasPaidEntitlement ?? false"
      @save-content="onContentSaved"
      @save-product="onProductSaved"
      @save-policy="onPolicySaved"
    />
  </div>
</template>

<script setup lang="ts">
import type {
  DiagnosisMatchDimensionDto,
  RegulationEntitlementEffectiveDto,
  RegulationPickPolicyDto,
  RegulationProductPoolItemDto,
} from "@/api/customer/types";
import ProductPoolCards from "./ProductPoolCards.vue";
import RecommendationContentDrawer, { type ContentDrawerMode } from "./RecommendationContentDrawer.vue";
import {
  buildCombinationLabel,
  cellHasContent,
  columnLabels,
  columnTypes,
  defaultPickPolicy,
  emptyCell,
  emptyCells,
  getDimensionsForModality,
  getModalityLabel,
  isProductColumn,
  type CombinationRecommendation,
  type OutputChannelConfig,
  type RecommendationColumnType,
  type RecommendationCell,
  type SimpleCombinationCondition,
} from "../constants/recommendationMatrix";
import type { ModalityCode } from "../constants/strategyConfig";

const props = defineProps<{
  combinations: CombinationRecommendation[];
  dimensionList: DiagnosisMatchDimensionDto[];
  dimensionItemsMap: Record<string, string[]>;
  outputChannels: OutputChannelConfig[];
  enabledModalities: string[];
  entitlementEffective?: RegulationEntitlementEffectiveDto | null;
}>();

const comboColumnTypes = computed(() => columnTypes(props.outputChannels));
const comboColumnLabels = computed(() => columnLabels(props.outputChannels));
const maxPoolSize = computed(() => {
  const n = Number(props.entitlementEffective?.entitlementSpec?.maxPoolSizePerCell);
  return Number.isFinite(n) && n > 0 ? n : 5;
});
const allowWeight = computed(() => props.entitlementEffective?.entitlementSpec?.allowWeight ?? false);
const quotaReady = computed(
  () => !!props.entitlementEffective?.hasPaidEntitlement && !!props.entitlementEffective?.entitlementSpec
);
const quotaHint = computed(() =>
  props.entitlementEffective?.scope === "customer"
    ? "客户专属方案需先购买调理权益"
    : "请先在「收费包」页启用平台默认 SKU"
);

const emit = defineEmits<{
  "update:combinations": [CombinationRecommendation[]];
}>();

const editor = reactive({
  visible: false,
  index: -1,
  label: "",
  conditions: [] as SimpleCombinationCondition[],
});

const contentDrawer = reactive({
  visible: false,
  mode: "content" as ContentDrawerMode,
  comboIndex: -1,
  colType: 0 as RecommendationColumnType,
  productIndex: -1,
  title: "",
  contentTitle: "",
  contentHtml: "",
  productItem: null as RegulationProductPoolItemDto | null,
  pickPolicy: null as RegulationPickPolicyDto | null,
});

const allDimensions = computed(() => {
  const mods = (props.enabledModalities.length ? props.enabledModalities : ["tongue", "face", "pulse"]) as ModalityCode[];
  const merged: DiagnosisMatchDimensionDto[] = [];
  for (const mod of mods) {
    for (const d of getDimensionsForModality(props.dimensionList, mod)) {
      if (!merged.some((x) => x.code === d.code)) merged.push(d);
    }
  }
  return merged;
});

function getValues(code: string) {
  return props.dimensionItemsMap[code] || [];
}

function defaultCondition(): SimpleCombinationCondition {
  const first = allDimensions.value[0];
  return {
    dimensionCode: first?.code || "",
    dimensionName: first?.name || "",
    modality: first?.modality || "",
    matchValue: "",
  };
}

function addCombination() {
  if (!allDimensions.value.length) {
    ElMessage.warning("请先配置方案的诊测类型");
    return;
  }
  const newCombo: CombinationRecommendation = {
    id: `combo-new-${Date.now()}`,
    label: "",
    conditions: [defaultCondition(), defaultCondition()],
    cells: emptyCells(props.outputChannels),
    ruleId: null,
    priority: (props.combinations.length + 1) * 10,
  };
  const list = [...props.combinations, newCombo];
  emit("update:combinations", list);
  openCombinationEditor(newCombo, list.length - 1);
}

function editCombination(index: number) {
  const combo = props.combinations[index];
  if (!combo) return;
  openCombinationEditor(combo, index);
}

function openCombinationEditor(combo: CombinationRecommendation, index: number) {
  editor.index = index;
  editor.label = combo.label ?? "";
  editor.conditions = combo.conditions.map((c) => ({ ...c }));
  if (editor.conditions.length < 2) {
    editor.conditions.push(defaultCondition());
  }
  editor.visible = true;
}

function onCondDimensionChange(cond: SimpleCombinationCondition) {
  const dim = props.dimensionList.find((d) => d.code === cond.dimensionCode);
  cond.dimensionName = dim?.name || cond.dimensionCode;
  cond.modality = dim?.modality || "";
  cond.matchValue = "";
}

function addEditorCondition() {
  editor.conditions.push(defaultCondition());
}

function saveCombinationEditor() {
  const invalid = editor.conditions.some((c) => !c.dimensionCode || !c.matchValue);
  if (invalid) {
    ElMessage.warning("请完整填写每个条件");
    return;
  }
  const list = [...props.combinations];
  const combo = list[editor.index];
  if (!combo) {
    editor.visible = false;
    return;
  }
  combo.label = editor.label || buildCombinationLabel(editor.conditions);
  combo.conditions = editor.conditions.map((c) => ({ ...c }));
  emit("update:combinations", list);
  editor.visible = false;
}

function removeCombination(index: number) {
  ElMessageBox.confirm("确认删除该组合推荐？", "提示", { type: "warning" }).then(() => {
    const list = [...props.combinations];
    list.splice(index, 1);
    emit("update:combinations", list);
  });
}

function patchComboCell(
  comboIndex: number,
  colType: RecommendationColumnType,
  patch: (cell: RecommendationCell) => RecommendationCell
) {
  const key = Number(colType);
  const list = props.combinations.map((c, i) => {
    if (i !== comboIndex) return c;
    const existing = c.cells[key] ?? c.cells[colType as number] ?? emptyCell();
    const current = {
      ...existing,
      productPool: [...(existing.productPool ?? [])],
    };
    return {
      ...c,
      cells: {
        ...c.cells,
        [key]: patch(current),
      },
    };
  });
  emit("update:combinations", list);
}

function openContentCell(comboIndex: number, colType: RecommendationColumnType) {
  const key = Number(colType);
  const combo = props.combinations[comboIndex];
  const cell = combo.cells[key] ?? combo.cells[colType as number] ?? emptyCell();
  contentDrawer.mode = "content";
  contentDrawer.comboIndex = comboIndex;
  contentDrawer.colType = key;
  contentDrawer.productIndex = -1;
  contentDrawer.title = `${combo.label || "组合推荐"} · ${comboColumnLabels.value[key]}`;
  contentDrawer.contentTitle = cell.title ?? "";
  contentDrawer.contentHtml = cell.content ?? "";
  contentDrawer.visible = true;
}

function addProduct(comboIndex: number, colType: RecommendationColumnType) {
  if (!quotaReady.value) {
    ElMessage.warning(quotaHint.value);
    return;
  }
  const key = Number(colType);
  const pool = props.combinations[comboIndex]?.cells[key]?.productPool ?? [];
  if (pool.length >= maxPoolSize.value) {
    ElMessage.warning(`最多配置 ${maxPoolSize.value} 个产品（收费包上限）`);
    return;
  }
  contentDrawer.mode = "product-item";
  contentDrawer.comboIndex = comboIndex;
  contentDrawer.colType = key;
  contentDrawer.productIndex = -1;
  contentDrawer.title = `${props.combinations[comboIndex]?.label || "组合推荐"} · 添加产品`;
  contentDrawer.productItem = {
    id: crypto.randomUUID?.() || String(Date.now()),
    title: "",
    content: "",
    relatedMaterialId: null,
    weight: 1,
  };
  contentDrawer.visible = true;
}

function editProduct(comboIndex: number, colType: RecommendationColumnType, index: number) {
  const key = Number(colType);
  const item = props.combinations[comboIndex]?.cells[key]?.productPool?.[index];
  if (!item) return;
  contentDrawer.mode = "product-item";
  contentDrawer.comboIndex = comboIndex;
  contentDrawer.colType = key;
  contentDrawer.productIndex = index;
  contentDrawer.title = `${props.combinations[comboIndex]?.label || "组合推荐"} · 编辑产品`;
  contentDrawer.productItem = { ...item };
  contentDrawer.visible = true;
}

function removeProduct(comboIndex: number, colType: RecommendationColumnType, index: number) {
  patchComboCell(comboIndex, colType, (cell) => {
    const pool = [...(cell.productPool ?? [])];
    pool.splice(index, 1);
    const pickCount = Math.min(cell.pickPolicy?.pickCount ?? 1, Math.max(pool.length, 1));
    return {
      ...cell,
      productPool: pool,
      pickPolicy: { ...(cell.pickPolicy ?? defaultPickPolicy()), pickCount },
      title: pool[0]?.title ?? "",
      content: pool[0]?.content ?? "",
    };
  });
}

function editPickPolicy(comboIndex: number, colType: RecommendationColumnType) {
  const key = Number(colType);
  const cell = props.combinations[comboIndex]?.cells[key] ?? emptyCell();
  contentDrawer.mode = "pick-policy";
  contentDrawer.comboIndex = comboIndex;
  contentDrawer.colType = key;
  contentDrawer.title = `${props.combinations[comboIndex]?.label || "组合推荐"} · 抽样设置`;
  contentDrawer.pickPolicy = { ...(cell.pickPolicy ?? defaultPickPolicy()) };
  contentDrawer.visible = true;
}

function onContentSaved(payload: { title: string; content: string }) {
  patchComboCell(contentDrawer.comboIndex, contentDrawer.colType, (cell) => ({
    ...cell,
    title: payload.title,
    content: payload.content,
  }));
}

function onProductSaved(item: RegulationProductPoolItemDto) {
  patchComboCell(contentDrawer.comboIndex, contentDrawer.colType, (cell) => {
    const pool = [...(cell.productPool ?? [])];
    if (contentDrawer.productIndex >= 0 && contentDrawer.productIndex < pool.length) {
      pool[contentDrawer.productIndex] = item;
    } else {
      if (pool.length >= maxPoolSize.value) {
        ElMessage.warning(`最多配置 ${maxPoolSize.value} 个产品`);
        return cell;
      }
      pool.push(item);
    }
    return {
      ...cell,
      productPool: pool,
      title: pool[0]?.title ?? cell.title,
      content: pool[0]?.content ?? cell.content,
      pickPolicy: cell.pickPolicy ?? defaultPickPolicy(),
    };
  });
}

function onPolicySaved(policy: RegulationPickPolicyDto) {
  patchComboCell(contentDrawer.comboIndex, contentDrawer.colType, (cell) => {
    const poolLen = cell.productPool?.length ?? 0;
    const pickCount = poolLen > 0 ? Math.min(policy.pickCount, poolLen) : policy.pickCount;
    return { ...cell, pickPolicy: { ...policy, pickCount } };
  });
}
</script>

<style scoped>
.combo-panel__head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  margin-bottom: 12px;
}
.combo-panel__title {
  font-weight: 600;
}
.combo-panel__sub {
  margin: 4px 0 0;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.combo-card {
  padding: 12px;
  margin-bottom: 10px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  background: var(--el-fill-color-lighter);
}
.combo-card__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 8px;
}
.combo-card__label {
  font-weight: 500;
}
.combo-card__conds {
  margin-bottom: 10px;
}
.combo-col-label {
  margin-bottom: 6px;
  font-size: 13px;
  font-weight: 500;
}
.combo-cell {
  padding: 10px;
  text-align: center;
  cursor: pointer;
  border: 1px dashed var(--el-border-color);
  border-radius: 6px;
  background: #fff;
}
.combo-cell:hover {
  border-color: var(--el-color-primary);
}
.combo-cell__filled {
  font-size: 12px;
  color: var(--el-color-success);
}
.combo-cell__empty {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.combo-cond-row {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
  margin-bottom: 10px;
}
.mr-6px {
  margin-right: 6px;
}
.mb-6px {
  margin-bottom: 6px;
}
.mb-10px {
  margin-bottom: 10px;
}
</style>
