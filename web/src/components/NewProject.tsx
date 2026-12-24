"use client";

import { useRouter } from "next/navigation";
import { useState } from "react";
import { Button, Field } from "@/components/ui";
import { send, type Failure } from "@/lib/client";

export function NewProject() {
  const router = useRouter();
  const [failure, setFailure] = useState<Failure | null>(null);
  const [busy, setBusy] = useState(false);

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    const form = e.currentTarget;
    const data = new FormData(form);
    setBusy(true);
    const result = await send("POST", "/projects", { name: data.get("name"), note: data.get("note"), done: false });
    setBusy(false);
    setFailure(result);
    if (result) return;
    form.reset();
    form.querySelector("input")?.focus();
    router.push("/");
    router.refresh();
  }

  return (
    <form onSubmit={handleSubmit} className="mt-8 rounded-3xl bg-tint p-5 sm:p-7">
      <div className="grid items-start gap-5 sm:grid-cols-2">
        <Field name="name" label="Project name" maxLength={120} required error={failure?.fields.name} />
        <Field name="note" label="Note (optional)" maxLength={1000} error={failure?.fields.note} />
      </div>
      <div className="mt-5 flex flex-wrap items-center gap-4">
        <Button type="submit" disabled={busy}>
          Add project
        </Button>
        <p role="alert" className="text-bad">
          {failure?.message}
        </p>
      </div>
    </form>
  );
}
