<script setup lang="ts">
import AppBadge from '../layout/AppBadge.vue'
</script>

<template>
  <div class="rounded-2xl border border-amber-200 bg-amber-50/70 p-4">
    <div class="flex flex-wrap items-start justify-between gap-3">
      <div class="space-y-1">
        <div class="flex items-center gap-2">
          <AppBadge variant="warning">Management Mode</AppBadge>
          <p class="text-sm font-medium text-amber-900">Leader tools are enabled for this group workspace.</p>
        </div>
        <p class="text-xs text-amber-800">
          You can manage subgroups, pages, and member invitations without leaving this context.
        </p>
      </div>
      <div class="flex flex-wrap items-center gap-2">
        <slot />
      </div>
    </div>
  </div>
</template>

