<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { http } from '../api/http'
import { useAuthStore } from '../stores/auth'

const route = useRoute()
const auth = useAuthStore()
const group = ref<any | null>(null)
const pages = ref<any[]>([])
const status = ref('')

const groupId = computed(() => route.params.id as string)

const load = async () => {
  const { data } = await http.get(`/api/groups/${groupId.value}`)
  group.value = data
  const list = await http.get(`/api/groups/${groupId.value}/pages`, { params: { lang: auth.language } })
  pages.value = list.data
}

const join = async () => {
  const { data } = await http.post(`/api/groups/${groupId.value}/join-request`)
  status.value = `Join status: ${data.status}`
  await auth.fetchMe()
}

onMounted(load)
</script>

<template>
  <section class="space-y-4" v-if="group">
    <div class="rounded-xl border bg-white p-4">
      <h1 class="text-2xl font-bold">{{ group.name }}</h1>
      <button class="mt-2 rounded bg-slate-900 px-3 py-2 text-white" @click="join">Join / Request</button>
      <RouterLink v-if="auth.hasLeaderAccess(group.id)" class="ml-3 text-blue-600" :to="`/groups/${group.id}/manage`">Manage</RouterLink>
      <p class="text-sm text-slate-500">{{ status }}</p>
    </div>

    <div class="space-y-2">
      <h2 class="text-xl font-semibold">Pages</h2>
      <article v-for="page in pages" :key="page.id" class="rounded-xl border bg-white p-3">
        <div class="font-medium">{{ page.title }}</div>
        <div class="text-sm text-slate-500">{{ page.visibility }}</div>
      </article>
    </div>
  </section>
</template>
