# Give-AID: Instructions for Coding Agents

Give-AID is a multi-NGO donation website built with ASP.NET Core MVC (.NET 10), Razor Views, SQL Server, EF Core Code First, ASP.NET Core Identity, and MailKit. All project documents are in the `docs/` folder.

## 1. Read the documents first
Before doing anything, read these files in this order:

1. `docs/RULES.md`: mandatory rules (highest priority)
2. `docs/PRD.md`: what to build
3. `docs/ARCHITECTURE.md`: how it is built (data model, limits, security baseline)
4. `docs/TASKS.md`: the task list, owners, and order
5. `docs/MEMORY.md`: current state, decisions, setup, and logs
6. `docs/DESIGN.md`: read it for any user-interface work

If two documents disagree, follow this priority: `RULES.md`, then `PRD.md`, then `ARCHITECTURE.md`, then `DESIGN.md`. Tell me about the conflict instead of choosing silently.

## 2. Start every session by inspecting the project
Before you build anything, look at what already exists and report it. The project is not empty, so never recreate existing work.

- The solution and project files (installed packages and versions)
- `Program.cs` (what is registered)
- The `Data` folder (`AppDbContext`, `ApplicationUser`) and the `Services` folder
- The `Migrations` folder
- `appsettings` and the names (never the values) of the User Secrets that are set
- The result of `dotnet build`

Compare what you find with `docs/MEMORY.md` (Section 4) and `docs/TASKS.md`. If reality differs, say so and correct `MEMORY.md`.

## 3. How to work
- Work on exactly one task from `docs/TASKS.md` at a time, and do nothing outside that task's scope.
- Use a branch named `feature/<task-id>-<short-name>` (for example `feature/p0-01-current-state`). Never work directly on `main`.
- Read the document sections listed in the task's "Refs" column before you start.
- Follow the layers: Controller, Service, `AppDbContext`. Views contain no data access or business logic.
- Use dedicated ViewModels, server-side validation, and anti-forgery on every POST.
- Use only the design tokens in `wwwroot/css/tokens.css` for colors, fonts, sizes, and spacing. Never hard-code them.
- Create migrations only when the task says so and follow `docs/RULES.md` Section 6 and 6.1. Never drop the database or delete migrations.
- Build, test the result manually, and check the task's "Done when" line.
- When the task is done: update `docs/TASKS.md` (mark the task and the counts), add a dated entry to your own log in `docs/MEMORY.md`, show me the list of changed files, and stop. Do not start the next task until I say so.

## 4. Never do these
- Never write secrets (passwords, tokens, SMTP credentials, OAuth secrets, real card numbers, connection strings with passwords) into any file, log, or commit. Secrets belong in User Secrets or environment configuration.
- Never store or log card numbers, CVV, or bank data. Demo payments validate card details and then discard them.
- Never invent features, entities, fields, routes, packages, pages, copy, or business rules that are not written in the documents. If something is missing or unclear, stop and ask me.
- Never add unapproved NuGet packages, a Web API, JWT, a single-page-app framework, or a repository or unit-of-work pattern.
- Never use GET requests to change data, and never disable anti-forgery or nullable reference types.
- Never edit another developer's in-progress files without telling me.

## 5. When you are unsure
Stop, explain what is unclear in one or two sentences, offer the options you see, and wait for my answer. Record my answer in `docs/MEMORY.md` (Decisions Log or Open Items).
