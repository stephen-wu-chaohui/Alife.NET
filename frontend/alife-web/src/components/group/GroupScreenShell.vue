<script setup lang="ts">
import { computed } from 'vue'
import AppActionButton from '../layout/AppActionButton.vue'
import AppEmptyState from '../layout/AppEmptyState.vue'
import AppPageShell from '../layout/AppPageShell.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'
import type { GroupDto, GroupPageDto, GroupSummaryDto, GroupTab } from '../../types/group'
import GroupActionBar from './GroupActionBar.vue'
import GroupHeaderCard from './GroupHeaderCard.vue'
import GroupOverviewPanel from './GroupOverviewPanel.vue'
import ManagementBanner from './ManagementBanner.vue'
import GroupTabs from './GroupTabs.vue'
import PageList from './PageList.vue'
import SubgroupList from './SubgroupList.vue'

const props = defineProps<{
  group: GroupDto | null
  subgroups: GroupSummaryDto[]
  pages: GroupPageDto[]
  loading: boolean
  error: string
  activeTab: GroupTab
  summary: string
  membershipStatus: 'Not joined' | 'Requested' | 'Approved' | 'Invited'
  membershipRole: 'Member' | 'CoLeader' | 'Leader' | null
  managementMode?: boolean
  canManageGroup: boolean
  canCreatePage: boolean
  canEditAllPages: boolean
  canPublishPages: boolean
  statusMessage?: string
}>()

const emit = defineEmits<{
  (e: 'update:activeTab', value: GroupTab): void
  (e: 'join'): void
  (e: 'manage'): void
  (e: 'add-subgroup'): void
  (e: 'add-page'): void
  (e: 'invite-member'): void
  (e: 'open-subgroup', subgroupId: string): void
  (e: 'edit-subgroup', subgroupId: string): void
  (e: 'delete-subgroup', subgroupId: string): void
  (e: 'open-page', slug: string): void
  (e: 'edit-page', pageId: string): void
  (e: 'delete-page', pageId: string): void
  (e: 'toggle-page-visibility', page: GroupPageDto): void
}>()

const showJoinAction = computed(() => props.membershipStatus === 'Not joined' || props.membershipStatus === 'Invited')
const subtitle = computed(() => (props.managementMode ? 'Management workspace for this group.' : 'Group workspace'))
</script>

<template>
  <AppPageShell :title="props.group?.name || 'Group'" :subtitle="subtitle">
    <template #actions>
      <AppActionButton v-if="showJoinAction && !props.managementMode" variant="primary" @click="emit('join')">
        Join / Request
      </AppActionButton>
      <AppActionButton v-if="props.canManageGroup && !props.managementMode" @click="emit('manage')">
        Manage Group
      </AppActionButton>
    </template>

    <AppSectionCard v-if="props.loading" dense>
      <p class="text-sm text-slate-600">Loading group...</p>
    </AppSectionCard>
    <AppSectionCard v-else-if="props.error" dense>
      <p class="text-sm text-rose-700">{{ props.error }}</p>
    </AppSectionCard>

    <template v-else-if="props.group">
      <GroupHeaderCard
        :group="props.group"
        :membership-status="props.membershipStatus"
        :membership-role="props.membershipRole"
        :summary="props.summary"
        :management-mode="props.managementMode"
      >
        <template #actions>
          <div class="mt-4 flex flex-wrap gap-2">
            <AppActionButton
              v-if="props.canCreatePage && !props.managementMode"
              variant="secondary"
              @click="emit('add-page')"
            >
              Create Page
            </AppActionButton>
          </div>
        </template>
      </GroupHeaderCard>

      <ManagementBanner v-if="props.managementMode">
        <GroupActionBar
          @add-subgroup="emit('add-subgroup')"
          @add-page="emit('add-page')"
          @invite-member="emit('invite-member')"
        />
      </ManagementBanner>

      <GroupTabs :model-value="props.activeTab" @update:model-value="emit('update:activeTab', $event)" />

      <div v-show="props.activeTab === 'overview'" class="space-y-3">
        <GroupOverviewPanel :group="props.group" :subgroup-count="props.subgroups.length" :page-count="props.pages.length" />
      </div>

      <div v-show="props.activeTab === 'subgroups'" class="space-y-3">
        <SubgroupList
          :items="props.subgroups"
          :can-manage="props.managementMode"
          @open="emit('open-subgroup', $event)"
          @edit="emit('edit-subgroup', $event)"
          @delete="emit('delete-subgroup', $event)"
        />
      </div>

      <div v-show="props.activeTab === 'pages'" class="space-y-3">
        <PageList
          :items="props.pages"
          :can-manage="props.canEditAllPages"
          :can-publish="props.canPublishPages"
          :show-create-action="props.canCreatePage || props.managementMode"
          @create="emit('add-page')"
          @open="emit('open-page', $event)"
          @edit="emit('edit-page', $event)"
          @delete="emit('delete-page', $event)"
          @toggle-visibility="emit('toggle-page-visibility', $event)"
        />
      </div>

      <AppSectionCard v-if="props.statusMessage" dense>
        <p class="text-sm text-slate-600">{{ props.statusMessage }}</p>
      </AppSectionCard>
    </template>
    <AppEmptyState
      v-else
      title="Group not found"
      description="Try returning to the group list and selecting a different group."
    />
  </AppPageShell>
</template>
