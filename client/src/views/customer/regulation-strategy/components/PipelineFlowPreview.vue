<template>
  <div class="pipeline-flow">
    <div v-for="(step, index) in steps" :key="index" class="pipeline-flow__item">
      <div class="pipeline-flow__node" :class="`pipeline-flow__node--${step.kind}`">
        <span class="pipeline-flow__index">{{ index + 1 }}</span>
        <span class="pipeline-flow__label">{{ step.label }}</span>
      </div>
      <div v-if="index < steps.length - 1" class="pipeline-flow__arrow">
        <el-icon><ArrowRight /></el-icon>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ArrowRight } from "@element-plus/icons-vue";
import type { PipelineFlowStep } from "../constants/strategyConfig";

defineProps<{
  steps: PipelineFlowStep[];
}>();
</script>

<style scoped>
.pipeline-flow {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 4px;
  padding: 12px 16px;
  background: var(--el-fill-color-lighter);
  border-radius: 8px;
}
.pipeline-flow__item {
  display: flex;
  align-items: center;
}
.pipeline-flow__node {
  display: flex;
  gap: 8px;
  align-items: center;
  padding: 8px 12px;
  background: #fff;
  border: 1px solid var(--el-border-color);
  border-radius: 8px;
}
.pipeline-flow__node--modality {
  border-color: var(--el-color-primary-light-5);
}
.pipeline-flow__node--process {
  border-color: var(--el-color-warning-light-5);
}
.pipeline-flow__node--match {
  border-color: var(--el-color-success-light-5);
}
.pipeline-flow__node--output {
  border-color: var(--el-color-danger-light-5);
}
.pipeline-flow__index {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 20px;
  height: 20px;
  font-size: 12px;
  font-weight: 600;
  color: #fff;
  background: var(--el-color-primary);
  border-radius: 50%;
}
.pipeline-flow__label {
  font-size: 13px;
  font-weight: 500;
}
.pipeline-flow__arrow {
  margin: 0 6px;
  color: var(--el-text-color-secondary);
}
</style>
