import type { DiagnosisMatchDimensionDto } from "@/api/customer/types";
import { ModalityCombinationMode, PulseHandScope, RegulationPipelineType } from "@/api/customer/types";

export type ModalityCode = "tongue" | "face" | "pulse";
export type FlowStepKind = "modality" | "process" | "match" | "output";

export interface PipelineFlowStep {
  label: string;
  kind: FlowStepKind;
}

export interface ModalityOption {
  code: ModalityCode;
  label: string;
  description: string;
}

export interface PipelineOption {
  pipelineType: RegulationPipelineType;
  title: string;
  subtitle: string;
  /** 中间处理步骤标签（不含采集与输出） */
  processLabel: string;
  requiresPulse?: boolean;
  requiresMultiModality?: boolean;
  excludesPulse?: boolean;
}

export const MODALITY_OPTIONS: ModalityOption[] = [
  { code: "tongue", label: "舌诊", description: "苔色、舌形、舌下等舌象维度" },
  { code: "face", label: "面诊", description: "面色、光泽、分区等面象维度" },
  { code: "pulse", label: "脉诊", description: "脉象、脏腑、左右手等脉诊维度" },
];

export const PIPELINE_OPTIONS: PipelineOption[] = [
  {
    pipelineType: RegulationPipelineType.DirectMatch,
    title: "直接维度匹配",
    subtitle: "诊测结果按维度取值，直接命中规则",
    processLabel: "提取维度特征",
    excludesPulse: true,
  },
  {
    pipelineType: RegulationPipelineType.PulsePatternMatch,
    title: "脉象匹配",
    subtitle: "按脉象（可多值、分左右手）直接匹配规则",
    processLabel: "脉象结构化",
    requiresPulse: true,
  },
  {
    pipelineType: RegulationPipelineType.PulseOrganMatch,
    title: "脉象 → 脏腑匹配",
    subtitle: "由脉象映射脏腑倾向，再按脏腑维度匹配",
    processLabel: "脏腑映射",
    requiresPulse: true,
  },
  {
    pipelineType: RegulationPipelineType.LlmConstitutionFromPulse,
    title: "脉象 → LLM → 体质匹配",
    subtitle: "大模型从脉象推导体质，规则匹配推导结果",
    processLabel: "LLM 推体质",
    requiresPulse: true,
  },
  {
    pipelineType: RegulationPipelineType.Composite,
    title: "多维度组合匹配",
    subtitle: "跨模态多条件 AND/OR 组合，适合任意模态组合",
    processLabel: "FactBag 汇总",
    requiresMultiModality: true,
  },
];

const MODALITY_LABEL: Record<string, string> = { tongue: "舌诊", face: "面诊", pulse: "脉诊" };

export function normalizeModalities(modalities: string[] = []): ModalityCode[] {
  const allowed: ModalityCode[] = ["tongue", "face", "pulse"];
  return [...new Set(modalities.filter((m): m is ModalityCode => allowed.includes(m as ModalityCode)))];
}

export function formatModalityList(modalities: string[] = []) {
  const list = normalizeModalities(modalities);
  if (!list.length) return "-";
  return list.map((m) => MODALITY_LABEL[m] || m).join(" + ");
}

export function getPipelineLabel(pipelineType: RegulationPipelineType) {
  return PIPELINE_OPTIONS.find((p) => p.pipelineType === pipelineType)?.title ?? "未知链路";
}

export function buildStrategySummary(modalities: string[], pipelineType: RegulationPipelineType) {
  return `${formatModalityList(modalities)} · ${getPipelineLabel(pipelineType)}`;
}

export function getAvailablePipelines(modalities: string[]): PipelineOption[] {
  const mods = normalizeModalities(modalities);
  const hasPulse = mods.includes("pulse");
  const hasNonPulse = mods.some((m) => m !== "pulse");
  const isMulti = mods.length > 1;

  return PIPELINE_OPTIONS.filter((p) => {
    if (mods.length === 0) return false;
    if (p.requiresMultiModality && !isMulti) return false;

    switch (p.pipelineType) {
      case RegulationPipelineType.DirectMatch:
        return !hasPulse;
      case RegulationPipelineType.PulsePatternMatch:
      case RegulationPipelineType.PulseOrganMatch:
        return hasPulse && !hasNonPulse;
      case RegulationPipelineType.LlmConstitutionFromPulse:
        return hasPulse;
      case RegulationPipelineType.Composite:
        return isMulti;
      default:
        return true;
    }
  });
}

export function suggestCombinationMode(modalities: string[]): ModalityCombinationMode {
  return normalizeModalities(modalities).length <= 1 ? ModalityCombinationMode.Single : ModalityCombinationMode.Any;
}

export function buildFlowSteps(modalities: string[], pipelineType: RegulationPipelineType): PipelineFlowStep[] {
  const mods = normalizeModalities(modalities);
  const collectLabel =
    mods.length === 0
      ? "诊测采集"
      : mods.length === 1
        ? `${MODALITY_LABEL[mods[0]]}采集`
        : mods.map((m) => MODALITY_LABEL[m]).join(" + ") + "采集";

  const pipeline = PIPELINE_OPTIONS.find((p) => p.pipelineType === pipelineType);
  const processLabel = pipeline?.processLabel ?? "特征处理";

  return [
    { label: collectLabel, kind: "modality" },
    { label: processLabel, kind: "process" },
    { label: "规则匹配", kind: "match" },
    { label: "推荐输出", kind: "output" },
  ];
}

export function filterDimensionsByStrategy(
  dimensions: DiagnosisMatchDimensionDto[],
  modalities: string[],
  pipelineType: RegulationPipelineType
) {
  const mods = normalizeModalities(modalities);
  const modSet = new Set(mods);

  return dimensions.filter((dim) => {
    if (dim.modality && modSet.has(dim.modality as ModalityCode)) return true;
    if (pipelineType === RegulationPipelineType.LlmConstitutionFromPulse) {
      return dim.code.includes("constitution") || dim.valueSource === 2;
    }
    if (mods.includes("pulse") && (dim.modality === "pulse" || dim.code.includes("pulse"))) return true;
    return false;
  });
}

export function getSuggestedDimensionCodes(modalities: string[], pipelineType: RegulationPipelineType): string[] {
  const mods = normalizeModalities(modalities);
  if (pipelineType === RegulationPipelineType.LlmConstitutionFromPulse) return ["constitution_derived"];
  if (pipelineType === RegulationPipelineType.PulsePatternMatch) return ["pulse_pattern"];
  if (pipelineType === RegulationPipelineType.PulseOrganMatch) return ["pulse_organ"];
  const codes: string[] = [];
  if (mods.includes("tongue")) codes.push("coating_color", "constitution");
  if (mods.includes("face")) codes.push("complexion", "face_color");
  if (mods.includes("pulse")) codes.push("pulse_pattern");
  return codes;
}

export function ensureValidPipeline(modalities: string[], pipelineType: RegulationPipelineType): RegulationPipelineType {
  const available = getAvailablePipelines(modalities);
  if (available.some((p) => p.pipelineType === pipelineType)) return pipelineType;
  return available[0]?.pipelineType ?? RegulationPipelineType.DirectMatch;
}

export function defaultLlmConfigForPipeline(pipelineType: RegulationPipelineType) {
  if (pipelineType !== RegulationPipelineType.LlmConstitutionFromPulse) return null;
  return {
    inputDimensions: ["pulse_pattern"],
    outputDimensionCode: "constitution_derived",
    handScope: PulseHandScope.Any,
    llmProfileCode: null,
  };
}
