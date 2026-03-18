interface Props {
  text: string;
  isStreaming: boolean;
  isVisible: boolean;
}

export function DirectivePanel({ text, isStreaming, isVisible }: Props) {
  if (!isVisible) return null;

  return (
    <div className="directive-panel">
      <div className="directive-header">LUMON INDUSTRIES — INTERNAL DIRECTIVE</div>
      <div className="directive-body">
        {text}
        {isStreaming && <span className="cursor">|</span>}
      </div>
      <div className="directive-footer">
        This directive is issued under the authority of the Board and the Nine Principles of Kier Eagan.
      </div>
    </div>
  );
}
