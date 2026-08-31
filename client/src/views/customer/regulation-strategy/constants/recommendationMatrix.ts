import type {
  DiagnosisMatchDimensionDto,
  RegulationMatchConditionDto,
  RegulationMatchRuleBundleSaveDto,
  RegulationOutputPresetDto,
  RegulationPickPolicyDto,
  RegulationProductPoolItemDto,
  RegulationRuleOutputBundleSaveDto,
  RegulationStrategyDto,
} from "@/api/customer/types";
import {
  ModalityCombinationMode,
  PulseHandScope,
  RegulationConditionOperator,
  RegulationMatchRuleMode,
  RegulationPipelineType,
  RegulationTemplateItemType,
} from "@/api/customer/types";
import {
  ensureValidPipeline,
  normalizeModalities,
  suggestCombinationMode,
  type ModalityCode,
} from "./strategyConfig";

/** 平台维护的输出维度（矩阵列）；推荐方案页只读，由 API resolved 注入 */
export interface OutputChannelConfig {
  itemType: number;
  name: string;
  code?: string;
  sortNo?: number;
}

export type RecommendationColumnType = number;

export type RecommendationCells = Record<number, RecommendationCell>;

export interface RecommendationCell {
  title: string;
  content: string;
  outputId?: number | null;
  productPool?: RegulationProductPoolItemDto[];
  pickPolicy?: RegulationPickPolicyDto;
}

export interface RecommendationRow {
  matchValue: string;
  dimensionItemId?: number | null;
  cells: RecommendationCells;
  ruleId?: number | null;
}

export interface RecommendationTable {
  key: string;
  modality: ModalityCode;
  dimensionCode: string;
  dimensionName: string;
  rows: RecommendationRow[];
}

export interface SimpleCombinationCondition {
  dimensionCode: string;
  dimensionName: string;
  modality: string;
  matchValue: string;
}

export interface CombinationRecommendation {
  id: string;
  label: string;
  conditions: SimpleCombinationCondition[];
  cells: RecommendationCells;
  ruleId?: number | null;
  priority: number;
}

export interface RecommendationMatrixState {
  tables: RecommendationTable[];
  combinations: CombinationRecommendation[];
}

const MODALITY_LABEL: Record<string, string> = {
  tongue: "舌诊",
  face: "面诊",
  pulse: "脉诊",
};

export function resolveOutputChannels(channels?: OutputChannelConfig[]): OutputChannelConfig[] {
  if (!channels?.length) return [];
  return [...channels].sort((a, b) => (a.sortNo ?? a.itemType) - (b.sortNo ?? b.itemType));
}

export function columnTypes(channels?: OutputChannelConfig[]): RecommendationColumnType[] {
  return resolveOutputChannels(channels).map((c) => Number(c.itemType));
}

export function columnLabels(channels?: OutputChannelConfig[]): Record<number, string> {
  const map: Record<number, string> = {};
  for (const c of resolveOutputChannels(channels)) {
    map[Number(c.itemType)] = c.name;
  }
  return map;
}

export function tableKey(modality: string, dimensionCode: string) {
  return `${modality}::${dimensionCode}`;
}

export function emptyCell(): RecommendationCell {
  return { title: "", content: "", outputId: null, productPool: [], pickPolicy: defaultPickPolicy() };
}

export function defaultPickPolicy(): RegulationPickPolicyDto {
  return { mode: "random", pickCount: 1 };
}

export function parseOutputPreset(presetJson?: string): RegulationOutputPresetDto {
  if (!presetJson?.trim() || presetJson === "{}") return {};
  try {
    return JSON.parse(presetJson) as RegulationOutputPresetDto;
  } catch {
    return {};
  }
}

function normalizePoolItems(pool?: RegulationProductPoolItemDto[]): RegulationProductPoolItemDto[] {
  return (pool ?? [])
    .map((p) => ({
      id: p.id || crypto.randomUUID?.() || String(Date.now()),
      title: (p.title || "").trim(),
      content: p.content || "",
      relatedMaterialId: p.relatedMaterialId ?? null,
      weight: p.weight && p.weight > 0 ? p.weight : 1,
    }))
    .filter((p) => p.title || stripHtml(p.content));
}

function stripHtml(html?: string) {
  if (!html?.trim()) return "";
  return html.replace(/<[^>]+>/g, " ").replace(/&nbsp;/gi, " ").replace(/\s+/g, " ").trim();
}

export function buildOutputPresetJson(
  dimensionCode: string,
  matchValue: string,
  _dimensionItemId: number | null | undefined,
  cell: RecommendationCell
): string {
  const preset: RegulationOutputPresetDto = {
    dimensionCode,
    matchValue,
    // 不要把雪花 Id 写成 JSON 字符串；后端 long? 无 System.Text.Json 默认读字符串会失败整段丢池。
    // dimensionItemId 已在 output DTO 顶层单独提交，preset 内可省略。
    productPool: normalizePoolItems(cell.productPool),
    pickPolicy: cell.pickPolicy ?? defaultPickPolicy(),
  };
  return JSON.stringify(preset);
}

export function isProductColumn(itemType: RecommendationColumnType) {
  return Number(itemType) === RegulationTemplateItemType.Product;
}

export function emptyCells(channels?: OutputChannelConfig[]): RecommendationCells {
  const cells: RecommendationCells = {};
  for (const type of columnTypes(channels)) {
    cells[Number(type)] = emptyCell();
  }
  return cells;
}

export function cellHasContent(cell: RecommendationCell) {
  const poolCount = normalizePoolItems(cell.productPool).length;
  return Boolean(cell.title?.trim() || stripHtml(cell.content) || poolCount > 0);
}

export function rowHasContent(row: RecommendationRow, channels?: OutputChannelConfig[]) {
  return columnTypes(channels).some((t) => cellHasContent(row.cells[t] ?? emptyCell()));
}

export function combinationHasContent(combo: CombinationRecommendation, channels?: OutputChannelConfig[]) {
  return columnTypes(channels).some((t) => cellHasContent(combo.cells[t] ?? emptyCell()));
}

export function getModalityLabel(modality: string) {
  return MODALITY_LABEL[modality] || modality;
}

const MODALITY_CODE_HINTS: Record<ModalityCode, string[]> = {
  tongue: ["tongue", "coating", "constitution_tongue"],
  face: ["face", "complexion", "constitution_face"],
  pulse: ["pulse", "organ"],
};

export function getDimensionsForModality(
  dimensionList: DiagnosisMatchDimensionDto[],
  modality: ModalityCode
) {
  const direct = dimensionList.filter((d) => d.status !== false && d.modality === modality);
  if (direct.length) return direct;

  const hints = MODALITY_CODE_HINTS[modality] ?? [];
  return dimensionList.filter(
    (d) => d.status !== false && hints.some((h) => d.code.includes(h))
  );
}

export function createEmptyRow(matchValue: string, channels?: OutputChannelConfig[]): RecommendationRow {
  return {
    matchValue,
    dimensionItemId: null,
    cells: emptyCells(channels),
    ruleId: null,
  };
}

export function createTable(
  dimension: DiagnosisMatchDimensionDto,
  dimensionItemsMap: Record<string, string[]>,
  dimensionItemIdMap: Record<string, Record<string, number>>,
  channels?: OutputChannelConfig[],
  modalityOverride?: ModalityCode
): RecommendationTable {
  const modality = modalityOverride ?? ((dimension.modality || "tongue") as ModalityCode);
  const values = dimensionItemsMap[dimension.code] || [];
  return {
    key: tableKey(modality, dimension.code),
    modality,
    dimensionCode: dimension.code,
    dimensionName: dimension.name,
    rows: values.length
      ? values.map((matchValue) => ({
          matchValue,
          dimensionItemId: dimensionItemIdMap[dimension.code]?.[matchValue] ?? null,
          cells: emptyCells(channels),
          ruleId: null,
        }))
      : [],
  };
}

function findDimension(dimensionList: DiagnosisMatchDimensionDto[], code: string) {
  return dimensionList.find((d) => d.code === code);
}

function isCombinationRule(rule: RegulationMatchRuleBundleSaveDto) {
  return rule.conditions.length >= 2 && rule.matchMode === RegulationMatchRuleMode.All;
}

function mergeOutputIntoCells(
  cells: RecommendationCells,
  output: RegulationRuleOutputBundleSaveDto,
  allowedTypes: Set<number>,
  existing?: RecommendationCells
) {
  const type = Number(output.itemType);
  if (!Number.isFinite(type)) return;
  // 输出维度尚未加载时先全部合并；加载后若列被禁用则跳过
  if (allowedTypes.size > 0 && !allowedTypes.has(type)) return;
  const base = existing ?? { ...cells };
  const preset = parseOutputPreset(output.presetJson);
  let productPool = normalizePoolItems(preset.productPool);
  // 兼容：旧数据或 preset 被截断时，用 output 标题/正文还原至少一条产品
  if (!productPool.length && type === RegulationTemplateItemType.Product) {
    if (output.title?.trim() || stripHtml(output.content)) {
      productPool = [
        {
          id: crypto.randomUUID?.() || String(Date.now()),
          title: output.title || "",
          content: output.content || "",
          relatedMaterialId: output.relatedMaterialId ?? null,
          weight: 1,
        },
      ];
    }
  }
  base[type] = {
    title: output.title || "",
    content: output.content || "",
    outputId: output.id ?? null,
    productPool,
    pickPolicy: preset.pickPolicy ?? defaultPickPolicy(),
  };
  return base;
}

function ensureTable(
  state: RecommendationMatrixState,
  dimension: DiagnosisMatchDimensionDto,
  dimensionItemsMap: Record<string, string[]>,
  dimensionItemIdMap: Record<string, Record<string, number>>,
  channels?: OutputChannelConfig[]
) {
  const modality = (dimension.modality || "other") as ModalityCode;
  const key = tableKey(modality, dimension.code);
  let table = state.tables.find((t) => t.key === key);
  if (!table) {
    table = createTable(dimension, dimensionItemsMap, dimensionItemIdMap, channels);
    state.tables.push(table);
  }
  return table;
}

function ensureRow(
  table: RecommendationTable,
  matchValue: string,
  channels?: OutputChannelConfig[],
  dimensionItemId?: number | null
) {
  let row = table.rows.find((r) => r.matchValue === matchValue);
  if (!row) {
    row = {
      matchValue,
      dimensionItemId: dimensionItemId ?? null,
      cells: emptyCells(channels),
      ruleId: null,
    };
    table.rows.push(row);
  }
  return row;
}

export function bundleToMatrix(
  rules: RegulationMatchRuleBundleSaveDto[],
  dimensionList: DiagnosisMatchDimensionDto[],
  dimensionItemsMap: Record<string, string[]>,
  dimensionItemIdMap: Record<string, Record<string, number>>,
  channels?: OutputChannelConfig[]
): RecommendationMatrixState {
  const state: RecommendationMatrixState = { tables: [], combinations: [] };
  const allowedTypes = new Set(columnTypes(channels));

  for (const rule of rules) {
    if (!rule.status) continue;

    if (isCombinationRule(rule)) {
      const cells = emptyCells(channels);
      for (const output of rule.outputs) {
        mergeOutputIntoCells(cells, output, allowedTypes, cells);
      }
      state.combinations.push({
        id: rule.id ? `combo-${rule.id}` : `combo-${state.combinations.length}`,
        label: rule.name || rule.code || "组合推荐",
        conditions: rule.conditions.map((c) => {
          const dim = findDimension(dimensionList, c.dimensionCode);
          return {
            dimensionCode: c.dimensionCode,
            dimensionName: dim?.name || c.dimensionCode,
            modality: c.modality || dim?.modality || "",
            matchValue: c.values[0] || "",
          };
        }),
        cells,
        ruleId: rule.id ?? null,
        priority: rule.priority,
      });
      continue;
    }

    const primaryDimCode =
      rule.conditions[0]?.dimensionCode || rule.outputs.find((o) => o.dimensionCode)?.dimensionCode;
    if (!primaryDimCode) continue;

    const dimension = findDimension(dimensionList, primaryDimCode);
    if (!dimension) continue;

    const table = ensureTable(state, dimension, dimensionItemsMap, dimensionItemIdMap, channels);

    if (rule.outputs.length) {
      for (const output of rule.outputs) {
        const matchValue = output.matchValue || rule.conditions[0]?.values[0];
        if (!matchValue) continue;
        const row = ensureRow(table, matchValue, channels, output.dimensionItemId);
        row.ruleId = rule.id ?? row.ruleId;
        mergeOutputIntoCells(row.cells, output, allowedTypes, row.cells);
      }
    } else if (rule.conditions[0]?.values.length) {
      const matchValue = rule.conditions[0].values[0];
      const row = ensureRow(table, matchValue, channels);
      row.ruleId = rule.id ?? row.ruleId;
    }
  }

  for (const table of state.tables) {
    table.rows.sort((a, b) => a.matchValue.localeCompare(b.matchValue, "zh-CN"));
  }
  state.combinations.sort((a, b) => a.priority - b.priority);

  return state;
}

function getRowCell(row: RecommendationRow | CombinationRecommendation, itemType: RecommendationColumnType): RecommendationCell {
  const key = Number(itemType);
  return row.cells[key] ?? (row.cells as RecommendationCells)[itemType] ?? emptyCell();
}

function buildOutput(
  dimensionCode: string,
  matchValue: string,
  dimensionItemId: number | null | undefined,
  itemType: RecommendationColumnType,
  cell: RecommendationCell,
  sortNo: number,
  existingId?: number | null
): RegulationRuleOutputBundleSaveDto | null {
  if (!cellHasContent(cell)) return null;
  const type = Number(itemType);
  const isProduct = type === RegulationTemplateItemType.Product;
  const pool = normalizePoolItems(cell.productPool);
  const cellForPreset: RecommendationCell = {
    ...cell,
    productPool: pool,
    pickPolicy: cell.pickPolicy ?? defaultPickPolicy(),
  };
  const primary = pool[0];
  return {
    id: existingId ?? cell.outputId ?? null,
    itemType: type,
    title: isProduct && pool.length ? primary?.title || cell.title : cell.title,
    content: isProduct && pool.length ? primary?.content || cell.content : cell.content,
    presetJson: buildOutputPresetJson(dimensionCode, matchValue, dimensionItemId, cellForPreset),
    relatedMaterialId: isProduct && pool.length ? primary?.relatedMaterialId ?? null : null,
    dimensionCode,
    matchValue,
    dimensionItemId: dimensionItemId ?? null,
    sortNo,
    status: true,
  };
}

function buildSimpleRule(
  table: RecommendationTable,
  row: RecommendationRow,
  priority: number,
  dimensionList: DiagnosisMatchDimensionDto[],
  channels?: OutputChannelConfig[]
): RegulationMatchRuleBundleSaveDto | null {
  if (!rowHasContent(row, channels)) return null;

  const dim = findDimension(dimensionList, table.dimensionCode);
  const condition: RegulationMatchConditionDto = {
    dimensionCode: table.dimensionCode,
    modality: dim?.modality || table.modality,
    operator: RegulationConditionOperator.In,
    values: [row.matchValue],
    handScope: PulseHandScope.Any,
  };

  const outputs: RegulationRuleOutputBundleSaveDto[] = [];
  let sortNo = 0;
  for (const type of columnTypes(channels)) {
    const out = buildOutput(
      table.dimensionCode,
      row.matchValue,
      row.dimensionItemId,
      type,
      getRowCell(row, type),
      sortNo++
    );
    if (out) outputs.push(out);
  }
  if (!outputs.length) return null;

  return {
    id: row.ruleId ?? null,
    code: row.ruleId ? "" : `R-${table.dimensionCode}-${row.matchValue}`.slice(0, 32),
    name: `${row.matchValue} · ${table.dimensionName}`,
    priority,
    matchMode: RegulationMatchRuleMode.Any,
    conditions: [condition],
    status: true,
    remark: "",
    outputs,
  };
}

function buildCombinationRule(
  combo: CombinationRecommendation,
  priority: number,
  dimensionList: DiagnosisMatchDimensionDto[],
  channels?: OutputChannelConfig[]
): RegulationMatchRuleBundleSaveDto | null {
  if (!combinationHasContent(combo, channels)) return null;
  if (combo.conditions.length < 2) return null;

  const conditions: RegulationMatchConditionDto[] = combo.conditions.map((c) => ({
    dimensionCode: c.dimensionCode,
    modality: c.modality || findDimension(dimensionList, c.dimensionCode)?.modality || "",
    operator: RegulationConditionOperator.In,
    values: [c.matchValue],
    handScope: PulseHandScope.Any,
  }));

  const primary = combo.conditions[0];
  const outputs: RegulationRuleOutputBundleSaveDto[] = [];
  let sortNo = 0;
  for (const type of columnTypes(channels)) {
    const out = buildOutput(primary.dimensionCode, primary.matchValue, null, type, getRowCell(combo, type), sortNo++);
    if (out) outputs.push(out);
  }
  if (!outputs.length) return null;

  return {
    id: combo.ruleId ?? null,
    code: combo.ruleId ? "" : `R-COMBO-${priority}`,
    name: combo.label || "组合推荐",
    priority,
    matchMode: RegulationMatchRuleMode.All,
    conditions,
    status: true,
    remark: "组合推荐",
    outputs,
  };
}

export function matrixToBundle(
  matrix: RecommendationMatrixState,
  dimensionList: DiagnosisMatchDimensionDto[],
  channels?: OutputChannelConfig[]
): RegulationMatchRuleBundleSaveDto[] {
  const rules: RegulationMatchRuleBundleSaveDto[] = [];
  let priority = 10;

  for (const table of matrix.tables) {
    for (const row of table.rows) {
      const rule = buildSimpleRule(table, row, priority, dimensionList, channels);
      if (rule) {
        rules.push(rule);
        priority += 10;
      }
    }
  }

  for (const combo of matrix.combinations) {
    const rule = buildCombinationRule(combo, priority, dimensionList, channels);
    if (rule) {
      rules.push(rule);
      priority += 10;
    }
  }

  return rules;
}

export function applyInferredPipeline(strategy: RegulationStrategyDto, matrix: RecommendationMatrixState) {
  const modalities = normalizeModalities(strategy.capabilityConfig?.modalities);
  const hasCombination = matrix.combinations.some((c) => combinationHasContent(c));
  const hasMultiTableModalities = new Set(matrix.tables.map((t) => t.modality)).size > 1;
  const hasMultiTable = matrix.tables.length > 1;

  let pipeline = strategy.pipelineType;
  if (modalities.length > 1 || hasCombination || hasMultiTableModalities) {
    pipeline = RegulationPipelineType.Composite;
  } else if (modalities.length === 1 && modalities[0] === "pulse" && !hasMultiTable) {
    pipeline = RegulationPipelineType.PulsePatternMatch;
  } else if (modalities.length === 1) {
    pipeline = RegulationPipelineType.DirectMatch;
  }

  strategy.pipelineType = ensureValidPipeline(modalities, pipeline);
  strategy.capabilityConfig.combinationMode = suggestCombinationMode(modalities);
  if (strategy.pipelineType !== RegulationPipelineType.LlmConstitutionFromPulse) {
    strategy.llmConfig = null;
  }
}

export function buildCombinationLabel(conditions: SimpleCombinationCondition[]) {
  return conditions.map((c) => `${c.dimensionName}=${c.matchValue}`).join(" 且 ");
}
