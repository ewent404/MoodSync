<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { useTeamMembers } from './composables/useTeamMembers';
import { useGoals } from './composables/useGoals';
import { useMoods } from './composables/useMoods';
import TeamMemberCard from './components/TeamMemberCard.vue';
import AddGoalForm from './components/AddGoalForm.vue';
import UpdateMoodForm from './components/UpdateMoodForm.vue';
import StatsPanel from './components/StatsPanel.vue';
import type { Mood } from './types';

const { teamMembers, loading, error, fetchAll } = useTeamMembers();
const { addGoal, completeGoal, loading: goalLoading, error: goalError } = useGoals();
const { updateMood, loading: moodLoading, error: moodError } = useMoods();

// Used to trigger stats refresh
const refreshTrigger = ref(0);

// Toast notification state
const toastMessage = ref<string | null>(null);
const toastType = ref<'error' | 'success'>('error');

function showToast(message: string, type: 'error' | 'success' = 'error') {
  toastMessage.value = message;
  toastType.value = type;
  setTimeout(() => {
    toastMessage.value = null;
  }, 3000);
}

onMounted(() => {
  fetchAll();
});

async function handleAddGoal(teamMemberId: number, description: string) {
  const result = await addGoal({ teamMemberId, description });
  if (goalError.value) {
    showToast(goalError.value, 'error');
  } else if (result) {
    await fetchAll();
    refreshTrigger.value++;
    showToast('Goal added successfully', 'success');
  }
}

async function handleCompleteGoal(goalId: number) {
  const result = await completeGoal(goalId);
  if (goalError.value) {
    showToast(goalError.value, 'error');
  } else if (result) {
    await fetchAll();
    refreshTrigger.value++;
  }
}

async function handleUpdateMood(teamMemberId: number, mood: Mood) {
  const result = await updateMood(teamMemberId, mood);
  if (moodError.value) {
    showToast(moodError.value, 'error');
  } else if (result) {
    await fetchAll();
    refreshTrigger.value++;
    showToast('Mood updated successfully', 'success');
  }
}
</script>

<template>
  <div class="min-h-screen bg-base-200 p-8">
    <div class="max-w-7xl mx-auto">
      <h1 class="text-4xl font-bold text-center mb-8">
        MoodSync - Team Daily Goals
      </h1>

      <!-- Loading State -->
      <div v-if="loading" class="flex justify-center">
        <span class="loading loading-spinner loading-lg"></span>
      </div>

      <!-- Error State -->
      <div v-else-if="error" class="alert alert-error">
        <span>{{ error }}</span>
        <button class="btn btn-sm" @click="fetchAll">Retry</button>
      </div>

      <!-- Empty State -->
      <div v-else-if="teamMembers.length === 0" class="text-center text-gray-500">
        No team members found
      </div>

      <!-- Main Content -->
      <div v-else>
        <!-- Stats Panel -->
        <div class="mb-8">
          <StatsPanel :refresh-trigger="refreshTrigger" />
        </div>

        <!-- Forms Row -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6 mb-8">
          <AddGoalForm
            :team-members="teamMembers"
            :loading="goalLoading"
            @submit="handleAddGoal"
          />
          <UpdateMoodForm
            :team-members="teamMembers"
            :loading="moodLoading"
            @submit="handleUpdateMood"
          />
        </div>

        <!-- Team Member Cards Grid -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          <TeamMemberCard
            v-for="member in teamMembers"
            :key="member.id"
            :member="member"
            @complete-goal="handleCompleteGoal"
          />
        </div>
      </div>
    </div>

    <!-- Toast Notification -->
    <div v-if="toastMessage" class="toast toast-top toast-end">
      <div :class="['alert', toastType === 'error' ? 'alert-error' : 'alert-success']">
        <span>{{ toastMessage }}</span>
      </div>
    </div>
  </div>
</template>
