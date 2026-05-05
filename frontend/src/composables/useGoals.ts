import { ref } from 'vue';
import type { Goal, CreateGoalRequest } from '../types';
import { goalApi } from '../api/client';

export function useGoals() {
  const loading = ref(false);
  const error = ref<string | null>(null);

  async function addGoal(request: CreateGoalRequest): Promise<Goal | null> {
    loading.value = true;
    error.value = null;
    try {
      return await goalApi.create(request);
    } catch (e) {
      error.value = e instanceof Error ? e.message : 'Failed to add goal';
      return null;
    } finally {
      loading.value = false;
    }
  }

  async function completeGoal(goalId: number): Promise<Goal | null> {
    loading.value = true;
    error.value = null;
    try {
      return await goalApi.complete(goalId);
    } catch (e) {
      error.value = e instanceof Error ? e.message : 'Failed to complete goal';
      return null;
    } finally {
      loading.value = false;
    }
  }

  return {
    loading,
    error,
    addGoal,
    completeGoal
  };
}
