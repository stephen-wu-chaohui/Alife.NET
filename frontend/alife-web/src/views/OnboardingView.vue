<script setup lang="ts">
import { computed, nextTick, ref } from 'vue'
import { useRouter } from 'vue-router'
import { http, type ApiError } from '../api/http'
import { useAuthStore } from '../stores/auth'

const auth = useAuthStore()
const router = useRouter()

type PhoneActionResponse = {
  ok: boolean
  phoneE164?: string
  displayName?: string
  sex?: string
  age?: number | null
  email?: string
  isRegistered?: boolean
}

const phoneInput = ref('')
const canonicalPhoneE164 = ref('')
const code = ref('')
const name = ref('')
const sex = ref('Unknown')
const age = ref<number | null>(null)
const email = ref('')
const message = ref('')
const startSucceeded = ref(false)
const phoneConfirmed = ref(false)
const existingPhoneDetected = ref(false)
const isStarting = ref(false)
const isConfirming = ref(false)
const isRegistering = ref(false)
const codeInputRef = ref<HTMLInputElement | null>(null)
const nameInputRef = ref<HTMLInputElement | null>(null)

const getErrorMessage = (error: unknown, fallback: string) => {
  const apiError = error as Partial<ApiError> | undefined
  if (apiError?.status === 401) {
    return 'Session is not ready. Guest sign-in failed; please try again shortly.'
  }

  return apiError?.message || fallback
}

const isPhoneValid = computed(() => {
  const input = phoneInput.value.trim()
  if (!input) return false
  if (!/^\+?[\d\s\-()]+$/.test(input)) return false

  const digitCount = input.replace(/\D/g, '').length
  return digitCount >= 7 && digitCount <= 15
})
const canStart = computed(() => isPhoneValid.value && !isStarting.value)
const canConfirm = computed(() => startSucceeded.value && code.value.trim().length > 0 && !isConfirming.value)
const canRegister = computed(() => phoneConfirmed.value && !isRegistering.value)

const start = async () => {
  if (!canStart.value) return
  isStarting.value = true
  try {
    await auth.bootstrap()
    const { data } = await http.post<PhoneActionResponse>('/api/members/phone/start', {
      phoneE164: phoneInput.value.trim(),
    })

    canonicalPhoneE164.value = data.phoneE164 ?? phoneInput.value.trim()
    phoneInput.value = canonicalPhoneE164.value
    startSucceeded.value = true
    phoneConfirmed.value = false
    existingPhoneDetected.value = false
    await nextTick()
    codeInputRef.value?.focus()
    message.value = 'Verification started.'
  } catch (error) {
    message.value = getErrorMessage(error, 'Unable to start verification.')
  } finally {
    isStarting.value = false
  }
}

const confirm = async () => {
  if (!canConfirm.value) return
  isConfirming.value = true
  try {
    await auth.bootstrap()
    const phoneForConfirm = canonicalPhoneE164.value || phoneInput.value.trim()
    const { data } = await http.post<PhoneActionResponse>('/api/members/phone/confirm', {
      phoneE164: phoneForConfirm,
      code: code.value.trim(),
    })

    canonicalPhoneE164.value = data.phoneE164 ?? phoneForConfirm
    phoneInput.value = canonicalPhoneE164.value

    name.value = data.displayName ?? ''
    sex.value = data.sex ?? 'Unknown'
    age.value = data.age ?? null
    email.value = data.email ?? ''
    existingPhoneDetected.value =
      !!data.isRegistered ||
      !!data.displayName ||
      !!data.sex ||
      data.age !== undefined ||
      !!data.email
    phoneConfirmed.value = true
    await nextTick()
    nameInputRef.value?.focus()
    message.value = 'Phone verified.'
  } catch (error) {
    message.value = getErrorMessage(error, 'Unable to confirm code.')
  } finally {
    isConfirming.value = false
  }
}

const register = async () => {
  if (!canRegister.value) return
  isRegistering.value = true
  try {
    await auth.bootstrap()
    await http.post('/api/members/register', {
      name: name.value,
      sex: sex.value,
      age: age.value,
      email: email.value,
    })
    await auth.fetchMe()
    message.value = 'Registered successfully.'
    await router.push('/')
  } catch (error) {
    message.value = getErrorMessage(error, 'Unable to complete registration.')
  } finally {
    isRegistering.value = false
  }
}
</script>

<template>
  <section class="mx-auto max-w-xl space-y-4 rounded-xl border bg-white p-6">
    <h1 class="text-2xl font-bold">Onboarding</h1>
    <input v-model="phoneInput" class="w-full rounded border p-2" placeholder="Input your number here" />
    <button
      class="rounded bg-slate-900 px-3 py-2 text-white disabled:cursor-not-allowed disabled:opacity-50"
      :disabled="!canStart"
      @click="start"
    >
      Start Verification
    </button>
    
    <template v-if="startSucceeded">
      <input ref="codeInputRef" v-model="code" class="w-full rounded border p-2" placeholder="6 digit code" />
      <button
        class="rounded bg-slate-900 px-3 py-2 text-white"
        @click="confirm"
      >
        Confirm
      </button>
    </template>

    <template v-if="phoneConfirmed">
      <p
        class="rounded px-3 py-2 text-sm font-medium"
        :class="existingPhoneDetected ? 'bg-amber-100 text-amber-900' : 'bg-emerald-100 text-emerald-900'"
      >
        {{ existingPhoneDetected ? 'Existing account' : 'New account' }}
      </p>
      <input ref="nameInputRef" v-model="name" class="w-full rounded border p-2" placeholder="Display Name" />
      <input v-model="sex" class="w-full rounded border p-2" placeholder="Sex" />
      <input v-model.number="age" class="w-full rounded border p-2" type="number" placeholder="Age" />
      <input v-model="email" class="w-full rounded border p-2" placeholder="Email" />
      <button
        class="rounded bg-blue-600 px-3 py-2 text-white disabled:cursor-not-allowed disabled:opacity-50"
        :disabled="!canRegister"
        @click="register"
      >
        {{ existingPhoneDetected ? 'Login' : 'Complete Registration' }}
      </button>
    </template>

    <p class="text-sm text-slate-600">{{ message }}</p>
  </section>
</template>
