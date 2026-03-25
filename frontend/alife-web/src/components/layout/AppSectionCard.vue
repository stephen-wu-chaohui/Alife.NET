<script setup lang="ts">
const props = withDefaults(
  defineProps<{
    title?: string
    subtitle?: string
    dense?: boolean
  }>(),
  {
    dense: false,
  },
)
</script>

<template>
  <article
    class="rounded-2xl border border-slate-200 bg-white shadow-sm"
    :class="props.dense ? 'p-4' : 'p-5 sm:p-6'"
  >
    <header v-if="title || subtitle" class="mb-4 space-y-1">
      <h2 v-if="title" class="text-base font-semibold text-slate-900">{{ title }}</h2>
      <p v-if="subtitle" class="text-sm text-slate-600">{{ subtitle }}</p>
    </header>
    <slot />
  </article>
</template>
