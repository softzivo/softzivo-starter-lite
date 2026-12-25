import { formatShortDate } from "@/lib/format";
import type { Overview } from "@/lib/types";

/** Finished tasks per week, oldest on the left. */
export function WeekChart({ weeks }: { weeks: Overview["weeks"] }) {
  const most = Math.max(1, ...weeks.map((w) => w.finished));
  return (
    <ol className="flex h-52 items-stretch gap-2 sm:gap-3">
      {weeks.map((w, i) => {
        const thisWeek = i === weeks.length - 1;
        return (
          <li key={w.from} className="flex min-w-0 flex-1 flex-col text-center">
            <span className="flex flex-1 flex-col justify-end">
              <span className="font-semibold tabular-nums">
                {w.finished}
                <span className="sr-only"> finished in the week of </span>
              </span>
              <span
                aria-hidden="true"
                className={`mt-1 rounded-t-lg ${thisWeek ? "bg-brand" : "bg-brand/35"}`}
                style={{ height: `${Math.max(2, (w.finished / most) * 72)}%` }}
              />
            </span>
            <span className="mt-2 min-h-10 border-t border-line pt-2 text-xs leading-tight text-muted sm:min-h-0 sm:text-sm">{formatShortDate(w.from)}</span>
          </li>
        );
      })}
    </ol>
  );
}
