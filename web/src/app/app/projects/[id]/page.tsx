import type { Metadata } from "next";
import Link from "next/link";
import { cache } from "react";
import { DeleteProject } from "@/components/DeleteProject";
import { ProjectForm } from "@/components/ProjectForm";
import { DueDate } from "@/components/ProjectRows";
import { TaskList } from "@/components/TaskList";
import { Avatar, PageTitle, Panel, Progress, StatusLabel } from "@/components/ui";
import { formatDate } from "@/lib/format";
import { getJson, requireUser } from "@/lib/server";
import type { ProjectDetails, Team } from "@/lib/types";

// Asked once per page load, for the title and the page.
const read = cache((id: string) => getJson<ProjectDetails>(`/projects/${encodeURIComponent(id)}`));

export async function generateMetadata({ params }: PageProps<"/app/projects/[id]">): Promise<Metadata> {
  return { title: (await read((await params).id)).project.name };
}

export default async function ProjectPage({ params }: PageProps<"/app/projects/[id]">) {
  const { id } = await params;
  const [{ project, tasks }, team, user] = await Promise.all([read(id), getJson<Team>("/team"), requireUser()]);

  return (
    <>
      <Link href="/app/projects" className="mb-3 inline-flex min-h-11 items-center font-semibold text-brand underline-offset-4 hover:underline">
        Projects
      </Link>
      <PageTitle title={project.name} intro={project.note}>
        <div className="flex items-start gap-2">
          <ProjectForm project={project} members={team.members} variant="outline" />
          {user.role === "owner" && <DeleteProject project={project} />}
        </div>
      </PageTitle>

      <div className="mt-8 grid items-start gap-5 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <Panel title="Tasks">
            <TaskList projectId={project.id} tasks={tasks} />
          </Panel>
        </div>
        <Panel title="About">
          <dl className="space-y-5">
            <div>
              <dt className="text-sm text-muted">Status</dt>
              <dd className="mt-1">
                <StatusLabel status={project.status} />
              </dd>
            </div>
            <div>
              <dt className="text-sm text-muted">Progress</dt>
              <dd className="mt-1">
                <Progress done={project.tasksDone} total={project.tasks} />
              </dd>
            </div>
            <div>
              <dt className="text-sm text-muted">Date</dt>
              <dd className="mt-1">
                <DueDate project={project} />
              </dd>
            </div>
            <div>
              <dt className="text-sm text-muted">Lead</dt>
              <dd className="mt-1 flex items-center gap-2">
                {project.lead ? (
                  <>
                    <Avatar name={project.lead} small />
                    {project.lead}
                  </>
                ) : (
                  <span className="text-muted">Nobody yet</span>
                )}
              </dd>
            </div>
            <div>
              <dt className="text-sm text-muted">Added</dt>
              <dd className="mt-1">{formatDate(project.createdAt)}</dd>
            </div>
          </dl>
        </Panel>
      </div>
    </>
  );
}
