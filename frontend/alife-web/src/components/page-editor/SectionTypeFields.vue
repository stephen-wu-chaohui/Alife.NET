<script setup lang="ts">
import type { JsonMap, SectionType } from '../../types/page-editor'

const props = defineProps<{
  type: SectionType | ''
  contentJson: JsonMap
  styleJson: JsonMap
  disabled?: boolean
}>()

const emit = defineEmits<{
  (e: 'update:contentJson', value: JsonMap): void
  (e: 'update:styleJson', value: JsonMap): void
}>()

const readText = (source: JsonMap, key: string) => {
  const value = source[key]
  return typeof value === 'string' ? value : ''
}

const patchContent = (patch: JsonMap) => {
  emit('update:contentJson', { ...props.contentJson, ...patch })
}

const patchStyle = (patch: JsonMap) => {
  emit('update:styleJson', { ...props.styleJson, ...patch })
}
</script>

<template>
  <div class="space-y-2 rounded-xl border border-slate-200 bg-slate-50 p-3">
    <p class="text-xs font-medium uppercase tracking-wide text-slate-500">Section Type Helper Fields</p>

    <template v-if="props.type === 'Hero'">
      <input
        :value="readText(props.contentJson, 'headline')"
        :disabled="props.disabled"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="Headline"
        @input="patchContent({ headline: ($event.target as HTMLInputElement).value })"
      />
      <input
        :value="readText(props.contentJson, 'subheadline')"
        :disabled="props.disabled"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="Subheadline"
        @input="patchContent({ subheadline: ($event.target as HTMLInputElement).value })"
      />
      <input
        :value="readText(props.contentJson, 'backgroundImageUrl')"
        :disabled="props.disabled"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="Background image URL"
        @input="patchContent({ backgroundImageUrl: ($event.target as HTMLInputElement).value })"
      />
    </template>

    <template v-else-if="props.type === 'RichText'">
      <textarea
        :value="readText(props.contentJson, 'text')"
        :disabled="props.disabled"
        rows="5"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="Rich text content"
        @input="patchContent({ text: ($event.target as HTMLTextAreaElement).value })"
      />
    </template>

    <template v-else-if="props.type === 'GroupList'">
      <input
        :value="readText(props.contentJson, 'title')"
        :disabled="props.disabled"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="List title"
        @input="patchContent({ title: ($event.target as HTMLInputElement).value })"
      />
      <textarea
        :value="readText(props.contentJson, 'description')"
        :disabled="props.disabled"
        rows="3"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="List description"
        @input="patchContent({ description: ($event.target as HTMLTextAreaElement).value })"
      />
    </template>

    <template v-else-if="props.type === 'PageList'">
      <input
        :value="readText(props.contentJson, 'title')"
        :disabled="props.disabled"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="Page list title"
        @input="patchContent({ title: ($event.target as HTMLInputElement).value })"
      />
    </template>

    <template v-else-if="props.type === 'SermonList'">
      <input
        :value="readText(props.contentJson, 'title')"
        :disabled="props.disabled"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="Sermon list title"
        @input="patchContent({ title: ($event.target as HTMLInputElement).value })"
      />
      <input
        :value="readText(props.contentJson, 'youtubeChannelId')"
        :disabled="props.disabled"
        class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
        placeholder="YouTube channel ID"
        @input="patchContent({ youtubeChannelId: ($event.target as HTMLInputElement).value })"
      />
    </template>

    <template v-else>
      <p class="text-xs text-slate-500">No helper fields for this section type. Use raw JSON editors below.</p>
    </template>

    <input
      :value="readText(props.styleJson, 'className')"
      :disabled="props.disabled"
      class="w-full rounded border border-slate-300 px-2 py-1 text-sm disabled:bg-slate-100"
      placeholder="Optional style class"
      @input="patchStyle({ className: ($event.target as HTMLInputElement).value })"
    />
  </div>
</template>
