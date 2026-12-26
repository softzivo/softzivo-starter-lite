"use client";

import { useEffect } from "react";
import { BASE_PATH } from "@/lib/config";

/**
 * Keeps people who only read signed in. The API sends a new session cookie
 * when half of the seven days are over, but pages are read by the Next.js
 * server, which can't pass that cookie on. So the browser asks once itself,
 * on each full page load and when someone comes back to the tab.
 */
export function KeepSession() {
  useEffect(() => {
    const ask = () => {
      if (document.visibilityState === "visible") fetch(`${BASE_PATH}/api/auth/me`).catch(() => {});
    };
    ask();
    document.addEventListener("visibilitychange", ask);
    return () => document.removeEventListener("visibilitychange", ask);
  }, []);
  return null;
}
