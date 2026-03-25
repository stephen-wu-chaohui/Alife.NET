<script setup lang="ts">
const props = withDefaults(
  defineProps<{
    variant?: 'primary' | 'secondary' | 'danger' | 'ghost'
    size?: 'sm' | 'md'
    disabled?: boolean
    block?: boolean
  }>(),
  {
    variant: 'secondary',
    size: 'md',
    disabled: false,
    block: false,
  },
)

const variantClass = () => {
  switch (props.variant) {
    case 'primary':
      return 'border border-slate-900 bg-slate-900 text-white hover:bg-slate-800'
    case 'danger':
      return 'border border-rose-300 bg-white text-rose-700 hover:bg-rose-50'
    case 'ghost':
      return 'border border-transparent bg-transparent text-slate-700 hover:bg-slate-100'
    default:
      return 'border border-slate-300 bg-white text-slate-700 hover:bg-slate-100'
  }
}

const sizeClass = () => (props.size === 'sm' ? 'px-2.5 py-1.5 text-xs' : 'px-3.5 py-2 text-sm')
</script>

<template>
  <button
    type="button"
    class="inline-flex items-center justify-center rounded-lg font-medium transition disabled:cursor-not-allowed disabled:opacity-50"
    :class="[variantClass(), sizeClass(), props.block ? 'w-full' : '']"
    :disabled="props.disabled"
  >
    <slot />
  </button>
</template>

