<script setup lang="ts">
import type { TeamMemberWithGoals } from '../types';
import { MOOD_EMOJIS } from '../types';
import GoalList from './GoalList.vue';

defineProps<{
  member: TeamMemberWithGoals;
}>();

defineEmits<{
  completeGoal: [goalId: number];
}>();
</script>

<template>
  <div class="card bg-base-100 shadow-xl">
    <div class="card-body">
      <div class="flex items-center justify-between">
        <h2 class="card-title">{{ member.name }}</h2>
        <span class="text-3xl" :title="member.currentMood">
          {{ MOOD_EMOJIS[member.currentMood] }}
        </span>
      </div>

      <div class="badge badge-outline">
        {{ member.completedGoalCount }}/{{ member.goalCount }} goals
      </div>

      <div class="divider my-2"></div>

      <GoalList
        :goals="member.goals"
        @complete="$emit('completeGoal', $event)"
      />
    </div>
  </div>
</template>
