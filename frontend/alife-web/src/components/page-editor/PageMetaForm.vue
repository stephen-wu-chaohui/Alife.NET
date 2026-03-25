<script setup lang="ts">
import AppSectionCard from '../layout/AppSectionCard.vue'
import type { PageEditModel } from '../../types/page-editor'

const props = defineProps<{
  model: PageEditModel
  canEdit: boolean
  isCreateMode: boolean
  titleError?: string
}>()

const emit = defineEmits<{
  (e: 'update:model', value: PageEditModel): void
}>()

const updateField = <K extends keyof PageEditModel>(key: K, value: PageEditModel[K]) => {
  emit('update:model', { ...props.model, [key]: value })
}

const tagsText = () => props.model.tags.join(', ')

const onTagsInput = (value: string) => {
  const tags = value
    .split(',')
    .map((item) => item.trim())
    .filter(Boolean)
  updateField('tags', tags)
}
</script>

<template>
  <AppSectionCard title="Page Metadata" subtitle="Core page identity and discovery fields.">

    <div class="space-y-4">
      <label class="block space-y-1">
        <span class="text-sm font-medium text-slate-700">Title</span>
        <input
          :value="props.model.title"
          :disabled="!props.canEdit"
          class="w-full rounded-md border border-slate-300 px-3 py-2 disabled:bg-slate-100"
          placeholder="Page title"
          @input="updateField('title', ($event.target as HTMLInputElement).value)"
        />
        <p v-if="props.titleError" class="text-xs text-red-600">{{ props.titleError }}</p>
      </label>

      <label class="block space-y-1">
        <span class="text-sm font-medium text-slate-700">Description</span>
        <textarea
          :value="props.model.description"
          :disabled="!props.canEdit"
          rows="4"
          class="w-full rounded-lg border border-slate-300 px-3 py-2 disabled:bg-slate-100"
          placeholder="Page summary"
          @input="updateField('description', ($event.target as HTMLTextAreaElement).value)"
        />
      </label>

      <div class="grid gap-3 sm:grid-cols-2">
        <label class="block space-y-1">
          <span class="text-sm font-medium text-slate-700">Slug</span>
          <input
            :value="props.model.slug"
            :disabled="!props.isCreateMode || !props.canEdit"
            class="w-full rounded-md border border-slate-300 px-3 py-2 disabled:bg-slate-100"
            @input="updateField('slug', ($event.target as HTMLInputElement).value)"
          />
        </label>

        <label class="block space-y-1">
          <span class="text-sm font-medium text-slate-700">Language</span>
          <input
            :value="props.model.language"
            :disabled="!props.canEdit"
            class="w-full rounded-md border border-slate-300 px-3 py-2 disabled:bg-slate-100"
            @input="updateField('language', ($event.target as HTMLInputElement).value)"
          />
        </label>
      </div>

      <div class="grid gap-3 sm:grid-cols-2">
        <label class="block space-y-1">
          <span class="text-sm font-medium text-slate-700">Tags</span>
          <input
            :value="tagsText()"
            :disabled="!props.canEdit"
            class="w-full rounded-md border border-slate-300 px-3 py-2 disabled:bg-slate-100"
            placeholder="welcome, youth, sunday"
            @input="onTagsInput(($event.target as HTMLInputElement).value)"
          />
        </label>

        <label class="block space-y-1">
          <span class="text-sm font-medium text-slate-700">Title Display Style</span>
          <input
            :value="props.model.titleDisplayStyle"
            :disabled="!props.canEdit"
            class="w-full rounded-md border border-slate-300 px-3 py-2 disabled:bg-slate-100"
            placeholder="Default"
            @input="updateField('titleDisplayStyle', ($event.target as HTMLInputElement).value)"
          />
        </label>
      </div>
    </div>
  </AppSectionCard>
</template>
