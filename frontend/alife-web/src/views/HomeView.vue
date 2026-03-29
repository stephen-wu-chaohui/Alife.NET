<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { groupService } from '../api/groupService'
import { useAuthStore } from '../stores/auth'
import type { GroupDto, GroupPageDto, GroupSummaryDto } from '../types/group'

const auth = useAuthStore()
const church = ref<GroupDto | null>(null)
const subgroups = ref<GroupSummaryDto[]>([])
const pages = ref<GroupPageDto[]>([])
const loading = ref(true)
const error = ref('')

const canManageChurch = computed(() => (church.value ? auth.hasLeaderAccess(church.value.id) : false))

const load = async () => {
  loading.value = true
  error.value = ''

  try {
    const nextGlobalPages = await groupService.getGlobalPages(auth.language)
    pages.value = nextGlobalPages

    if (!auth.isGuest) {
      const nextChurch = await groupService.getChurch()
      church.value = nextChurch
      subgroups.value = await groupService.getSubgroups(nextChurch.id)
      return
    }

    church.value = null
    subgroups.value = []
  } catch {
    error.value = 'Unable to load home feed right now.'
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <section class="space-y-5">
    <header class="space-y-2">
      <h1 class="text-3xl font-bold text-slate-900">Alife Church Hub</h1>
      <p class="text-sm text-slate-600">Browse church updates and public pages.</p>
    </header>

    <p v-if="loading" class="rounded-lg border border-slate-200 bg-white p-3 text-slate-600">Loading home data...</p>
    <p v-else-if="error" class="rounded-lg border border-red-200 bg-red-50 p-3 text-red-700">{{ error }}</p>

    <template v-else>
      <article v-if="church" class="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
        <div class="flex flex-wrap items-center justify-between gap-3">
          <div>
            <p class="text-xs font-semibold uppercase tracking-wide text-slate-500">Primary Group</p>
            <h2 class="text-xl font-semibold text-slate-900">{{ church.name }}</h2>
          </div>
          <div class="flex flex-wrap gap-2">
            <RouterLink
              :to="`/groups/${church.id}`"
              class="rounded border border-slate-300 px-3 py-2 text-sm text-slate-700 hover:bg-slate-100"
            >
              Open Group
            </RouterLink>
            <RouterLink
              v-if="canManageChurch"
              :to="`/groups/${church.id}/manage`"
              class="rounded bg-slate-900 px-3 py-2 text-sm text-white hover:bg-slate-800"
            >
              Manage Group
            </RouterLink>
          </div>
        </div>
      </article>

      <section v-if="!auth.isGuest" class="space-y-3">
        <h2 class="text-lg font-semibold text-slate-900">Subgroups</h2>
        <div class="grid gap-3 md:grid-cols-2">
          <article v-for="subgroup in subgroups" :key="subgroup.id" class="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
            <h3 class="font-semibold text-slate-900">{{ subgroup.name }}</h3>
            <p class="text-sm text-slate-600">Access: {{ subgroup.accessType }}</p>
            <RouterLink :to="`/groups/${subgroup.id}`" class="mt-2 inline-flex text-sm font-medium text-blue-700 hover:text-blue-600">
              View details
            </RouterLink>
          </article>
        </div>
      </section>

      <section class="space-y-3">
        <h2 class="text-lg font-semibold text-slate-900">Global Pages</h2>
        <div class="grid gap-3 md:grid-cols-2">
          <article v-for="page in pages" :key="page.id" class="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
            <h3 class="font-semibold text-slate-900">{{ page.title }}</h3>
            <p class="text-sm text-slate-600">{{ page.description || 'No description.' }}</p>
            <RouterLink :to="`/pages/${page.slug}`" class="mt-2 inline-flex text-sm font-medium text-blue-700 hover:text-blue-600">
              Read page
            </RouterLink>
          </article>
        </div>
        <p v-if="!pages.length" class="rounded-lg border border-slate-200 bg-white p-3 text-slate-600">No global pages yet.</p>
      </section>
    </template>
  </section>
</template>
