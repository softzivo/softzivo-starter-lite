import Link from "next/link";
import { Avatar, Progress, StatusLabel } from "@/components/ui";
import { formatShortDate, isLate } from "@/lib/format";
import type { Project } from "@/lib/types";

export function DueDate({ project }: { project: Pick<Project, "dueOn" | "status"> }) {
  if (!project.dueOn) return <span className="text-muted">No date</span>;
  const late = isLate(project);
  return (
    <span className={late ? "font-semibold text-bad" : "text-muted"}>
      {late ? "Was due" : "Due"} {formatShortDate(project.dueOn)}
    </span>
  );
}

export function ProjectRows({ projects }: { projects: Project[] }) {
  return (
    <ul className="divide-y divide-line">
      {projects.map((p) => (
        <li key={p.id} className="relative grid grid-cols-[1fr_auto] items-center gap-x-6 gap-y-3 py-5 first:pt-0 last:pb-0 md:grid-cols-[1fr_7rem_11rem_7rem]">
          <div className="min-w-0">
            <Link href={`/app/projects/${p.id}`} className="text-lg font-semibold wrap-break-word after:absolute after:inset-0 hover:underline">
              {p.name}
            </Link>
            {p.lead && (
              <p className="mt-1 flex items-center gap-2 text-sm text-muted">
                <Avatar name={p.lead} small />
                {p.lead}
              </p>
            )}
          </div>
          <span className="justify-self-end md:justify-self-start">
            <StatusLabel status={p.status} />
          </span>
          <Progress done={p.tasksDone} total={p.tasks} />
          <span className="text-right text-sm">
            <DueDate project={p} />
          </span>
        </li>
      ))}
    </ul>
  );
}
