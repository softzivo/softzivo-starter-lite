"use client";

import { useRouter } from "next/navigation";
import { AskFirst } from "@/components/AskFirst";
import { useSend } from "@/lib/client";
import type { Project } from "@/lib/types";

export function DeleteProject({ project }: { project: Project }) {
  const router = useRouter();
  const { run, busy, failure } = useSend();

  async function remove() {
    if (await run("DELETE", `/projects/${project.id}`)) router.replace("/app/projects");
  }

  return (
    <div>
      <AskFirst label="Delete" about={project.name} yes="Delete for good" onYes={remove} busy={busy} />
      <p role="alert" className="text-bad">
        {failure?.message}
      </p>
    </div>
  );
}
