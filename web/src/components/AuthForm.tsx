"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { Button, Field } from "@/components/ui";
import { send, type Failure } from "@/lib/client";

const text = {
  login: { title: "Log in", button: "Log in", ask: "New here?", other: "Create an account", href: "/register" },
  register: { title: "Create your account", button: "Create account", ask: "Already have an account?", other: "Log in", href: "/login" },
};

export function AuthForm({ mode }: { mode: keyof typeof text }) {
  const router = useRouter();
  const [failure, setFailure] = useState<Failure | null>(null);
  const [busy, setBusy] = useState(false);
  const t = text[mode];

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setBusy(true);
    const result = await send("POST", `/auth/${mode}`, Object.fromEntries(new FormData(e.currentTarget)));
    setFailure(result);
    if (result) {
      setBusy(false);
      return;
    }
    router.replace("/");
    router.refresh();
  }

  return (
    <main className="grid min-h-dvh place-items-center bg-tint px-4 py-12">
      <div className="w-full max-w-md rounded-3xl bg-canvas p-7 sm:p-10">
        <h1 className="text-3xl font-bold tracking-tight">{t.title}</h1>
        <form onSubmit={handleSubmit} className="mt-7 flex flex-col gap-5">
          {mode === "register" && (
            <Field name="name" label="Name" autoComplete="name" maxLength={100} required error={failure?.fields.name} />
          )}
          <Field name="email" type="email" label="Email" autoComplete="email" maxLength={254} required error={failure?.fields.email} />
          <Field
            name="password"
            type="password"
            label="Password"
            hint={mode === "register" ? "At least 10 characters" : undefined}
            autoComplete={mode === "register" ? "new-password" : "current-password"}
            minLength={mode === "register" ? 10 : undefined}
            maxLength={128}
            required
            error={failure?.fields.password}
          />
          <div role="alert">{failure && <p className="text-bad">{failure.message}</p>}</div>
          <Button type="submit" disabled={busy}>
            {t.button}
          </Button>
        </form>
        <p className="mt-6 text-muted">
          {t.ask}{" "}
          <Link href={t.href} className="font-semibold text-brand underline underline-offset-4">
            {t.other}
          </Link>
        </p>
      </div>
    </main>
  );
}
