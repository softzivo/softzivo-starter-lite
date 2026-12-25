"use client";

import { useState, useSyncExternalStore } from "react";
import { Button, Field } from "@/components/ui";
import { useSend } from "@/lib/client";
import { readTheme, saveTheme, watchTheme, type Theme } from "@/lib/theme";

export function NameForm({ name, email }: { name: string; email: string }) {
  const { run, busy, failure } = useSend();
  const [saved, setSaved] = useState(false);

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setSaved(!!(await run("PUT", "/account", { name: new FormData(e.currentTarget).get("name") })));
  }

  return (
    <form onSubmit={handleSubmit} onChange={() => setSaved(false)} className="flex flex-col items-start gap-5">
      <div className="flex w-full flex-col gap-5">
        <Field name="name" label="Name" defaultValue={name} autoComplete="name" maxLength={100} required error={failure?.fields.name} />
        <Field name="email" label="Email" value={email} readOnly hint="You log in with this address" />
      </div>
      <Button type="submit" disabled={busy}>
        Save name
      </Button>
      <p role="status" className={failure ? "text-bad" : "text-good"}>
        {failure?.message ?? (saved && "Saved")}
      </p>
    </form>
  );
}

export function PasswordForm() {
  const { run, busy, failure } = useSend();
  const [saved, setSaved] = useState(false);

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    const form = e.currentTarget;
    const answer = await run("PUT", "/account/password", Object.fromEntries(new FormData(form)));
    setSaved(!!answer);
    if (answer) form.reset();
  }

  return (
    <form onSubmit={handleSubmit} onChange={() => setSaved(false)} className="flex flex-col items-start gap-5">
      <div className="flex w-full flex-col gap-5">
        <Field name="currentPassword" type="password" label="Current password" autoComplete="current-password" maxLength={128} required error={failure?.fields.currentPassword} />
        <Field name="newPassword" type="password" label="New password" hint="At least 10 characters" autoComplete="new-password" minLength={10} maxLength={128} required error={failure?.fields.newPassword} />
      </div>
      <Button type="submit" variant="outline" disabled={busy}>
        Change password
      </Button>
      <p role="status" className={failure ? "text-bad" : "text-good"}>
        {failure?.message ?? (saved && "Changed. Your other devices are logged out.")}
      </p>
    </form>
  );
}

const themes: { value: Theme; label: string }[] = [
  { value: "system", label: "Same as my device" },
  { value: "light", label: "Light" },
  { value: "dark", label: "Dark" },
];

export function ThemeForm() {
  const current = useSyncExternalStore(watchTheme, readTheme, () => null);
  return (
    <fieldset>
      <legend className="sr-only">Colors</legend>
      {themes.map(({ value, label }) => (
        <label key={value} className="flex min-h-11 cursor-pointer items-center gap-3">
          <input type="radio" name="theme" checked={current === value} onChange={() => saveTheme(value)} className="h-5 w-5 accent-brand" />
          {label}
        </label>
      ))}
    </fieldset>
  );
}
