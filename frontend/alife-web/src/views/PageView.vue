<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { groupService } from '../api/groupService'
import { pageService } from '../services/pageService'
import { useAuthStore } from '../stores/auth'
import type { GroupPageDto } from '../types/group'
import type { SectionEditModel } from '../types/page-editor'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const page = ref<GroupPageDto | null>(null)
const sections = ref<SectionEditModel[]>([])
const subgroupItems = ref<Array<{ id: string; name: string; accessType: string }>>([])
const groupPageItems = ref<Array<{ id: string; title: string; slug: string; visibility: string }>>([])
const loading = ref(false)
const error = ref('')

const slug = computed(() => String(route.params.slug || ''))

const load = async () => {
  if (!slug.value) {
    return
  }

  loading.value = true
  error.value = ''

  try {
    page.value = await groupService.getPageBySlug(slug.value, auth.language)
    sections.value = page.value?.id ? await pageService.getPageSections(page.value.id) : []
    if (page.value?.ownerGroupId) {
      const [subgroups, pages] = await Promise.all([
        groupService.getSubgroups(page.value.ownerGroupId),
        groupService.getGroupPages(page.value.ownerGroupId, auth.language),
      ])
      subgroupItems.value = subgroups
      groupPageItems.value = pages
    } else {
      subgroupItems.value = []
      groupPageItems.value = []
    }
  } catch {
    error.value = 'Page not found or not accessible for your membership.'
    sections.value = []
    subgroupItems.value = []
    groupPageItems.value = []
  } finally {
    loading.value = false
  }
}

const openEditor = async () => {
  if (!page.value?.id || !page.value.ownerGroupId) {
    return
  }

  await router.push(`/pages/${page.value.id}/edit?groupId=${page.value.ownerGroupId}`)
}

onMounted(load)
watch([slug, () => auth.language], load)

const readText = (source: Record<string, unknown>, ...keys: string[]) => {
  for (const key of keys) {
    const value = source[key]
    if (typeof value === 'string' && value.trim()) {
      return value
    }
  }

  return ''
}

const parseLimit = (source: Record<string, unknown>, key: string, fallback = 5) => {
  const raw = source[key]
  if (typeof raw === 'number' && Number.isFinite(raw) && raw > 0) {
    return Math.floor(raw)
  }

  if (typeof raw === 'string') {
    const parsed = Number.parseInt(raw, 10)
    if (Number.isFinite(parsed) && parsed > 0) {
      return parsed
    }
  }

  return fallback
}
</script>

<template>
  <section class="mx-auto max-w-3xl space-y-4">
    <p v-if="loading" class="rounded-lg border border-slate-200 bg-white p-3 text-slate-600">Loading page...</p>
    <p v-else-if="error" class="rounded-lg border border-red-200 bg-red-50 p-3 text-red-700">{{ error }}</p>

    <article v-else-if="page" class="space-y-4 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <header class="space-y-2 border-b border-slate-200 pb-3">
        <h1 class="text-3xl font-bold text-slate-900">{{ page.title }}</h1>
        <p class="text-sm text-slate-600">{{ page.description || 'No description for this page yet.' }}</p>
        <div class="flex flex-wrap gap-2 text-xs">
          <span class="rounded-full bg-slate-100 px-2 py-1 text-slate-700">Slug: {{ page.slug }}</span>
          <span class="rounded-full bg-slate-100 px-2 py-1 text-slate-700">Visibility: {{ page.visibility }}</span>
        </div>
      </header>

      <div class="space-y-4">
        <template v-for="section in sections" :key="section.id || `${section.order}-${section.type}`">
          <section
            v-if="section.type === 'Hero'"
            class="overflow-hidden rounded-lg border border-slate-200"
          >
            <div
              class="bg-cover bg-center px-5 py-12 text-white"
              :style="{
                backgroundImage: `linear-gradient(rgba(15, 23, 42, 0.45), rgba(15, 23, 42, 0.45)), url(${readText(section.contentJson, 'backgroundImage', 'backgroundImageUrl') || ''})`,
              }"
            >
              <h2 class="text-2xl font-bold">
                {{ readText(section.contentJson, 'title', 'headline') || 'Hero Section' }}
              </h2>
              <p class="mt-2 text-sm text-slate-100">
                {{ readText(section.contentJson, 'subtitle', 'subheadline') || 'No subtitle yet.' }}
              </p>
            </div>
          </section>

          <section
            v-else-if="section.type === 'RichText'"
            class="rounded-lg border border-slate-200 bg-slate-50 p-4 text-slate-700"
          >
            <p class="whitespace-pre-wrap">
              {{ readText(section.contentJson, 'text') || 'No rich text content yet.' }}
            </p>
          </section>

          <section
            v-else-if="section.type === 'GroupList'"
            class="rounded-lg border border-slate-200 bg-white p-4"
          >
            <h3 class="text-lg font-semibold text-slate-900">
              {{ readText(section.contentJson, 'title') || 'Groups' }}
            </h3>
            <p v-if="readText(section.contentJson, 'description')" class="mt-1 text-sm text-slate-600">
              {{ readText(section.contentJson, 'description') }}
            </p>
            <ul class="mt-3 grid gap-2 sm:grid-cols-2">
              <li
                v-for="group in subgroupItems.slice(0, parseLimit(section.contentJson, 'limit', 6))"
                :key="group.id"
                class="rounded border border-slate-200 bg-slate-50 px-3 py-2"
              >
                <p class="font-medium text-slate-900">{{ group.name }}</p>
                <p class="text-xs text-slate-500">Access: {{ group.accessType }}</p>
              </li>
            </ul>
            <p v-if="subgroupItems.length === 0" class="mt-3 text-sm text-slate-500">No groups available.</p>
          </section>

          <section
            v-else-if="section.type === 'PageList'"
            class="rounded-lg border border-slate-200 bg-white p-4"
          >
            <h3 class="text-lg font-semibold text-slate-900">
              {{ readText(section.contentJson, 'title') || 'Pages' }}
            </h3>
            <ul class="mt-3 space-y-2">
              <li
                v-for="item in groupPageItems.slice(0, parseLimit(section.contentJson, 'limit', 8))"
                :key="item.id"
                class="rounded border border-slate-200 bg-slate-50 px-3 py-2"
              >
                <router-link class="font-medium text-blue-700 hover:underline" :to="`/pages/${item.slug}`">
                  {{ item.title }}
                </router-link>
                <p class="text-xs text-slate-500">Visibility: {{ item.visibility }}</p>
              </li>
            </ul>
            <p v-if="groupPageItems.length === 0" class="mt-3 text-sm text-slate-500">No pages available.</p>
          </section>

          <section
            v-else-if="section.type === 'SermonList'"
            class="rounded-lg border border-slate-200 bg-white p-4"
          >
            <h3 class="text-lg font-semibold text-slate-900">
              {{ readText(section.contentJson, 'title') || 'Sermons' }}
            </h3>
            <p class="mt-1 text-sm text-slate-600">
              Sermons are synced into this section. Set a YouTube channel to drive updates.
            </p>
            <a
              v-if="readText(section.contentJson, 'youtubeChannelId')"
              class="mt-3 inline-flex rounded border border-red-300 px-3 py-2 text-sm text-red-700 hover:bg-red-50"
              :href="`https://www.youtube.com/channel/${readText(section.contentJson, 'youtubeChannelId')}`"
              target="_blank"
              rel="noopener noreferrer"
            >
              Open YouTube Channel
            </a>
          </section>

          <section
            v-else
            class="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-4 text-sm text-slate-600"
          >
            {{ section.type }} section configured.
          </section>
        </template>

        <div
          v-if="sections.length === 0"
          class="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-4 text-sm text-slate-600"
        >
          No sections yet.
        </div>
      </div>

      <div class="flex flex-wrap gap-2">
        <button
          v-if="page.ownerGroupId"
          class="rounded border border-blue-300 px-3 py-2 text-sm text-blue-700 hover:bg-blue-50"
          type="button"
          @click="openEditor"
        >
          Edit Page
        </button>
      </div>
    </article>
  </section>
</template>
