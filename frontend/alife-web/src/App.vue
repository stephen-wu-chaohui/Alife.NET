<script setup lang="ts">
import { onMounted } from 'vue'
import { useAuthStore } from './stores/auth'

const auth = useAuthStore()

onMounted(async () => {
  await auth.bootstrap()
})
</script>

<template>
  <div class="min-h-screen bg-gradient-to-b from-amber-50 to-slate-100 text-slate-900">
    <header class="border-b bg-white/90 backdrop-blur">
      <div class="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-3 px-4 py-3">
        <nav class="flex items-center gap-4">
          <RouterLink to="/" class="font-bold">Alife</RouterLink>
          <RouterLink to="/groups">Groups</RouterLink>
          <RouterLink to="/onboarding">Onboarding</RouterLink>
        </nav>

        <div class="flex items-center gap-2">
          <button class="rounded border px-2 py-1" @click="auth.setLanguage('en')">EN</button>
          <button class="rounded border px-2 py-1" @click="auth.setLanguage('zh')">ZH</button>
          <button class="rounded bg-slate-900 px-3 py-1 text-white" @click="auth.logout">Reset Guest</button>
        </div>
      </div>
    </header>

    <main class="mx-auto max-w-6xl px-4 py-6">
      <p v-if="auth.loading" class="rounded bg-white p-3">Loading identity...</p>
      <p v-else-if="auth.me" class="mb-4 rounded bg-white p-3 text-sm">
        Signed in as: {{ auth.me.displayName || 'Guest' }} | Registered: {{ auth.me.isRegistered }}
      </p>
      <RouterView />
    </main>
  </div>
</template>
