"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useState } from "react";
import { FolderKanban, History, House, LogOut, Menu as MenuIcon, UserRound, Users, X } from "lucide-react";
import { Avatar } from "@/components/ui";
import { Logo } from "@/components/Logo";
import { useSend } from "@/lib/client";
import type { User } from "@/lib/types";

const items = [
  { href: "/app", label: "Overview", Icon: House },
  { href: "/app/projects", label: "Projects", Icon: FolderKanban },
  { href: "/app/team", label: "Team", Icon: Users },
  { href: "/app/activity", label: "Activity", Icon: History },
  { href: "/app/account", label: "Account", Icon: UserRound },
];

/** The menu on the left. On a phone it opens from a button. */
export function Menu({ user }: { user: User }) {
  const path = usePathname();
  const router = useRouter();
  const [open, setOpen] = useState(false);
  const { run, busy, failure } = useSend();

  async function logOut() {
    if (await run("POST", "/auth/logout")) router.replace("/login");
  }

  return (
    <header className="flex flex-col bg-canvas px-4 py-3 lg:sticky lg:top-0 lg:h-dvh lg:w-64 lg:shrink-0 lg:px-4 lg:py-6">
      <div className="flex items-center justify-between lg:px-3">
        <Link href="/app" className="inline-flex min-h-11 items-center text-brand">
          <Logo />
        </Link>
        <button
          type="button"
          aria-expanded={open}
          aria-controls="menu"
          onClick={() => setOpen(!open)}
          className="inline-flex min-h-11 items-center gap-2 px-2 font-semibold lg:hidden"
        >
          {open ? <X aria-hidden="true" className="h-5 w-5" /> : <MenuIcon aria-hidden="true" className="h-5 w-5" />}
          Menu
        </button>
      </div>

      <div id="menu" className={`${open ? "flex" : "hidden"} flex-1 flex-col lg:flex`}>
        <nav aria-label="Main" className="mt-4 lg:mt-8">
          <ul className="space-y-1">
            {items.map(({ href, label, Icon }) => {
              const current = href === "/app" ? path === href : path.startsWith(href);
              return (
                <li key={href}>
                  <Link
                    href={href}
                    aria-current={current ? "page" : undefined}
                    onClick={() => setOpen(false)}
                    className="flex min-h-11 items-center gap-3 rounded-full px-4 font-semibold text-muted hover:text-ink aria-[current]:bg-brand aria-[current]:text-on-brand"
                  >
                    <Icon aria-hidden="true" className="h-5 w-5" />
                    {label}
                  </Link>
                </li>
              );
            })}
          </ul>
        </nav>

        <div className="mt-6 border-t border-line pt-4 lg:mt-auto">
          <div className="flex items-center gap-3 px-3">
            <Avatar name={user.name} />
            <p className="min-w-0 flex-1 leading-tight">
              <span className="block truncate font-semibold">{user.name}</span>
              <span className="block truncate text-sm text-muted">{user.team}</span>
            </p>
            <button
              type="button"
              aria-label="Log out"
              title="Log out"
              disabled={busy}
              onClick={logOut}
              className="inline-flex h-11 w-11 shrink-0 items-center justify-center rounded-full text-muted hover:bg-tint hover:text-ink"
            >
              <LogOut aria-hidden="true" className="h-5 w-5" />
            </button>
          </div>
          <p role="alert" className="px-3 text-bad">
            {failure && "Couldn’t log out. Try again."}
          </p>
        </div>
      </div>
    </header>
  );
}
