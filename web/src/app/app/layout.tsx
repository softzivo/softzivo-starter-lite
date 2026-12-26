import { KeepSession } from "@/components/KeepSession";
import { Menu } from "@/components/Menu";
import { requireUser } from "@/lib/server";

/** Every page in this folder needs an account. The API checks again on each call. */
export default async function AppLayout({ children }: { children: React.ReactNode }) {
  const user = await requireUser();
  return (
    <div className="min-h-dvh bg-tint lg:flex">
      <KeepSession />
      <Menu user={user} />
      <main className="mx-auto w-full max-w-5xl min-w-0 px-4 py-8 sm:px-8 sm:py-12">{children}</main>
    </div>
  );
}
