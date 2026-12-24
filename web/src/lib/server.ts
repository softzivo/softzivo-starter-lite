import "server-only";
import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { cache } from "react";
import { API_URL } from "@/lib/config";
import type { User } from "@/lib/types";

/** Reads from the API as the signed-in user. Use it in server components. */
async function get(path: string): Promise<Response> {
  const cookie = (await cookies()).toString();
  return fetch(`${API_URL}/api${path}`, { headers: { cookie }, cache: "no-store" });
}

/** The answer as JSON. Sends visitors without a session to the login page. */
export async function getJson<T>(path: string): Promise<T> {
  const response = await get(path);
  if (response.status === 401) redirect("/login");
  if (!response.ok) throw new Error(`GET ${path} answered ${response.status}`);
  return response.json();
}

/** The signed-in user, or null. Asked once per page load. */
export const currentUser = cache(async (): Promise<User | null> => {
  const response = await get("/auth/me");
  if (response.status === 401) return null;
  if (!response.ok) throw new Error(`GET /auth/me answered ${response.status}`);
  return response.json();
});
