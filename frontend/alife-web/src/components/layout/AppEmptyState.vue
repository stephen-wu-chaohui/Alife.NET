<script setup lang="ts">
defineProps<{
  title: string
  description: string
  actionLabel?: string
}>()

const emit = defineEmits<{
  (e: 'action'): void
}>()
</script>

<template>
  <div class="rounded-2xl border border-dashed border-slate-300 bg-slate-50 p-6 text-center">
    <div class="mx-auto mb-3 flex h-10 w-10 items-center justify-center rounded-full bg-white text-slate-400">•</div>
    <p class="text-sm font-semibold text-slate-900">{{ title }}</p>
    <p class="mt-1 text-sm text-slate-600">{{ description }}</p>
    <button
      v-if="actionLabel"
      type="button"
      class="mt-4 rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100"
      @click="emit('action')"
    >
      {{ actionLabel }}
    </button>
  </div>
</template>

