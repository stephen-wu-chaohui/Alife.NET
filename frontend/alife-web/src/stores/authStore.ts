import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { authService } from '../services/authService'
import type { MeDto, MembershipRole } from '../types'

export const useAuthStore = defineStore('auth', () => {
  const me = ref<MeDto | null>(null)
  const loading = ref(false)
  const language = ref<'en' | 'zh'>('en')

  const isGuest = computed(() => !me.value || me.value.isGuest)
  const isRegistered = computed(() => Boolean(me.value?.isRegistered))
  const isAdmin = computed(() => Boolean(me.value?.isAdmin))
  const memberships = computed(() => me.value?.memberships ?? [])

  const fetchMe = async () => {
    const profile = await authService.getMe()
    me.value = profile
    return profile
  }

  const bootstrap = async () => {
    if (me.value) {
      return me.value
    }

    loading.value = true
    try {
      await fetchMe()
    } catch {
      await authService.createGuest()
      await fetchMe()
    } finally {
      loading.value = false
    }
  }

  const logout = async () => {
    await authService.logout()
    me.value = null
    await bootstrap()
  }

  const setLanguage = (value: 'en' | 'zh') => {
    language.value = value
  }

  const hasGroupRole = (groupId: string, role: MembershipRole) =>
    memberships.value.some((membership) => membership.groupId === groupId && membership.status === 'Approved' && membership.role === role)

  const canManageGroup = (groupId: string) =>
    hasGroupRole(groupId, 'Leader') || hasGroupRole(groupId, 'CoLeader')

  // Backward compatibility helper used in existing views/router.
  const hasLeaderAccess = (groupId: string) => canManageGroup(groupId)

  return {
    me,
    loading,
    language,
    isGuest,
    isRegistered,
    isAdmin,
    memberships,
    fetchMe,
    bootstrap,
    logout,
    setLanguage,
    hasGroupRole,
    canManageGroup,
    hasLeaderAccess,
  }
})
