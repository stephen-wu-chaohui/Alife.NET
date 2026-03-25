<script setup lang="ts">
import type { GroupTab } from '../../types/group'

const props = defineProps<{
  modelValue: GroupTab
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: GroupTab): void
}>()

const tabs: Array<{ key: GroupTab; label: string }> = [
  { key: 'overview', label: 'Overview' },
  { key: 'subgroups', label: 'Subgroups' },
  { key: 'pages', label: 'Pages' },
]
</script>

<template>
  <nav class="rounded-2xl border border-slate-200 bg-white p-1.5 shadow-sm" aria-label="Group sections">
    <ul class="grid grid-cols-3 gap-1">
      <li v-for="tab in tabs" :key="tab.key">
        <button
          class="w-full rounded-xl px-3 py-2 text-sm font-medium transition"
          :class="
            props.modelValue === tab.key
              ? 'bg-slate-900 text-white shadow-sm'
              : 'bg-transparent text-slate-600 hover:bg-slate-100 hover:text-slate-900'
          "
          type="button"
          @click="emit('update:modelValue', tab.key)"
        >
          {{ tab.label }}
        </button>
      </li>
    </ul>
  </nav>
</template>
