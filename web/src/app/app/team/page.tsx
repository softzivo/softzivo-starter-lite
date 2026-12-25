import type { Metadata } from "next";
import { CancelInvite, InviteForm, MemberActions, TeamName } from "@/components/TeamForms";
import { Avatar, PageTitle, Panel } from "@/components/ui";
import { fromNow } from "@/lib/format";
import { getJson, requireUser } from "@/lib/server";
import type { Team } from "@/lib/types";

export const metadata: Metadata = { title: "Team" };

export default async function TeamPage() {
  const [user, team] = await Promise.all([requireUser(), getJson<Team>("/team")]);
  const isOwner = user.role === "owner";

  return (
    <>
      <PageTitle title={team.name} intro={`${team.members.length} ${team.members.length === 1 ? "person" : "people"}`} />
      <div className={`mt-8 grid items-start gap-5 ${isOwner ? "lg:grid-cols-[1fr_20rem]" : ""}`}>
        <div className="space-y-5">
          <Panel title="People">
            <ul className="divide-y divide-line">
              {team.members.map((m) => (
                <li key={m.id} className="flex flex-wrap items-center justify-between gap-x-6 gap-y-3 py-4 first:pt-0 last:pb-0">
                  <div className="flex min-w-0 items-center gap-4">
                    <Avatar name={m.name} />
                    <p className="min-w-0">
                      <span className="block font-semibold wrap-break-word">
                        {m.name}
                        {m.id === user.id && <span className="font-normal text-muted"> (you)</span>}
                      </span>
                      <span className="block text-sm wrap-break-word text-muted">
                        {m.email}, {m.projects} open {m.projects === 1 ? "project" : "projects"}
                      </span>
                    </p>
                  </div>
                  {isOwner && m.id !== user.id ? <MemberActions member={m} /> : <span className="text-muted">{m.role === "owner" ? "Owner" : "Member"}</span>}
                </li>
              ))}
            </ul>
          </Panel>
          {team.invites.length > 0 && (
            <Panel title="Waiting for an answer">
              <ul className="divide-y divide-line">
                {team.invites.map((i) => (
                  <li key={i.id} className="flex items-center justify-between gap-4 py-3 first:pt-0 last:pb-0">
                    <p className="min-w-0">
                      <span className="block font-semibold wrap-break-word">{i.email}</span>
                      <span className="block text-sm text-muted">
                        {i.role === "owner" ? "Owner" : "Member"}, the link ends {fromNow(i.expiresAt)}
                      </span>
                    </p>
                    <CancelInvite invite={i} />
                  </li>
                ))}
              </ul>
            </Panel>
          )}
        </div>
        {isOwner && (
          <div className="space-y-5">
            <Panel title="Invite someone">
              <InviteForm />
            </Panel>
            <Panel>
              <TeamName name={team.name} />
            </Panel>
          </div>
        )}
      </div>
    </>
  );
}
