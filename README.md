# Softzivo Starter Lite

A small .NET 10 API and Next.js 16 app that already work together: accounts, one example module, tests and Docker. MIT licensed.

- **Accounts:** register, log in, log out. Passwords are hashed, the session is an HttpOnly cookie, and five wrong passwords lock an account for 5 minutes.
- **Example module:** projects with add, finish, delete and paging. Users only see their own.
- **No paid libraries:** no MediatR or AutoMapper. Endpoints are plain methods.
- **Tests:** the API tests run the real app on a throwaway database.

## Run it with Docker

```bash
docker compose up --build
```

Open http://localhost:3000 and create an account.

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
| `api.tests` | API tests |
| `web/src/app` | Pages. Everything in `(app)` needs an account |
| `web/src/lib` | `server.ts` reads from the API, `client.ts` sends changes |
| `DESIGN.md` | Colors, type and rules for new screens |

## Add your own module

1. Add an entity in `api/Data` and a `DbSet` in `AppDbContext`.
2. Create the migration: `dotnet ef migrations add AddInvoices --project api -o Data/Migrations`. It is applied when the API starts.
3. Copy `api/Features/Projects`, rename it, and call its `Map…` method in `Program.cs`.
4. Copy `api.tests/ProjectTests.cs`. Keep the test that checks one user can't reach another user's data.
5. Add a page in `web/src/app/(app)`.

`dotnet ef` comes from `dotnet tool install --global dotnet-ef`.

## Settings

| Name | Default | Meaning |
| --- | --- | --- |
| `ConnectionStrings__Default` | `Data Source=starter.db` | Database file |
| `Auth__SecureCookies` | `true` (`false` in development) | Send the cookie over HTTPS only |
| `Auth__KeysPath` | `.keys` | Folder for the cookie keys. Keep it private and keep it between deployments |
| `API_URL` | `http://localhost:5080` | Where Next.js finds the API. Set it for the build and when running |

## Before you go live

- Use HTTPS and start Docker with `SECURE_COOKIES=true`.
- Back up the `data` volume. It holds the database and the cookie keys.
- Limit requests per visitor at your proxy or CDN. The starter only limits wrong passwords per account.
- SQLite suits one server. For more, change the EF Core provider and create new migrations.
- There is no email yet, so no email confirmation or password reset.

## License

MIT, see `LICENSE`. The Schibsted Grotesk font comes from npm under the SIL Open Font License.

Made by [Softzivo](https://softzivo.com).
