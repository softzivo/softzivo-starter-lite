import type { Metadata } from "next";
import { redirect } from "next/navigation";
import { AuthForm } from "@/components/AuthForm";
import { currentUser } from "@/lib/server";

export const metadata: Metadata = { title: "Create your account" };

export default async function RegisterPage() {
  if (await currentUser()) redirect("/");
  return <AuthForm mode="register" />;
}
