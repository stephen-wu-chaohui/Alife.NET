import { defineStore } from 'pinia'
import { http } from '../api/http'
import type { MeResponse } from '../types'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    me: null as MeResponse | null,
    loading: false,
    language: 'en' as 'en' | 'zh',
  }),
  getters: {
    isGuest: (state) => !state.me || state.me.isGuest,
    memberships: (state) => state.me?.memberships ?? [],
  },
  actions: {
    async bootstrap() {
      this.loading = true
      try {
        await this.fetchMe()
      } catch {
        await http.post('/api/auth/guest')
        await this.fetchMe()
      } finally {
        this.loading = false
      }
    },
    async fetchMe() {
      const { data } = await http.get<MeResponse>('/api/me')
      this.me = data
      return data
    },
    async logout() {
      await http.post('/api/auth/logout')
      this.me = null
      await this.bootstrap()
    },
    setLanguage(value: 'en' | 'zh') {
      this.language = value
    },
    hasLeaderAccess(groupId: string) {
      return this.memberships.some(
        (x) => x.groupId === groupId && x.status === 'Approved' && (x.role === 'Leader' || x.role === 'CoLeader'),
      )
    },
  },
})
