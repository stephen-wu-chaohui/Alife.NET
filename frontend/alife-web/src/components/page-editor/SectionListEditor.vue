<script setup lang="ts">
import AppActionButton from '../layout/AppActionButton.vue'
import AppEmptyState from '../layout/AppEmptyState.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'
import SectionCardEditor from './SectionCardEditor.vue'
import type { SectionEditModel } from '../../types/page-editor'

const props = defineProps<{
  sections: SectionEditModel[]
  canEdit: boolean
  sectionTypeErrors: string[]
}>()

const emit = defineEmits<{
  (e: 'add'): void
  (e: 'update', payload: { index: number; section: SectionEditModel }): void
  (e: 'remove', index: number): void
  (e: 'move-up', index: number): void
  (e: 'move-down', index: number): void
}>()
</script>

<template>
  <AppSectionCard title="Section List" subtitle="Compose your page with modular content blocks.">
    <div class="mb-4 flex flex-wrap items-center justify-between gap-2">
      <p class="text-sm text-slate-600">Reorder sections with move controls and configure each section below.</p>
      <AppActionButton variant="primary" :disabled="!props.canEdit" @click="emit('add')">Add Section</AppActionButton>
    </div>

    <AppEmptyState
      v-if="props.sections.length === 0"
      title="No sections yet"
      description="Add a section to start building this page."
      action-label="Add Section"
      @action="emit('add')"
    />

    <div v-else class="space-y-3">
      <SectionCardEditor
        v-for="(section, index) in props.sections"
        :key="`${section.id ?? 'new'}-${index}`"
        :section="section"
        :index="index"
        :total="props.sections.length"
        :can-edit="props.canEdit"
        :type-error="props.sectionTypeErrors[index]"
        @update="emit('update', { index, section: $event })"
        @remove="emit('remove', index)"
        @move-up="emit('move-up', index)"
        @move-down="emit('move-down', index)"
      />
    </div>
  </AppSectionCard>
</template>
