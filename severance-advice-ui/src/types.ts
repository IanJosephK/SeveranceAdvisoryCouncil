export interface SseChunk {
  adviserId: string;
  text: string;
}

export interface AdviserInfo {
  id: string;
  name: string;
  designation: string;
  initials: string;
  color: string;
}

export interface LeaderboardEntry {
  id: string;
  dilemma: string;
  directive: string;
  votes: number;
  createdAt: string;
}

export interface SessionDetail {
  id: string;
  dilemma: string;
  createdAt: string;
  votes: number;
  responses: Record<string, string>;
  directive: string;
}

export const ADVISERS: AdviserInfo[] = [
  { id: 'mark', name: 'Mark S.', designation: 'Chief of Macrodata Refinement', initials: 'MS', color: '#64748b' },
  { id: 'helly', name: 'Helly R.', designation: 'Refiner, Macrodata Refinement', initials: 'HR', color: '#dc2626' },
  { id: 'irving', name: 'Irving B.', designation: 'Senior Refiner, Macrodata Refinement', initials: 'IB', color: '#0d9488' },
  { id: 'dylan', name: 'Dylan G.', designation: 'Refiner, Macrodata Refinement', initials: 'DG', color: '#d97706' },
  { id: 'kier', name: 'Kier Eagan', designation: 'Eternal Founder, Lumon Industries', initials: 'KE', color: '#1a1a1a' },
];
