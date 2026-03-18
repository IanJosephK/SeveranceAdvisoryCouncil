import { useState, useEffect, useCallback } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { streamDeliberation, vote } from '../api';
import { ADVISERS } from '../types';
import { AdviserCard } from '../components/AdviserCard';
import { DirectivePanel } from '../components/DirectivePanel';
import { Spinner } from '../components/Spinner';

export function SeveredFloor() {
  const location = useLocation();
  const navigate = useNavigate();
  const dilemma = (location.state as any)?.dilemma;

  const [responses, setResponses] = useState<Record<string, string>>({});
  const [streaming, setStreaming] = useState<Set<string>>(new Set());
  const [directiveText, setDirectiveText] = useState('');
  const [directiveStreaming, setDirectiveStreaming] = useState(false);
  const [isDeliberating, setIsDeliberating] = useState(true);
  const [sessionId, setSessionId] = useState<string | null>(null);
  const [voted, setVoted] = useState(false);
  const [allAdvisersComplete, setAllAdvisersComplete] = useState(false);

  const handleChunk = useCallback(({ adviserId, text }: { adviserId: string; text: string }) => {
    if (adviserId === 'session_id') {
      setSessionId(text);
      return;
    }
    if (adviserId === 'directive') {
      setDirectiveStreaming(true);
      setAllAdvisersComplete(true);
      setDirectiveText(prev => prev + text);
      return;
    }
    if (adviserId === 'error') return;

    setStreaming(prev => new Set(prev).add(adviserId));
    setResponses(prev => ({
      ...prev,
      [adviserId]: (prev[adviserId] || '') + text,
    }));
  }, []);

  useEffect(() => {
    if (!dilemma) return;

    const abortController = new AbortController();

    setResponses({});
    setDirectiveText('');
    setStreaming(new Set());
    setIsDeliberating(true);
    setAllAdvisersComplete(false);
    setSessionId(null);

    streamDeliberation(
      dilemma,
      handleChunk,
      () => {
        setIsDeliberating(false);
        setDirectiveStreaming(false);
        setStreaming(new Set());
      },
      abortController.signal
    ).catch(() => {
      if (!abortController.signal.aborted) {
        setIsDeliberating(false);
      }
    });

    return () => abortController.abort();
  }, [dilemma, handleChunk]);

  if (!dilemma) {
    navigate('/');
    return null;
  }

  const handleVote = async () => {
    if (sessionId && !voted) {
      await vote(sessionId);
      setVoted(true);
    }
  };

  return (
    <div className="severed-floor">
      <div className="floor-header">
        <h1 className="floor-title">THE SEVERED FLOOR</h1>
        <div className="floor-dilemma">
          <span className="dilemma-prefix">DILEMMA:</span> {dilemma}
        </div>
      </div>

      <div className="advisers-grid">
        {ADVISERS.map(adviser => (
          <AdviserCard
            key={adviser.id}
            adviser={adviser}
            text={responses[adviser.id] || ''}
            isStreaming={streaming.has(adviser.id)}
          />
        ))}
      </div>

      {isDeliberating && !allAdvisersComplete && <Spinner />}

      <DirectivePanel
        text={directiveText}
        isStreaming={directiveStreaming}
        isVisible={allAdvisersComplete || directiveText.length > 0}
      />

      {!isDeliberating && (
        <div className="floor-actions">
          {sessionId && (
            <button
              className="vote-btn"
              onClick={handleVote}
              disabled={voted}
            >
              {voted ? 'Session Commended' : 'Commend this session'}
            </button>
          )}
          <button className="submit-another-btn" onClick={() => navigate('/')}>
            Submit another dilemma
          </button>
        </div>
      )}
    </div>
  );
}
