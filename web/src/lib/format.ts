/** "3 April 2026" from "2026-04-03" or a full time. */
export function formatDate(date: string) {
  return new Date(date).toLocaleDateString("en-GB", { day: "numeric", month: "long", year: "numeric", timeZone: "UTC" });
}

/** "3 Apr" */
export function formatShortDate(date: string) {
  return new Date(date).toLocaleDateString("en-GB", { day: "numeric", month: "short", timeZone: "UTC" });
}

const words = new Intl.RelativeTimeFormat("en", { numeric: "auto" });

/** "5 minutes ago", "yesterday", "in 6 days" */
export function fromNow(time: string) {
  const minutes = (new Date(time).getTime() - Date.now()) / 60_000;
  if (Math.abs(minutes) < 1) return "just now";
  if (Math.abs(minutes) < 60) return words.format(Math.round(minutes), "minute");
  if (Math.abs(minutes) < 24 * 60) return words.format(Math.round(minutes / 60), "hour");
  return words.format(Math.round(minutes / (24 * 60)), "day");
}

export function isLate(project: { dueOn: string | null; status: string }) {
  return project.dueOn !== null && project.status !== "done" && project.dueOn < new Date().toISOString().slice(0, 10);
}

/** The first page is 1. Anything that isn't a number counts as 1. */
export function readPage(value: string | string[] | undefined) {
  return Math.min(100_000, Math.max(1, Math.trunc(Number(value)) || 1));
}
