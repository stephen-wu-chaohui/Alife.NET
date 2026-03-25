<script setup lang="ts">
import AppSectionCard from '../layout/AppSectionCard.vue'
import type { GroupDto } from '../../types/group'

const props = defineProps<{
  group: GroupDto
  subgroupCount: number
  pageCount: number
}>()
</script>

<template>
  <AppSectionCard title="Overview" subtitle="Quick context and metadata for this group.">
    <div class="grid gap-4 lg:grid-cols-3">
      <div class="space-y-2 rounded-xl border border-slate-200 bg-slate-50 p-4 lg:col-span-2">
        <p class="text-xs uppercase tracking-wide text-slate-500">Metadata</p>
        <p class="text-sm text-slate-700">Group ID: {{ props.group.id }}</p>
        <p class="text-sm text-slate-700">Access: {{ props.group.accessType }}</p>
        <p class="text-sm text-slate-700">Status: {{ props.group.isClosed ? 'Closed' : 'Active' }}</p>
      </div>

      <div class="grid grid-cols-2 gap-3 rounded-xl border border-slate-200 bg-slate-50 p-4">
        <div>
          <p class="text-xs uppercase tracking-wide text-slate-500">Subgroups</p>
          <p class="text-2xl font-semibold text-slate-900">{{ props.subgroupCount }}</p>
        </div>
        <div>
          <p class="text-xs uppercase tracking-wide text-slate-500">Pages</p>
          <p class="text-2xl font-semibold text-slate-900">{{ props.pageCount }}</p>
        </div>
      </div>
    </div>
  </AppSectionCard>
</template>
