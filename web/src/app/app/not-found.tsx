import Link from "next/link";
import { buttonClass, PageTitle } from "@/components/ui";

export default function NotFound() {
  return (
    <>
      <PageTitle title="Nothing here" intro="It was deleted, or it belongs to another team." />
      <Link href="/app/projects" className={`${buttonClass()} mt-6`}>
        See all projects
      </Link>
    </>
  );
}
