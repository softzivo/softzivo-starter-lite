/** Where the .NET API runs, as seen from the Next.js server. */
export const API_URL = process.env.API_URL ?? "http://localhost:5080";

/** Set this for the build when the site lives in a folder, such as "/tracker". */
export const BASE_PATH = process.env.NEXT_PUBLIC_BASE_PATH ?? "";
