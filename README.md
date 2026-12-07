# TaskTracker-DevOps

A deliberately small full-stack app used to practice the **M4 · DevOps Basics & CI/CD** path.
The app is simple on purpose, so all the learning goes into Docker, CI, tests and deployment.

| Part | Stack | Folder | Local URL |
|---|---|---|---|
| Frontend | Angular 20 (standalone, signals) | `frontend/` | http://localhost:4200 |
| Backend | .NET 10 Web API (in-memory store) | `backend/` | http://localhost:5080 |

API: `GET /api/tasks`, `POST /api/tasks` `{ "title": "..." }`, `PUT /api/tasks/{id}/toggle`, `GET /health`.

## Run locally

```powershell
# backend
cd backend
dotnet run --project src/TaskTracker.Api --launch-profile http

# frontend (second terminal)
cd frontend
npm start
```

Build / test commands (these are what CI will run):

```powershell
dotnet build backend/TaskTracker.slnx
dotnet test  backend/TaskTracker.slnx
cd frontend; npm ci; npm run build; npm test -- --watch=false --browsers=ChromeHeadless
```

## Practice plan (maps to the M4 assignments)

Nothing below exists yet. Each step is yours to build.

### 1. Git and branching
- [ ] Create a GitHub repo and push `master`/`main`, then create a `develop` branch.
- [ ] Do all work on feature branches, open PRs into `develop`, and keep commits small.
- [ ] Add branch protection on `develop` (PR required, status checks required).

### 2. Docker
- [ ] `backend/Dockerfile`: multi-stage build (sdk to aspnet runtime), `EXPOSE 8080`.
- [ ] `frontend/Dockerfile`: build with node, serve with nginx.
- [ ] `docker-compose.yml` at the root: run both, map ports, and set `Cors__AllowedOrigins__0`.
- [ ] Swap the in-memory store for a real DB (e.g. Postgres) to practice compose with a dependency, volumes and networks.
- [ ] Push the images to Docker Hub or GHCR.

### 3. CI with GitHub Actions (`.github/workflows/ci.yml`)
- [ ] Trigger on `pull_request` to `develop` and `push` to `develop`.
- [ ] Backend job: restore, build, test. Frontend job: `npm ci`, lint (`ng add angular-eslint`), build, test.
- [ ] Run the two jobs in parallel, and cache NuGet and npm.
- [ ] If you add a DB, run EF migrations as a step and use a service container for integration tests.
- [ ] On push to `develop`, build and push the Docker images to the registry.
- [ ] Slack notification when the pipeline finishes (webhook stored as a secret).
- [ ] Make the workflow a required status check.

### 4. Automated tests (Gate 2 requires at least one you wrote)
- [ ] Backend: xUnit unit test for `TaskService`, and an integration test with `WebApplicationFactory<Program>` (the package is already referenced).
- [ ] Frontend: a spec for `TaskService` (use `HttpTestingController`) or for the `App` component.
- [ ] Add coverage and aim for 60% or more on new code.
- [ ] Break a test on purpose and confirm the PR is blocked.

### 5. Staging deploy
- [ ] Pick a target (a small VM with docker compose, Azure App Service or Container Apps, Render, etc.).
- [ ] Create a GitHub **Environment** called `staging` with its own secrets and optional required reviewers.
- [ ] Add a `deploy` job with `needs: [build, test]` and `environment: staging`.
- [ ] Set the frontend `apiUrl` and backend CORS origins for staging.
- [ ] Verify the feature in staging, and practice a rollback (redeploy the previous image tag).
- [ ] Document the pipeline and deploy steps in this README.

### Gate 2 checklist
- [ ] A staging deploy done by you through the pipeline.
- [ ] At least one automated test you wrote, running in CI.
- [ ] Build success rate of 90% or more.

Out of scope for M4: Kubernetes, Helm, cloud certification, deep observability, SAST/DAST.
