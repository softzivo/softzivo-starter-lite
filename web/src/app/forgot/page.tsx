import type { Metadata } from "next";
import { AuthCard } from "@/components/AuthCard";
import { ForgotForm } from "@/components/AuthForms";

export const metadata: Metadata = { title: "Forgot your password?" };

export default function ForgotPage() {
  return (
    <AuthCard title="Forgot your password?" intro="Enter your email and we’ll send you a link to choose a new one.">
      <ForgotForm />
    </AuthCard>
  );
}
