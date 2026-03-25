<script setup lang="ts">
import AppActionButton from '../layout/AppActionButton.vue'
import AppBadge from '../layout/AppBadge.vue'
import AppEmptyState from '../layout/AppEmptyState.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'
import type { GroupPageDto } from '../../types/group'

const props = defineProps<{
  items: GroupPageDto[]
  canManage?: boolean
  canPublish?: boolean
  showCreateAction?: boolean
}>()

const emit = defineEmits<{
  (e: 'create'): void
  (e: 'open', slug: string): void
  (e: 'edit', pageId: string): void
  (e: 'delete', pageId: string): void
  (e: 'toggle-visibility', page: GroupPageDto): void
}>()

const dateLabel = (value?: string) => {
  if (!value) {
    return 'N/A'
  }

  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return value
  }

  return date.toLocaleDateString()
}

const visibilityVariant = (value: GroupPageDto['visibility']) => {
  if (value === 'VisiblePublic') {
    return 'success'
  }
  if (value === 'VisibleToGroup') {
    return 'info'
  }
  return 'warning'
}
</script>

<template>
  <AppSectionCard title="Pages" subtitle="Published and draft pages for this group.">
    <div class="mb-4 flex items-center justify-end">
      <AppActionButton
        v-if="props.showCreateAction ?? true"
        variant="primary"
        @click="emit('create')"
      >
        Create Page
      </AppActionButton>
    </div>

    <AppEmptyState
      v-if="props.items.length === 0"
      title="No pages yet"
      description="Create a page to share updates, events, and resources."
      :action-label="(props.showCreateAction ?? true) ? 'Create Page' : undefined"
      @action="emit('create')"
    />

    <ul v-else class="grid gap-3 md:grid-cols-2">
      <li v-for="page in props.items" :key="page.id" class="rounded-xl border border-slate-200 bg-slate-50 p-4">
        <div class="flex flex-wrap items-start justify-between gap-3">
          <div class="space-y-1">
            <h3 class="font-semibold text-slate-900">{{ page.title }}</h3>
            <p class="text-sm text-slate-600">{{ page.description || 'No description yet.' }}</p>
            <div class="flex flex-wrap items-center gap-2 text-xs">
              <AppBadge :variant="visibilityVariant(page.visibility)">
                {{ page.visibility }}
              </AppBadge>
              <span class="text-slate-500">Updated: {{ dateLabel(page.updatedUtc) }}</span>
            </div>
          </div>

          <div class="flex flex-wrap gap-2">
            <AppActionButton size="sm" @click="emit('open', page.slug)">Open</AppActionButton>

            <template v-if="props.canManage">
              <AppActionButton size="sm" variant="ghost" @click="emit('edit', page.id)">Edit</AppActionButton>
              <AppActionButton size="sm" variant="danger" @click="emit('delete', page.id)">Delete</AppActionButton>
              <AppActionButton
                v-if="props.canPublish"
                size="sm"
                variant="secondary"
                @click="emit('toggle-visibility', page)"
              >
                {{ page.visibility === 'InvisibleDraft' ? 'Publish' : 'Unpublish' }}
              </AppActionButton>
            </template>
          </div>
        </div>
      </li>
    </ul>
  </AppSectionCard>
</template>
