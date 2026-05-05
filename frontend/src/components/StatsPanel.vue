<script setup lang="ts">
import { ref, onMounted, watch } from 'vue';
import type { TeamStats, Mood } from '../types';
import { MOOD_EMOJIS, ALL_MOODS } from '../types';
import { statsApi } from '../api/client';

const props = defineProps<{
  refreshTrigger?: number;
}>();

const stats = ref<TeamStats | null>(null);
const loading = ref(false);
const error = ref<string | null>(null);

async function fetchStats() {
  loading.value = true;
  error.value = null;
  try {
    stats.value = await statsApi.get();
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Failed to fetch stats';
  } finally {
    loading.value = false;
  }
}

onMounted(() => {
  fetchStats();
});

watch(() => props.refreshTrigger, () => {
  fetchStats();
});

function getMoodCount(mood: Mood): number {
  return stats.value?.moodDistribution[mood] ?? 0;
}
</script>

<template>
  <div class="card bg-base-100 shadow-xl">
    <div class="card-body">
      <h2 class="card-title">Team Statistics</h2>

      <div v-if="loading" class="flex justify-center py-4">
        <span class="loading loading-spinner loading-md"></span>
      </div>

      <div v-else-if="error" class="text-error text-sm">
        {{ error }}
      </div>

      <div v-else-if="stats" class="space-y-4">
        <!-- Completion Percentage -->
        <div class="stat bg-base-200 rounded-lg">
          <div class="stat-title">Goal Completion</div>
          <div class="stat-value text-primary">{{ stats.completionPercentage }}%</div>
          <div class="stat-desc">{{ stats.totalCompleted }} of {{ stats.totalGoals }} goals completed</div>
        </div>

        <!-- Mood Distribution -->
        <div>
          <h3 class="font-semibold mb-2">Mood Distribution</h3>
          <div class="flex flex-wrap gap-3">
            <div
              v-for="mood in ALL_MOODS"
              :key="mood"
              class="badge badge-lg gap-1"
            >
              <span class="text-lg">{{ MOOD_EMOJIS[mood] }}</span>
              <span>{{ getMoodCount(mood) }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
