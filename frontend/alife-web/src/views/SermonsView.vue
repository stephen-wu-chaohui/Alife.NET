<script setup lang="ts">
import SermonList from '../components/sermon/SermonList.vue'
import SermonCardSkeleton from '../components/sermon/SermonCardSkeleton.vue'
</script>

<template>
  <Suspense timeout="0">
    <template #default>
      <SermonList />
    </template>

    <template #fallback>
      <section class="space-y-4">
        <header class="space-y-2">
          <div class="h-8 w-56 animate-pulse rounded bg-slate-200" />
          <div class="h-4 w-80 max-w-full animate-pulse rounded bg-slate-200" />
        </header>

        <div class="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
          <SermonCardSkeleton v-for="i in 6" :key="i" />
        </div>
      </section>
    </template>
  </Suspense>
</template>
