<script setup lang="ts">
import { ref, computed } from 'vue';
import type { TeamMemberWithGoals } from '../types';

defineProps<{
  teamMembers: TeamMemberWithGoals[];
  loading?: boolean;
}>();

const emit = defineEmits<{
  submit: [teamMemberId: number, description: string];
}>();

const selectedMemberId = ref<number | null>(null);
const description = ref('');
const validationError = ref<string | null>(null);

const isValid = computed(() => {
  return selectedMemberId.value !== null &&
         description.value.trim().length > 0 &&
         description.value.length <= 200;
});

function validate(): boolean {
  validationError.value = null;

  if (selectedMemberId.value === null) {
    validationError.value = 'Please select a team member';
    return false;
  }

  if (description.value.trim().length === 0) {
    validationError.value = 'Please enter a goal description';
    return false;
  }

  if (description.value.length > 200) {
    validationError.value = 'Description must be 200 characters or less';
    return false;
  }

  return true;
}

function handleSubmit() {
  if (!validate()) return;

  emit('submit', selectedMemberId.value!, description.value.trim());
  description.value = '';
}
</script>

<template>
  <div class="card bg-base-100 shadow-xl">
    <div class="card-body">
      <h2 class="card-title">Add Goal</h2>

      <div class="form-control">
        <label class="label">
          <span class="label-text">Team Member</span>
        </label>
        <select
          v-model="selectedMemberId"
          class="select select-bordered w-full"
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

      <div class="form-control">
        <label class="label">
          <span class="label-text">Goal Description</span>
          <span class="label-text-alt">{{ description.length }}/200</span>
        </label>
        <input
          v-model="description"
          type="text"
          placeholder="Enter goal description"
          class="input input-bordered w-full"
          maxlength="200"
          @keyup.enter="handleSubmit"
        />
      </div>

      <div v-if="validationError" class="text-error text-sm mt-2">
        {{ validationError }}
      </div>

      <div class="card-actions justify-end mt-4">
        <button
          class="btn btn-primary"
          :disabled="!isValid || loading"
          @click="handleSubmit"
        >
          <span v-if="loading" class="loading loading-spinner loading-sm"></span>
          Add Goal
        </button>
      </div>
    </div>
  </div>
</template>
