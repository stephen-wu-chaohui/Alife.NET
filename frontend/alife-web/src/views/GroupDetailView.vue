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
  joinOrRequest,
} = useGroupScreen(groupId)

const goManage = async () => {
  await router.push(`/groups/${groupId.value}/manage`)
}

const openSubgroup = async (subgroupId: string) => {
  await router.push(`/groups/${subgroupId}`)
}

const openPage = async (slug: string) => {
  await router.push(`/pages/${slug}`)
}

const addPage = async () => {
  await router.push(`/groups/${groupId.value}/pages/new`)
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
    :can-manage-group="canManageGroup"
    :can-create-page="canCreatePage"
    :can-edit-all-pages="false"
    :can-publish-pages="false"
    :status-message="statusMessage"
    @update:active-tab="activeTab = $event"
    @join="joinOrRequest"
    @manage="goManage"
    @add-page="addPage"
    @open-subgroup="openSubgroup"
    @open-page="openPage"
  />
</template>
