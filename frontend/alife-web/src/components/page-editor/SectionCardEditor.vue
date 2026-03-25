<script setup lang="ts">
import { ref, watch } from 'vue'
import AppActionButton from '../layout/AppActionButton.vue'
import AppSectionCard from '../layout/AppSectionCard.vue'
import RawJsonEditor from './RawJsonEditor.vue'
import SectionTypeFields from './SectionTypeFields.vue'
import type { JsonMap, SectionEditModel, SectionType } from '../../types/page-editor'

const props = defineProps<{
  section: SectionEditModel
  index: number
  total: number
  canEdit: boolean
  typeError?: string
}>()

const emit = defineEmits<{
  (e: 'update', value: SectionEditModel): void
  (e: 'remove'): void
  (e: 'move-up'): void
  (e: 'move-down'): void
}>()

const sectionTypes: SectionType[] = ['Hero', 'RichText', 'PostFeed', 'Sermon', 'GroupList', 'PageList', 'SermonList']

const stringifyPretty = (value: unknown) => JSON.stringify(value ?? {}, null, 2)

const contentText = ref(stringifyPretty(props.section.contentJson))
const styleText = ref(stringifyPretty(props.section.styleJson))
const contentError = ref('')
const styleError = ref('')
const rawOpen = ref(false)

watch(
  () => props.section.contentJson,
  (next) => {
    contentText.value = stringifyPretty(next)
    contentError.value = ''
  },
  { deep: true },
)

watch(
  () => props.section.styleJson,
  (next) => {
    styleText.value = stringifyPretty(next)
    styleError.value = ''
  },
  { deep: true },
)

const patchSection = (patch: Partial<SectionEditModel>) => {
  emit('update', { ...props.section, ...patch })
}

const parseJson = (value: string): { ok: true; data: JsonMap } | { ok: false; error: string } => {
  try {
    const parsed = JSON.parse(value) as unknown
    if (!parsed || typeof parsed !== 'object' || Array.isArray(parsed)) {
      return { ok: false, error: 'JSON must be an object.' }
    }

    return { ok: true, data: parsed as JsonMap }
  } catch {
    return { ok: false, error: 'Invalid JSON syntax.' }
  }
}

const onContentRawChange = (value: string) => {
  contentText.value = value
  const parsed = parseJson(value)
  if (!parsed.ok) {
    contentError.value = parsed.error
    return
  }

  contentError.value = ''
  patchSection({ contentJson: parsed.data })
}

const onStyleRawChange = (value: string) => {
  styleText.value = value
  const parsed = parseJson(value)
  if (!parsed.ok) {
    styleError.value = parsed.error
    return
  }

  styleError.value = ''
  patchSection({ styleJson: parsed.data })
}
</script>

<template>
  <AppSectionCard dense>
    <div class="flex flex-wrap items-center justify-between gap-2">
      <h3 class="text-sm font-semibold text-slate-900">Section {{ props.index + 1 }}</h3>
      <div class="flex flex-wrap gap-2">
        <AppActionButton size="sm" :disabled="props.index === 0 || !props.canEdit" @click="emit('move-up')">Move Up</AppActionButton>
        <AppActionButton size="sm" :disabled="props.index === props.total - 1 || !props.canEdit" @click="emit('move-down')">Move Down</AppActionButton>
        <AppActionButton size="sm" variant="danger" :disabled="!props.canEdit" @click="emit('remove')">Remove</AppActionButton>
      </div>
    </div>

    <div class="mt-3 space-y-3">
      <label class="block space-y-1">
        <span class="text-sm font-medium text-slate-700">Type</span>
        <select
          :value="props.section.type"
          :disabled="!props.canEdit"
          class="w-full rounded-lg border border-slate-300 px-3 py-2 disabled:bg-slate-100"
          @change="patchSection({ type: ($event.target as HTMLSelectElement).value as SectionEditModel['type'] })"
        >
          <option value="">Select type</option>
          <option v-for="sectionType in sectionTypes" :key="sectionType" :value="sectionType">{{ sectionType }}</option>
        </select>
        <p v-if="props.typeError" class="text-xs text-red-600">{{ props.typeError }}</p>
      </label>

      <SectionTypeFields
        :type="props.section.type"
        :content-json="props.section.contentJson"
        :style-json="props.section.styleJson"
        :disabled="!props.canEdit"
        @update:content-json="patchSection({ contentJson: $event })"
        @update:style-json="patchSection({ styleJson: $event })"
      />

      <div class="rounded-xl border border-slate-200 bg-slate-50 p-3">
        <button
          type="button"
          class="text-xs font-medium uppercase tracking-wide text-slate-600"
          @click="rawOpen = !rawOpen"
        >
          {{ rawOpen ? 'Hide Raw JSON' : 'Show Raw JSON' }}
        </button>
        <div v-if="rawOpen" class="mt-3 space-y-3">
          <RawJsonEditor
            label="contentJson"
            :model-value="contentText"
            :parse-error="contentError"
            :disabled="!props.canEdit"
            @update:model-value="onContentRawChange"
          />

          <RawJsonEditor
            label="styleJson"
            :model-value="styleText"
            :parse-error="styleError"
            :disabled="!props.canEdit"
            @update:model-value="onStyleRawChange"
          />
        </div>
      </div>
    </div>
  </AppSectionCard>
</template>
