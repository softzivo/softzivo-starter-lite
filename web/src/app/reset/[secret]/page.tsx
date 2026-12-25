import type { Metadata } from "next";
import { AuthCard } from "@/components/AuthCard";
import { ResetForm } from "@/components/AuthForms";

// The secret is in the address, so it must not travel on to other sites.
export const metadata: Metadata = { title: "Choose a new password", referrer: "no-referrer", robots: { index: false } };

export default async function ResetPage({ params }: PageProps<"/reset/[secret]">) {
  const { secret } = await params;
  return (
    <AuthCard title="Choose a new password" intro="Your other devices will be logged out.">
      <ResetForm secret={secret} />
    </AuthCard>
  );
}
