<template>
  <BomManage :bom-type="BomType.Manufacturing" bom-label="生产配方" />
</template>

<script setup lang="ts">
defineOptions({ name: "ProductManufacturingBom", inheritAttrs: false });

import BomManage from "../components/BomManage.vue";
import { BomType } from "@/api/product/types";
</script>
