import { ref } from 'vue';
import type { TeamMemberWithGoals } from '../types';
import { teamMemberApi } from '../api/client';

export function useTeamMembers() {
  const teamMembers = ref<TeamMemberWithGoals[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);

  async function fetchAll() {
    loading.value = true;
    error.value = null;
    try {
      teamMembers.value = await teamMemberApi.getAll();
    } catch (e) {
      error.value = e instanceof Error ? e.message : 'Failed to fetch team members';
    } finally {
      loading.value = false;
    }
  }

  async function fetchById(id: number) {
    loading.value = true;
    error.value = null;
    try {
      return await teamMemberApi.getById(id);
    } catch (e) {
      error.value = e instanceof Error ? e.message : 'Failed to fetch team member';
      return null;
    } finally {
      loading.value = false;
    }
  }

  return {
    teamMembers,
    loading,
    error,
    fetchAll,
    fetchById
  };
}
