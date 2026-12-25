/**
 * The text of the landing page. It describes the sample product, so replace
 * it with yours. The plans are an example: this starter takes no payments.
 */

export const hero = {
  title: "Keep every project straight.",
  text: "Projects, tasks and dates for small teams. One calm list that everyone trusts, so nobody has to ask how it’s going.",
};

export const features = [
  {
    title: "See what’s late before it hurts",
    text: "The overview puts the next dates on top and marks the ones that slipped. Open it with your coffee and know where to look first.",
  },
  {
    title: "Break it into steps",
    text: "Every project is a short list of tasks. Tick one off and the bar moves, for you and for everybody else.",
  },
  {
    title: "Everyone knows who did what",
    text: "Invite your team with a link. The history shows each change with a name next to it, so a question takes one glance.",
  },
];

export const plans = [
  {
    name: "Free",
    price: "$0",
    note: "for as long as you like",
    includes: ["Up to 3 people", "Unlimited projects", "30 days of history"],
    button: "Start for free",
  },
  {
    name: "Team",
    price: "$6",
    note: "per person each month",
    includes: ["As many people as you need", "Owners and members", "The full history", "Answers within a day"],
    button: "Start with your team",
    main: true,
  },
];

export const questions = [
  {
    question: "Do I need to install anything?",
    answer: "No. It runs in the browser, on a phone too.",
  },
  {
    question: "Who can see our projects?",
    answer: "Only the people in your team. Every request is checked on the server.",
  },
  {
    question: "What happens when someone leaves?",
    answer: "An owner removes them and their access ends at once. Their projects stay with the team.",
  },
];
