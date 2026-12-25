import { BRAND } from "@/lib/brand";

/** A plumb line: a thread with a weight, which always hangs straight. */
export function Logo() {
  return (
    <span className="inline-flex items-center gap-2 text-xl font-bold tracking-tight">
      <svg viewBox="0 0 20 28" aria-hidden="true" className="h-7 w-5">
        <path d="M10 0V12" stroke="currentColor" strokeWidth="2.5" />
        <path d="M3 11H17L10 28Z" fill="currentColor" />
      </svg>
      {BRAND}
    </span>
  );
}
