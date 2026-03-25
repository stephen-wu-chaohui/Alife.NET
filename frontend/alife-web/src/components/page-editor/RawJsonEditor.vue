<script setup lang="ts">
const props = defineProps<{
  label: string
  modelValue: string
  parseError?: string
  rows?: number
  disabled?: boolean
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: string): void
}>()
</script>

<template>
  <label class="block space-y-1">
    <span class="text-xs font-semibold uppercase tracking-wide text-slate-500">{{ props.label }}</span>
    <textarea
      :value="props.modelValue"
      :rows="props.rows ?? 8"
      :disabled="props.disabled"
      class="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 font-mono text-xs shadow-inner disabled:bg-slate-100"
      @input="emit('update:modelValue', ($event.target as HTMLTextAreaElement).value)"
    />
    <p v-if="props.parseError" class="text-xs text-red-600">{{ props.parseError }}</p>
  </label>
</template>
