"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { Button, Field } from "@/components/ui";
import { useSend, type Failure } from "@/lib/client";

const link = "font-semibold text-brand underline underline-offset-4";

/** Sends the form to the API and opens the app when it worked. */
function useAuth(path: string) {
  const router = useRouter();
  const { run, busy, failure } = useSend();

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    if (await run("POST", path, Object.fromEntries(new FormData(e.currentTarget)))) router.replace("/app");
  }

  return { handleSubmit, busy, failure };
}

function FormEnd({ failure, busy, button }: { failure: Failure | null; busy: boolean; button: string }) {
  return (
    <>
      <div role="alert">{failure && <p className="text-bad">{failure.message}</p>}</div>
      <Button type="submit" disabled={busy}>
        {button}
      </Button>
    </>
  );
}

function NewPassword({ label = "Password", error }: { label?: string; error?: string }) {
  return (
    <Field
      name="password"
      type="password"
      label={label}
      hint="At least 10 characters"
      autoComplete="new-password"
      minLength={10}
      maxLength={128}
      required
      error={error}
    />
  );
}

export function LoginForm() {
  const { handleSubmit, busy, failure } = useAuth("/auth/login");
  return (
    <>
      <form onSubmit={handleSubmit} className="flex flex-col gap-5">
        <Field name="email" type="email" label="Email" autoComplete="email" maxLength={254} required error={failure?.fields.email} />
        <Field name="password" type="password" label="Password" autoComplete="current-password" maxLength={128} required error={failure?.fields.password} />
        <FormEnd failure={failure} busy={busy} button="Log in" />
      </form>
      <div className="mt-6 flex flex-wrap justify-between gap-x-6 gap-y-2">
        <Link href="/register" className={link}>
          Create an account
        </Link>
        <Link href="/forgot" className={link}>
          Forgot your password?
        </Link>
      </div>
    </>
  );
}

export function RegisterForm() {
  const { handleSubmit, busy, failure } = useAuth("/auth/register");
  return (
    <>
      <form onSubmit={handleSubmit} className="flex flex-col gap-5">
        <Field name="name" label="Name" autoComplete="name" maxLength={100} required error={failure?.fields.name} />
        <Field name="email" type="email" label="Email" autoComplete="email" maxLength={254} required error={failure?.fields.email} />
        <NewPassword error={failure?.fields.password} />
        <FormEnd failure={failure} busy={busy} button="Create account" />
      </form>
      <p className="mt-6 text-muted">
        Already have an account?{" "}
        <Link href="/login" className={link}>
          Log in
        </Link>
      </p>
    </>
  );
}

export function JoinForm({ secret, email }: { secret: string; email: string }) {
  const { handleSubmit, busy, failure } = useAuth("/auth/join");
  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-5">
      <input type="hidden" name="secret" value={secret} />
      <Field name="email" type="email" label="Email" value={email} readOnly autoComplete="email" hint="The invite is for this address" error={failure?.fields.email} />
      <Field name="name" label="Name" autoComplete="name" maxLength={100} required error={failure?.fields.name} />
      <NewPassword error={failure?.fields.password} />
      <FormEnd failure={failure} busy={busy} button="Join the team" />
    </form>
  );
}

export function ResetForm({ secret }: { secret: string }) {
  const { handleSubmit, busy, failure } = useAuth("/auth/reset");
  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-5">
      <input type="hidden" name="secret" value={secret} />
      <NewPassword label="New password" error={failure?.fields.password} />
      <FormEnd failure={failure} busy={busy} button="Save and log in" />
    </form>
  );
}

export function ForgotForm() {
  const { run, busy, failure } = useSend();
  const [sentTo, setSentTo] = useState<string | null>(null);

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    const email = String(new FormData(e.currentTarget).get("email"));
    if (await run("POST", "/auth/forgot", { email })) setSentTo(email);
  }

  if (sentTo) {
    return (
      <p role="status" className="text-lg">
        If {sentTo} has an account, a link is on its way. It works for one hour.
      </p>
    );
  }
  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-5">
      <Field name="email" type="email" label="Email" autoComplete="email" maxLength={254} required error={failure?.fields.email} />
      <FormEnd failure={failure} busy={busy} button="Send the link" />
    </form>
  );
}
