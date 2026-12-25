"use client";

import { useRouter } from "next/navigation";
import { useState } from "react";
import { Dialog } from "@/components/Dialog";
import { Button, Field, SelectField, TextField, type ButtonStyle } from "@/components/ui";
import { useSend } from "@/lib/client";
import type { Member, Project } from "@/lib/types";

/** A button that opens the form for a new project, or for changing one. */
export function ProjectForm({ project, members, variant }: { project?: Project; members: Pick<Member, "id" | "name">[]; variant?: ButtonStyle }) {
  const router = useRouter();
  const [open, setOpen] = useState(false);
  const { run, busy, failure } = useSend();
  const title = project ? "Change project" : "New project";

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    const { name, note, status, dueOn, leadId } = Object.fromEntries(new FormData(e.currentTarget));
    // An empty date or person means "none", which the API expects as null.
    const body = { name, note, status, dueOn: dueOn || null, leadId: leadId || null };
    const answer = project
      ? await run("PUT", `/projects/${project.id}`, body)
      : await run<Project>("POST", "/projects", body);
    if (!answer) return;
    setOpen(false);
    if (!project && answer.data) router.push(`/app/projects/${(answer.data as Project).id}`);
  }

  return (
    <>
      <Button variant={variant} onClick={() => setOpen(true)}>
        {title}
      </Button>
      <Dialog title={title} open={open} onClose={() => setOpen(false)}>
        <form onSubmit={handleSubmit} className="flex flex-col gap-5">
          <Field name="name" label="Name" defaultValue={project?.name} maxLength={120} required autoFocus error={failure?.fields.name} />
          <TextField name="note" label="Note (optional)" defaultValue={project?.note} maxLength={1000} error={failure?.fields.note} />
          <div className="grid gap-5 sm:grid-cols-2">
            <SelectField name="status" label="Status" defaultValue={project?.status ?? "active"}>
              <option value="planned">Planned</option>
              <option value="active">Active</option>
              <option value="done">Finished</option>
            </SelectField>
            <Field name="dueOn" type="date" label="Due (optional)" defaultValue={project?.dueOn ?? ""} error={failure?.fields.dueOn} />
          </div>
          <SelectField name="leadId" label="Lead" defaultValue={project ? (project.leadId ?? "") : members[0]?.id} error={failure?.fields.leadId}>
            <option value="">Nobody yet</option>
            {members.map((m) => (
              <option key={m.id} value={m.id}>
                {m.name}
              </option>
            ))}
          </SelectField>
          <div role="alert">{failure && <p className="text-bad">{failure.message}</p>}</div>
          <Button type="submit" disabled={busy}>
            {project ? "Save changes" : "Add project"}
          </Button>
        </form>
      </Dialog>
    </>
  );
}
