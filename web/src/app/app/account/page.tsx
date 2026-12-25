import type { Metadata } from "next";
import { NameForm, PasswordForm, ThemeForm } from "@/components/AccountForms";
import { PageTitle, Panel } from "@/components/ui";
import { requireUser } from "@/lib/server";

export const metadata: Metadata = { title: "Account" };

export default async function AccountPage() {
  const user = await requireUser();
  return (
    <>
      <PageTitle title="Account" />
      <div className="mt-8 grid items-start gap-5 lg:grid-cols-2">
        <Panel title="About you">
          <NameForm name={user.name} email={user.email} />
        </Panel>
        <Panel title="Password">
          <PasswordForm />
        </Panel>
        <Panel title="Colors">
          <ThemeForm />
        </Panel>
      </div>
    </>
  );
}
