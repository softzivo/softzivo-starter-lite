import type { Metadata } from "next";
import { redirect } from "next/navigation";
import { ActivityList } from "@/components/ActivityList";
import { Pages } from "@/components/Pages";
import { PageTitle, Panel } from "@/components/ui";
import { readPage } from "@/lib/format";
import { getJson } from "@/lib/server";
import type { ActivityPage } from "@/lib/types";

export const metadata: Metadata = { title: "Activity" };

export default async function Activity({ searchParams }: PageProps<"/app/activity">) {
  const page = readPage((await searchParams).page);
  const activity = await getJson<ActivityPage>(`/activity?page=${page}`);
  if (page > activity.pages) redirect(`/app/activity?page=${activity.pages}`);

  return (
    <>
      <PageTitle title="Activity" intro="Who did what, newest first" />
      <div className="mt-8 max-w-3xl">
        <Panel>
          <ActivityList items={activity.items} />
        </Panel>
        <Pages page={page} pages={activity.pages} />
      </div>
    </>
  );
}
