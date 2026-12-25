import Link from "next/link";

/** Links to the page before and after. `query` is what else must stay in the address. */
export function Pages({ page, pages, query = {}, newer = "Newer", older = "Older" }: { page: number; pages: number; query?: Record<string, string>; newer?: string; older?: string }) {
  if (pages < 2) return null;
  const link = (to: number, text: string) => (
    <Link href={{ query: { ...query, page: to } }} className="inline-flex min-h-11 items-center font-semibold text-brand underline-offset-4 hover:underline">
      {text}
    </Link>
  );
  return (
    <nav aria-label="Pages" className="mt-6 flex items-center justify-between">
      {page > 1 ? link(page - 1, newer) : <span />}
      <span className="text-muted">
        Page {page} of {pages}
      </span>
      {page < pages ? link(page + 1, older) : <span />}
    </nav>
  );
}
