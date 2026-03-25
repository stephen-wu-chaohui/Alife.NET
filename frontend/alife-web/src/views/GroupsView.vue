<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { groupService } from '../services/groupService'
import type { GroupDto, GroupSummaryDto } from '../types'

const church = ref<GroupDto | null>(null)
const subgroups = ref<GroupSummaryDto[]>([])

onMounted(async () => {
  const data = await groupService.getChurch()
  church.value = data
  subgroups.value = await groupService.getSubgroups(data.id)
})
</script>

<template>
  <section class="space-y-4">
    <h1 class="text-2xl font-bold">Groups</h1>
    <article v-if="church" class="rounded-xl border bg-white p-4">
      <h2 class="text-xl font-semibold">{{ church.name }}</h2>
      <RouterLink class="text-blue-600" :to="`/groups/${church.id}`">Open church</RouterLink>
    </article>
    <div class="grid gap-3 md:grid-cols-2">
      <article v-for="group in subgroups" :key="group.id" class="rounded-xl border bg-white p-4">
        <h3 class="font-semibold">{{ group.name }}</h3>
        <p class="text-sm text-slate-600">{{ group.accessType }}</p>
        <RouterLink class="text-blue-600" :to="`/groups/${group.id}`">Details</RouterLink>
      </article>
    </div>
  </section>
</template>
