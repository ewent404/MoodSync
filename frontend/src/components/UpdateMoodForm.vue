<script setup lang="ts">
import { ref } from 'vue';
import type { TeamMemberWithGoals, Mood } from '../types';
import MoodSelector from './MoodSelector.vue';

defineProps<{
  teamMembers: TeamMemberWithGoals[];
  loading?: boolean;
}>();

const emit = defineEmits<{
  submit: [teamMemberId: number, mood: Mood];
}>();

const selectedMemberId = ref<number | null>(null);
const selectedMood = ref<Mood | undefined>(undefined);

function handleMoodSelect(mood: Mood) {
  selectedMood.value = mood;
  if (selectedMemberId.value !== null) {
    emit('submit', selectedMemberId.value, mood);
  }
}

function handleMemberChange() {
  selectedMood.value = undefined;
}
</script>

<template>
  <div class="card bg-base-100 shadow-xl">
    <div class="card-body">
      <h2 class="card-title">Update Mood</h2>

      <div class="form-control">
        <label class="label">
          <span class="label-text">Team Member</span>
        </label>
        <select
          v-model="selectedMemberId"
          class="select select-bordered w-full"
          @change="handleMemberChange"
        >
          <option :value="null" disabled>Select a team member</option>
          <option
            v-for="member in teamMembers"
            :key="member.id"
            :value="member.id"
          >
            {{ member.name }}
          </option>
        </select>
      </div>

      <div v-if="selectedMemberId !== null" class="mt-4">
        <label class="label">
          <span class="label-text">Select Mood</span>
        </label>
        <MoodSelector
          :selected-mood="selectedMood"
          @select="handleMoodSelect"
        />
      </div>

      <div v-if="loading" class="mt-4 flex justify-center">
        <span class="loading loading-spinner loading-sm"></span>
      </div>
    </div>
  </div>
</template>
