<script setup lang="ts">
import AppActionButton from '../layout/AppActionButton.vue'
import AppBadge from '../layout/AppBadge.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'
import type { PageVisibility } from '../../types/group'
import type { PageEditModel } from '../../types/page-editor'

const props = defineProps<{
  model: PageEditModel
  canEditVisibility: boolean
  canPublish: boolean
  canDelete: boolean
  canSaveDraft: boolean
  isCreateMode: boolean
  isBusy: boolean
  message?: string
}>()

const emit = defineEmits<{
  (e: 'update:model', value: PageEditModel): void
  (e: 'save-draft'): void
  (e: 'publish'): void
  (e: 'delete'): void
  (e: 'cancel'): void
}>()

const visibilityOptions: PageVisibility[] = ['InvisibleDraft', 'VisibleToGroup', 'VisiblePublic']

const updateVisibility = (value: string) => {
  emit('update:model', {
    ...props.model,
    visibility: value as PageVisibility,
  })
}
</script>

<template>
  <div class="space-y-4">
    <AppSectionCard title="Page Settings" subtitle="Visibility and publishing controls.">
      <div class="space-y-3">
        <label class="block space-y-1">
          <span class="text-sm font-medium text-slate-700">Visibility</span>
          <select
            :value="props.model.visibility"
            :disabled="!props.canEditVisibility"
            class="w-full rounded-lg border border-slate-300 px-3 py-2 disabled:bg-slate-100"
            @change="updateVisibility(($event.target as HTMLSelectElement).value)"
          >
            <option v-for="option in visibilityOptions" :key="option" :value="option">{{ option }}</option>
          </select>
          <p v-if="!props.canEditVisibility" class="text-xs text-slate-500">Only leader/co-leader can edit visibility.</p>
        </label>

        <div class="flex flex-wrap items-center gap-2">
          <AppBadge variant="warning">Draft: InvisibleDraft</AppBadge>
          <AppBadge variant="info">Group: VisibleToGroup</AppBadge>
          <AppBadge variant="success">Public: VisiblePublic</AppBadge>
        </div>

        <div class="space-y-2">
          <AppActionButton
            block
            variant="primary"
            :disabled="!props.canSaveDraft || props.isBusy"
            @click="emit('save-draft')"
          >
            Save Draft
          </AppActionButton>
          <AppActionButton
            block
            variant="secondary"
            :disabled="!props.canPublish || props.isBusy"
            @click="emit('publish')"
          >
            Publish
          </AppActionButton>
          <AppActionButton
            v-if="!props.isCreateMode"
            block
            variant="danger"
            :disabled="!props.canDelete || props.isBusy"
            @click="emit('delete')"
          >
            Delete
          </AppActionButton>
          <AppActionButton block variant="ghost" @click="emit('cancel')">Cancel</AppActionButton>
        </div>
      </div>
    </AppSectionCard>

    <AppSectionCard title="Editing Tips" dense>
      <ul class="list-disc space-y-1 pl-5 text-xs text-slate-600">
        <li>Save draft frequently while editing sections.</li>
        <li>Use publish only when content is ready for members.</li>
        <li>Raw JSON fields are available for advanced customization.</li>
      </ul>
      <p v-if="props.message" class="mt-3 rounded-lg border border-slate-200 bg-slate-50 p-2 text-xs text-slate-700">{{ props.message }}</p>
    </AppSectionCard>
  </div>
</template>
