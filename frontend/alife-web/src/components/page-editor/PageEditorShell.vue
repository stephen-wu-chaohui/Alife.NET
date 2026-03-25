<script setup lang="ts">
import AppPageShell from '../layout/AppPageShell.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'

defineProps<{
  title: string
  loading: boolean
  error?: string
}>()
</script>

<template>
  <AppPageShell :title="title" subtitle="Draft pages stay private until they are published.">
    <template #actions>
      <slot name="actions" />
    </template>

    <AppSectionCard v-if="loading" dense>
      <p class="text-sm text-slate-600">Loading editor...</p>
    </AppSectionCard>
    <AppSectionCard v-else-if="error" dense>
      <p class="text-sm text-rose-700">{{ error }}</p>
    </AppSectionCard>

    <div v-else class="grid gap-4 lg:grid-cols-[2fr_1fr]">
      <main class="space-y-4">
        <slot name="main" />
      </main>
      <aside class="space-y-4">
        <slot name="sidebar" />
      </aside>
    </div>
  </AppPageShell>
</template>
