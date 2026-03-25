<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import GroupScreenShell from '../components/group/GroupScreenShell.vue'
import { useGroupScreen } from '../composables/useGroupScreen'

const route = useRoute()
const router = useRouter()
const groupId = computed(() => String(route.params.groupId || ''))
const {
  activeTab,
  group,
  subgroups,
  pages,
  loading,
  error,
  statusMessage,
  summary,
  membershipStatus,
  membershipRole,
  canManageGroup,
  canCreatePage,
  canEditAllPages,
  canPublishPages,
  addSubgroup: createSubgroup,
  inviteMember: inviteMemberByPhone,
  editSubgroup: runEditSubgroup,
  deleteSubgroup: runDeleteSubgroup,
  deletePage,
  togglePageVisibility,
} = useGroupScreen(groupId)

const openSubgroup = async (subgroupId: string) => {
  await router.push(`/groups/${subgroupId}`)
}

const openPage = async (slug: string) => {
  await router.push(`/pages/${slug}`)
}

const addPage = async () => {
  await router.push(`/groups/${groupId.value}/pages/new?from=manage`)
}

const editPage = async (pageId: string) => {
  await router.push(`/pages/${pageId}/edit?groupId=${groupId.value}`)
}

const addSubgroup = async () => {
  const subgroupName = window.prompt('Subgroup name')
  if (!subgroupName?.trim()) {
    return
  }

  try {
    await createSubgroup(subgroupName.trim(), 'Protected')
  } catch {
    statusMessage.value = 'Failed to add subgroup.'
  }
}

const inviteMember = async () => {
  const phone = window.prompt('Invite member by phone (E.164), e.g. +10000000008')
  if (!phone?.trim()) {
    return
  }

  try {
    await inviteMemberByPhone(phone.trim())
  } catch {
    statusMessage.value = 'Failed to send invite.'
  }
}

const editSubgroup = async (subgroupId: string) => {
  try {
    await runEditSubgroup(subgroupId)
  } catch (error) {
    statusMessage.value = error instanceof Error ? error.message : 'Subgroup edit is not available yet.'
  }
}

const deleteSubgroup = async (subgroupId: string) => {
  try {
    await runDeleteSubgroup(subgroupId)
  } catch (error) {
    statusMessage.value = error instanceof Error ? error.message : 'Subgroup delete is not available yet.'
  }
}
</script>

<template>
  <GroupScreenShell
    :group="group"
    :subgroups="subgroups"
    :pages="pages"
    :loading="loading"
    :error="error"
    :active-tab="activeTab"
    :summary="summary"
    :membership-status="membershipStatus"
    :membership-role="membershipRole"
    :management-mode="true"
    :can-manage-group="canManageGroup"
    :can-create-page="canCreatePage"
    :can-edit-all-pages="canEditAllPages"
    :can-publish-pages="canPublishPages"
    :status-message="statusMessage"
    @update:active-tab="activeTab = $event"
    @add-subgroup="addSubgroup"
    @add-page="addPage"
    @invite-member="inviteMember"
    @open-subgroup="openSubgroup"
    @edit-subgroup="editSubgroup"
    @delete-subgroup="deleteSubgroup"
    @open-page="openPage"
    @edit-page="editPage"
    @delete-page="deletePage"
    @toggle-page-visibility="togglePageVisibility"
  />
</template>
