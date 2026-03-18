import type { AdviserInfo } from '../types';

interface Props {
  adviser: AdviserInfo;
  text: string;
  isStreaming: boolean;
}

export function AdviserCard({ adviser, text, isStreaming }: Props) {
  return (
    <div className="adviser-card">
      <div className="adviser-header">
        <div className="adviser-avatar" style={{ borderColor: adviser.color, color: adviser.color }}>
          {adviser.initials}
        </div>
        <div>
          <div className="adviser-name">{adviser.name}</div>
          <div className="adviser-designation">{adviser.designation}</div>
        </div>
      </div>
      <div className="adviser-text">
        {text || <span className="adviser-waiting">Awaiting deliberation...</span>}
        {isStreaming && <span className="cursor">|</span>}
      </div>
    </div>
  );
}
