import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: { default: "Projects", template: "%s | Starter" },
  description: "A .NET and Next.js starter with accounts and one example module.",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
