"use client";

import { Button } from "@/components/ui";

export default function AppError() {
  return (
    <div role="alert">
      <h1 className="text-3xl font-bold tracking-tight">This page couldn&rsquo;t load</h1>
      <p className="mt-3 mb-6 text-muted">The API didn&rsquo;t answer. Check that it is running, then reload.</p>
      <Button onClick={() => location.reload()}>Reload</Button>
    </div>
  );
}
