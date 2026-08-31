<template>
  <div v-if="rule" class="rule-editor">
    <div class="rule-editor__header">
      <div>
        <h4 class="rule-editor__title">{{ rule.name || rule.code || "未命名规则" }}</h4>
        <p class="rule-editor__hint">{{ scenarioHint }}</p>
      </div>
      <el-button type="danger" link @click="emit('remove')">删除规则</el-button>
    </div>

    <el-form label-width="96px" class="rule-editor__form">
      <el-row :gutter="12">
        <el-col :span="8">
          <el-form-item label="规则编码">
            <el-input v-model="rule.code" placeholder="如 R-PULSE-01" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="规则名称">
            <el-input v-model="rule.name" placeholder="如 细脉推荐" />
          </el-form-item>
        </el-col>
        <el-col :span="4">
          <el-form-item label="优先级">
            <el-input-number v-model="rule.priority" :min="1" :max="9999" style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="4">
          <el-form-item label="条件组合">
            <el-select v-model="rule.matchMode" style="width: 100%">
              <el-option v-for="o in RegulationMatchRuleModeOptions" :key="o.value" :value="o.value" :label="o.label" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>

    <div class="rule-section">
      <div class="rule-section__head">
        <span>匹配条件</span>
        <div class="rule-section__actions">
          <el-dropdown v-if="quickDimensionOptions.length" trigger="click" @command="addQuickCondition">
            <el-button type="primary" link>+ 从推荐维度添加</el-button>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item v-for="d in quickDimensionOptions" :key="d.code" :command="d.code">
                  {{ d.name }}（{{ d.code }}）
                </el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
          <el-button type="primary" link @click="addBlankCondition">+ 自定义条件</el-button>
        </div>
      </div>

      <el-empty v-if="!rule.conditions.length" description="请添加至少一条匹配条件" :image-size="64" />

      <div v-for="(cond, ci) in rule.conditions" :key="ci" class="condition-card">
        <div class="condition-card__head">
          <span>条件 {{ ci + 1 }}</span>
          <el-button type="danger" link @click="rule.conditions.splice(ci, 1)">移除</el-button>
        </div>

        <el-row :gutter="12">
          <el-col :span="8">
            <el-form-item label="匹配维度" label-width="80px">
              <el-select
                v-model="cond.dimensionCode"
                filterable
                placeholder="选择维度"
                style="width: 100%"
                @change="onDimensionChange(cond)"
              >
                <el-option-group v-for="group in dimensionGroups" :key="group.label" :label="group.label">
                  <el-option
                    v-for="d in group.items"
                    :key="d.code"
                    :value="d.code"
                    :label="`${d.name} (${d.code})`"
                  />
                </el-option-group>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="运算符" label-width="64px">
              <el-select v-model="cond.operator" style="width: 100%">
                <el-option v-for="o in RegulationConditionOperatorOptions" :key="o.value" :value="o.value" :label="o.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col v-if="showHandScope" :span="5">
            <el-form-item label="左右手" label-width="64px">
              <el-select v-model="cond.handScope" style="width: 100%">
                <el-option v-for="o in PulseHandScopeOptions" :key="o.value" :value="o.value" :label="o.label" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item label="匹配值" label-width="80px">
          <div class="value-picker">
            <el-check-tag
              v-for="v in getDimensionValueOptions(cond.dimensionCode)"
              :key="v"
              :checked="cond.values.includes(v)"
              class="value-picker__tag"
              @change="toggleValue(cond, v)"
            >
              {{ v }}
            </el-check-tag>
            <el-select
              v-model="cond.values"
              multiple
              filterable
              allow-create
              default-first-option
              placeholder="可点选上方标签，或手动输入"
              style="width: 100%; margin-top: 8px"
            >
              <el-option v-for="v in getDimensionValueOptions(cond.dimensionCode)" :key="v" :value="v" :label="v" />
            </el-select>
          </div>
        </el-form-item>
      </div>
    </div>

    <div class="rule-section">
      <div class="rule-section__head">
        <div>
          <span>推荐内容（按维度取值）</span>
          <p class="rule-section__sub">每条输出绑定一个「匹配维度 + 取值」；输出类型仅可选已在「输出维度」配置的列。</p>
        </div>
        <div class="rule-section__actions">
          <el-button type="primary" link @click="syncOutputsFromConditions">从匹配条件生成</el-button>
          <el-button type="primary" link @click="openAddOutputDialog">+ 手动添加</el-button>
        </div>
      </div>

      <el-empty v-if="!rule.outputs.length" description="请先配置匹配条件，再「从匹配条件生成」推荐位" :image-size="64" />
      <el-alert
        v-else-if="!outputTypeOptions.length"
        title="当前方案未解析到输出维度，请先在「输出维度」维护"
        type="warning"
        :closable="false"
        show-icon
        class="mb-12px"
      />

      <div v-for="(output, oi) in rule.outputs" :key="oi" class="output-card">
        <div class="output-card__head">
          <div class="output-card__tags">
            <el-tag v-if="output.dimensionCode" type="success">{{ formatDimensionLabel(output.dimensionCode) }}</el-tag>
            <el-tag v-if="output.matchValue" type="warning">{{ output.matchValue }}</el-tag>
            <el-tag v-if="!output.dimensionCode && !output.matchValue" type="info">未绑定维度</el-tag>
          </div>
          <el-button type="danger" link @click="rule.outputs.splice(oi, 1)">删除</el-button>
        </div>

        <el-row :gutter="12" class="mb-8px">
          <el-col :span="8">
            <el-form-item label="输出类型" label-width="80px">
              <el-select v-model="output.itemType" style="width: 100%" :disabled="!outputTypeOptions.length">
                <el-option v-for="o in outputTypeOptions" :key="o.value" :value="o.value" :label="o.label" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item label="标题" label-width="48px">
              <el-input v-model="output.title" placeholder="推荐标题（可选）" />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="排序" label-width="48px">
              <el-input-number v-model="output.sortNo" :min="0" style="width: 100%" />
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item label="图文内容" label-width="80px">
          <WangEditor v-model="output.content" height="260px" />
        </el-form-item>
      </div>
    </div>

    <el-dialog v-model="addOutputDialog.visible" title="添加推荐内容" width="520px" append-to-body>
      <el-form label-width="96px">
        <el-form-item label="匹配维度">
          <el-select v-model="addOutputDialog.dimensionCode" filterable style="width: 100%" @change="addOutputDialog.matchValue = ''">
            <el-option
              v-for="d in conditionDimensions"
              :key="d.code"
              :value="d.code"
              :label="`${d.name} (${d.code})`"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="维度取值">
          <el-select v-model="addOutputDialog.matchValue" filterable allow-create style="width: 100%">
            <el-option
              v-for="v in getDimensionValueOptions(addOutputDialog.dimensionCode)"
              :key="v"
              :value="v"
              :label="v"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="输出类型">
          <el-select v-model="addOutputDialog.itemType" style="width: 100%" :disabled="!outputTypeOptions.length">
            <el-option v-for="o in outputTypeOptions" :key="o.value" :value="o.value" :label="o.label" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="addOutputDialog.visible = false">取消</el-button>
        <el-button type="primary" @click="confirmAddOutput">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import WangEditor from "@/components/WangEditor/index.vue";
import type {
  DiagnosisMatchDimensionDto,
  RegulationMatchConditionDto,
  RegulationMatchRuleBundleSaveDto,
  RegulationRuleOutputBundleSaveDto,
  RegulationStrategyDto,
} from "@/api/customer/types";
import {
  PulseHandScope,
  PulseHandScopeOptions,
  RegulationConditionOperator,
  RegulationConditionOperatorOptions,
  RegulationMatchRuleMode,
  RegulationMatchRuleModeOptions,
  RegulationPipelineType,
  RegulationTemplateItemType,
} from "@/api/customer/types";
import {
  filterDimensionsByStrategy,
  getSuggestedDimensionCodes,
} from "../constants/strategyConfig";
import { columnLabels, columnTypes, type OutputChannelConfig } from "../constants/recommendationMatrix";

const props = defineProps<{
  rule: RegulationMatchRuleBundleSaveDto | null;
  strategy: RegulationStrategyDto;
  dimensionList: DiagnosisMatchDimensionDto[];
  dimensionItemsMap: Record<string, string[]>;
  dimensionItemIdMap: Record<string, Record<string, number>>;
  outputChannels: OutputChannelConfig[];
}>();

const emit = defineEmits<{
  remove: [];
}>();

const outputTypeOptions = computed(() => {
  const types = columnTypes(props.outputChannels);
  const labels = columnLabels(props.outputChannels);
  return types.map((value) => ({ value, label: labels[value] || String(value) }));
});

const defaultOutputItemType = computed(
  () => outputTypeOptions.value[0]?.value ?? RegulationTemplateItemType.Product
);

const addOutputDialog = reactive({
  visible: false,
  dimensionCode: "",
  matchValue: "",
  itemType: RegulationTemplateItemType.Product,
});

const modalityLabels: Record<string, string> = {
  tongue: "舌诊",
  face: "面诊",
  pulse: "脉诊",
  other: "其他",
};

const scenarioHint = computed(() => {
  const p = props.strategy.pipelineType;
  if (p === RegulationPipelineType.LlmConstitutionFromPulse) {
    return "规则条件可匹配推导维度；推荐内容请绑定到具体维度取值（如体质、脉象）";
  }
  if (p === RegulationPipelineType.Composite) {
    return "可跨舌/面/脉配置条件；每条推荐内容需绑定到某一维度的具体取值";
  }
  if (p === RegulationPipelineType.PulsePatternMatch || p === RegulationPipelineType.PulseOrganMatch) {
    return "脉诊规则请配置左右手；推荐内容按脉象等维度取值分别配置图文";
  }
  return "先配匹配条件，再为每个维度取值配置图文推荐内容";
});

const filteredDimensions = computed(() =>
  filterDimensionsByStrategy(
    props.dimensionList,
    props.strategy.capabilityConfig?.modalities ?? [],
    props.strategy.pipelineType
  )
);

const dimensionGroups = computed(() => {
  const map = new Map<string, DiagnosisMatchDimensionDto[]>();
  for (const dim of filteredDimensions.value) {
    const key = dim.modality || "other";
    if (!map.has(key)) map.set(key, []);
    map.get(key)!.push(dim);
  }
  return Array.from(map.entries()).map(([modality, items]) => ({
    label: modalityLabels[modality] || modality,
    items,
  }));
});

const conditionDimensions = computed(() => {
  const codes = new Set(props.rule?.conditions.map((c) => c.dimensionCode).filter(Boolean));
  return filteredDimensions.value.filter((d) => codes.has(d.code));
});

const quickDimensionOptions = computed(() => {
  const codes = getSuggestedDimensionCodes(
    props.strategy.capabilityConfig?.modalities ?? [],
    props.strategy.pipelineType
  );
  if (!codes.length) return filteredDimensions.value.slice(0, 8);
  const picked = codes
    .map((code) => filteredDimensions.value.find((d) => d.code === code))
    .filter(Boolean) as DiagnosisMatchDimensionDto[];
  return picked.length ? picked : filteredDimensions.value.slice(0, 6);
});

const showHandScope = computed(() => {
  const p = props.strategy.pipelineType;
  return (
    p === RegulationPipelineType.PulsePatternMatch ||
    p === RegulationPipelineType.PulseOrganMatch ||
    p === RegulationPipelineType.LlmConstitutionFromPulse
  );
});

function getDimensionValueOptions(code: string) {
  return props.dimensionItemsMap[code] || [];
}

function formatDimensionLabel(code: string) {
  const dim = props.dimensionList.find((d) => d.code === code);
  return dim ? `${dim.name} (${code})` : code;
}

function onDimensionChange(cond: RegulationMatchConditionDto) {
  const dim = props.dimensionList.find((d) => d.code === cond.dimensionCode);
  cond.modality = dim?.modality || "";
}

function defaultCondition(dimensionCode = ""): RegulationMatchConditionDto {
  const cond: RegulationMatchConditionDto = {
    dimensionCode,
    modality: "",
    operator: RegulationConditionOperator.In,
    values: [],
    handScope: PulseHandScope.Any,
  };
  if (dimensionCode) onDimensionChange(cond);
  return cond;
}

function defaultOutput(partial?: Partial<RegulationRuleOutputBundleSaveDto>): RegulationRuleOutputBundleSaveDto {
  return {
    itemType: defaultOutputItemType.value,
    title: "",
    content: "",
    presetJson: "",
    relatedMaterialId: null,
    dimensionCode: "",
    matchValue: "",
    dimensionItemId: null,
    sortNo: props.rule?.outputs.length ?? 0,
    status: true,
    ...partial,
  };
}

function outputKey(output: RegulationRuleOutputBundleSaveDto) {
  return `${output.dimensionCode}::${output.matchValue}`;
}

function resolveDimensionItemId(dimensionCode: string, matchValue: string) {
  return props.dimensionItemIdMap[dimensionCode]?.[matchValue] ?? null;
}

function addBlankCondition() {
  props.rule?.conditions.push(defaultCondition());
}

function addQuickCondition(code: string) {
  props.rule?.conditions.push(defaultCondition(code));
}

function toggleValue(cond: RegulationMatchConditionDto, value: string) {
  const idx = cond.values.indexOf(value);
  if (idx >= 0) cond.values.splice(idx, 1);
  else cond.values.push(value);
}

function syncOutputsFromConditions() {
  if (!props.rule) return;
  const slots: RegulationRuleOutputBundleSaveDto[] = [];
  let sortNo = 0;
  for (const cond of props.rule.conditions) {
    if (!cond.dimensionCode) continue;
    const values = cond.values.filter((v) => v.trim());
    if (!values.length) continue;
    for (const matchValue of values) {
      slots.push(
        defaultOutput({
          dimensionCode: cond.dimensionCode,
          matchValue,
          dimensionItemId: resolveDimensionItemId(cond.dimensionCode, matchValue),
          sortNo: sortNo++,
        })
      );
    }
  }
  if (!slots.length) {
    ElMessage.warning("请先在匹配条件中选择维度和取值");
    return;
  }
  const existing = new Map(props.rule.outputs.map((o) => [outputKey(o), o]));
  props.rule.outputs = slots.map((slot) => {
    const prev = existing.get(outputKey(slot));
    return prev
      ? { ...prev, dimensionCode: slot.dimensionCode, matchValue: slot.matchValue, sortNo: slot.sortNo }
      : slot;
  });
  ElMessage.success(`已生成 ${props.rule.outputs.length} 条推荐位，请填写图文内容`);
}

function openAddOutputDialog() {
  const first = conditionDimensions.value[0];
  addOutputDialog.dimensionCode = first?.code ?? "";
  addOutputDialog.matchValue = "";
  addOutputDialog.itemType = defaultOutputItemType.value;
  addOutputDialog.visible = true;
}

function confirmAddOutput() {
  if (!props.rule) return;
  if (!addOutputDialog.dimensionCode || !addOutputDialog.matchValue) {
    ElMessage.warning("请选择维度与取值");
    return;
  }
  const dup = props.rule.outputs.some(
    (o) => o.dimensionCode === addOutputDialog.dimensionCode && o.matchValue === addOutputDialog.matchValue
  );
  if (dup) {
    ElMessage.warning("该维度取值已存在推荐内容");
    return;
  }
  props.rule.outputs.push(
    defaultOutput({
      dimensionCode: addOutputDialog.dimensionCode,
      matchValue: addOutputDialog.matchValue,
      dimensionItemId: resolveDimensionItemId(addOutputDialog.dimensionCode, addOutputDialog.matchValue),
      itemType: addOutputDialog.itemType,
      sortNo: props.rule.outputs.length,
    })
  );
  addOutputDialog.visible = false;
}
</script>

<style scoped>
.rule-editor__header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  margin-bottom: 12px;
}
.rule-editor__title {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
}
.rule-editor__hint {
  margin: 4px 0 0;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
.rule-section {
  margin-top: 16px;
}
.rule-section__head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  margin-bottom: 10px;
  font-weight: 600;
}
.rule-section__sub {
  margin: 4px 0 0;
  font-size: 12px;
  font-weight: normal;
  color: var(--el-text-color-secondary);
}
.rule-section__actions {
  display: flex;
  flex-shrink: 0;
  gap: 8px;
}
.condition-card,
.output-card {
  padding: 12px;
  margin-bottom: 10px;
  background: var(--el-fill-color-lighter);
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
}
.condition-card__head,
.output-card__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 8px;
  font-size: 13px;
  font-weight: 500;
}
.output-card__tags {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
}
.value-picker__tag {
  margin: 0 6px 6px 0;
}
.mb-8px {
  margin-bottom: 8px;
}
</style>
