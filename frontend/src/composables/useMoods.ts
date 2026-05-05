import { ref } from 'vue';
import type { TeamMember, Mood } from '../types';
import { moodApi } from '../api/client';

export function useMoods() {
  const loading = ref(false);
  const error = ref<string | null>(null);

  async function updateMood(teamMemberId: number, mood: Mood): Promise<TeamMember | null> {
    loading.value = true;
    error.value = null;
    try {
      return await moodApi.update({ teamMemberId, mood });
    } catch (e) {
      error.value = e instanceof Error ? e.message : 'Failed to update mood';
      return null;
    } finally {
      loading.value = false;
    }
  }

  return {
    loading,
    error,
    updateMood
  };
}
