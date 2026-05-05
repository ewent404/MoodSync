<script setup lang="ts">
import type { Mood } from '../types';
import { MOOD_EMOJIS, ALL_MOODS } from '../types';

defineProps<{
  selectedMood?: Mood;
}>();

defineEmits<{
  select: [mood: Mood];
}>();
</script>

<template>
  <div class="flex gap-2">
    <button
      v-for="mood in ALL_MOODS"
      :key="mood"
      class="btn btn-circle text-2xl"
      :class="{ 'btn-primary': selectedMood === mood, 'btn-ghost': selectedMood !== mood }"
      :title="mood"
      @click="$emit('select', mood)"
    >
      {{ MOOD_EMOJIS[mood] }}
    </button>
  </div>
</template>
