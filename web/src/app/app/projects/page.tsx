import type { Metadata } from "next";
import Link from "next/link";
import { redirect } from "next/navigation";
import { Search } from "lucide-react";
import { Pages } from "@/components/Pages";
import { ProjectForm } from "@/components/ProjectForm";
import { ProjectRows } from "@/components/ProjectRows";
import { PageTitle, Panel } from "@/components/ui";
import { readPage } from "@/lib/format";
import { getJson } from "@/lib/server";
import type { ProjectPage, Status, Team } from "@/lib/types";

export const metadata: Metadata = { title: "Projects" };

const filters: { status?: Status; label: string }[] = [
  { label: "All" },
  { status: "active", label: "Active" },
  { status: "planned", label: "Planned" },
  { status: "done", label: "Finished" },
];

export default async function ProjectsPage({ searchParams }: PageProps<"/app/projects">) {
  const params = await searchParams;
  const page = readPage(params.page);
  const status = filters.find((f) => f.status && f.status === params.status)?.status;
  const search = typeof params.search === "string" ? params.search.slice(0, 120) : "";
  const query = { ...(status && { status }), ...(search && { search }) };

  const [projects, team] = await Promise.all([
    getJson<ProjectPage>(`/projects?${new URLSearchParams({ ...query, page: String(page) })}`),
    getJson<Team>("/team"),
  ]);
  // The last project on the last page was deleted, or the address was typed.
  if (page > projects.pages) redirect(`/app/projects?${new URLSearchParams({ ...query, page: String(projects.pages) })}`);

  return (
    <>
      <PageTitle title="Projects">
        <ProjectForm members={team.members} />
      </PageTitle>

      <div className="mt-8 flex flex-wrap items-center justify-between gap-4">
        <nav aria-label="Status" className="-ml-1 flex flex-wrap gap-1">
          {filters.map((f) => (
            <Link
              key={f.label}
              href={{ query: { ...(f.status && { status: f.status }), ...(search && { search }) } }}
              aria-current={status === f.status ? "true" : undefined}
              className="inline-flex min-h-11 items-center rounded-full px-4 font-semibold text-muted hover:text-ink aria-[current]:bg-canvas aria-[current]:text-ink"
            >
              {f.label}
            </Link>
          ))}
        </nav>
        <form role="search" className="relative w-full sm:w-72">
          {status && <input type="hidden" name="status" value={status} />}
          <Search aria-hidden="true" className="pointer-events-none absolute top-3 left-3 h-5 w-5 text-muted" />
          <input
            key={search}
            type="search"
            name="search"
            aria-label="Search projects"
            placeholder="Search"
            defaultValue={search}
            maxLength={120}
            className="min-h-11 w-full rounded-full border border-muted bg-canvas pr-4 pl-10 placeholder:text-muted"
          />
        </form>
      </div>

      <div className="mt-5">
        <Panel>
          {projects.total === 0 ? (
            <p className="py-6 text-lg text-muted">
              {search || status ? "No project matches. Try another word or status." : "Your projects will be listed here. Add the first one above."}
            </p>
          ) : (
            <ProjectRows projects={projects.items} />
          )}
        </Panel>
      </div>
      <Pages page={page} pages={projects.pages} query={query} />
    </>
  );
}
