import type { NextConfig } from "next";
import { API_URL, BASE_PATH } from "./src/lib/config";

const nextConfig: NextConfig = {
  output: "standalone",
  basePath: BASE_PATH,
  // The browser only ever talks to this site. /api goes on to the .NET API, so
  // the session cookie is first-party and no CORS setup is needed. Next.js
  // stores this address during the build.
  rewrites: () => [{ source: "/api/:path*", destination: `${API_URL}/api/:path*` }],
};

export default nextConfig;
