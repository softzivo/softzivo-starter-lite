import { redirect } from "next/navigation";
import { LogoutButton } from "@/components/LogoutButton";
import { currentUser } from "@/lib/server";

/** Every page in this folder needs an account. The API checks again on each call. */
export default async function AppLayout({ children }: { children: React.ReactNode }) {
  const user = await currentUser();
  if (!user) redirect("/login");

  return (
    <div className="mx-auto max-w-3xl px-4 pb-16">
      <header className="flex items-center justify-between gap-4 py-5">
        <span className="min-w-0 truncate text-muted">{user.name}</span>
        <LogoutButton />
      </header>
      <main>{children}</main>
    </div>
  );
}
