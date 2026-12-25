"use client";

import { X } from "lucide-react";
import { Button } from "@/components/ui";
import { useSend } from "@/lib/client";
import type { Task } from "@/lib/types";

export function TaskList({ projectId, tasks }: { projectId: string; tasks: Task[] }) {
  const { run, busy, failure } = useSend();
  const path = `/projects/${projectId}/tasks`;

  async function add(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    const form = e.currentTarget;
    if (await run("POST", path, { title: new FormData(form).get("title"), done: false })) form.reset();
  }

  return (
    <>
      {tasks.length === 0 ? (
        <p className="text-muted">No tasks yet. Write the first step below.</p>
      ) : (
        <ul className="divide-y divide-line">
          {tasks.map((t) => (
            <li key={t.id} className="flex items-center justify-between gap-3">
              <label className="flex min-h-12 min-w-0 flex-1 cursor-pointer items-center gap-4 py-2">
                <input
                  type="checkbox"
                  checked={t.done}
                  disabled={busy}
                  onChange={() => run("PUT", `${path}/${t.id}`, { title: t.title, done: !t.done })}
                  className="h-5 w-5 shrink-0 accent-brand"
                />
                <span className={`min-w-0 text-lg wrap-break-word ${t.done ? "text-muted line-through" : ""}`}>{t.title}</span>
              </label>
              <button
                type="button"
                aria-label={`Delete ${t.title}`}
                disabled={busy}
                onClick={() => run("DELETE", `${path}/${t.id}`)}
                className="inline-flex h-11 w-11 shrink-0 items-center justify-center rounded-full text-muted hover:bg-tint hover:text-ink"
              >
                <X aria-hidden="true" className="h-4 w-4" />
              </button>
            </li>
          ))}
        </ul>
      )}
      <form onSubmit={add} className="mt-5 flex gap-3">
        <input
          name="title"
          aria-label="New task"
          placeholder="Next step"
          maxLength={200}
          required
          autoComplete="off"
          className="min-h-11 min-w-0 flex-1 rounded-lg border border-muted bg-canvas px-3 placeholder:text-muted"
        />
        <Button type="submit" variant="outline" disabled={busy}>
          Add task
        </Button>
      </form>
      <p role="alert" className="mt-2 text-bad">
        {failure && (failure.fields.title ?? failure.message)}
      </p>
    </>
  );
}
