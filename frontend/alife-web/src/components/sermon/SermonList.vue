<script setup lang="ts">
import { ref } from 'vue'
import { normalizeApiError } from '../../api/http'
import { sermonService } from '../../services/sermonService'
import type { SermonDto } from '../../services/sermonService'

const sermons = ref<SermonDto[]>([])
const initialLoading = ref(false)
const isRefreshing = ref(false)
const error = ref('')

const loadSermons = async ({ initial = false }: { initial?: boolean } = {}) => {
  if (initial) {
    initialLoading.value = true
  } else {
    isRefreshing.value = true
  }

  error.value = ''

  try {
    sermons.value = await sermonService.getLatest()
  } catch (err) {
    error.value = normalizeApiError(err).message
  } finally {
    if (initial) {
      initialLoading.value = false
    } else {
      isRefreshing.value = false
    }
  }
}

await loadSermons({ initial: true })
</script>

<template>
  <section class="space-y-4">
    <header class="flex items-center justify-between gap-3">
      <div>
        <h1 class="text-2xl font-bold text-slate-900">Latest Sermons</h1>
        <p class="text-sm text-slate-600">Watch the latest messages from the Alife channel.</p>
      </div>
      <button
        type="button"
        class="rounded-md border border-slate-300 bg-white px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100 disabled:cursor-not-allowed disabled:opacity-60"
        :disabled="isRefreshing || initialLoading"
        @click="loadSermons()"
      >
        {{ isRefreshing ? 'Refreshing...' : 'Refresh' }}
      </button>
    </header>

    <p v-if="error && sermons.length === 0" class="rounded-lg border border-red-200 bg-red-50 p-3 text-sm text-red-700">
      {{ error }}
    </p>
    <p v-else-if="sermons.length === 0" class="rounded-lg border border-slate-200 bg-white p-3 text-sm text-slate-600">
      No sermons available right now.
    </p>

    <p v-if="error && sermons.length > 0" class="rounded-lg border border-amber-200 bg-amber-50 p-3 text-sm text-amber-700">
      {{ error }}
    </p>

    <div v-if="sermons.length > 0" class="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
      <article
        v-for="sermon in sermons"
        :key="sermon.id"
        class="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-sm"
      >
        <img
          v-if="sermon.thumbnailUrl"
          :src="sermon.thumbnailUrl"
          :alt="sermon.title"
          class="h-44 w-full object-cover"
          loading="lazy"
        />
        <div v-else class="h-44 w-full bg-slate-100" />

        <div class="space-y-2 p-4">
          <h2 class="line-clamp-2 text-base font-semibold text-slate-900">{{ sermon.title }}</h2>
          <p class="text-sm text-slate-600">{{ sermon.speakerName || 'Guest Speaker' }}</p>

          <a
            v-if="sermon.videoUrl"
            :href="sermon.videoUrl"
            target="_blank"
            rel="noopener noreferrer"
            class="inline-flex text-sm font-medium text-blue-700 hover:text-blue-600"
          >
            Watch sermon
          </a>
        </div>
      </article>
    </div>
  </section>
</template>
