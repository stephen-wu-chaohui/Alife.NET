<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { http } from '../api/http'
import { useAuthStore } from '../stores/auth'

const route = useRoute()
const auth = useAuthStore()
const groupId = computed(() => route.params.id as string)
const pages = ref<any[]>([])
const memberships = ref<any[]>([])
const requests = ref<any[]>([])
const phoneInvite = ref('')
const pageTitle = ref('')
const pageSlug = ref('')

const load = async () => {
  const [pageRes, membershipRes] = await Promise.all([
    http.get(`/api/groups/${groupId.value}/pages`, { params: { lang: auth.language } }),
    http.get(`/api/groups/${groupId.value}/memberships`),
  ])
  pages.value = pageRes.data
  memberships.value = membershipRes.data
  requests.value = memberships.value.filter((x: any) => x.status === 'Requested')
}

const invite = async () => {
  await http.post(`/api/groups/${groupId.value}/invite`, { targetPhoneE164: phoneInvite.value })
  phoneInvite.value = ''
}

const createPage = async () => {
  await http.post(`/api/groups/${groupId.value}/pages`, {
    title: pageTitle.value,
    slug: pageSlug.value,
    language: auth.language,
    description: '',
    tagsJson: '[]',
    titleDisplayStyle: 'Default',
  })
  pageTitle.value = ''
  pageSlug.value = ''
  await load()
}

const approve = async (memberId: string) => {
  await http.post(`/api/groups/${groupId.value}/approve`, { memberId })
  await load()
}

const reject = async (memberId: string) => {
  await http.post(`/api/groups/${groupId.value}/reject`, { memberId })
  await load()
}

const publish = async (id: string) => {
  await http.post(`/api/pages/${id}/publish`, { visibility: 'VisibleToGroup' })
  await load()
}

onMounted(load)
</script>

<template>
  <section class="space-y-4">
    <h1 class="text-2xl font-bold">Group Manage</h1>
    <p v-if="!auth.hasLeaderAccess(groupId)" class="rounded bg-red-100 p-3 text-red-700">You do not have leader access.</p>

    <div class="rounded-xl border bg-white p-4">
      <h2 class="mb-2 text-lg font-semibold">Invite by phone</h2>
      <input v-model="phoneInvite" class="w-full rounded border p-2" placeholder="+10000000008" />
      <button class="mt-2 rounded bg-slate-900 px-3 py-2 text-white" @click="invite">Invite</button>
    </div>

    <div class="rounded-xl border bg-white p-4">
      <h2 class="mb-2 text-lg font-semibold">Create Page Draft</h2>
      <input v-model="pageTitle" class="mb-2 w-full rounded border p-2" placeholder="Title" />
      <input v-model="pageSlug" class="w-full rounded border p-2" placeholder="Slug" />
      <button class="mt-2 rounded bg-blue-600 px-3 py-2 text-white" @click="createPage">Create</button>
    </div>

    <div class="space-y-2">
      <h2 class="text-lg font-semibold">Pages</h2>
      <article v-for="page in pages" :key="page.id" class="rounded-xl border bg-white p-3">
        <div>{{ page.title }} ({{ page.visibility }})</div>
        <button class="mt-2 rounded bg-green-600 px-3 py-1 text-white" @click="publish(page.id)">Publish</button>
      </article>
    </div>

    <div class="space-y-2">
      <h2 class="text-lg font-semibold">Pending Requests</h2>
      <article v-for="req in requests" :key="req.memberId" class="rounded border p-2">
        <div class="text-sm">Member: {{ req.memberId }}</div>
        <div class="text-sm text-slate-600">Status: {{ req.status }}</div>
        <div class="mt-2 flex gap-2">
          <button class="rounded bg-green-600 px-3 py-1 text-white" @click="approve(req.memberId)">Approve</button>
          <button class="rounded bg-red-600 px-3 py-1 text-white" @click="reject(req.memberId)">Reject</button>
        </div>
      </article>
    </div>

    <div class="space-y-2">
      <h2 class="text-lg font-semibold">All Memberships</h2>
      <article v-for="m in memberships" :key="m.memberId + m.status" class="rounded border p-2 text-sm">
        {{ m.memberId }} | {{ m.status }} | {{ m.role }}
      </article>
    </div>
  </section>
</template>
