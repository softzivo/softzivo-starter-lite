# Softzivo Starter Lite

A .NET 10 API and a Next.js 16 app that already work together. You get a landing page, accounts, teams with roles, a project tracker as the example, tests and Docker. MIT licensed.

**[Live demo](https://demo.softzivo.com/starter-lite/)** · [Product page](https://softzivo.com/products/starter-lite)

[![The landing page of the sample product](.github/screenshot.png)](https://demo.softzivo.com/starter-lite/)

- **Accounts:** register, log in, log out, forgotten password, change password. Passwords are hashed, the session is an HttpOnly cookie, five wrong passwords lock an account for 5 minutes, and a new password logs out every other device.
- **Teams:** owners invite people with a link, change roles and remove members. A team always keeps an owner. Nobody can reach another team's data.
- **Projects and tasks:** status, date, lead, progress, search, filters and paging.
- **Overview and history:** a dashboard with a chart, late projects and the next dates, and a list of who did what.
- **Landing page:** text and sample plans in one file, `web/src/content.ts`.
- **Email:** any SMTP server. Without one, emails are written to the API's log, so you can develop without an account anywhere.
- **No paid libraries:** no MediatR or AutoMapper. Endpoints are plain methods.
- **Tests:** 29 API tests run the real app on a throwaway database.

## Run it with Docker

```bash
docker compose up --build
```

Open http://localhost:3000 and create an account. Choose "Fill with sample projects" to see the app in use.

## Run it for development

You need the .NET 10 SDK and Node.js 20.9 or newer. Use two terminals:

```bash
dotnet run --project api
```

```bash
cd web
npm install
npm run dev
```

Open http://localhost:3000. The API runs on port 5080, and its OpenAPI description is at http://localhost:5080/openapi/v1.json.

Run the tests with `dotnet test`.

## How it fits together

```
browser  ->  web (Next.js)  ->  api (.NET)  ->  SQLite
             /api/* is passed on
```

The browser only talks to the Next.js site, which passes `/api` requests to the .NET API. The session cookie therefore belongs to one site, and you need no CORS setup.

| Folder | What is in it |
| --- | --- |
| `api/Features` | One folder per feature, with its requests, responses and endpoints |
| `api/Data` | Entities, `AppDbContext` and migrations |
| `api/Email` | The mailbox and the SMTP sender |
| `api.tests` | API tests |
| `web/src/app` | Pages. Everything in `app/app` needs an account |
| `web/src/lib` | `server.ts` reads from the API, `client.ts` sends changes |
| `DESIGN.md` | Colors, type and rules for new screens |

## Pages

| Address | What it shows |
| --- | --- |
| `/` | Landing page |
| `/login`, `/register`, `/forgot` | Accounts |
| `/join/…`, `/reset/…` | Where the links in emails lead |
| `/app` | Overview |
| `/app/projects` | Projects, and one page for each with its tasks |
| `/app/team` | People, roles and invites |
| `/app/activity` | Who did what |
| `/app/account` | Name, password, light or dark |

## Make it yours

1. Change the name in `web/src/lib/brand.ts` and the drawing in `web/src/components/Logo.tsx`.
2. Replace the texts in `web/src/content.ts`. The plans there are an example: the starter takes no payments and sets no limits.
3. Change the colors in `web/src/app/globals.css`.

## Add your own module

1. Add an entity in `api/Data` and a `DbSet` in `AppDbContext`.
2. Create the migration: `dotnet ef migrations add AddInvoices --project api -o Data/Migrations`. It is applied when the API starts.
3. Copy `api/Features/Projects`, rename it, and call its `Map…` method in `Program.cs`. `CurrentUser` tells you who is asking. `OwnersOnly()` keeps members out.
4. Copy `api.tests/ProjectTests.cs`. Keep the test that checks one team can't reach another team's data.
5. Add a page in `web/src/app/app` and a line in `web/src/components/Menu.tsx`.

`dotnet ef` comes from `dotnet tool install --global dotnet-ef`.

## Settings

| Name | Default | Meaning |
| --- | --- | --- |
| `ConnectionStrings__Default` | `Data Source=starter.db` | Database file |
| `WebUrl` | `http://localhost:3000` | Public address of the site, without a slash at the end. Links in emails start with it |
| `Auth__SecureCookies` | `true` (`false` in development) | Send the cookie over HTTPS only |
| `Auth__KeysPath` | `.keys` | Folder for the cookie keys. Keep it private and keep it between deployments |
| `Email__Host`, `Email__Port` | empty, `587` | Your SMTP server |
| `Email__User`, `Email__Password` | empty | Its login |
| `Email__UseTls` | `true` | Encrypt the connection with STARTTLS |
| `Email__From` | `Plumline <hello@example.com>` | The sender |
| `API_URL` | `http://localhost:5080` | Where Next.js finds the API. Set it for the build and when running |
| `NEXT_PUBLIC_BASE_PATH` | empty | Set it for the build when the site lives in a folder, such as `/tracker` |

With Docker, set `WEB_URL`, `SECURE_COOKIES` and the `EMAIL_…` values from `docker-compose.yml` in a `.env` file.

## Before you go live

- Use HTTPS and set `SECURE_COOKIES=true`.
- Set up email. Until then, reset links are in the API's log, and anyone who can read the log can use them.
- Back up the `data` volume. It holds the database and the cookie keys.
- Limit requests per visitor at your proxy or CDN. The starter only limits wrong passwords per account.
- SQLite suits one server. For more, change the EF Core provider and create new migrations.
- New accounts don't confirm their email address.
- A person belongs to one team. Removing them deletes their account.

## From version 1

The database is new. Version 2 can't open a version 1 database, so start with an empty one.

## Other versions

The same design is available for [Vue](https://github.com/softzivo/softzivo-starter-lite-vue), [Angular](https://github.com/softzivo/softzivo-starter-lite-angular) and [Bootstrap](https://github.com/softzivo/softzivo-starter-lite-bootstrap).

## License

MIT, see `LICENSE`. From npm: the Schibsted Grotesk font (SIL Open Font License) and Lucide icons (ISC).

Made by [Softzivo](https://softzivo.com).
