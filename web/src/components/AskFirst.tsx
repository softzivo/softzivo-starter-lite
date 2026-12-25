"use client";

import { useState } from "react";
import { Button } from "@/components/ui";

/** A button that asks before it does something that can't be undone. */
export function AskFirst({ label, about, yes, onYes, busy }: { label: string; about: string; yes: string; onYes: () => void; busy: boolean }) {
  const [asking, setAsking] = useState(false);
  if (!asking) {
    return (
      <Button variant="quiet" aria-label={`${label} ${about}`} onClick={() => setAsking(true)}>
        {label}
      </Button>
    );
  }
  return (
    <span className="flex">
      <Button variant="quiet" className="text-bad" disabled={busy} onClick={onYes} autoFocus>
        {yes}
      </Button>
      <Button variant="quiet" disabled={busy} onClick={() => setAsking(false)}>
        Keep
      </Button>
    </span>
  );
}
