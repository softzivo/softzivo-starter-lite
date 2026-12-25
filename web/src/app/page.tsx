import Link from "next/link";
import { Check } from "lucide-react";
import { Logo } from "@/components/Logo";
import { Avatar, buttonClass, Progress, StatusLabel } from "@/components/ui";
import { features, hero, plans, questions } from "@/content";
import { BRAND } from "@/lib/brand";
import type { Status } from "@/lib/types";

const light = "inline-flex min-h-12 items-center rounded-full bg-petal px-6 font-semibold text-deep hover:underline";

export default function LandingPage() {
  return (
    <>
      <div className="relative overflow-hidden bg-deep text-on-deep">
        <PlumbLine />
        <header className="relative mx-auto flex max-w-6xl items-center justify-between gap-4 px-5 py-5 sm:px-8">
          <Link href="/" className="inline-flex min-h-11 items-center">
            <Logo />
          </Link>
          <nav aria-label="Main" className="flex items-center gap-x-2 font-semibold sm:gap-x-6">
            <a href="#features" className="hidden min-h-11 items-center hover:underline sm:inline-flex">
              What it does
            </a>
            <a href="#plans" className="hidden min-h-11 items-center hover:underline sm:inline-flex">
              Plans
            </a>
            <Link href="/login" className="inline-flex min-h-11 items-center px-2 hover:underline">
              Log in
            </Link>
          </nav>
        </header>
        <div className="relative mx-auto max-w-6xl px-5 pt-12 sm:px-8 sm:pt-20">
          <h1 className="max-w-3xl text-6xl leading-[0.98] font-bold tracking-tight text-balance sm:text-8xl">{hero.title}</h1>
          <p className="mt-7 max-w-xl text-xl text-on-deep/85">{hero.text}</p>
          <div className="mt-9 flex flex-wrap items-center gap-x-6 gap-y-3">
            <Link href="/register" className={light}>
              Start for free
            </Link>
            <a href="#features" className="inline-flex min-h-12 items-center font-semibold underline underline-offset-4">
              See what it does
            </a>
          </div>
          <div className="mt-16 sm:mt-20">
            <Preview />
          </div>
        </div>
      </div>

      <main>
        <section id="features" aria-label="What it does" className="mx-auto max-w-6xl px-5 py-20 sm:px-8 sm:py-28">
          <div className="space-y-20 sm:space-y-28">
            {features.map((f, i) => (
              <div key={f.title} className="grid items-center gap-8 lg:grid-cols-2 lg:gap-20">
                <div className={i % 2 ? "lg:order-last" : ""}>
                  <h2 className="text-4xl leading-tight font-bold tracking-tight text-balance sm:text-5xl">{f.title}</h2>
                  <p className="mt-5 max-w-lg text-xl text-muted">{f.text}</p>
                </div>
                <div aria-hidden="true" className="rounded-3xl bg-tint p-5 sm:p-10">
                  {[<Dates key="0" />, <Steps key="1" />, <Story key="2" />][i]}
                </div>
              </div>
            ))}
          </div>
        </section>

        <section id="plans" aria-labelledby="plans-title" className="bg-tint">
          <div className="mx-auto max-w-6xl px-5 py-20 sm:px-8 sm:py-28">
            <h2 id="plans-title" className="text-4xl font-bold tracking-tight sm:text-5xl">
              Two plans, no surprises
            </h2>
            <ul className="mt-12 grid gap-5 md:grid-cols-2">
              {plans.map((p) => (
                <li key={p.name} className={`flex flex-col rounded-3xl p-7 sm:p-10 ${p.main ? "bg-deep text-on-deep" : "bg-canvas"}`}>
                  <h3 className="text-2xl font-bold tracking-tight">{p.name}</h3>
                  <p className="mt-4 flex items-baseline gap-3">
                    <span className="text-6xl font-bold tracking-tight">{p.price}</span>
                    <span className={p.main ? "text-on-deep/80" : "text-muted"}>{p.note}</span>
                  </p>
                  <ul className="mt-7 mb-9 space-y-3 text-lg">
                    {p.includes.map((item) => (
                      <li key={item} className="flex gap-3">
                        <Check aria-hidden="true" className={`mt-1 h-5 w-5 shrink-0 ${p.main ? "text-brass" : "text-brand"}`} />
                        {item}
                      </li>
                    ))}
                  </ul>
                  <Link href="/register" className={`mt-auto self-start ${p.main ? light : buttonClass()}`}>
                    {p.button}
                  </Link>
                </li>
              ))}
            </ul>
          </div>
        </section>

        <section aria-labelledby="questions-title" className="mx-auto grid max-w-6xl gap-10 px-5 py-20 sm:px-8 sm:py-28 lg:grid-cols-[1fr_2fr]">
          <h2 id="questions-title" className="text-4xl font-bold tracking-tight sm:text-5xl">
            Good to know
          </h2>
          <dl className="space-y-8">
            {questions.map((q) => (
              <div key={q.question}>
                <dt className="text-xl font-bold tracking-tight">{q.question}</dt>
                <dd className="mt-2 text-lg text-muted">{q.answer}</dd>
              </div>
            ))}
          </dl>
        </section>
      </main>

      <footer className="bg-deep text-on-deep">
        <div className="mx-auto max-w-6xl px-5 pt-20 pb-8 sm:px-8 sm:pt-28">
          <p className="max-w-3xl text-5xl leading-[1.02] font-bold tracking-tight text-balance sm:text-7xl">Hang up your first project today.</p>
          <Link href="/register" className={`${light} mt-9`}>
            Start for free
          </Link>
          <div className="mt-20 flex flex-wrap items-center justify-between gap-4 border-t border-white/20 pt-6">
            <Logo />
            <Link href="/login" className="inline-flex min-h-11 items-center hover:underline">
              Log in
            </Link>
          </div>
        </div>
      </footer>
    </>
  );
}

/** The one ornament: a thread from the top edge with a brass weight. */
function PlumbLine() {
  return (
    <svg viewBox="0 0 120 640" aria-hidden="true" className="plumb pointer-events-none absolute top-0 right-3 hidden h-[30rem] lg:block">
      <path d="M60 0V500" stroke="var(--color-petal)" strokeWidth="3" />
      <rect x="42" y="486" width="36" height="20" rx="5" fill="var(--color-petal)" />
      <path d="M26 506H94L60 636Z" fill="var(--color-brass)" />
      <path d="M60 506H94L60 636Z" fill="#b97f22" />
    </svg>
  );
}

const sample: { name: string; lead: string; status: Status; done: number; total: number; due: string; late?: boolean }[] = [
  { name: "New booking page", lead: "Noor Hadad", status: "active", done: 4, total: 5, due: "Was due 3 Apr", late: true },
  { name: "Move to the new office", lead: "Ada Winter", status: "active", done: 4, total: 6, due: "Due 14 Apr" },
  { name: "Spring catalogue", lead: "Jonas Berg", status: "active", done: 4, total: 5, due: "Due 28 Apr" },
  { name: "Hire a second designer", lead: "Ada Winter", status: "planned", done: 1, total: 3, due: "Due 30 May" },
];

/** The project list, drawn with the same parts as the app itself. */
function Preview() {
  return (
    <div role="img" aria-label={`The project list in ${BRAND} with four projects. One is late.`} className="rounded-t-3xl bg-canvas px-5 pt-6 text-ink sm:px-10 sm:pt-9">
      <div className="flex items-center justify-between">
        <span className="text-3xl font-bold tracking-tight">Projects</span>
        <span className={buttonClass()}>New project</span>
      </div>
      <div className="mt-6 divide-y divide-line border-t border-line">
        {sample.map((p) => (
          <div key={p.name} className="grid grid-cols-[1fr_auto] items-center gap-x-6 gap-y-3 py-4 md:grid-cols-[1fr_7rem_11rem_8rem]">
            <span className="flex min-w-0 items-center gap-3 text-lg font-semibold">
              <Avatar name={p.lead} small />
              <span className="min-w-0">{p.name}</span>
            </span>
            <span className="justify-self-end md:justify-self-start">
              <StatusLabel status={p.status} />
            </span>
            <span className="hidden md:block">
              <Progress done={p.done} total={p.total} />
            </span>
            <span className={`hidden text-right text-sm md:block ${p.late ? "font-semibold text-bad" : "text-muted"}`}>{p.due}</span>
          </div>
        ))}
      </div>
    </div>
  );
}

function Dates() {
  return (
    <div className="divide-y divide-line rounded-2xl bg-canvas px-5">
      {sample.slice(0, 3).map((p) => (
        <div key={p.name} className="flex items-center justify-between gap-4 py-4">
          <span className="font-semibold">{p.name}</span>
          <span className={`text-sm whitespace-nowrap ${p.late ? "font-semibold text-bad" : "text-muted"}`}>{p.due}</span>
        </div>
      ))}
    </div>
  );
}

function Steps() {
  const steps = ["Choose the products", "Take the photos", "Write the texts", "Check the prices", "Send to the printer"];
  return (
    <div className="rounded-2xl bg-canvas p-5">
      <span className="text-xl font-bold tracking-tight">Spring catalogue</span>
      <div className="mt-3 mb-4">
        <Progress done={4} total={5} />
      </div>
      {steps.map((s, i) => (
        <div key={s} className="flex items-center gap-3 py-1.5">
          <span className={`inline-flex h-5 w-5 items-center justify-center rounded border ${i < 4 ? "border-brand bg-brand text-on-brand" : "border-muted"}`}>
            {i < 4 && <Check className="h-4 w-4" />}
          </span>
          <span className={i < 4 ? "text-muted line-through" : ""}>{s}</span>
        </div>
      ))}
    </div>
  );
}

function Story() {
  const lines = [
    ["Noor Hadad", "ticked off", "Try it with real bookings", "12 minutes ago"],
    ["Jonas Berg", "joined the team", "", "2 hours ago"],
    ["Ada Winter", "added the project", "Hire a second designer", "yesterday"],
  ];
  return (
    <div className="space-y-4 rounded-2xl bg-canvas p-5">
      {lines.map(([who, did, what, when]) => (
        <div key={when} className="flex gap-3">
          <Avatar name={who} small />
          <span className="leading-snug">
            <span className="font-semibold">{who}</span> {did} <span className="font-semibold">{what}</span>
            <span className="block text-sm text-muted">{when}</span>
          </span>
        </div>
      ))}
    </div>
  );
}
