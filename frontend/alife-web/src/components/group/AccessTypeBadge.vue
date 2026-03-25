<script setup lang="ts">
import { computed } from 'vue'
import AppBadge from '../layout/AppBadge.vue'
import type { AccessType } from '../../types/group'

const props = defineProps<{
  accessType: AccessType
}>()

const variant = computed<'success' | 'warning' | 'neutral'>(() => {
  if (props.accessType === 'Public') {
    return 'success'
  }

  if (props.accessType === 'Protected') {
    return 'warning'
  }

  return 'neutral'
})
</script>

<template>
  <AppBadge :variant="variant">
    {{ props.accessType }}
  </AppBadge>
</template>
