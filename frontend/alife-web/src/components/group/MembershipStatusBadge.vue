<script setup lang="ts">
import { computed } from 'vue'
import AppBadge from '../layout/AppBadge.vue'

const props = defineProps<{
  status: 'Not joined' | 'Requested' | 'Approved' | 'Invited'
}>()

const variant = computed<'success' | 'warning' | 'info' | 'neutral'>(() => {
  if (props.status === 'Approved') {
    return 'success'
  }

  if (props.status === 'Requested') {
    return 'warning'
  }

  if (props.status === 'Invited') {
    return 'info'
  }

  return 'neutral'
})
</script>

<template>
  <AppBadge :variant="variant">
    {{ props.status }}
  </AppBadge>
</template>
