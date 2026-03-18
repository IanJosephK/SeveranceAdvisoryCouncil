import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { getSession, vote } from '../api';
import type { SessionDetail } from '../types';
import { ADVISERS } from '../types';
import { AdviserCard } from '../components/AdviserCard';
import { DirectivePanel } from '../components/DirectivePanel';

export function SessionView() {
  const { sessionId } = useParams<{ sessionId: string }>();
  const navigate = useNavigate();
  const [session, setSession] = useState<SessionDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [voted, setVoted] = useState(false);

  useEffect(() => {
    if (sessionId) {
      getSession(sessionId)
        .then(setSession)
        .catch(() => {})
        .finally(() => setLoading(false));
    }
  }, [sessionId]);

  const handleVote = async () => {
    if (sessionId && !voted) {
      await vote(sessionId);
      setVoted(true);
      if (session) setSession({ ...session, votes: session.votes + 1 });
    }
  };

  if (loading) return <div className="spinner-container"><div className="spinner"></div></div>;
  if (!session) return <div className="empty-state">Session not found.</div>;

  return (
    <div className="session-view">
      <h1 className="floor-title">SESSION RECORD</h1>
      <div className="floor-dilemma">
        <span className="dilemma-prefix">DILEMMA:</span> {session.dilemma}
      </div>

      <div className="advisers-grid">
        {ADVISERS.map(adviser => (
          <AdviserCard
            key={adviser.id}
            adviser={adviser}
            text={session.responses[adviser.id] || ''}
            isStreaming={false}
          />
        ))}
      </div>

      <DirectivePanel text={session.directive} isStreaming={false} isVisible={!!session.directive} />

      <div className="floor-actions">
        <span className="vote-count">{session.votes + (voted ? 1 : 0)} commendation{(session.votes + (voted ? 1 : 0)) !== 1 ? 's' : ''}</span>
        <button className="vote-btn" onClick={handleVote} disabled={voted}>
          {voted ? 'Session Commended' : 'Commend this session'}
        </button>
        <button className="submit-another-btn" onClick={() => navigate('/')}>
          Submit another dilemma
        </button>
      </div>
    </div>
  );
}
