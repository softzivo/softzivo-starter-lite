"use client";

import { Button } from "@/components/ui";
import { useSend } from "@/lib/client";

export function AddSamples() {
  const { run, busy, failure } = useSend();
  return (
    <>
      <Button variant="outline" disabled={busy} onClick={() => run("POST", "/overview/samples")}>
        Fill with sample projects
      </Button>
      <p role="alert" className="text-bad">
        {failure?.message}
      </p>
    </>
  );
}
