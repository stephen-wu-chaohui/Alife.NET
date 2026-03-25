<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    variant?: 'neutral' | 'success' | 'warning' | 'info' | 'danger'
  }>(),
  {
    variant: 'neutral',
  },
)

const variantClass = computed(() => {
  switch (props.variant) {
    case 'success':
      return 'bg-emerald-50 text-emerald-700 ring-emerald-200'
    case 'warning':
      return 'bg-amber-50 text-amber-700 ring-amber-200'
    case 'info':
      return 'bg-blue-50 text-blue-700 ring-blue-200'
    case 'danger':
      return 'bg-rose-50 text-rose-700 ring-rose-200'
    default:
      return 'bg-slate-100 text-slate-700 ring-slate-200'
  }
})
</script>

<template>
  <span class="inline-flex items-center rounded-full px-2.5 py-1 text-xs font-medium ring-1 ring-inset" :class="variantClass">
    <slot />
  </span>
</template>

