import type { RegulationCapabilityConfigDto } from "@/api/customer/types";
import { ModalityCombinationMode } from "@/api/customer/types";
import { MODALITY_OPTIONS, normalizeModalities, type ModalityCode } from "./strategyConfig";

/** 槽位：关闭 / 单独出推荐 / 仅参与组合 */
export type SlotMode = "off" | "standalone" | "composite_member";

export type ModalitySlots = Record<ModalityCode, SlotMode>;

export const SLOT_MODE_OPTIONS: { value: SlotMode; label: string; hint: string }[] = [
  { value: "off", label: "不使用", hint: "不接此诊测" },
  { value: "standalone", label: "单独推荐", hint: "本诊测结论即可出调理/产品" },
  { value: "composite_member", label: "参与组合", hint: "与至少一种其他诊测组合后出一份推荐" },
];

export function defaultSlots(): ModalitySlots {
  return { tongue: "off", face: "off", pulse: "off" };
}

export function slotsFromCapability(config?: RegulationCapabilityConfigDto): ModalitySlots {
  const slots = defaultSlots();
  if (!config) return slots;

  if (config.slots) {
    for (const mod of MODALITY_OPTIONS) {
      const mode = config.slots[mod.code];
      if (mode === "off" || mode === "standalone" || mode === "composite_member") {
        slots[mod.code] = mode;
      }
    }
    return slots;
  }

  const mods = normalizeModalities(config.modalities);
  const required = new Set(normalizeModalities(config.requiredModalities));
  for (const mod of MODALITY_OPTIONS) {
    if (!mods.includes(mod.code)) {
      slots[mod.code] = "off";
    } else if (required.has(mod.code) && required.size >= 2) {
      slots[mod.code] = "composite_member";
    } else {
      slots[mod.code] = "standalone";
    }
  }
  return slots;
}

export function applySlotsToCapability(slots: ModalitySlots, config: RegulationCapabilityConfigDto) {
  const modalities: ModalityCode[] = [];
  const compositeMembers: ModalityCode[] = [];

  for (const mod of MODALITY_OPTIONS) {
    const mode = slots[mod.code];
    if (mode === "standalone" || mode === "composite_member") {
      modalities.push(mod.code);
    }
    if (mode === "composite_member") {
      compositeMembers.push(mod.code);
    }
  }

  config.modalities = modalities;
  config.slots = { ...slots };
  config.outputMode = config.outputMode || "rule_table";

  if (compositeMembers.length >= 2) {
    config.requiredModalities = compositeMembers;
    config.combinationMode = ModalityCombinationMode.All;
  } else if (modalities.length > 1) {
    config.requiredModalities = [];
    config.combinationMode = ModalityCombinationMode.Any;
  } else {
    config.requiredModalities = [];
    config.combinationMode = ModalityCombinationMode.Single;
  }
}

export function validateSlots(slots: ModalitySlots): string | null {
  const active = MODALITY_OPTIONS.filter((m) => slots[m.code] !== "off");
  if (!active.length) {
    return "请至少启用一种诊测（单独推荐或参与组合）";
  }

  const compositeCount = MODALITY_OPTIONS.filter((m) => slots[m.code] === "composite_member").length;
  if (compositeCount === 1) {
    return "「参与组合」至少需要两种诊测，请再选一种或改为「单独推荐」";
  }

  return null;
}

export function formatSlotSummary(slots: ModalitySlots): string {
  return MODALITY_OPTIONS.filter((m) => slots[m.code] !== "off")
    .map((m) => {
      const mode = slots[m.code];
      const suffix = mode === "composite_member" ? "·组合" : "·单独";
      return `${m.label}${suffix}`;
    })
    .join("、");
}

export function standaloneModalities(slots: ModalitySlots): ModalityCode[] {
  return MODALITY_OPTIONS.filter((m) => slots[m.code] === "standalone").map((m) => m.code);
}

export function compositeModalities(slots: ModalitySlots): ModalityCode[] {
  return MODALITY_OPTIONS.filter((m) => slots[m.code] === "composite_member").map((m) => m.code);
}
