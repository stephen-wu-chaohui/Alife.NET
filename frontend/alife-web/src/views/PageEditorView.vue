<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppActionButton from '../components/layout/AppActionButton.vue'
import AppBadge from '../components/layout/AppBadge.vue'
import PageEditorShell from '../components/page-editor/PageEditorShell.vue'
import PageMetaForm from '../components/page-editor/PageMetaForm.vue'
import PageSettingsPanel from '../components/page-editor/PageSettingsPanel.vue'
import SectionListEditor from '../components/page-editor/SectionListEditor.vue'
import { groupService } from '../api/groupService'
import { useAuthStore } from '../stores/auth'
import type { GroupPageDto, PageVisibility } from '../types/group'
import type { PageEditModel, PageEditorValidation, SectionEditModel } from '../types/page-editor'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()

const loading = ref(false)
const saving = ref(false)
const error = ref('')
const message = ref('')

const createGroupId = computed(() => (typeof route.params.groupId === 'string' ? route.params.groupId : ''))
const editPageId = computed(() => (typeof route.params.pageId === 'string' ? route.params.pageId : ''))
const queryGroupId = computed(() => (typeof route.query.groupId === 'string' ? route.query.groupId : ''))

const isCreateMode = computed(() => Boolean(createGroupId.value))
const resolvedGroupId = computed(() => createGroupId.value || queryGroupId.value || pageModel.value.groupId)
const editorTitle = computed(() => (isCreateMode.value ? 'Create Group Page' : 'Edit Group Page'))

const createEmptySection = (): SectionEditModel => ({
  order: 0,
  type: 'RichText',
  contentJson: { text: '' },
  styleJson: {},
})

const createInitialModel = (groupId: string): PageEditModel => ({
  groupId,
  slug: '',
  title: '',
  description: '',
  tags: [],
  titleDisplayStyle: 'Default',
  language: auth.language,
  visibility: 'InvisibleDraft',
  sections: [],
})

const pageModel = ref<PageEditModel>(createInitialModel(createGroupId.value))

const membership = computed(() =>
  auth.memberships.find((item) => item.groupId === resolvedGroupId.value),
)

const canEditAllPages = computed(() => {
  if (!resolvedGroupId.value) {
    return false
  }

  return auth.hasLeaderAccess(resolvedGroupId.value)
})

const isCreatorDraft = computed(() => {
  if (!pageModel.value.createdByMemberId || !auth.me?.id) {
    return false
  }

  return auth.me.id === pageModel.value.createdByMemberId && pageModel.value.visibility === 'InvisibleDraft'
})

const canCreatePage = computed(
  () => membership.value?.status === 'Approved' || canEditAllPages.value,
)

const canEditPage = computed(() => {
  if (isCreateMode.value) {
    return canCreatePage.value
  }

  return canEditAllPages.value || isCreatorDraft.value
})

const canPublish = computed(() => canEditAllPages.value && !isCreateMode.value)
const canDelete = computed(() => !isCreateMode.value && (canEditAllPages.value || isCreatorDraft.value))
const canEditVisibility = computed(() => canEditAllPages.value)
const visibilityVariant = computed(() => {
  if (pageModel.value.visibility === 'VisiblePublic') {
    return 'success'
  }
  if (pageModel.value.visibility === 'VisibleToGroup') {
    return 'info'
  }
  return 'warning'
})

const validation = computed<PageEditorValidation>(() => {
  const title = pageModel.value.title.trim()
  const sectionTypeErrors = pageModel.value.sections.map((section) => (section.type ? '' : 'Section type is required.'))

  return {
    title: title ? undefined : 'Page title is required.',
    sectionTypeErrors,
  }
})

const hasValidationErrors = computed(
  () =>
    Boolean(validation.value.title) ||
    validation.value.sectionTypeErrors.some((item) => item.length > 0),
)

const canSaveDraft = computed(
  () => canEditPage.value && !saving.value && !hasValidationErrors.value,
)

const parseTags = (tagsJson?: string): string[] => {
  if (!tagsJson) {
    return []
  }

  try {
    const parsed = JSON.parse(tagsJson) as unknown
    if (!Array.isArray(parsed)) {
      return []
    }

    return parsed.map((item) => String(item)).filter(Boolean)
  } catch {
    return []
  }
}

const slugify = (value: string) =>
  value
    .toLowerCase()
    .trim()
    .replace(/[^a-z0-9\s-]/g, '')
    .replace(/\s+/g, '-')
    .replace(/-+/g, '-')

const normalizeSort = (sections: SectionEditModel[]) =>
  sections.map((section, index) => ({
    ...section,
    order: index,
  }))

const mapPageToEditModel = (page: GroupPageDto, groupId: string): PageEditModel => ({
  id: page.id,
  groupId,
  createdByMemberId: page.createdByMemberId,
  slug: page.slug,
  title: page.title,
  description: page.description ?? '',
  tags: parseTags(page.tagsJson),
  titleDisplayStyle: page.titleDisplayStyle ?? 'Default',
  language: page.language,
  visibility: page.visibility,
  sections: [],
})

const saveSectionsWithFallback = async (pageId: string) => {
  await groupService.savePageSections(pageId, pageModel.value.sections)
}

const loadExistingPage = async () => {
  const pageId = editPageId.value
  if (!pageId) {
    return
  }

  let groupId = resolvedGroupId.value
  let pageData: GroupPageDto | null = null

  if (groupId) {
    const pages = await groupService.getGroupPages(groupId, auth.language)
    pageData = pages.find((page) => page.id === pageId) ?? null
  }

  if (!pageData) {
    const fallbackPage = await groupService.getPageById(pageId, auth.language)
    pageData = fallbackPage
    groupId = fallbackPage.ownerGroupId ?? groupId
  }

  if (!pageData || !groupId) {
    throw new Error('Failed to resolve page/group context for editor.')
  }

  pageModel.value = mapPageToEditModel(pageData, groupId)
  const sections = await groupService.getPageSections(pageId)
  pageModel.value.sections = normalizeSort(sections)
}

const initialize = async () => {
  loading.value = true
  error.value = ''
  message.value = ''

  try {
    if (isCreateMode.value) {
      pageModel.value = createInitialModel(createGroupId.value)
      if (!canCreatePage.value) {
        message.value = 'You need approved membership to create a page in this group.'
      }
      return
    }

    await loadExistingPage()
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Failed to load page editor.'
  } finally {
    loading.value = false
  }
}

const applyVisibility = async (pageId: string, visibility: PageVisibility) => {
  await groupService.publishPage(pageId, visibility)
}

const persist = async (publish: boolean) => {
  if (!canSaveDraft.value) {
    return
  }

  const groupId = resolvedGroupId.value
  if (!groupId) {
    error.value = 'Missing group context.'
    return
  }

  saving.value = true
  message.value = ''
  error.value = ''

  try {
    let pageId = editPageId.value
    const tagsJson = JSON.stringify(pageModel.value.tags)

    if (isCreateMode.value) {
      const slug = pageModel.value.slug.trim() || slugify(pageModel.value.title)
      const created = await groupService.createGroupPage(groupId, {
        title: pageModel.value.title.trim(),
        slug,
        language: pageModel.value.language.trim() || auth.language,
        description: pageModel.value.description.trim(),
        tagsJson,
        titleDisplayStyle: pageModel.value.titleDisplayStyle.trim() || 'Default',
      })

      pageId = created.id
      pageModel.value = {
        ...pageModel.value,
        id: created.id,
        groupId,
        slug: created.slug,
        createdByMemberId: created.createdByMemberId,
        visibility: created.visibility,
      }

      await saveSectionsWithFallback(pageId)
    } else {
      await groupService.updatePage(pageId, {
        title: pageModel.value.title.trim(),
        description: pageModel.value.description.trim(),
        tagsJson,
        titleDisplayStyle: pageModel.value.titleDisplayStyle.trim() || 'Default',
      })
      await saveSectionsWithFallback(pageId)
    }

    if (publish && canEditAllPages.value && pageId) {
      const nextVisibility = pageModel.value.visibility === 'VisiblePublic' ? 'VisiblePublic' : 'VisibleToGroup'
      await applyVisibility(pageId, nextVisibility)
      pageModel.value.visibility = nextVisibility
      message.value = 'Page saved and published.'
    } else if (canEditVisibility.value && pageId && pageModel.value.visibility === 'InvisibleDraft') {
      await applyVisibility(pageId, 'InvisibleDraft')
      message.value = 'Draft saved.'
    } else if (!message.value) {
      message.value = 'Page saved.'
    }

    if (isCreateMode.value && pageId) {
      await router.replace(`/pages/${pageId}/edit?groupId=${groupId}`)
    }
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Failed to save page.'
  } finally {
    saving.value = false
  }
}

const saveDraft = async () => {
  await persist(false)
}

const publish = async () => {
  if (!canPublish.value) {
    return
  }

  await persist(true)
}

const removePage = async () => {
  if (!canDelete.value || !editPageId.value) {
    return
  }

  saving.value = true
  error.value = ''
  message.value = ''

  try {
    await groupService.deletePage(editPageId.value)
    const fallback = resolvedGroupId.value ? `/groups/${resolvedGroupId.value}` : '/'
    await router.push(fallback)
  } catch {
    error.value = 'Failed to delete page.'
  } finally {
    saving.value = false
  }
}

const cancel = async () => {
  const fromManage = route.query.from === 'manage'
  const groupId = resolvedGroupId.value

  if (fromManage && groupId) {
    await router.push(`/groups/${groupId}/manage`)
    return
  }

  if (groupId) {
    await router.push(`/groups/${groupId}`)
    return
  }

  await router.push('/')
}

const addSection = () => {
  pageModel.value = {
    ...pageModel.value,
    sections: normalizeSort([...pageModel.value.sections, createEmptySection()]),
  }
}

const updateSection = (index: number, section: SectionEditModel) => {
  const sections = [...pageModel.value.sections]
  sections[index] = section
  pageModel.value = { ...pageModel.value, sections: normalizeSort(sections) }
}

const removeSection = (index: number) => {
  const sections = [...pageModel.value.sections]
  sections.splice(index, 1)
  pageModel.value = { ...pageModel.value, sections: normalizeSort(sections) }
}

const moveSection = (index: number, direction: -1 | 1) => {
  const nextIndex = index + direction
  if (nextIndex < 0 || nextIndex >= pageModel.value.sections.length) {
    return
  }

  const sections = [...pageModel.value.sections]
  const [item] = sections.splice(index, 1)
  if (!item) {
    return
  }
  sections.splice(nextIndex, 0, item)
  pageModel.value = { ...pageModel.value, sections: normalizeSort(sections) }
}

onMounted(initialize)
</script>

<template>
  <PageEditorShell :title="editorTitle" :loading="loading" :error="error">
    <template #actions>
      <AppBadge :variant="visibilityVariant">{{ pageModel.visibility }}</AppBadge>
      <AppActionButton variant="ghost" :disabled="saving" @click="cancel">Back</AppActionButton>
      <AppActionButton variant="primary" :disabled="!canSaveDraft || saving" @click="saveDraft">Save Draft</AppActionButton>
      <AppActionButton variant="secondary" :disabled="!canPublish || saving" @click="publish">Publish</AppActionButton>
      <AppActionButton
        v-if="!isCreateMode"
        variant="danger"
        :disabled="!canDelete || saving"
        @click="removePage"
      >
        Delete
      </AppActionButton>
    </template>

    <template #main>
      <PageMetaForm
        :model="pageModel"
        :can-edit="canEditPage"
        :is-create-mode="isCreateMode"
        :title-error="validation.title"
        @update:model="pageModel = $event"
      />

      <SectionListEditor
        :sections="pageModel.sections"
        :can-edit="canEditPage"
        :section-type-errors="validation.sectionTypeErrors"
        @add="addSection"
        @update="updateSection($event.index, $event.section)"
        @remove="removeSection"
        @move-up="moveSection($event, -1)"
        @move-down="moveSection($event, 1)"
      />
    </template>

    <template #sidebar>
      <PageSettingsPanel
        :model="pageModel"
        :can-edit-visibility="canEditVisibility"
        :can-publish="canPublish"
        :can-delete="canDelete"
        :can-save-draft="canSaveDraft"
        :is-create-mode="isCreateMode"
        :is-busy="saving"
        :message="message"
        @update:model="pageModel = $event"
        @save-draft="saveDraft"
        @publish="publish"
        @delete="removePage"
        @cancel="cancel"
      />
    </template>
  </PageEditorShell>
</template>
