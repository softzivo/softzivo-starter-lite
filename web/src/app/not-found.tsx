import Link from "next/link";
import { AuthCard } from "@/components/AuthCard";
import { buttonClass } from "@/components/ui";

export default function NotFound() {
  return (
    <AuthCard title="This page doesn’t exist" intro="Check the address, or start again from the front page.">
      <Link href="/" className={buttonClass()}>
        Go to the front page
      </Link>
    </AuthCard>
  );
}
