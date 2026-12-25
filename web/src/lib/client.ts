import { useRouter } from "next/navigation";
import { useState } from "react";
import { BASE_PATH } from "@/lib/config";

export interface Failure {
  message: string;
  /** Messages by field name, straight from the API's validation. */
  fields: Record<string, string>;
}

type Method = "POST" | "PUT" | "DELETE";

/** Sends a change to the API from the browser, and returns its answer or what went wrong. */
async function send<T>(method: Method, path: string, body?: unknown): Promise<{ data: T | null; failure: Failure | null }> {
  let response: Response;
  try {
    response = await fetch(`${BASE_PATH}/api${path}`, {
      method,
      headers: body === undefined ? undefined : { "Content-Type": "application/json" },
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    return failed("The server can't be reached. Check your connection and try again.");
  }
  if (response.ok) return { data: response.status === 204 ? null : await response.json(), failure: null };

  const problem: { title?: string; errors?: Record<string, string[]> } = await response.json().catch(() => ({}));
  if (problem.errors) {
    const fields = Object.fromEntries(Object.entries(problem.errors).map(([name, messages]) => [name, messages[0]]));
    return failed("Check the marked fields.", fields);
  }
  if (response.status === 401 && !path.startsWith("/auth/")) {
    return failed("Your session has ended. Log in again to continue.");
  }
  if (response.status === 404) {
    return failed("This was already deleted. Reload the page to see what is there now.");
  }
  return failed(response.status < 500 && problem.title ? problem.title : "The server had a problem. Try again in a moment.");
}

function failed(message: string, fields: Record<string, string> = {}) {
  return { data: null, failure: { message, fields } };
}

/**
 * For every form and button that changes something. `run` sends the change and
 * reloads the page's data. It returns the API's answer, or null after a failure.
 */
export function useSend() {
  const router = useRouter();
  const [busy, setBusy] = useState(false);
  const [failure, setFailure] = useState<Failure | null>(null);

  async function run<T = unknown>(method: Method, path: string, body?: unknown): Promise<{ data: T | null } | null> {
    setBusy(true);
    const result = await send<T>(method, path, body);
    setBusy(false);
    setFailure(result.failure);
    if (result.failure) return null;
    router.refresh();
    return { data: result.data };
  }

  return { run, busy, failure };
}
