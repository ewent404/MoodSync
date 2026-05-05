import axios from 'axios';
import type { TeamMemberWithGoals, Goal, TeamMember, TeamStats, CreateGoalRequest, UpdateMoodRequest } from '../types';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json'
  }
});

export const teamMemberApi = {
  getAll: async (): Promise<TeamMemberWithGoals[]> => {
    const response = await api.get<TeamMemberWithGoals[]>('/team-members');
    return response.data;
  },

  getById: async (id: number): Promise<TeamMemberWithGoals> => {
    const response = await api.get<TeamMemberWithGoals>(`/team-members/${id}`);
    return response.data;
  }
};

export const goalApi = {
  create: async (request: CreateGoalRequest): Promise<Goal> => {
    const response = await api.post<Goal>('/goals', request);
    return response.data;
  },

  complete: async (id: number): Promise<Goal> => {
    const response = await api.put<Goal>(`/goals/${id}/complete`);
    return response.data;
  }
};

export const moodApi = {
  update: async (request: UpdateMoodRequest): Promise<TeamMember> => {
    const response = await api.put<TeamMember>('/moods', request);
    return response.data;
  }
};

export const statsApi = {
  get: async (): Promise<TeamStats> => {
    const response = await api.get<TeamStats>('/stats');
    return response.data;
  }
};

export default api;
