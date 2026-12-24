"use client";

import { useRouter } from "next/navigation";
import { useState, useTransition } from "react";
import { Button } from "@/components/ui";
import { send } from "@/lib/client";
import type { Project } from "@/lib/types";

export function ProjectRow({ project }: { project: Project }) {
  const router = useRouter();
  const [error, setError] = useState<string | null>(null);
  const [asking, setAsking] = useState(false);
  const [busy, startChange] = useTransition();

  function change(method: "PUT" | "DELETE", body?: unknown) {
    startChange(async () => {
      const failure = await send(method, `/projects/${project.id}`, body);
      setError(failure?.message ?? null);
      if (!failure) router.refresh();
    });
  }

  return (
    <li className="py-4">
      <div className="flex flex-wrap items-center justify-between gap-x-4 gap-y-1">
        <label className="flex min-w-0 flex-1 cursor-pointer items-start gap-4">
          <input
            type="checkbox"
            checked={project.done}
            disabled={busy}
            onChange={() => change("PUT", { name: project.name, note: project.note, done: !project.done })}
            className="mt-1 h-5 w-5 shrink-0 accent-brand"
          />
          <span className="min-w-0 wrap-break-word">
            <span className={`text-lg font-semibold ${project.done ? "text-muted line-through" : ""}`}>{project.name}</span>
            {project.note && <span className="block text-muted">{project.note}</span>}
          </span>
        </label>
        {asking ? (
          <span className="flex">
            <Button variant="quiet" disabled={busy} onClick={() => change("DELETE")} autoFocus>
              Delete for good
            </Button>
            <Button variant="quiet" disabled={busy} onClick={() => setAsking(false)}>
              Keep
            </Button>
          </span>
        ) : (
          <Button variant="quiet" aria-label={`Delete ${project.name}`} onClick={() => setAsking(true)}>
            Delete
          </Button>
        )}
      </div>
      <p role="alert" className="text-bad">
        {error}
      </p>
    </li>
  );
}
