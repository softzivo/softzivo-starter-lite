import type { Metadata } from "next";
import Link from "next/link";
import { ActivityList } from "@/components/ActivityList";
import { AddSamples } from "@/components/AddSamples";
import { ProjectForm } from "@/components/ProjectForm";
import { DueDate } from "@/components/ProjectRows";
import { PageTitle, Panel, Progress } from "@/components/ui";
import { WeekChart } from "@/components/WeekChart";
import { getJson, requireUser } from "@/lib/server";
import type { ActivityPage, Overview, Team } from "@/lib/types";

export const metadata: Metadata = { title: "Overview" };

const link = "font-semibold text-brand underline-offset-4 hover:underline";

export default async function OverviewPage() {
  const [user, overview, activity, team] = await Promise.all([
    requireUser(),
    getJson<Overview>("/overview"),
    getJson<ActivityPage>("/activity?size=5"),
    getJson<Team>("/team"),
  ]);
  const first = user.name.split(" ")[0];

  if (overview.planned + overview.active + overview.done === 0) {
    return (
      <>
        <PageTitle title={`Welcome, ${first}`} intro="Add your first project, or look around with sample ones. You can delete them later." />
        <div className="mt-8 flex flex-wrap items-center gap-3">
          <ProjectForm members={team.members} />
          {user.role === "owner" && <AddSamples />}
        </div>
      </>
    );
  }

  const finished = overview.weeks.reduce((sum, w) => sum + w.finished, 0);
  const figures = [
    { label: "Active projects", value: overview.active, href: "/app/projects?status=active" },
    { label: "Planned", value: overview.planned, href: "/app/projects?status=planned" },
    { label: "Finished", value: overview.done, href: "/app/projects?status=done" },
  ];

  return (
    <>
      <PageTitle
        title={`Hello, ${first}`}
        intro={
          <>
            {overview.openTasks} open {overview.openTasks === 1 ? "task" : "tasks"}
            {overview.overdue > 0 && (
              <>
                {" "}
                and <span className="font-semibold text-bad">{overview.overdue} late</span> {overview.overdue === 1 ? "project" : "projects"}
              </>
            )}
          </>
        }
      >
        <ProjectForm members={team.members} />
      </PageTitle>

      <div className="mt-8 grid gap-5 lg:grid-cols-3">
        <ul className="grid grid-cols-3 rounded-3xl bg-deep text-on-deep lg:grid-cols-1">
          {figures.map((f) => (
            <li key={f.label} className="relative border-white/20 p-5 not-first:border-l sm:p-7 lg:flex lg:items-center lg:justify-between lg:py-0 lg:not-first:border-t lg:not-first:border-l-0">
              <Link href={f.href} className="block leading-tight after:absolute after:inset-0 hover:underline">
                {f.label}
              </Link>
              <span className="mt-2 block text-5xl font-bold tracking-tight text-petal tabular-nums lg:mt-0">{f.value}</span>
            </li>
          ))}
        </ul>
        <div className="lg:col-span-2">
          <Panel title={`${finished} tasks finished in 8 weeks`}>
            <WeekChart weeks={overview.weeks} />
          </Panel>
        </div>

        <div className="lg:col-span-2">
          <Panel
            title="Next dates"
            action={
              <Link href="/app/projects" className={link}>
                All projects
              </Link>
            }
          >
            {overview.next.length === 0 ? (
              <p className="text-muted">No open project has a date.</p>
            ) : (
              <ul className="divide-y divide-line">
                {overview.next.map((p) => (
                  <li key={p.id} className="relative grid grid-cols-[1fr_auto] items-center gap-x-6 gap-y-2 py-4 first:pt-0 last:pb-0 sm:grid-cols-[1fr_10rem_7rem]">
                    <Link href={`/app/projects/${p.id}`} className="font-semibold wrap-break-word after:absolute after:inset-0 hover:underline">
                      {p.name}
                    </Link>
                    <span className="order-last col-span-2 sm:order-none sm:col-span-1">
                      <Progress done={p.tasksDone} total={p.tasks} />
                    </span>
                    <span className="text-right text-sm">
                      <DueDate project={p} />
                    </span>
                  </li>
                ))}
              </ul>
            )}
          </Panel>
        </div>
        <Panel
          title="Latest"
          action={
            <Link href="/app/activity" className={link}>
              All
            </Link>
          }
        >
          <ActivityList items={activity.items} />
        </Panel>
      </div>
    </>
  );
}
