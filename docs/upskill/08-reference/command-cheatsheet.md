# Command Cheatsheet

| Command | Status | Output / note |
| --- | --- | --- |
| `git log --oneline` | Verified (2026-10-06) | One commit on `main`: `f366038 Initial commit: netlinear snapshot`. (The original pass ran before this commit existed.) |
| `git branch -r` | Verified (2026-10-06) | `origin/main` and `origin/gemini-copy`; this curriculum targets `main`. |
| `rg --files -g '!web/node_modules/**' -g '!web/dist/**'` | Verified | Listed solution, src, tests, web, and docs files. |
| `where.exe dotnet` | Verified fail | `INFO: Could not find files for the given pattern(s).` |
| `cd web; npm run build` | Verified pass (2026-06-09) | TypeScript no-emit plus Vite production build passed. |
| `dotnet test --filter FullyQualifiedName~IssueDomainTests` | Inferred | Runs only the 2 domain tests, which need no Docker. The third test (`ApiSmokeTests`) starts a PostgreSQL container. |
| `docker compose up -d` | Inferred | Not run. Requires Docker. |
| `dotnet test NetLinear.sln` | Blocked | Requires .NET SDK on PATH. |

## Local Run Sequence

This sequence is inferred from project files and README, not verified in this environment:

```powershell
docker compose up -d
dotnet restore NetLinear.sln
dotnet ef migrations add InitialCreate --project src/NetLinear.Infrastructure --startup-project src/NetLinear.Api
dotnet ef database update --project src/NetLinear.Infrastructure --startup-project src/NetLinear.Api
dotnet run --project src/NetLinear.Api
```

Frontend verified:

```powershell
cd web
npm ci
npm run build
```
