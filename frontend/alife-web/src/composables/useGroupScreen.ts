import { computed, ref, watch } from 'vue'
import type { ComputedRef } from 'vue'
import { storeToRefs } from 'pinia'
import { groupService } from '../services/groupService'
import { pageService } from '../services/pageService'
import { useAuthStore } from '../stores/auth'
import { useGroupStore } from '../stores/groupStore'
import type { GroupDto, GroupTab, PageSummaryDto } from '../types/group'

type MembershipStatusLabel = 'Not joined' | 'Requested' | 'Approved' | 'Invited'
type MembershipRole = 'Member' | 'CoLeader' | 'Leader' | null

export const useGroupScreen = (groupId: ComputedRef<string>) => {
  const auth = useAuthStore()
  const groupStore = useGroupStore()
  const { currentGroup, currentSubgroups, currentPages, loading, error } = storeToRefs(groupStore)
  const activeTab = ref<GroupTab>('overview')
  const statusMessage = ref('')

  const membership = computed(() => auth.memberships.find((item) => item.groupId === groupId.value))

  const membershipStatus = computed<MembershipStatusLabel>(() => {
    const status = membership.value?.status
    if (status === 'Requested' || status === 'Approved' || status === 'Invited') {
      return status
    }

    return 'Not joined'
  })

  const membershipRole = computed<MembershipRole>(() => membership.value?.role ?? null)

  const canManageGroup = computed(
    () => membership.value?.status === 'Approved' && (membership.value.role === 'Leader' || membership.value.role === 'CoLeader'),
  )
  const canCreatePage = computed(() => membership.value?.status === 'Approved')
  const canEditAllPages = computed(() => canManageGroup.value)
  const canPublishPages = computed(() => canManageGroup.value)

  const summary = computed(() => {
    if (!currentGroup.value) {
      return ''
    }

    return `${currentSubgroups.value.length} subgroups - ${currentPages.value.length} pages - ${currentGroup.value.accessType}`
  })

  const load = async () => {
    if (!groupId.value) {
      return
    }

    await groupStore.loadGroupScreen(groupId.value, auth.language)
  }

  const refreshSubgroups = async () => {
    if (!groupId.value) {
      return
    }

    await groupStore.refreshSubgroups(groupId.value)
  }

  const refreshPages = async () => {
    if (!groupId.value) {
      return
    }

    await groupStore.refreshPages(groupId.value, auth.language)
  }

  const joinOrRequest = async () => {
    if (!groupId.value) {
      return
    }

    const result = await groupService.requestJoin(groupId.value)
    statusMessage.value = `Join status: ${result.status}`
    await auth.fetchMe()
  }

  const addSubgroup = async (name: string, accessType: GroupDto['accessType']) => {
    if (!groupId.value) {
      return
    }

    await groupService.createSubgroup(groupId.value, { name, accessType })
    await refreshSubgroups()
    statusMessage.value = 'Subgroup added.'
  }

  const inviteMember = async (targetPhoneE164: string) => {
    if (!groupId.value) {
      return
    }

    await groupService.inviteMember(groupId.value, { targetPhoneE164 })
    statusMessage.value = 'Invite sent.'
  }

  const editSubgroup = async (subgroupId: string) => {
    await groupService.updateSubgroup(subgroupId, { name: 'TODO', accessType: 'Protected' })
  }

  const deleteSubgroup = async (subgroupId: string) => {
    await groupService.deleteSubgroup(subgroupId)
  }

  const deletePage = async (pageId: string) => {
    await pageService.deletePage(pageId)
    await refreshPages()
    statusMessage.value = 'Page deleted.'
  }

  const togglePageVisibility = async (page: PageSummaryDto) => {
    const nextVisibility = page.visibility === 'InvisibleDraft' ? 'VisibleToGroup' : 'InvisibleDraft'
    await pageService.publishPage(page.id, { visibility: nextVisibility })
    await refreshPages()
    statusMessage.value = nextVisibility === 'VisibleToGroup' ? 'Page published.' : 'Page moved to draft.'
  }

  watch([groupId, () => auth.language], load, { immediate: true })

  return {
    activeTab,
    group: currentGroup,
    subgroups: currentSubgroups,
    pages: currentPages,
    loading,
    error,
    statusMessage,
    membership,
    membershipStatus,
    membershipRole,
    canManageGroup,
    canCreatePage,
    canEditAllPages,
    canPublishPages,
    summary,
    load,
    refreshSubgroups,
    refreshPages,
    joinOrRequest,
    addSubgroup,
    inviteMember,
    editSubgroup,
    deleteSubgroup,
    deletePage,
    togglePageVisibility,
  }
}
