<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useAuthStore } from './stores/auth'
import logo from './assets/logo.png'

const auth = useAuthStore()
const toggleLanguageLabel = computed(() => auth.language.toUpperCase())
const primaryMembershipGroupId = computed(() => auth.memberships[0]?.groupId || '')

const toggleLanguage = () => {
  auth.setLanguage(auth.language === 'en' ? 'zh' : 'en')
}

onMounted(async () => {
  await auth.bootstrap()
})
</script>

<template>
  <div class="min-h-screen bg-gradient-to-b from-amber-50 to-slate-100 text-slate-900">
    <header class="border-b bg-white/90 backdrop-blur">
      <div class="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-3 px-4 py-3">
        <nav class="flex items-center gap-4">
          <RouterLink
            to="/"
            class="inline-flex h-10 items-center justify-center rounded-md border border-slate-300 bg-white px-2 text-slate-800"
            aria-label="Home"
            title="Home"
          >
            <img :src="logo" alt="Alife" class="h-7 w-auto" />
          </RouterLink>
          <RouterLink to="/sermons">Sermons</RouterLink>
          <RouterLink v-if="primaryMembershipGroupId" :to="`/groups/${primaryMembershipGroupId}`">My Group</RouterLink>
          <RouterLink v-if="!auth.loading && auth.isGuest" to="/onboarding">Onboarding</RouterLink>
          <RouterLink v-if="!auth.loading && auth.me?.isAdmin" to="/admin">Admin</RouterLink>
        </nav>

        <div class="flex items-center gap-2">
          <span v-if="!auth.loading && auth.me" class="text-sm text-slate-700">{{ auth.me.displayName || 'Guest' }}</span>
          <button class="rounded border px-3 py-1" @click="toggleLanguage">{{ toggleLanguageLabel }}</button>
        </div>
      </div>
    </header>

    <main class="mx-auto max-w-6xl px-4 py-6">
      <p v-if="auth.loading" class="rounded bg-white p-3">Loading identity...</p>
      <RouterView />
    </main>
  </div>
</template>
