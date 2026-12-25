import type { ButtonHTMLAttributes, InputHTMLAttributes, SelectHTMLAttributes, TextareaHTMLAttributes } from "react";
import type { Status } from "@/lib/types";

const styles = {
  primary: "bg-brand px-5 text-on-brand hover:bg-brand-strong",
  outline: "border border-muted px-5 text-ink hover:bg-tint",
  quiet: "px-3 text-brand underline-offset-4 hover:underline",
  danger: "bg-bad px-5 text-canvas",
};

export type ButtonStyle = keyof typeof styles;

/** For links that look like buttons. */
export const buttonClass = (variant: ButtonStyle = "primary") =>
  `inline-flex min-h-11 items-center justify-center gap-2 rounded-full font-semibold transition-colors disabled:opacity-50 ${styles[variant]}`;

export function Button({ variant, className = "", ...props }: ButtonHTMLAttributes<HTMLButtonElement> & { variant?: ButtonStyle }) {
  return <button type="button" className={`${buttonClass(variant)} ${className}`} {...props} />;
}

interface FieldText {
  name: string;
  label: string;
  hint?: string;
  error?: string;
}

const box = "min-h-11 w-full rounded-lg border border-muted bg-canvas px-3 aria-invalid:border-bad";

/** The label above a field and the note under it. */
function FieldFrame({ name, label, hint, error, children }: FieldText & { children: React.ReactNode }) {
  const note = error ?? hint;
  return (
    <div className="flex flex-col gap-1.5">
      <label htmlFor={name} className="font-semibold">
        {label}
      </label>
      {children}
      {note && (
        <p id={`${name}-note`} className={error ? "text-bad" : "text-muted"}>
          {note}
        </p>
      )}
    </div>
  );
}

const aria = ({ name, hint, error }: FieldText) => ({
  id: name,
  name,
  "aria-invalid": error ? true : undefined,
  "aria-describedby": (error ?? hint) ? `${name}-note` : undefined,
});

export function Field({ label, hint, error, ...props }: InputHTMLAttributes<HTMLInputElement> & FieldText) {
  const text = { name: props.name, label, hint, error };
  return (
    <FieldFrame {...text}>
      <input {...props} {...aria(text)} className={box} />
    </FieldFrame>
  );
}

export function TextField({ label, hint, error, ...props }: TextareaHTMLAttributes<HTMLTextAreaElement> & FieldText) {
  const text = { name: props.name, label, hint, error };
  return (
    <FieldFrame {...text}>
      <textarea rows={3} {...props} {...aria(text)} className={`${box} py-2`} />
    </FieldFrame>
  );
}

export function SelectField({ label, hint, error, ...props }: SelectHTMLAttributes<HTMLSelectElement> & FieldText) {
  const text = { name: props.name, label, hint, error };
  return (
    <FieldFrame {...text}>
      <select {...props} {...aria(text)} className={box} />
    </FieldFrame>
  );
}

export function PageTitle({ title, intro, children }: { title: string; intro?: React.ReactNode; children?: React.ReactNode }) {
  return (
    <div className="flex flex-wrap items-end justify-between gap-x-6 gap-y-4">
      <div className="min-w-0">
        <h1 className="text-4xl leading-tight font-bold tracking-tight wrap-break-word sm:text-5xl">{title}</h1>
        {intro && <p className="mt-2 text-lg text-muted">{intro}</p>}
      </div>
      {children}
    </div>
  );
}

export function Panel({ title, action, children }: { title?: string; action?: React.ReactNode; children: React.ReactNode }) {
  return (
    <section className="rounded-3xl bg-canvas p-5 sm:p-7">
      {title && (
        <div className="mb-4 flex items-baseline justify-between gap-4">
          <h2 className="text-xl font-bold tracking-tight">{title}</h2>
          {action}
        </div>
      )}
      {children}
    </section>
  );
}

const statuses: Record<Status, { label: string; className: string }> = {
  planned: { label: "Planned", className: "bg-wait-soft text-wait" },
  active: { label: "Active", className: "bg-tint text-brand" },
  done: { label: "Finished", className: "bg-good-soft text-good" },
};

export function StatusLabel({ status }: { status: Status }) {
  const { label, className } = statuses[status];
  return <span className={`inline-block rounded-full px-3 py-0.5 text-sm font-semibold ${className}`}>{label}</span>;
}

export function Progress({ done, total }: { done: number; total: number }) {
  return (
    <span className="flex items-center gap-3">
      <span aria-hidden="true" className="h-2 min-w-16 flex-1 overflow-hidden rounded-full bg-line">
        <span className="block h-full rounded-full bg-brand" style={{ width: `${total ? (done / total) * 100 : 0}%` }} />
      </span>
      <span className="text-sm whitespace-nowrap text-muted tabular-nums">{total ? `${done} of ${total}` : "No tasks"}</span>
    </span>
  );
}

const people = ["bg-[#7a2467]", "bg-[#1f6a5c]", "bg-[#8a4b12]", "bg-[#3d4f9e]", "bg-[#a03a3a]"];

/** Initials on a color that belongs to the name. */
export function Avatar({ name, small }: { name: string; small?: boolean }) {
  const initials = name.split(/\s+/).map((w) => w[0]).filter(Boolean).slice(0, 2).join("").toUpperCase();
  const color = people[[...name].reduce((sum, c) => (sum * 31 + c.charCodeAt(0)) % 997, 0) % people.length];
  return (
    <span
      aria-hidden="true"
      className={`inline-flex shrink-0 items-center justify-center rounded-full font-semibold text-white ${color} ${small ? "h-7 w-7 text-xs" : "h-10 w-10 text-sm"}`}
    >
      {initials}
    </span>
  );
}
