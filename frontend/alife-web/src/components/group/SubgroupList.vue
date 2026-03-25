<script setup lang="ts">
import AppActionButton from '../layout/AppActionButton.vue'
import AppEmptyState from '../layout/AppEmptyState.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'
import AccessTypeBadge from './AccessTypeBadge.vue'
import type { GroupSummaryDto } from '../../types/group'

const props = defineProps<{
  items: GroupSummaryDto[]
  canManage?: boolean
}>()

const emit = defineEmits<{
  (e: 'open', subgroupId: string): void
  (e: 'edit', subgroupId: string): void
  (e: 'delete', subgroupId: string): void
}>()
</script>

<template>
  <AppSectionCard title="Subgroups" subtitle="Browse connected groups in this workspace.">
    <AppEmptyState
      v-if="props.items.length === 0"
      title="No subgroups yet"
      description="Subgroups created for this group will appear here."
    />

    <ul v-else class="grid gap-3 md:grid-cols-2">
      <li v-for="subgroup in props.items" :key="subgroup.id" class="rounded-xl border border-slate-200 bg-slate-50 p-4">
        <div class="flex flex-wrap items-center justify-between gap-3">
          <div>
            <h3 class="font-semibold text-slate-900">{{ subgroup.name }}</h3>
            <div class="mt-1 flex items-center gap-2">
              <AccessTypeBadge :access-type="subgroup.accessType" />
            </div>
          </div>

          <div class="flex flex-wrap gap-2">
            <AppActionButton size="sm" @click="emit('open', subgroup.id)">Open</AppActionButton>
            <template v-if="props.canManage">
              <AppActionButton size="sm" variant="ghost" @click="emit('edit', subgroup.id)">Edit</AppActionButton>
              <AppActionButton size="sm" variant="danger" @click="emit('delete', subgroup.id)">Delete</AppActionButton>
            </template>
          </div>
        </div>
      </li>
    </ul>
  </AppSectionCard>
</template>
