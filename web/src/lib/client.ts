export interface Failure {
  message: string;
  /** Messages by field name, straight from the API's validation. */
  fields: Record<string, string>;
}

/** Sends a change to the API from the browser. Returns what went wrong, or null. */
export async function send(method: "POST" | "PUT" | "DELETE", path: string, body?: unknown): Promise<Failure | null> {
  let response: Response;
  try {
    response = await fetch(`/api${path}`, {
      method,
      headers: body === undefined ? undefined : { "Content-Type": "application/json" },
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    return { message: "The server can't be reached. Check your connection and try again.", fields: {} };
  }
  if (response.ok) return null;

  const problem: { title?: string; errors?: Record<string, string[]> } = await response.json().catch(() => ({}));
  if (problem.errors) {
    const fields = Object.fromEntries(Object.entries(problem.errors).map(([name, messages]) => [name, messages[0]]));
    return { message: "Check the marked fields.", fields };
  }
  if (response.status === 401 && !path.startsWith("/auth/")) {
    return { message: "Your session has ended. Log in again to continue.", fields: {} };
  }
  if (response.status === 404) {
    return { message: "This was already deleted. Reload the page to see the current list.", fields: {} };
  }
  return {
    message: response.status < 500 && problem.title ? problem.title : "The server had a problem. Try again in a moment.",
    fields: {},
  };
}
