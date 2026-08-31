<template>
  <BomManage :bom-type="BomType.SalesKit" bom-label="销售套装" />
</template>

<script setup lang="ts">
defineOptions({ name: "ProductSalesBom", inheritAttrs: false });

import BomManage from "../components/BomManage.vue";
import { BomType } from "@/api/product/types";
</script>
