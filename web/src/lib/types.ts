export interface User {
  id: string;
  name: string;
  email: string;
}

export interface Project {
  id: string;
  name: string;
  note: string;
  done: boolean;
  createdAt: string;
}

export interface ProjectPage {
  items: Project[];
  page: number;
  pages: number;
  total: number;
}
