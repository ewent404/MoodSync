export type Mood = 'Happy' | 'Content' | 'Neutral' | 'Sad' | 'Stressed';

export interface Goal {
  id: number;
  description: string;
  isCompleted: boolean;
}

export interface TeamMember {
  id: number;
  name: string;
  currentMood: Mood;
}

export interface TeamMemberWithGoals extends TeamMember {
  goals: Goal[];
  goalCount: number;
  completedGoalCount: number;
}

export interface TeamStats {
  totalGoals: number;
  totalCompleted: number;
  completionPercentage: number;
  moodDistribution: Record<Mood, number>;
}

export interface CreateGoalRequest {
  teamMemberId: number;
  description: string;
}

export interface UpdateMoodRequest {
  teamMemberId: number;
  mood: Mood;
}

export const MOOD_EMOJIS: Record<Mood, string> = {
  Happy: '😀',
  Content: '😊',
  Neutral: '😐',
  Sad: '😞',
  Stressed: '😤'
};

export const ALL_MOODS: Mood[] = ['Happy', 'Content', 'Neutral', 'Sad', 'Stressed'];
