import Link from "next/link";
import { redirect } from "next/navigation";
import { NewProject } from "@/components/NewProject";
import { ProjectRow } from "@/components/ProjectRow";
import { getJson } from "@/lib/server";
import type { ProjectPage } from "@/lib/types";

export default async function ProjectsPage({ searchParams }: { searchParams: Promise<{ page?: string | string[] }> }) {
  const page = Math.min(100_000, Math.max(1, Math.trunc(Number((await searchParams).page)) || 1));
  const projects = await getJson<ProjectPage>(`/projects?page=${page}`);
  // The last project on the last page was deleted, or the address was typed.
  if (page > projects.pages) redirect(`/?page=${projects.pages}`);

  return (
    <>
      <h1 className="text-5xl font-bold tracking-tight">Projects</h1>
      <NewProject />
      {projects.total === 0 ? (
        <p className="mt-10 text-lg text-muted">Your projects will be listed here. Add the first one above.</p>
      ) : (
        <ul className="mt-8 divide-y divide-line border-y border-line">
          {projects.items.map((p) => (
            <ProjectRow key={p.id} project={p} />
          ))}
        </ul>
      )}
      {projects.pages > 1 && (
        <nav aria-label="Pages" className="mt-6 flex items-center justify-between">
          {page > 1 ? <PageLink page={page - 1}>Newer</PageLink> : <span />}
          <span className="text-muted">
            Page {page} of {projects.pages}
          </span>
          {page < projects.pages ? <PageLink page={page + 1}>Older</PageLink> : <span />}
        </nav>
      )}
    </>
  );
}

function PageLink({ page, children }: { page: number; children: string }) {
  return (
    <Link href={`/?page=${page}`} className="font-semibold text-brand underline-offset-4 hover:underline">
      {children}
    </Link>
  );
}
