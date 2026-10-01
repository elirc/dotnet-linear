# NetLinear Training Lab

Snapshot: `uncommitted-initial` because `git rev-parse HEAD` failed; this repository has no commits yet. Treat every line anchor as pinned to the current working tree documented in [verification-log](08-reference/verification-log.md). Provenance verdict: synthetic/freshly generated. Evidence: empty Git history, no CONTRIBUTING/SECURITY/CHANGELOG/LICENSE files found, uniform layered scaffold, and source code currently uncommitted.

NetLinear is a .NET 8 and React issue tracker scaffold. The backend is split into API, Application, Domain, Infrastructure, and Tests projects in [NetLinear.sln](../../NetLinear.sln#L5-L13). The API uses controllers, MediatR, JWT bearer auth, Swagger, health checks, rate limiting, Serilog, and OpenTelemetry setup in [Program](../../src/NetLinear.Api/Program.cs#L17-L66). The domain centers on issues, workflow states, assignments, comments, activity events, and notification domain events in [Issue](../../src/NetLinear.Domain/Issues/Issue.cs#L13-L123). Persistence uses EF Core PostgreSQL with configured indexes, soft-delete query filters, `xmin` concurrency, and seed data in [AppDbContext](../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L25-L227). The frontend is a Vite app using TanStack Query for issue list state and optimistic mutations in [useMoveIssue](../../web/src/api/issues.ts#L84-L129).

This curriculum is for a junior engineer growing toward mid-level and senior judgment. Junior asks: "how do I make it work?" Mid-level asks: "is this the right pattern here?" Senior asks: "what does this commit us to, who pays, and how do we reduce risk?"

## How To Use This

| Track | Duration | Path |
| --- | --- | --- |
| Weekend | 4-8 hours | Read [00-fast-track](00-fast-track.md), trace one flow in [key flows](01-codebase-cartography/05-key-flows.md), then do one ticket in [good first tickets](06-contribution-practice/01-good-first-tickets.md). |
| Two weeks | 30-45 minutes/day | Alternate cartography, pattern catalog, one debugging scenario, and one comparison card. |
| Eight weeks | 3-5 hours/week | Complete all filled drills; treat stubbed files as research prompts and fill them yourself in a branch. |
| Ongoing | After first contribution | Use [risk register](08-reference/risk-register.md), [review katas](04-code-reading-gym/04-review-katas.md), and [interview prep](07-career-and-collaboration/04-interview-prep-from-this-repo.md). |

## Recommended Paths

| Learner | Start | Then |
| --- | --- | --- |
| Brand-new junior | [00-fast-track](00-fast-track.md) | [file reading order](01-codebase-cartography/02-file-reading-order.md), then annotation drills. |
| Junior with .NET/React familiarity | [key flows](01-codebase-cartography/05-key-flows.md) | Pattern catalog, then good-first tickets. |
| Mid-level new to repo | [system map](01-codebase-cartography/01-system-map.md) | Comparative implementations, debugging, risk register. |
| Senior doing architecture review | [architecture critique](03-architecture-and-patterns/06-architecture-critique.md) | Risk register, comparison cards, senior projects. |

## Conventions

- Anchor format is a Markdown link whose label names the symbol and whose target ends with `#Lx-Ly`. A claim about this codebase should have an anchor or be explicitly labeled inferred.
- Invented snippets are labeled `// Illustrative: not from this repo`.
- Because provenance is synthetic, modules 06 and 07 are a simulated OSS workflow. The learner role-plays contributor; the maintainer bar is strict.
- Verified commands and failures are recorded in [verification-log](08-reference/verification-log.md). Backend commands are inferred until a .NET SDK is available on PATH.
- Self-grading is part of the lab. Do the drill first, then compare your result to the rubric.

## Strongest Starting Files

1. [00-fast-track](00-fast-track.md)
2. [key flows](01-codebase-cartography/05-key-flows.md)
3. [pattern catalog](03-architecture-and-patterns/05-pattern-catalog.md)
4. [comparative implementations](03-architecture-and-patterns/07-comparative-implementations.md)
5. [risk register](08-reference/risk-register.md)
