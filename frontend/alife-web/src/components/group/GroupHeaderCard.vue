<script setup lang="ts">
import AppBadge from '../layout/AppBadge.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'
import AccessTypeBadge from './AccessTypeBadge.vue'
import MembershipStatusBadge from './MembershipStatusBadge.vue'
import type { GroupDto } from '../../types/group'

const props = defineProps<{
  group: GroupDto
  membershipStatus: 'Not joined' | 'Requested' | 'Approved' | 'Invited'
  membershipRole: 'Member' | 'CoLeader' | 'Leader' | null
  summary: string
  managementMode?: boolean
}>()
</script>

<template>
  <AppSectionCard>
    <div class="flex flex-wrap items-start justify-between gap-3">
      <div class="space-y-2">
        <p class="text-xs font-semibold uppercase tracking-widest text-slate-500">
          {{ props.group.isChurch ? 'Church Group' : 'Group' }}
        </p>
        <h1 class="text-2xl font-semibold text-slate-900">{{ props.group.name }}</h1>
        <p class="max-w-2xl text-sm text-slate-600">{{ props.summary }}</p>
      </div>

      <div class="flex flex-wrap items-center gap-2">
        <AccessTypeBadge :access-type="props.group.accessType" />
        <MembershipStatusBadge :status="props.membershipStatus" />
        <AppBadge v-if="props.membershipRole" variant="info">
          Role: {{ props.membershipRole }}
        </AppBadge>
        <AppBadge v-if="props.managementMode" variant="warning">
          Manage Mode
        </AppBadge>
      </div>
    </div>
    <slot name="actions" />
  </AppSectionCard>
</template>
