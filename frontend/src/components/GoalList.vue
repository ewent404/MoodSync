<script setup lang="ts">
import type { Goal } from '../types';

defineProps<{
  goals: Goal[];
}>();

defineEmits<{
  complete: [goalId: number];
}>();
</script>

<template>
  <div class="space-y-2">
    <div v-if="goals.length === 0" class="text-gray-400 text-sm italic">
      No goals yet
    </div>
    <div
      v-for="goal in goals"
      :key="goal.id"
      class="flex items-center gap-2"
    >
      <input
        type="checkbox"
        class="checkbox checkbox-sm"
        :checked="goal.isCompleted"
        :disabled="goal.isCompleted"
        @change="$emit('complete', goal.id)"
      />
      <span
        :class="{ 'line-through text-gray-400': goal.isCompleted }"
        class="text-sm"
      >
        {{ goal.description.length > 100 ? goal.description.slice(0, 100) + '...' : goal.description }}
      </span>
    </div>
  </div>
</template>
