import type { Metadata } from "next";
import { redirect } from "next/navigation";
import { AuthCard } from "@/components/AuthCard";
import { RegisterForm } from "@/components/AuthForms";
import { currentUser } from "@/lib/server";

export const metadata: Metadata = { title: "Create your account" };

export default async function RegisterPage() {
  if (await currentUser()) redirect("/app");
  return (
    <AuthCard title="Create your account" intro="You get a team of your own. Invite the others when you are in.">
      <RegisterForm />
    </AuthCard>
  );
}
