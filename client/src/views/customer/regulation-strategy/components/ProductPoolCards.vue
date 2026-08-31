<template>
  <div class="pool-cards">
    <div class="pool-cards__head">
      <span class="pool-cards__quota">
        已配 {{ pool.length }}/{{ maxPoolSize }}
        <template v-if="pickCount"> · 随机抽 {{ pickCount }}</template>
      </span>
      <div class="pool-cards__actions">
        <el-button type="primary" link size="small" @click.stop="emit('edit-policy')">抽样设置</el-button>
        <el-button
          type="primary"
          link
          size="small"
          :disabled="!canAdd"
          @click.stop="emit('add')"
        >
          + 添加产品
        </el-button>
      </div>
    </div>

    <el-alert
      v-if="!quotaReady"
      :title="quotaHint"
      type="warning"
      :closable="false"
      show-icon
      class="mb-8px"
    />

    <div v-if="pool.length" class="pool-cards__list">
      <div
        v-for="(item, index) in pool"
        :key="item.id || index"
        class="product-card"
        @click.stop="emit('edit', index)"
      >
        <div class="product-card__title">{{ item.title?.trim() || "未命名产品" }}</div>
        <div v-if="stripHtml(item.content)" class="product-card__summary">{{ stripHtml(item.content) }}</div>
        <div class="product-card__meta">
          <el-tag v-if="showWeight" size="small" type="info">权重 {{ item.weight || 1 }}</el-tag>
          <el-button type="danger" link size="small" @click.stop="emit('remove', index)">删除</el-button>
        </div>
      </div>
    </div>
    <div v-else class="pool-cards__empty" @click.stop="canAdd && emit('add')">
      {{ canAdd ? "点击「添加产品」为该诊断结果配置多条推荐（数量受收费包限制）" : "请先完成权益配置后再添加产品" }}
    </div>
  </div>
</template>

<script setup lang="ts">
import type { RegulationProductPoolItemDto } from "@/api/customer/types";

const props = withDefaults(
  defineProps<{
    pool: RegulationProductPoolItemDto[];
    maxPoolSize: number;
    pickCount?: number;
    canAdd?: boolean;
    quotaReady?: boolean;
    quotaHint?: string;
    showWeight?: boolean;
  }>(),
  {
    pickCount: 1,
    canAdd: true,
    quotaReady: true,
    quotaHint: "",
    showWeight: false,
  }
);

const emit = defineEmits<{
  add: [];
  edit: [number];
  remove: [number];
  "edit-policy": [];
}>();

function stripHtml(html?: string) {
  if (!html?.trim()) return "";
  return html.replace(/<[^>]+>/g, " ").replace(/\s+/g, " ").trim().slice(0, 60);
}
</script>

<style scoped>
.pool-cards__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
  margin-bottom: 8px;
}
.pool-cards__quota {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
.pool-cards__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
}
.pool-cards__list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}
.product-card {
  padding: 8px 10px;
  cursor: pointer;
  background: #fff;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  transition: border-color 0.15s;
}
.product-card:hover {
  border-color: var(--el-color-primary);
}
.product-card__title {
  font-size: 13px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}
.product-card__summary {
  margin-top: 4px;
  font-size: 12px;
  line-height: 1.4;
  color: var(--el-text-color-secondary);
}
.product-card__meta {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-top: 6px;
}
.pool-cards__empty {
  padding: 12px 8px;
  font-size: 12px;
  color: var(--el-text-color-placeholder);
  text-align: center;
  cursor: pointer;
  border: 1px dashed var(--el-border-color);
  border-radius: 8px;
  background: var(--el-fill-color-blank);
}
.mb-8px {
  margin-bottom: 8px;
}
</style>
