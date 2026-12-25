export type Role = "owner" | "member";

export interface User {
  id: string;
  name: string;
  email: string;
  role: Role;
  team: string;
}

export type Status = "planned" | "active" | "done";

export interface Project {
  id: string;
  name: string;
  note: string;
  status: Status;
  /** Year-month-day, or null when there is no date. */
  dueOn: string | null;
  leadId: string | null;
  lead: string | null;
  tasks: number;
  tasksDone: number;
  createdAt: string;
}

export interface Task {
  id: string;
  title: string;
  done: boolean;
}

export interface ProjectDetails {
  project: Project;
  tasks: Task[];
}

export interface ProjectPage {
  items: Project[];
  page: number;
  pages: number;
  total: number;
}

export interface Overview {
  planned: number;
  active: number;
  done: number;
  openTasks: number;
  overdue: number;
  weeks: { from: string; finished: number }[];
  next: Project[];
}

export interface Member {
  id: string;
  name: string;
  email: string;
  role: Role;
  createdAt: string;
  projects: number;
}

export interface Team {
  name: string;
  members: Member[];
  invites: { id: string; email: string; role: Role; expiresAt: string }[];
}

export interface Activity {
  id: string;
  kind:
    | "teamCreated"
    | "teamRenamed"
    | "memberInvited"
    | "memberJoined"
    | "memberRemoved"
    | "roleChanged"
    | "projectCreated"
    | "projectFinished"
    | "projectDeleted"
    | "taskFinished";
  actor: string;
  subject: string;
  at: string;
}

export interface ActivityPage {
  items: Activity[];
  page: number;
  pages: number;
}
