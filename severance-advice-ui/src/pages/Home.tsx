import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { getLeaderboard } from '../api';
import type { LeaderboardEntry } from '../types';

export function Home() {
  const [dilemma, setDilemma] = useState('');
  const [topEntries, setTopEntries] = useState<LeaderboardEntry[]>([]);
  const navigate = useNavigate();

  useEffect(() => {
    getLeaderboard().then(entries => setTopEntries(entries.slice(0, 3))).catch(() => {});
  }, []);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (dilemma.trim()) {
      navigate('/deliberate', { state: { dilemma: dilemma.trim() } });
    }
  };

  return (
    <div className="home">
      <div className="lumon-header">
        <h1 className="lumon-title">LUMON INDUSTRIES</h1>
        <div className="lumon-subtitle">Severance Advisory Council</div>
        <div className="lumon-tagline">The work is mysterious and important.</div>
      </div>

      <form onSubmit={handleSubmit} className="dilemma-form">
        <label htmlFor="dilemma" className="dilemma-label">
          Submit your dilemma to the Wellness Counsel
        </label>
        <textarea
          id="dilemma"
          value={dilemma}
          onChange={e => setDilemma(e.target.value)}
          className="dilemma-input"
          placeholder="Describe the situation troubling your outie..."
          maxLength={1000}
          rows={4}
        />
        <button type="submit" className="submit-btn" disabled={!dilemma.trim()}>
          Convene the Council
        </button>
      </form>

      {topEntries.length > 0 && (
        <div className="home-leaderboard">
          <h2 className="section-title">Most Commended Directives</h2>
          {topEntries.map(entry => (
            <div key={entry.id} className="leaderboard-preview" onClick={() => navigate(`/session/${entry.id}`)}>
              <div className="preview-dilemma">"{entry.dilemma}"</div>
              <div className="preview-directive">{entry.directive}</div>
              <div className="preview-votes">{entry.votes} commendation{entry.votes !== 1 ? 's' : ''}</div>
            </div>
          ))}
          <button className="link-btn" onClick={() => navigate('/leaderboard')}>
            View all commended sessions
          </button>
        </div>
      )}
    </div>
  );
}
