<script setup lang="ts">
defineProps<{
  title?: string
  description?: string
}>()
</script>

<template>
  <div class="rounded-2xl border border-slate-200 bg-slate-50/70 p-3 sm:p-4">
    <div class="flex flex-wrap items-start justify-between gap-3">
      <div v-if="title || description" class="space-y-1">
        <p v-if="title" class="text-sm font-semibold text-slate-900">{{ title }}</p>
        <p v-if="description" class="text-xs text-slate-600">{{ description }}</p>
      </div>
      <div class="flex flex-wrap items-center gap-2">
        <slot />
      </div>
    </div>
  </div>
</template>

