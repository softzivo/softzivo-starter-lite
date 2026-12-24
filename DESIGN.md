# Design

How the starter looks, in one file. AI coding tools can read it to build new screens that match.

## Character

Calm and direct. One plum accent, generous space, large page titles. No cards inside cards, no shadows, no gradients.

## Color

Defined in `web/src/app/globals.css`. The page follows the device's light or dark setting.

| Token | Light | Dark | Use |
| --- | --- | --- | --- |
| `canvas` | `#ffffff` | `#1c1622` | Page and input background |
| `tint` | `#f3ebf4` | `#2b2233` | Panel that holds a form |
| `line` | `#d9cadc` | `#4a3c55` | Lines between list rows |
| `ink` | `#2a1830` | `#f2eaf4` | Text |
| `muted` | `#6b5672` | `#b9a7c1` | Secondary text, input borders |
| `brand` | `#7a2467` | `#e79bd3` | Main button, links, focus ring |
| `bad` | `#a8261f` | `#ffa39b` | Error text |

Use the tokens (`bg-tint`, `text-muted`), never a raw color.

## Type

Schibsted Grotesk for everything. Page title: `text-5xl font-bold tracking-tight`. Row title: `text-lg font-semibold`. Body: the default size.

## Shape and layout

- One column, at most `max-w-3xl`.
- Panels `rounded-3xl`, buttons fully round, inputs `rounded-lg`.
- Buttons and inputs are at least 44 pixels high.
- Lists are rows with lines between them, not cards.

## Components

`Button` and `Field` are in `web/src/components/ui.tsx`. A screen has one `primary` button. Everything else is `quiet`.

## Words

- A button says what it does: "Add project", not "Submit".
- An error says what happened and what to do next.
- An empty list says how to add the first item.
- Ask before deleting, in place, without a popup.
