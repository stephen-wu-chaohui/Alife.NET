import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { groupService } from '../services/groupService'
import type { GroupDto, GroupSummaryDto, PageSummaryDto } from '../types'

type GroupCache = Record<string, GroupDto>
type SubgroupCache = Record<string, GroupSummaryDto[]>
type PageCache = Record<string, PageSummaryDto[]>

export const useGroupStore = defineStore('group', () => {
  const selectedGroupId = ref<string | null>(null)
  const groupsById = ref<GroupCache>({})
  const subgroupsByGroupId = ref<SubgroupCache>({})
  const pagesByGroupId = ref<PageCache>({})
  const loading = ref(false)
  const error = ref('')

  const currentGroup = computed(() => {
    if (!selectedGroupId.value) {
      return null
    }

    return groupsById.value[selectedGroupId.value] ?? null
  })

  const currentSubgroups = computed(() => {
    if (!selectedGroupId.value) {
      return []
    }

    return subgroupsByGroupId.value[selectedGroupId.value] ?? []
  })

  const currentPages = computed(() => {
    if (!selectedGroupId.value) {
      return []
    }

    return pagesByGroupId.value[selectedGroupId.value] ?? []
  })

  const selectGroup = (groupId: string | null) => {
    selectedGroupId.value = groupId
  }

  const setGroupCache = (group: GroupDto) => {
    groupsById.value = { ...groupsById.value, [group.id]: group }
  }

  const setSubgroupCache = (groupId: string, subgroups: GroupSummaryDto[]) => {
    subgroupsByGroupId.value = { ...subgroupsByGroupId.value, [groupId]: subgroups }
  }

  const setPageCache = (groupId: string, pages: PageSummaryDto[]) => {
    pagesByGroupId.value = { ...pagesByGroupId.value, [groupId]: pages }
  }

  const loadGroupScreen = async (groupId: string, language: string) => {
    if (!groupId) {
      return
    }

    selectGroup(groupId)
    loading.value = true
    error.value = ''

    try {
      const [group, subgroups, pages] = await Promise.all([
        groupService.getGroup(groupId),
        groupService.getSubgroups(groupId),
        groupService.getGroupPages(groupId, language),
      ])

      setGroupCache(group)
      setSubgroupCache(groupId, subgroups)
      setPageCache(groupId, pages)
    } catch (reason) {
      error.value = reason instanceof Error ? reason.message : 'Failed to load group screen.'
    } finally {
      loading.value = false
    }
  }

  const refreshSubgroups = async (groupId: string) => {
    const subgroups = await groupService.getSubgroups(groupId)
    setSubgroupCache(groupId, subgroups)
    return subgroups
  }

  const refreshPages = async (groupId: string, language: string) => {
    const pages = await groupService.getGroupPages(groupId, language)
    setPageCache(groupId, pages)
    return pages
  }

  const clear = () => {
    selectedGroupId.value = null
    groupsById.value = {}
    subgroupsByGroupId.value = {}
    pagesByGroupId.value = {}
    loading.value = false
    error.value = ''
  }

  return {
    selectedGroupId,
    groupsById,
    subgroupsByGroupId,
    pagesByGroupId,
    loading,
    error,
    currentGroup,
    currentSubgroups,
    currentPages,
    selectGroup,
    loadGroupScreen,
    refreshSubgroups,
    refreshPages,
    clear,
  }
})
