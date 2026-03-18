import type { SseChunk, LeaderboardEntry, SessionDetail } from './types';

const API_BASE = '/api/bureau';

export async function streamDeliberation(
  dilemma: string,
  onChunk: (chunk: SseChunk) => void,
  onDone: () => void,
  signal?: AbortSignal
) {
  const response = await fetch(`${API_BASE}/deliberate`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ dilemma }),
    signal,
  });

  if (!response.ok) throw new Error(`HTTP ${response.status}`);
  if (!response.body) throw new Error('No response body');

  const reader = response.body.getReader();
  const decoder = new TextDecoder();
  let buffer = '';

  while (true) {
    const { done, value } = await reader.read();
    if (done) break;

    buffer += decoder.decode(value, { stream: true });
    const lines = buffer.split('\n');
    buffer = lines.pop() || '';

    for (const line of lines) {
      if (line.startsWith('data: ')) {
        try {
          const chunk: SseChunk = JSON.parse(line.slice(6));
          onChunk(chunk);
        } catch {
          // skip malformed
        }
      }
    }
  }
  onDone();
}

export async function vote(sessionId: string): Promise<void> {
  await fetch(`${API_BASE}/${sessionId}/vote`, { method: 'POST' });
}

export async function getLeaderboard(): Promise<LeaderboardEntry[]> {
  const res = await fetch(`${API_BASE}/leaderboard`);
  return res.json();
}

export async function getSession(sessionId: string): Promise<SessionDetail> {
  const res = await fetch(`${API_BASE}/${sessionId}`);
  return res.json();
}
