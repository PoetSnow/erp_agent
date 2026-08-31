<template>
  <ManufacturingMaterialReturn />
</template>

<script setup lang="ts">
/** 兼容旧菜单路径 supplychain/materialReturn/index */
import ManufacturingMaterialReturn from "@/views/manufacturing/materialReturn/index.vue";

defineOptions({ name: "SupplyChainMaterialReturn", inheritAttrs: false });
</script>
