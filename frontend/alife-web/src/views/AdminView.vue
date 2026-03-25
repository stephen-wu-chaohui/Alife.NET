<script setup lang="ts">
import { ref } from 'vue'
import { groupService } from '../api/groupService'

const loading = ref(false)
const result = ref('')

const syncSermons = async () => {
  loading.value = true
  result.value = ''

  try {
    const response = await groupService.syncSermons()
    result.value = response.message || 'Sermon sync triggered.'
  } catch {
    result.value = 'Failed to trigger sermon sync.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <section class="mx-auto max-w-2xl space-y-4">
    <header class="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
      <h1 class="text-2xl font-bold text-slate-900">Admin</h1>
      <p class="text-sm text-slate-600">System-level operations for Alife administrators.</p>
    </header>

    <article class="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
      <h2 class="text-lg font-semibold text-slate-900">Sermons</h2>
      <p class="mt-1 text-sm text-slate-600">Run manual sync from connected sources.</p>
      <button
        class="mt-3 rounded bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-800 disabled:cursor-not-allowed disabled:opacity-60"
        type="button"
        :disabled="loading"
        @click="syncSermons"
      >
        {{ loading ? 'Syncing...' : 'Sync Sermons' }}
      </button>
    </article>

    <p v-if="result" class="rounded-lg border border-slate-200 bg-white p-3 text-sm text-slate-600">{{ result }}</p>
  </section>
</template>
