import type { ButtonHTMLAttributes, InputHTMLAttributes } from "react";

const styles = {
  primary: "bg-brand px-5 text-on-brand hover:bg-brand-strong",
  quiet: "px-3 text-brand underline-offset-4 hover:underline",
};

export function Button({
  variant = "primary",
  className = "",
  ...props
}: ButtonHTMLAttributes<HTMLButtonElement> & { variant?: keyof typeof styles }) {
  return (
    <button
      type="button"
      className={`min-h-11 rounded-full font-semibold transition-colors disabled:opacity-50 ${styles[variant]} ${className}`}
      {...props}
    />
  );
}

export function Field({
  name,
  label,
  hint,
  error,
  ...props
}: InputHTMLAttributes<HTMLInputElement> & { name: string; label: string; hint?: string; error?: string }) {
  const note = error ?? hint;
  return (
    <div className="flex flex-col gap-1.5">
      <label htmlFor={name} className="font-semibold">
        {label}
      </label>
      <input
        id={name}
        name={name}
        aria-invalid={error ? true : undefined}
        aria-describedby={note ? `${name}-note` : undefined}
        className="min-h-11 rounded-lg border border-muted bg-canvas px-3 aria-invalid:border-bad"
        {...props}
      />
      {note && (
        <p id={`${name}-note`} className={error ? "text-bad" : "text-muted"}>
          {note}
        </p>
      )}
    </div>
  );
}
