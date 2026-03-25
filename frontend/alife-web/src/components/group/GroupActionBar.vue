<script setup lang="ts">
import AppActionButton from '../layout/AppActionButton.vue'
import AppToolbar from '../layout/AppToolbar.vue'

const emit = defineEmits<{
  (e: 'add-subgroup'): void
  (e: 'add-page'): void
  (e: 'invite-member'): void
}>()
</script>

<template>
  <AppToolbar title="Workspace Actions" description="Quick actions for leaders and co-leaders.">
    <AppActionButton variant="primary" @click="emit('add-subgroup')">Add Subgroup</AppActionButton>
    <AppActionButton variant="secondary" @click="emit('add-page')">Add Page</AppActionButton>
    <AppActionButton variant="ghost" @click="emit('invite-member')">Invite Member</AppActionButton>
  </AppToolbar>
</template>
