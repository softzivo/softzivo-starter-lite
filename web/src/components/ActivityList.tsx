import { Avatar } from "@/components/ui";
import { formatDate, fromNow } from "@/lib/format";
import type { Activity } from "@/lib/types";

const texts: Record<Activity["kind"], (subject: React.ReactNode) => React.ReactNode> = {
  teamCreated: (s) => <>started {s}</>,
  teamRenamed: (s) => <>renamed the team to {s}</>,
  memberInvited: (s) => <>invited {s}</>,
  memberJoined: () => <>joined the team</>,
  memberRemoved: (s) => <>removed {s} from the team</>,
  roleChanged: (s) => <>changed the role of {s}</>,
  projectCreated: (s) => <>added the project {s}</>,
  projectFinished: (s) => <>finished the project {s}</>,
  projectDeleted: (s) => <>deleted the project {s}</>,
  taskFinished: (s) => <>ticked off {s}</>,
};

export function ActivityList({ items }: { items: Activity[] }) {
  return (
    <ul className="space-y-4">
      {items.map((a) => (
        <li key={a.id} className="flex gap-3">
          <Avatar name={a.actor} small />
          <p className="min-w-0 flex-1 leading-snug wrap-break-word">
            <span className="font-semibold">{a.actor}</span> {texts[a.kind](<span className="font-semibold">{a.subject}</span>)}
            <time dateTime={a.at} title={formatDate(a.at)} className="block text-sm text-muted">
              {fromNow(a.at)}
            </time>
          </p>
        </li>
      ))}
    </ul>
  );
}
