# Design

How the starter looks, in one file. AI coding tools can read it to build new screens that match.

## Character

Calm and direct. One plum accent, generous space, large page titles. The plumb line, a thread with a brass weight, is the only ornament. It hangs on the landing page and the login pages, never inside the app. No shadows and no gradients.

## Color

Defined in `web/src/app/globals.css`. The page follows the device's light or dark setting until the user chooses one on the account page.

| Token | Light | Dark | Use |
| --- | --- | --- | --- |
| `canvas` | `#ffffff` | `#1c1622` | Panels, the menu and inputs |
| `tint` | `#f3ebf4` | `#2b2233` | Page background inside the app |
| `line` | `#d9cadc` | `#4a3c55` | Lines between rows, empty part of a bar |
| `ink` | `#2a1830` | `#f2eaf4` | Text |
| `muted` | `#6b5672` | `#b9a7c1` | Secondary text, input borders |
| `brand` | `#7a2467` | `#e79bd3` | Main button, links, focus ring |
| `bad`, `good`, `wait` | | | Errors and late dates, finished, planned. Each has a `-soft` background |
| `deep`, `on-deep` | `#3b1033`, `#ffffff` | same | Landing page top and bottom, login side, figures |
| `petal`, `brass` | `#f3bfe4`, `#e0ab4a` | same | Accents on `deep` only |

Use the tokens (`bg-tint`, `text-muted`), never a raw color.

## Type

Schibsted Grotesk for everything. Page title: `text-4xl sm:text-5xl font-bold tracking-tight`. Panel title: `text-xl font-bold`. Landing page headline: up to `text-8xl`. Row title: `text-lg font-semibold`. Body: the default size.

## Shape and layout

- Inside the app: menu on the left, content at most `max-w-5xl`. On a phone the menu opens from a button.
- Panels `rounded-3xl` without a border, buttons fully round, inputs `rounded-lg`.
- Never put a panel inside a panel.
- Buttons and inputs are at least 44 pixels high.
- Lists are rows with lines between them, not cards.

## Components

In `web/src/components`:

| Name | Use |
| --- | --- |
| `Button`, `buttonClass` | `primary` once per screen, then `outline` and `quiet` |
| `Field`, `TextField`, `SelectField` | A label, the input and its hint or error |
| `PageTitle`, `Panel` | The top of a page and a part of it |
| `StatusLabel`, `Progress`, `Avatar` | Status, bar with numbers, initials |
| `Dialog` | A form that opens over the page |
| `AskFirst` | Asks in place before something is deleted |
| `AuthCard` | Pages without an account |

`useSend()` in `web/src/lib/client.ts` sends a change, reloads the data and returns the error messages by field.

## Words

- A button says what it does: "Add project", not "Submit".
- An error says what happened and what to do next.
- An empty list says how to add the first item.
- Ask before deleting, in place, without a popup.
