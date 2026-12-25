import type { Metadata } from "next";
import { BRAND } from "@/lib/brand";
import { themeScript } from "@/lib/theme";
import "./globals.css";

export const metadata: Metadata = {
  title: { default: `${BRAND}: keep every project straight`, template: `%s | ${BRAND}` },
  description: "Projects, tasks and dates for small teams, in one calm place.",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    // The theme script sets data-theme before React loads, so the attribute
    // differs from the server's HTML on purpose.
    <html lang="en" suppressHydrationWarning>
      <head>
        <script dangerouslySetInnerHTML={{ __html: themeScript }} />
      </head>
      <body>{children}</body>
    </html>
  );
}
