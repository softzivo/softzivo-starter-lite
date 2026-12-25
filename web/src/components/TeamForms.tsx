"use client";

import { Check, Copy } from "lucide-react";
import { useState } from "react";
import { AskFirst } from "@/components/AskFirst";
import { Button, Field, SelectField } from "@/components/ui";
import { useSend } from "@/lib/client";
import type { Member, Role, Team } from "@/lib/types";

export function TeamName({ name }: { name: string }) {
  const { run, busy, failure } = useSend();
  const [saved, setSaved] = useState(false);

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setSaved(!!(await run("PUT", "/team", { name: new FormData(e.currentTarget).get("name") })));
  }

  return (
    <form onSubmit={handleSubmit} onChange={() => setSaved(false)} className="flex flex-col items-start gap-4">
      <div className="w-full">
        <Field name="name" label="Team name" defaultValue={name} maxLength={100} required error={failure?.fields.name} />
      </div>
      <Button type="submit" variant="outline" disabled={busy}>
        Save name
      </Button>
      <p role="status" className={failure ? "text-bad" : "text-good"}>
        {failure?.message ?? (saved && "Saved")}
      </p>
    </form>
  );
}

export function InviteForm() {
  const { run, busy, failure } = useSend();
  const [invite, setInvite] = useState<{ email: string; link: string } | null>(null);
  const [copied, setCopied] = useState(false);

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    const form = e.currentTarget;
    const { email, role } = Object.fromEntries(new FormData(form)) as Record<string, string>;
    const answer = await run<{ link: string }>("POST", "/team/invites", { email, role });
    setCopied(false);
    setInvite(answer?.data ? { email, link: answer.data.link } : null);
    if (answer) form.reset();
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4">
      <Field name="email" type="email" label="Email" maxLength={254} required autoComplete="off" error={failure?.fields.email} />
      <SelectField name="role" label="Role" defaultValue="member" hint="Owners manage the team and delete projects">
        <option value="member">Member</option>
        <option value="owner">Owner</option>
      </SelectField>
      <Button type="submit" disabled={busy}>
        Invite
      </Button>
      <p role="alert" className="text-bad">
        {failure?.message}
      </p>
      {invite && (
        <div role="status" className="rounded-2xl bg-good-soft p-4">
          <p className="wrap-break-word">
            <span className="font-semibold">{invite.email} is invited.</span> You can also send this link yourself. It is shown only now.
          </p>
          <div className="mt-3 flex gap-2">
            <input
              readOnly
              aria-label="Invite link"
              value={invite.link}
              onFocus={(e) => e.target.select()}
              className="min-h-11 min-w-0 flex-1 rounded-lg border border-muted bg-canvas px-3"
            />
            <Button
              variant="outline"
              onClick={() => navigator.clipboard.writeText(invite.link).then(() => setCopied(true), () => setCopied(false))}
            >
              {copied ? <Check aria-hidden="true" className="h-4 w-4" /> : <Copy aria-hidden="true" className="h-4 w-4" />}
              {copied ? "Copied" : "Copy"}
            </Button>
          </div>
        </div>
      )}
    </form>
  );
}

/** What an owner can do with one member. */
export function MemberActions({ member }: { member: Member }) {
  const { run, busy, failure } = useSend();
  const path = `/team/members/${member.id}`;

  return (
    <div className="flex flex-col sm:items-end">
      <div className="flex items-center gap-1">
        <select
          aria-label={`Role of ${member.name}`}
          value={member.role}
          disabled={busy}
          onChange={(e) => run("PUT", path, { role: e.target.value as Role })}
          className="min-h-11 rounded-lg border border-muted bg-canvas px-2"
        >
          <option value="member">Member</option>
          <option value="owner">Owner</option>
        </select>
        <AskFirst label="Remove" about={member.name} yes="Delete account" onYes={() => run("DELETE", path)} busy={busy} />
      </div>
      <p role="alert" className="text-bad sm:text-right">
        {failure?.message}
      </p>
    </div>
  );
}

export function CancelInvite({ invite }: { invite: Team["invites"][number] }) {
  const { run, busy } = useSend();
  return (
    <Button variant="quiet" disabled={busy} aria-label={`Cancel the invite for ${invite.email}`} onClick={() => run("DELETE", `/team/invites/${invite.id}`)}>
      Cancel
    </Button>
  );
}
