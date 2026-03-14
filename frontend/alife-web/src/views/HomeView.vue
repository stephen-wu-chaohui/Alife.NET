<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { useAuthStore } from '../stores/auth'
import { http } from '../api/http'

const auth = useAuthStore()
const pages = ref<any[]>([])

const load = async () => {
  const { data } = await http.get('/api/pages/global', { params: { lang: auth.language } })
  pages.value = data
}

onMounted(load)
watch(() => auth.language, load)
</script>

<template>
  <div class="space-y-4">
    <h1 class="text-3xl font-bold">Alife</h1>
    <p class="text-slate-600">Global pages</p>
    <div class="grid gap-3 md:grid-cols-2">
      <article v-for="page in pages" :key="page.id" class="rounded-xl border bg-white p-4">
        <h2 class="text-xl font-semibold">{{ page.title }}</h2>
        <p class="text-sm text-slate-500">{{ page.description }}</p>
        <p class="mt-2 text-sm text-blue-600">slug: {{ page.slug }}</p>
      </article>
    </div>
  </div>
</template>
