// Geri alınamayan işler için düğme: ilk tıklama sorar, "Evet" yapar.
import { useState } from 'react';

export default function ConfirmButton({ children, question, onConfirm, className = 'button secondary' }) {
  const [asking, setAsking] = useState(false);
  const [busy, setBusy] = useState(false);

  async function confirm() {
    setBusy(true);
    try {
      await onConfirm();
    } finally {
      setBusy(false);
      setAsking(false);
    }
  }

  if (!asking) {
    return <button type="button" className={className} onClick={() => setAsking(true)}>{children}</button>;
  }
  return (
    <span className="confirm" role="group" aria-label={question}>
      <span>{question}</span>
      <button type="button" autoFocus className="button danger" disabled={busy} onClick={confirm}>Evet</button>
      <button type="button" className="button secondary" onClick={() => setAsking(false)}>Hayır</button>
    </span>
  );
}
