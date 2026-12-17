# Pantrymancer

A pantry-to-plate planner. Log what's in your kitchen (with expiry dates), and
Pantrymancer tells you which dishes you can make, including sub-dishes
("you have everything for guacamole, which gets you most of the way to tacos").

**Stack:** ASP.NET Core Web API on .NET 10 (LTS) · EF Core 10 · SQLite · Angular 22 · GitHub Actions CI

> Status: early build. The data model, app shell and read-only ingredient catalog
> API are in place. Catalog editing, pantry, dishes and the matcher come next.

---

## Run it locally

### Prerequisites

| Tool | Version | Check with |
|------|---------|------------|
| .NET SDK | 10.0.x or newer (11 works too) | `dotnet --version` |
| Node.js | 22.22+ (or 24.15+) | `node -v` |

No database server is needed: SQLite is a single file that is created for you.

The projects target .NET 10 (LTS). If you only have a newer SDK installed (say .NET 11),
that's fine: `global.json` lets a newer SDK build the code, and `Directory.Build.props`
sets `RollForward=Major` so the API and tests run on the newer runtime when the .NET 10
runtime isn't installed.

### 1. Start the API (terminal 1)

```bash
cd src/Pantrymancer.Api
dotnet run
```

The API listens on **http://localhost:5080**. On first start in Development it
applies the EF Core migrations, which creates `pantrymancer.db` next to the
project and fills it with starter data.

Quick check: open http://localhost:5080/api/health in a browser.

To browse the endpoints and send test requests, open the API explorer at
**http://localhost:5080/scalar** (Development only).

### 2. Start the Angular app (terminal 2)

```bash
cd client
npm install      # first time only
npm start        # same as: ng serve
```

Open **http://localhost:4200/status**. You should see three green dots: Angular, the
.NET API, and the database, plus row counts from the seeded tables.

![Stack check page](docs/stack-check.png)

The app itself starts at **http://localhost:4200**, which opens the Pantry page.

### 3. Run the tests

```bash
dotnet test                      # from the repo root: API + data model tests
cd client && npx ng test --watch=false   # Angular component tests (Vitest)
```

### Resetting the database

Stop the API, delete `src/Pantrymancer.Api/pantrymancer.db`, start the API again.

---

## How it fits together

```
Browser ──> Angular dev server (:4200) ──/api/*──> ASP.NET Core API (:5080) ──> EF Core ──> SQLite file
                       proxy.conf.json
```

* **The proxy.** The Angular dev server forwards any `/api/...` request to the
  API (`client/proxy.conf.json`). The browser only ever talks to `:4200`, so
  there are no cross-origin (CORS) requests to configure.
* **Request flow for the health check:**
  `HealthCheck` component → Angular `HealthService` → `GET /api/health` →
  `HealthController` → `IHealthService` (`HealthService`) → `PantrymancerDbContext` → SQLite.

### API endpoints

| Request | Returns |
|---------|---------|
| `GET /api/health` | API and database status |
| `GET /api/ingredients?search=&category=` | Ingredients sorted by name. Both filters are optional. |
| `GET /api/ingredients/{id}` | One ingredient, or 404 |

### API errors

Every error from the API is [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457)
JSON, so the client can handle them all the same way:

| Status | When | Body |
|--------|------|------|
| 400 | Invalid input | `errors` lists the messages for each field |
| 404 | Unknown URL or id | `title` and `status` |
| 500 | Unhandled exception | Generic message. The details go to the API's log, never to the client. |

Validation comes from `[ApiController]` plus attributes such as `[Required]` on
the request type. The rest is set up in `src/Pantrymancer.Api/Program.cs`.

### Solution layout

```
Pantrymancer.slnx
├─ src/
│  ├─ Pantrymancer.Domain/          Plain C# entity classes. No EF or ASP.NET references.
│  ├─ Pantrymancer.Infrastructure/  EF Core: DbContext, entity configurations, seed data,
│  │                                migrations, and AddInfrastructure() DI registration.
│  └─ Pantrymancer.Api/             ASP.NET Core: Program.cs, controllers, services, DTOs.
├─ tests/
│  └─ Pantrymancer.Tests/           xUnit integration tests (real API + throwaway SQLite DB).
├─ client/                          Angular app.
└─ .github/workflows/ci.yml         CI: builds and tests the API and the client.
```

Dependencies point inwards: **Api → Infrastructure → Domain**. The domain model
doesn't know how it is stored, so swapping SQLite for SQL Server/Postgres later
only touches Infrastructure.

### Dependency injection, where to look

* `src/Pantrymancer.Api/Program.cs`: every service registration, with lifetimes
  explained (singleton vs scoped).
* `src/Pantrymancer.Infrastructure/DependencyInjection.cs`: the
  `AddInfrastructure()` extension method that registers the DbContext.
* `HealthController` asks for `IHealthService` in its constructor; `HealthService`
  asks for the DbContext, environment, `TimeProvider` and a logger. The container
  builds that whole graph per request.
* Angular uses the same idea: `HealthService` is `@Injectable({ providedIn: 'root' })`
  and gets `HttpClient` via `inject()`; `app.config.ts` is the Angular version of
  the registrations in `Program.cs`.
* Tests swap configuration (connection string) without changing app code:
  see `tests/Pantrymancer.Tests/PantrymancerApiFactory.cs`.

---

## Data model

```
Cuisine ──(parent)──> Cuisine                 East Asian > Korean
   │
   └──< Dish ──(parent)──> Dish               Gumbo > Creole Gumbo / Cajun Gumbo
          │
          └──< DishComponent ──> Ingredient   Tacos needs Corn Tortillas
                     │
                     └──────────> Dish        Tacos needs Guacamole (a sub-dish)

Ingredient ──< PantryItem                     "I have avocados, they expire Friday"
```

| Table | What it is | Notable rules |
|-------|-----------|---------------|
| `Cuisines` | Style of cooking, in a tree via `ParentCuisineId`. | Unique name. Can't delete a cuisine that still has sub-cuisines. |
| `Ingredients` | Shared catalog of raw ingredients. `DefaultShelfLifeDays` suggests an expiry date; null = doesn't expire (salt, canned goods). | Category stored as text. Shelf life must be > 0 if set. |
| `Dishes` | Something you can cook. Optional `CuisineId`. `ParentDishId` marks a regional variant. | Unique name. Can't delete a parent dish that has variants. |
| `DishComponents` | One line of a dish's ingredient list. Points at **either** an ingredient **or** another dish. `IsOptional` for nice-to-haves (tomato on a burger). | DB `CHECK` constraint: exactly one of `IngredientId` / `ComponentDishId`. A dish can't contain itself. No duplicate lines. |
| `PantryItems` | An ingredient a user has, with `AddedOn` and optional `ExpiresOn`. | `OwnerId` is nullable until accounts exist (see below). Indexed on `ExpiresOn` for "expiring soon". |

**Design decisions worth knowing:**

* **Sub-dishes via a nullable pair of foreign keys** instead of one generic
  "food item" table. It keeps ingredients and dishes as separate, simple tables,
  and the database itself guarantees each component is exactly one kind.
* **Quantities and units are deferred.** The MVP tracks "have it / don't have it";
  amounts can be added as new columns on `DishComponent` and `PantryItem` later.
* **Accounts later.** `PantryItem.OwnerId` already exists (nullable, indexed,
  sized for an ASP.NET Identity user id). Adding Identity + JWT will make it a
  required foreign key in a small migration.
* **Seed data** lives in `Infrastructure/Persistence/SeedData.cs` and ships in
  the migration (8 cuisines, 21 ingredients, 7 dishes) so the app isn't empty.
* **Deleting a dish never cascades into other dishes.** A dish's own component
  lines are deleted with it, but you can't delete Guacamole while Tacos uses it.

### Changing the model

```bash
dotnet tool restore   # installs the pinned dotnet-ef CLI (see dotnet-tools.json)
dotnet ef migrations add <DescriptiveName> \
  --project src/Pantrymancer.Infrastructure \
  --startup-project src/Pantrymancer.Api \
  --output-dir Persistence/Migrations
```

The next `dotnet run` applies it automatically in Development.

---

## CI

`.github/workflows/ci.yml` runs on every push to `main` and every pull request:

* **API job:** restore, build (Release), run the xUnit tests.
* **Client job:** `npm ci`, run the Angular tests, production build.

---

## Workflow

Every change takes the same path: **branch → PR → CI → merge → tag**. Tagging
happens only when there is a release.

1. **Branch** from an up-to-date `main`, named after the issue:

   ```bash
   git switch main
   git pull
   git switch -c 6-ingredient-read-endpoints
   ```

2. **PR.** Add a line under `Unreleased` in [CHANGELOG.md](CHANGELOG.md), push the
   branch, and open a pull request into `main`. The template in
   `.github/pull_request_template.md` fills in the description. Writing
   `Closes #6` there closes the issue when the PR merges.
3. **CI** builds and tests the API and the client. Fix a red check by pushing
   more commits to the same branch; CI runs again.
4. **Merge** once CI is green and the diff has been reviewed, then delete the branch.
5. **Tag** when a milestone is finished (see below).

### Versions

Versions follow [Semantic Versioning](https://semver.org/): `MAJOR.MINOR.PATCH`.
Before 1.0, a new set of features bumps MINOR and a fix bumps PATCH. From 1.0 on,
a breaking change bumps MAJOR.

| Tag | When |
|-----|------|
| `v0.0.1` | Scaffold and .NET 11 roll-forward |
| `v0.1.0` | End of Week 1: pantry and expiry |
| `v0.2.0` | End of Week 2: the demo |
| `v1.0.0` | After the v1 milestone |

### Making a release

1. In a PR, rename `Unreleased` in `CHANGELOG.md` to the version and date, such as
   `[0.1.0] - YYYY-MM-DD`. Add a new empty `Unreleased` section above it, and
   update the links at the bottom of the file.
2. Once that PR is merged, tag the commit on `main` and push the tag:

   ```bash
   git switch main
   git pull
   git tag -a v0.1.0 -m "v0.1.0"
   git push origin v0.1.0
   ```
