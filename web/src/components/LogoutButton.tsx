"use client";

import { useRouter } from "next/navigation";
import { useState } from "react";
import { Button } from "@/components/ui";
import { send } from "@/lib/client";

export function LogoutButton() {
  const router = useRouter();
  const [failed, setFailed] = useState(false);

  async function handleClick() {
    const failure = await send("POST", "/auth/logout");
    setFailed(failure !== null);
    if (failure) return;
    router.replace("/login");
    router.refresh();
  }

  return (
    <div className="flex items-center gap-2">
      <span role="status" className="text-bad">
        {failed && "Couldn't log out. Try again."}
      </span>
      <Button variant="quiet" onClick={handleClick}>
        Log out
      </Button>
    </div>
  );
}
