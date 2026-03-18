import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { getLeaderboard } from '../api';
import type { LeaderboardEntry } from '../types';

export function Leaderboard() {
  const [entries, setEntries] = useState<LeaderboardEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    getLeaderboard()
      .then(setEntries)
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  return (
    <div className="leaderboard">
      <h1 className="leaderboard-title">COMMENDED SESSIONS</h1>
      <p className="leaderboard-subtitle">
        The following directives have been recognized for their outstanding contribution to employee wellness.
      </p>

      {loading ? (
        <div className="spinner-container">
          <div className="spinner"></div>
        </div>
      ) : entries.length === 0 ? (
        <p className="empty-state">No sessions have been commended yet. Be the first to convene the Council.</p>
      ) : (
        <div className="leaderboard-list">
          {entries.map((entry, idx) => (
            <div key={entry.id} className="leaderboard-entry">
              <div className="entry-rank">#{idx + 1}</div>
              <div className="entry-content">
                <div className="entry-dilemma">"{entry.dilemma}"</div>
                <div className="entry-directive">{entry.directive}</div>
                <div className="entry-meta">
                  <span className="entry-votes">{entry.votes} commendation{entry.votes !== 1 ? 's' : ''}</span>
                  <button className="link-btn" onClick={() => navigate(`/session/${entry.id}`)}>
                    Review full session
                  </button>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}

      <button className="submit-another-btn" onClick={() => navigate('/')}>
        Return to lobby
      </button>
    </div>
  );
}
