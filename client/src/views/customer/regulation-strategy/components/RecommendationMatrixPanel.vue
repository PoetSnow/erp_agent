<template>
  <div class="matrix-panel">
    <el-card shadow="never" class="mb-12px">
      <div class="matrix-panel__head">
        <div>
          <h3 class="matrix-panel__title">{{ strategy.name || strategy.code || "推荐方案" }}</h3>
          <p class="matrix-panel__sub">
            按诊断结果填写各输出维度的图文推荐。矩阵列由「输出维度」统一维护（平台默认或客户专属），此处只读展示、不可改列。
          </p>
          <div v-if="outputChannels.length" class="matrix-panel__channels">
            <span class="matrix-panel__channels-label">当前输出列：</span>
            <el-tag v-for="ch in outputChannels" :key="ch.code || ch.itemType" size="small" class="mr-4px">
              {{ ch.name }}
            </el-tag>
          </div>
        </div>
        <div class="matrix-panel__actions">
          <span class="matrix-panel__enable">
            <span class="matrix-panel__enable-label">启用</span>
            <el-switch :model-value="strategy.isActive" @change="emit('update:isActive', $event as boolean)" />
          </span>
          <el-button type="success" icon="check" :loading="saving" @click="emit('save')">保存</el-button>
          <el-button type="warning" icon="upload" @click="emit('publish')">发布到 AI</el-button>
        </div>
      </div>
    </el-card>

    <el-alert
      v-if="outputChannels.length"
      type="info"
      :closable="false"
      show-icon
      class="mb-12px matrix-panel__guide"
    >
      <template #title>如何维护推荐内容？</template>
      同一诊断结果可添加多条产品（数量上限由收费包决定）。产品列直接展示卡片列表；理疗/食疗等列点击编辑图文。配完后点右上角 <strong>保存</strong>，再 <strong>发布到 AI</strong>。
    </el-alert>

    <el-empty
      v-if="!outputChannels.length"
      description="尚未配置输出维度，无法渲染推荐矩阵"
      :image-size="80"
      class="mb-12px"
    >
      <p class="matrix-panel__empty-hint">
        请先在「输出维度」维护平台默认或本客户专属列（如理疗、食疗、产品），保存后回到此页刷新。
      </p>
      <el-button type="primary" @click="emit('maintain-output-channels')">去配置输出维度</el-button>
    </el-empty>

    <el-card v-if="entitlementEffective" shadow="never" class="mb-12px">
      <el-descriptions :column="5" size="small" border>
        <el-descriptions-item label="权益来源">
          <el-tag :type="entitlementEffective.scope === 'platform' ? 'primary' : 'success'">
            {{ entitlementEffective.scope === "platform" ? "平台默认" : "客户付费" }}
          </el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="收费包">{{ entitlementEffective.skuName || "—" }}</el-descriptions-item>
        <el-descriptions-item label="状态">
          <el-tag :type="entitlementEffective.hasPaidEntitlement ? 'success' : 'warning'">
            {{ entitlementEffective.hasPaidEntitlement ? "已启用" : "未配置" }}
          </el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="每格产品上限">{{ entitlementEffective.entitlementSpec?.maxPoolSizePerCell ?? "—" }}</el-descriptions-item>
        <el-descriptions-item label="随机上限">{{ entitlementEffective.entitlementSpec?.maxPickCount ?? "—" }}</el-descriptions-item>
      </el-descriptions>
    </el-card>

    <!-- 诊测类型 Tab -->
    <el-empty v-if="!enabledModalityOptions.length" description="请先在方案中配置诊测类型（舌/面/脉）" :image-size="72" />
    <el-tabs v-else v-model="activeModality" class="modality-tabs">
      <el-tab-pane v-for="mod in enabledModalityOptions" :key="mod.code" :label="mod.label" :name="mod.code" lazy>
        <!-- 按什么结果推荐 -->
        <div class="table-toolbar">
          <span class="table-toolbar__label">按什么结果推荐：</span>
          <el-radio-group
            v-if="tablesForModality(mod.code).length"
            :model-value="getActiveTableKey(mod.code)"
            size="default"
            @update:model-value="setActiveTableKey(mod.code, $event)"
          >
            <el-radio-button
              v-for="table in tablesForModality(mod.code)"
              :key="table.key"
              :label="table.key"
            >
              {{ table.dimensionName }}
            </el-radio-button>
          </el-radio-group>
          <el-button type="primary" link class="ml-8px" @click="openAddTableDialog(mod.code)">+ 添加</el-button>
          <el-button v-if="canMaintainTypes" type="warning" link class="ml-8px" @click="emit('maintain-types')">
            维护推荐类型
          </el-button>
        </div>

        <el-alert
          v-if="!getDimensionsForModality(dimensionList, mod.code).length"
          :title="canMaintainTypes ? '当前诊测类型尚未配置推荐类型，请先维护（如 体质、苔色、脉象）' : '当前诊测类型尚未配置推荐类型，请联系平台管理员维护'"
          type="warning"
          :closable="false"
          show-icon
          class="mb-12px"
        >
          <el-button v-if="canMaintainTypes" type="primary" link @click="emit('maintain-types')">去维护推荐类型</el-button>
        </el-alert>

        <el-empty
          v-if="!currentTable(mod.code)"
          description="请点击「添加」选择按体质、苔色、面色等维度配置"
          :image-size="72"
        />

        <template v-else>
          <div class="table-hint">
            当前：<strong>{{ getModalityLabel(mod.code) }} · 按{{ currentTable(mod.code)!.dimensionName }}</strong>
            — 每一行一种诊断结果；产品列可添加多条卡片（上限见上方权益）
            <el-button type="primary" link class="ml-8px" @click="openAddRowDialog(mod.code)">+ 添加诊断结果</el-button>
          </div>

          <el-empty
            v-if="!currentTable(mod.code)!.rows.length"
            description="暂无诊断结果，请点击「添加诊断结果」或联系平台导入标准结果库"
            :image-size="64"
          />

          <el-table v-else :data="currentTable(mod.code)!.rows" border class="matrix-table">
            <el-table-column prop="matchValue" label="诊断结果" width="140" fixed>
              <template #default="{ row }">
                <span>{{ row.matchValue }}</span>
                <el-button type="danger" link size="small" @click.stop="removeRow(mod.code, row.matchValue)">删除</el-button>
              </template>
            </el-table-column>
            <el-table-column
              v-for="colType in matrixColumnTypes"
              :key="colType"
              :label="matrixColumnLabels[colType]"
              :min-width="isProductColumn(colType) ? 280 : 160"
            >
              <template #default="{ row }">
                <ProductPoolCards
                  v-if="isProductColumn(colType)"
                  :pool="readCell(row, colType)?.productPool ?? []"
                  :max-pool-size="maxPoolSize"
                  :pick-count="readCell(row, colType)?.pickPolicy?.pickCount ?? 1"
                  :can-add="quotaReady && (readCell(row, colType)?.productPool?.length ?? 0) < maxPoolSize"
                  :quota-ready="quotaReady"
                  :quota-hint="quotaHint"
                  :show-weight="allowWeight"
                  @add="addProduct(currentTable(mod.code)!, row, colType)"
                  @edit="(i) => editProduct(currentTable(mod.code)!, row, colType, i)"
                  @remove="(i) => removeProduct(currentTable(mod.code)!, row, colType, i)"
                  @edit-policy="editPickPolicy(currentTable(mod.code)!, row, colType)"
                />
                <div v-else class="matrix-cell" @click="openContentCell(currentTable(mod.code)!, row, colType)">
                  <template v-if="cellHasContent(readCell(row, colType) ?? emptyCell())">
                    <el-tag size="small" type="success">已配置</el-tag>
                    <span v-if="readCell(row, colType)?.title" class="matrix-cell__title">{{ readCell(row, colType)?.title }}</span>
                  </template>
                  <span v-else class="matrix-cell__empty">点击配置</span>
                </div>
              </template>
            </el-table-column>
          </el-table>
        </template>
      </el-tab-pane>
    </el-tabs>

    <template v-if="showCombination">
      <el-divider />
      <CombinationRecommendPanel
        :combinations="combinations"
        :dimension-list="dimensionList"
        :dimension-items-map="dimensionItemsMap"
        :output-channels="outputChannels"
        :enabled-modalities="enabledModalities"
        :entitlement-effective="entitlementEffective"
        @update:combinations="emit('update:combinations', $event)"
      />
    </template>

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

    <el-dialog v-model="addTableDialog.visible" title="添加推荐维度" width="480px" append-to-body destroy-on-close>
      <el-form label-width="96px">
        <el-form-item label="诊测类型">
          <el-tag>{{ getModalityLabel(addTableDialog.modality) }}</el-tag>
        </el-form-item>
        <el-form-item label="按什么推荐">
          <el-select v-model="addTableDialog.dimensionCode" filterable placeholder="如 体质、苔色、面色" style="width: 100%">
            <el-option
              v-for="d in addTableDialog.options"
              :key="d.code"
              :value="d.code"
              :label="d.name"
            />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="addTableDialog.visible = false">取消</el-button>
        <el-button type="primary" :disabled="!addTableDialog.dimensionCode" @click="confirmAddTable">确定</el-button>
      </template>
    </el-dialog>
    <el-dialog v-model="addRowDialog.visible" title="添加诊断结果" width="440px" append-to-body destroy-on-close>
      <el-form label-width="96px">
        <el-form-item label="结果名称">
          <el-select
            v-model="addRowDialog.matchValue"
            filterable
            allow-create
            default-first-option
            placeholder="如 气虚、黄苔、细脉，可手动输入"
            style="width: 100%"
          >
            <el-option v-for="v in addRowDialog.suggestions" :key="v" :value="v" :label="v" />
          </el-select>
        </el-form-item>
        <p class="form-tip">常见结果可从下拉选择；没有的可直接输入新建。</p>
      </el-form>
      <template #footer>
        <el-button @click="addRowDialog.visible = false">取消</el-button>
        <el-button type="primary" :disabled="!addRowDialog.matchValue.trim()" @click="confirmAddRow">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import type { DiagnosisMatchDimensionDto, RegulationEntitlementEffectiveDto, RegulationPickPolicyDto, RegulationProductPoolItemDto, RegulationStrategyDto } from "@/api/customer/types";
import CombinationRecommendPanel from "./CombinationRecommendPanel.vue";
import ProductPoolCards from "./ProductPoolCards.vue";
import RecommendationContentDrawer, { type ContentDrawerMode } from "./RecommendationContentDrawer.vue";
import {
  cellHasContent,
  columnLabels,
  columnTypes,
  createEmptyRow,
  createTable,
  defaultPickPolicy,
  emptyCell,
  getDimensionsForModality,
  getModalityLabel,
  isProductColumn,
  tableKey,
  type CombinationRecommendation,
  type OutputChannelConfig,
  type RecommendationColumnType,
  type RecommendationCell,
  type RecommendationRow,
  type RecommendationTable,
} from "../constants/recommendationMatrix";
import { MODALITY_OPTIONS, normalizeModalities, type ModalityCode } from "../constants/strategyConfig";

const props = withDefaults(
  defineProps<{
    strategy: RegulationStrategyDto;
    tables: RecommendationTable[];
    combinations: CombinationRecommendation[];
    dimensionList: DiagnosisMatchDimensionDto[];
    dimensionItemsMap: Record<string, string[]>;
    dimensionItemIdMap: Record<string, Record<string, number>>;
    outputChannels: OutputChannelConfig[];
    entitlementEffective?: RegulationEntitlementEffectiveDto | null;
    canMaintainTypes?: boolean;
    showCombination?: boolean;
    saving?: boolean;
  }>(),
  { showCombination: false }
);

const emit = defineEmits<{
  "update:tables": [RecommendationTable[]];
  "update:combinations": [CombinationRecommendation[]];
  save: [];
  publish: [];
  "maintain-types": [];
  "maintain-output-channels": [];
  "update:isActive": [boolean];
}>();

const activeModality = ref<ModalityCode>("tongue");
const activeTableKeyByModality = reactive<Record<string, string>>({});

const contentDrawer = reactive({
  visible: false,
  mode: "content" as ContentDrawerMode,
  tableKey: "",
  matchValue: "",
  colType: 0 as RecommendationColumnType,
  productIndex: -1,
  title: "",
  contentTitle: "",
  contentHtml: "",
  productItem: null as RegulationProductPoolItemDto | null,
  pickPolicy: null as RegulationPickPolicyDto | null,
});

const matrixColumnTypes = computed(() => columnTypes(props.outputChannels));
const matrixColumnLabels = computed(() => columnLabels(props.outputChannels));
// 与后端 RegulationEntitlementSpecDto 默认一致；缺字段时勿用 1，否则每格只能配 1 个产品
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

const addTableDialog = reactive({
  visible: false,
  modality: "tongue" as ModalityCode,
  dimensionCode: "",
  options: [] as DiagnosisMatchDimensionDto[],
});

const addRowDialog = reactive({
  visible: false,
  modality: "tongue" as ModalityCode,
  matchValue: "",
  suggestions: [] as string[],
});

const enabledModalities = computed(() => normalizeModalities(props.strategy.capabilityConfig?.modalities));

const enabledModalityOptions = computed(() =>
  MODALITY_OPTIONS.filter((m) => enabledModalities.value.includes(m.code))
);

watch(
  enabledModalityOptions,
  (opts) => {
    if (opts.length && !opts.some((o) => o.code === activeModality.value)) {
      activeModality.value = opts[0].code;
    }
    for (const mod of opts) {
      if (!activeTableKeyByModality[mod.code]) {
        const first = props.tables.find((t) => t.modality === mod.code);
        if (first) activeTableKeyByModality[mod.code] = first.key;
      }
    }
  },
  { immediate: true }
);

watch(
  () => props.tables,
  (tables) => {
    for (const mod of enabledModalities.value) {
      const modTables = tables.filter((t) => t.modality === mod);
      if (modTables.length && !modTables.some((t) => t.key === activeTableKeyByModality[mod])) {
        activeTableKeyByModality[mod] = modTables[0].key;
      }
    }
  },
  { deep: true }
);

function getActiveTableKey(modality: ModalityCode) {
  const key = activeTableKeyByModality[modality];
  if (key) return key;
  return tablesForModality(modality)[0]?.key ?? "";
}

function setActiveTableKey(modality: ModalityCode, key: string | number | boolean | undefined) {
  if (typeof key === "string" && key) {
    activeTableKeyByModality[modality] = key;
  }
}

function tablesForModality(modality: ModalityCode) {
  return props.tables.filter((t) => t.modality === modality);
}

function currentTable(modality: ModalityCode) {
  const key = getActiveTableKey(modality);
  if (key) {
    const found = props.tables.find((t) => t.key === key);
    if (found) return found;
  }
  return tablesForModality(modality)[0] ?? null;
}

function availableDimensionsToAdd(modality: ModalityCode) {
  const existing = new Set(tablesForModality(modality).map((t) => t.dimensionCode));
  return getDimensionsForModality(props.dimensionList, modality).filter((d) => !existing.has(d.code));
}

function openAddTableDialog(modality: ModalityCode) {
  const all = getDimensionsForModality(props.dimensionList, modality);
  if (!all.length) {
    if (props.canMaintainTypes) {
      ElMessageBox.confirm("当前诊测类型暂无推荐类型，是否前往维护？", "提示", { type: "warning" }).then(() => {
        emit("maintain-types");
      });
    } else {
      ElMessage.warning("暂无可用的推荐类型，请联系平台管理员配置");
    }
    return;
  }
  const options = availableDimensionsToAdd(modality);
  if (!options.length) {
    ElMessage.info("该诊测类型下的推荐类型已全部添加，可点上方标签切换");
    return;
  }
  addTableDialog.modality = modality;
  addTableDialog.options = options;
  addTableDialog.dimensionCode = options[0]?.code ?? "";
  addTableDialog.visible = true;
}

function confirmAddTable() {
  if (!addTableDialog.dimensionCode) return;
  addTable(addTableDialog.modality, addTableDialog.dimensionCode);
  addTableDialog.visible = false;
}

function addTable(modality: ModalityCode, dimensionCode: string) {
  const dim =
    props.dimensionList.find((d) => d.code === dimensionCode) ??
    getDimensionsForModality(props.dimensionList, modality).find((d) => d.code === dimensionCode);
  if (!dim) {
    ElMessage.warning("未找到该推荐类型");
    return;
  }
  const key = tableKey(modality, dimensionCode);
  if (props.tables.some((t) => t.key === key)) {
    activeTableKeyByModality[modality] = key;
    return;
  }
  const list = [
    ...props.tables,
    createTable(dim, props.dimensionItemsMap, props.dimensionItemIdMap, props.outputChannels, modality),
  ];
  emit("update:tables", list);
  activeTableKeyByModality[modality] = key;
}

function openAddRowDialog(modality: ModalityCode) {
  const table = currentTable(modality);
  if (!table) {
    ElMessage.warning("请先添加一张推荐配置表（如 按体质、按苔色）");
    return;
  }
  addRowDialog.modality = modality;
  addRowDialog.matchValue = "";
  addRowDialog.suggestions = props.dimensionItemsMap[table.dimensionCode] || [];
  addRowDialog.visible = true;
}

function confirmAddRow() {
  const value = addRowDialog.matchValue.trim();
  if (!value) return;
  const table = currentTable(addRowDialog.modality);
  if (!table) return;
  if (table.rows.some((r) => r.matchValue === value)) {
    ElMessage.warning("该诊断结果已存在");
    return;
  }
  const list = props.tables.map((t) =>
    t.key === table.key ? { ...t, rows: [...t.rows, createEmptyRow(value, props.outputChannels)] } : t
  );
  emit("update:tables", list);
  addRowDialog.visible = false;
}

function removeRow(modality: ModalityCode, matchValue: string) {
  const table = currentTable(modality);
  if (!table) return;
  ElMessageBox.confirm(`确认删除诊断结果「${matchValue}」及其推荐内容？`, "提示", { type: "warning" }).then(() => {
    const list = props.tables.map((t) =>
      t.key === table.key ? { ...t, rows: t.rows.filter((r) => r.matchValue !== matchValue) } : t
    );
    emit("update:tables", list);
  });
}

function cellKey(colType: RecommendationColumnType) {
  return Number(colType);
}

function readCell(row: RecommendationRow, colType: RecommendationColumnType): RecommendationCell | undefined {
  const key = cellKey(colType);
  return row.cells[key] ?? row.cells[colType as number];
}

function ensureCell(row: RecommendationRow, colType: RecommendationColumnType): RecommendationCell {
  const key = cellKey(colType);
  const existing = readCell(row, colType);
  if (!existing) {
    row.cells[key] = emptyCell();
  } else if (!row.cells[key]) {
    // 历史数据可能用字符串 key 存过，统一落到数字 key
    row.cells[key] = existing;
  }
  if (!row.cells[key].productPool) row.cells[key].productPool = [];
  if (!row.cells[key].pickPolicy) row.cells[key].pickPolicy = defaultPickPolicy();
  return row.cells[key];
}

function patchCell(
  table: RecommendationTable,
  matchValue: string,
  colType: RecommendationColumnType,
  patch: (cell: RecommendationCell) => RecommendationCell
) {
  const key = cellKey(colType);
  const list = props.tables.map((t) => {
    if (t.key !== table.key) return t;
    return {
      ...t,
      rows: t.rows.map((row) => {
        if (row.matchValue !== matchValue) return row;
        const base = ensureCell(row, key);
        const current = { ...base, productPool: [...(base.productPool ?? [])] };
        return {
          ...row,
          cells: {
            ...row.cells,
            [key]: patch(current),
          },
        };
      }),
    };
  });
  emit("update:tables", list);
}

function openContentCell(table: RecommendationTable, row: RecommendationRow, colType: RecommendationColumnType) {
  const cell = readCell(row, colType) ?? emptyCell();
  contentDrawer.mode = "content";
  contentDrawer.tableKey = table.key;
  contentDrawer.matchValue = row.matchValue;
  contentDrawer.colType = cellKey(colType);
  contentDrawer.productIndex = -1;
  contentDrawer.title = `${row.matchValue} · ${matrixColumnLabels.value[cellKey(colType)]}`;
  contentDrawer.contentTitle = cell.title ?? "";
  contentDrawer.contentHtml = cell.content ?? "";
  contentDrawer.visible = true;
}

function addProduct(table: RecommendationTable, row: RecommendationRow, colType: RecommendationColumnType) {
  if (!quotaReady.value) {
    ElMessage.warning(quotaHint.value);
    return;
  }
  const pool = readCell(row, colType)?.productPool ?? [];
  if (pool.length >= maxPoolSize.value) {
    ElMessage.warning(`该诊断结果最多配置 ${maxPoolSize.value} 个产品（收费包上限）`);
    return;
  }
  contentDrawer.mode = "product-item";
  contentDrawer.tableKey = table.key;
  contentDrawer.matchValue = row.matchValue;
  contentDrawer.colType = cellKey(colType);
  contentDrawer.productIndex = -1;
  contentDrawer.title = `${row.matchValue} · 添加产品`;
  contentDrawer.productItem = {
    id: crypto.randomUUID?.() || String(Date.now()),
    title: "",
    content: "",
    relatedMaterialId: null,
    weight: 1,
  };
  contentDrawer.visible = true;
}

function editProduct(table: RecommendationTable, row: RecommendationRow, colType: RecommendationColumnType, index: number) {
  const item = readCell(row, colType)?.productPool?.[index];
  if (!item) return;
  contentDrawer.mode = "product-item";
  contentDrawer.tableKey = table.key;
  contentDrawer.matchValue = row.matchValue;
  contentDrawer.colType = cellKey(colType);
  contentDrawer.productIndex = index;
  contentDrawer.title = `${row.matchValue} · 编辑产品`;
  contentDrawer.productItem = { ...item };
  contentDrawer.visible = true;
}

function removeProduct(table: RecommendationTable, row: RecommendationRow, colType: RecommendationColumnType, index: number) {
  patchCell(table, row.matchValue, colType, (cell) => {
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

function editPickPolicy(table: RecommendationTable, row: RecommendationRow, colType: RecommendationColumnType) {
  const cell = readCell(row, colType) ?? emptyCell();
  contentDrawer.mode = "pick-policy";
  contentDrawer.tableKey = table.key;
  contentDrawer.matchValue = row.matchValue;
  contentDrawer.colType = cellKey(colType);
  contentDrawer.title = `${row.matchValue} · 抽样设置`;
  contentDrawer.pickPolicy = { ...(cell.pickPolicy ?? defaultPickPolicy()) };
  contentDrawer.visible = true;
}

function onContentSaved(payload: { title: string; content: string }) {
  const table = props.tables.find((t) => t.key === contentDrawer.tableKey);
  if (!table) return;
  patchCell(table, contentDrawer.matchValue, contentDrawer.colType, (cell) => ({
    ...cell,
    title: payload.title,
    content: payload.content,
  }));
}

function onProductSaved(item: RegulationProductPoolItemDto) {
  const table = props.tables.find((t) => t.key === contentDrawer.tableKey);
  if (!table) return;
  patchCell(table, contentDrawer.matchValue, contentDrawer.colType, (cell) => {
    const pool = [...(cell.productPool ?? [])];
    if (contentDrawer.productIndex >= 0 && contentDrawer.productIndex < pool.length) {
      pool[contentDrawer.productIndex] = item;
    } else {
      if (pool.length >= maxPoolSize.value) {
        ElMessage.warning(`该诊断结果最多配置 ${maxPoolSize.value} 个产品`);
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
  const table = props.tables.find((t) => t.key === contentDrawer.tableKey);
  if (!table) return;
  patchCell(table, contentDrawer.matchValue, contentDrawer.colType, (cell) => {
    const poolLen = cell.productPool?.length ?? 0;
    const pickCount = poolLen > 0 ? Math.min(policy.pickCount, poolLen) : policy.pickCount;
    return { ...cell, pickPolicy: { ...policy, pickCount } };
  });
}

defineExpose({ getModalityLabel });
</script>

<style scoped>
.mb-12px {
  margin-bottom: 12px;
}
.ml-8px {
  margin-left: 8px;
}
.matrix-panel__head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
}
.matrix-panel__title {
  margin: 0;
  font-size: 16px;
}
.matrix-panel__sub {
  margin: 4px 0 0;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
.matrix-panel__channels {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
  align-items: center;
  margin-top: 8px;
}
.matrix-panel__channels-label {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.matrix-panel__guide :deep(strong) {
  font-weight: 600;
}
.matrix-panel__guide-warn {
  display: block;
  margin-top: 6px;
  color: var(--el-color-warning);
  font-size: 12px;
}
.matrix-panel__empty-hint {
  margin: 0 0 12px;
  max-width: 420px;
  font-size: 13px;
  color: var(--el-text-color-secondary);
  text-align: center;
}
.matrix-panel__actions {
  display: flex;
  flex-shrink: 0;
  gap: 12px;
  align-items: center;
}
.matrix-panel__enable {
  display: flex;
  gap: 6px;
  align-items: center;
  margin-right: 4px;
}
.matrix-panel__enable-label {
  font-size: 13px;
  color: var(--el-text-color-regular);
}
.table-toolbar {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
  margin-bottom: 12px;
}
.table-toolbar__label {
  font-size: 14px;
  color: var(--el-text-color-regular);
}
.table-hint {
  margin-bottom: 10px;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
.matrix-table {
  margin-bottom: 8px;
}
.matrix-cell {
  min-height: 36px;
  padding: 6px 4px;
  cursor: pointer;
  border-radius: 4px;
}
.matrix-cell:hover {
  background: var(--el-fill-color-light);
}
.matrix-cell__pool {
  display: block;
  margin-top: 4px;
  font-size: 12px;
  color: var(--el-color-primary);
}
.matrix-cell__title {
  display: block;
  margin-top: 4px;
  font-size: 12px;
  color: var(--el-text-color-regular);
}
.matrix-cell__empty {
  font-size: 12px;
  color: var(--el-text-color-placeholder);
}
.form-tip {
  margin: 0;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
</style>
