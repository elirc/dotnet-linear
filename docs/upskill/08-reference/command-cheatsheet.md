# Command Cheatsheet

| Command | Status | Output / note |
| --- | --- | --- |
| `git rev-parse HEAD` | Verified fail | `fatal: ambiguous argument 'HEAD'`; repo has no commits. |
| `git log --oneline -30` | Verified fail | `fatal: your current branch 'main' does not have any commits yet`. |
| `git status --short` | Verified | Shows workspace is under parent `C:\Users\Owner` Git root; NetLinear files are untracked. See verification log. |
| `rg --files -g '!web/node_modules/**' -g '!web/dist/**'` | Verified | Listed solution, src, tests, web, and docs files. |
| `where.exe dotnet` | Verified fail | `INFO: Could not find files for the given pattern(s).` |
| `cd web; npm run build` | Verified pass | TypeScript no-emit plus Vite production build passed. |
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
