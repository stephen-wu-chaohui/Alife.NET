<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { http } from '../api/http'
import { useAuthStore } from '../stores/auth'

const auth = useAuthStore()
const router = useRouter()

const phoneE164 = ref('')
const code = ref('000000')
const name = ref('')
const sex = ref('Unknown')
const age = ref<number | null>(null)
const email = ref('')
const message = ref('')

const start = async () => {
  await http.post('/api/members/phone/start', { phoneE164: phoneE164.value })
  message.value = 'Verification started (stub code is 000000).'
}

const confirm = async () => {
  await http.post('/api/members/phone/confirm', { phoneE164: phoneE164.value, code: code.value })
  message.value = 'Phone verified.'
}

const register = async () => {
  await http.post('/api/members/register', {
    name: name.value,
    sex: sex.value,
    age: age.value,
    email: email.value,
  })
  await auth.fetchMe()
  message.value = 'Registered successfully.'
  await router.push('/')
}
</script>

<template>
  <section class="mx-auto max-w-xl space-y-4 rounded-xl border bg-white p-6">
    <h1 class="text-2xl font-bold">Onboarding</h1>
    <input v-model="phoneE164" class="w-full rounded border p-2" placeholder="+10000000009" />
    <button class="rounded bg-slate-900 px-3 py-2 text-white" @click="start">Start Verify</button>
    <input v-model="code" class="w-full rounded border p-2" placeholder="Code" />
    <button class="rounded bg-slate-900 px-3 py-2 text-white" @click="confirm">Confirm</button>
    <input v-model="name" class="w-full rounded border p-2" placeholder="Display Name" />
    <input v-model="sex" class="w-full rounded border p-2" placeholder="Sex" />
    <input v-model.number="age" class="w-full rounded border p-2" type="number" placeholder="Age" />
    <input v-model="email" class="w-full rounded border p-2" placeholder="Email" />
    <button class="rounded bg-blue-600 px-3 py-2 text-white" @click="register">Complete Registration</button>
    <p class="text-sm text-slate-600">{{ message }}</p>
  </section>
</template>
