<template>
  <el-drawer v-model="visible" :title="drawerTitle" size="720px" append-to-body destroy-on-close @closed="emit('closed')">
    <el-alert
      v-if="mode === 'product-item' && entitlementHint"
      :title="entitlementHint"
      :type="quotaReady ? 'info' : 'warning'"
      :closable="false"
      show-icon
      class="mb-12px"
    />

    <template v-if="mode === 'pick-policy'">
      <el-form label-width="96px">
        <el-form-item label="抽样模式">
          <el-select v-model="policyDraft.mode" style="width: 160px">
            <el-option v-for="m in allowedModeOptions" :key="m.value" :value="m.value" :label="m.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="随机条数">
          <el-input-number v-model="policyDraft.pickCount" :min="1" :max="maxPickCount" />
          <span class="field-hint">运行时从此格产品池中抽 {{ policyDraft.pickCount }} 条（上限 {{ maxPickCount }}）</span>
        </el-form-item>
      </el-form>
    </template>

    <template v-else-if="mode === 'product-item'">
      <el-form label-width="80px">
        <el-form-item label="产品名称" required>
          <el-input v-model="itemDraft.title" placeholder="产品名称" />
        </el-form-item>
        <el-form-item v-if="allowWeight" label="权重">
          <el-input-number v-model="itemDraft.weight" :min="1" :max="999" />
        </el-form-item>
        <el-form-item label="图文内容">
          <WangEditor v-if="visible" v-model="itemDraft.content" height="360px" />
        </el-form-item>
      </el-form>
    </template>

    <template v-else>
      <el-form label-width="80px">
        <el-form-item label="标题">
          <el-input v-model="contentDraft.title" placeholder="推荐标题（可选，设备端展示用）" />
        </el-form-item>
        <el-form-item label="图文内容">
          <WangEditor v-if="visible" v-model="contentDraft.content" height="360px" />
        </el-form-item>
      </el-form>
    </template>

    <template #footer>
      <el-button @click="visible = false">取消</el-button>
      <el-button v-if="mode !== 'pick-policy'" type="danger" plain @click="clearDraft">清空</el-button>
      <el-button type="primary" :disabled="mode === 'product-item' && !quotaReady" @click="confirm">确定</el-button>
    </template>
  </el-drawer>
</template>

<script setup lang="ts">
import WangEditor from "@/components/WangEditor/index.vue";
import type { RegulationEntitlementSpecDto, RegulationPickPolicyDto, RegulationProductPoolItemDto } from "@/api/customer/types";
import { defaultPickPolicy } from "../constants/recommendationMatrix";

export type ContentDrawerMode = "content" | "product-item" | "pick-policy";

const props = withDefaults(
  defineProps<{
    modelValue: boolean;
    title: string;
    mode?: ContentDrawerMode;
    contentTitle?: string;
    contentHtml?: string;
    productItem?: RegulationProductPoolItemDto | null;
    pickPolicy?: RegulationPickPolicyDto | null;
    applyEntitlementQuota?: boolean;
    entitlementScope?: string;
    entitlementSpec?: RegulationEntitlementSpecDto | null;
    hasPaidEntitlement?: boolean;
  }>(),
  {
    mode: "content",
    contentTitle: "",
    contentHtml: "",
    productItem: null,
    pickPolicy: null,
    applyEntitlementQuota: true,
    entitlementScope: "platform",
    entitlementSpec: null,
    hasPaidEntitlement: false,
  }
);

const emit = defineEmits<{
  "update:modelValue": [boolean];
  "save-content": [{ title: string; content: string }];
  "save-product": [RegulationProductPoolItemDto];
  "save-policy": [RegulationPickPolicyDto];
  closed: [];
}>();

const visible = computed({
  get: () => props.modelValue,
  set: (v) => emit("update:modelValue", v),
});

const drawerTitle = computed(() => props.title || "编辑推荐内容");

const quotaReady = computed(
  () => !props.applyEntitlementQuota || (props.hasPaidEntitlement && !!props.entitlementSpec)
);

const maxPickCount = computed(() => props.entitlementSpec?.maxPickCount ?? 1);
const allowWeight = computed(() => props.entitlementSpec?.allowWeight ?? false);

const allowedModeOptions = computed(() => {
  const modes = props.entitlementSpec?.allowedPickModes?.length
    ? props.entitlementSpec.allowedPickModes
    : ["random"];
  const labels: Record<string, string> = { random: "随机", weighted: "权重", rotate: "轮询" };
  return modes.map((m) => ({ value: m, label: labels[m] || m }));
});

const entitlementHint = computed(() => {
  if (!props.applyEntitlementQuota) return "";
  if (quotaReady.value) {
    return `当前权益：每格最多 ${props.entitlementSpec?.maxPoolSizePerCell ?? 1} 个产品，随机最多 ${maxPickCount.value} 条`;
  }
  if (props.entitlementScope === "customer") {
    return "客户专属方案需先购买调理权益，请先在「权益订单」开单。";
  }
  return "请先在「收费包」页启用平台默认 SKU。";
});

const contentDraft = reactive({ title: "", content: "" });
const itemDraft = reactive<RegulationProductPoolItemDto>({
  id: "",
  title: "",
  content: "",
  relatedMaterialId: null,
  weight: 1,
});
const policyDraft = reactive<RegulationPickPolicyDto>(defaultPickPolicy());

watch(
  () => props.modelValue,
  (open) => {
    if (!open) return;
    if (props.mode === "product-item") {
      itemDraft.id = props.productItem?.id || crypto.randomUUID?.() || String(Date.now());
      itemDraft.title = props.productItem?.title || "";
      itemDraft.content = props.productItem?.content || "";
      itemDraft.relatedMaterialId = props.productItem?.relatedMaterialId ?? null;
      itemDraft.weight = props.productItem?.weight && props.productItem.weight > 0 ? props.productItem.weight : 1;
    } else if (props.mode === "pick-policy") {
      Object.assign(policyDraft, props.pickPolicy ?? defaultPickPolicy());
      if (policyDraft.pickCount > maxPickCount.value) policyDraft.pickCount = maxPickCount.value;
    } else {
      contentDraft.title = props.contentTitle || "";
      contentDraft.content = props.contentHtml || "";
    }
  }
);

function clearDraft() {
  if (props.mode === "product-item") {
    itemDraft.title = "";
    itemDraft.content = "";
    itemDraft.weight = 1;
  } else {
    contentDraft.title = "";
    contentDraft.content = "";
  }
}

function confirm() {
  if (props.mode === "pick-policy") {
    if (policyDraft.pickCount > maxPickCount.value) {
      ElMessage.warning(`随机条数不能超过 ${maxPickCount.value}`);
      return;
    }
    emit("save-policy", { ...policyDraft });
  } else if (props.mode === "product-item") {
    if (!quotaReady.value) {
      ElMessage.warning(entitlementHint.value || "请先配置权益");
      return;
    }
    if (!itemDraft.title.trim() && !itemDraft.content.trim()) {
      ElMessage.warning("请填写产品名称或图文内容");
      return;
    }
    emit("save-product", {
      ...itemDraft,
      title: itemDraft.title.trim(),
      weight: itemDraft.weight > 0 ? itemDraft.weight : 1,
    });
  } else {
    emit("save-content", { title: contentDraft.title, content: contentDraft.content });
  }
  visible.value = false;
}
</script>

<style scoped>
.mb-12px {
  margin-bottom: 12px;
}
.field-hint {
  margin-left: 8px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
</style>
