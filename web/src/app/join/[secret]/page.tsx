import type { Metadata } from "next";
import { AuthCard } from "@/components/AuthCard";
import { JoinForm } from "@/components/AuthForms";
import { currentUser, readInvite } from "@/lib/server";

// The secret is in the address, so it must not travel on to other sites.
export const metadata: Metadata = { title: "Join the team", referrer: "no-referrer", robots: { index: false } };

export default async function JoinPage({ params }: PageProps<"/join/[secret]">) {
  const { secret } = await params;
  const [invite, user] = await Promise.all([readInvite(secret), currentUser()]);

  if (!invite) {
    return <AuthCard title="This invite no longer works" intro="It is too old or was already used. Ask the team for a new one.">{null}</AuthCard>;
  }
  return (
    <AuthCard
      title={`Join ${invite.team}`}
      intro={user ? `You are logged in as ${user.email}. Joining creates a separate account.` : "Choose a name and a password to get started."}
    >
      <JoinForm secret={secret} email={invite.email} />
    </AuthCard>
  );
}
