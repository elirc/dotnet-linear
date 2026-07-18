# Runtime And Tooling Map

## Backend

| Concern | Evidence | Mental model |
| --- | --- | --- |
| Target framework | [NetLinear.Api.csproj](../../../src/NetLinear.Api/NetLinear.Api.csproj#L1-L6) | The API targets `net8.0`; backend code uses C# features such as primary constructors and collection expressions. |
| Project references | [NetLinear.Api.csproj](../../../src/NetLinear.Api/NetLinear.Api.csproj#L7-L10) | API depends on Application and Infrastructure; Domain is reached through those layers. |
| Composition root | [Program](../../../src/NetLinear.Api/Program.cs#L17-L66) | Services are registered before `builder.Build()`. Lifetime mistakes here affect the whole app. |
| Middleware pipeline | [Program](../../../src/NetLinear.Api/Program.cs#L70-L123) | Order matters: exception handler wraps later middleware; auth runs before mapped controllers. |
| EF Core provider | [AddInfrastructure](../../../src/NetLinear.Infrastructure/DependencyInjection.cs#L12-L21) | `AppDbContext` is scoped and uses Npgsql. A scoped DbContext should not be injected into singleton services. |
| Hosted worker | [AddInfrastructure](../../../src/NetLinear.Infrastructure/DependencyInjection.cs#L18-L20) | The singleton channel feeds a hosted service; the worker creates scopes per event. |
| Tests | [ApiSmokeTests](../../../tests/NetLinear.Tests/ApiSmokeTests.cs#L8-L42) | Testcontainers starts PostgreSQL and `WebApplicationFactory` hosts the API in-process. |

## Frontend

| Concern | Evidence | Mental model |
| --- | --- | --- |
| Build scripts | [package.json](../../../web/package.json#L6-L9) | `npm run build` type-checks with no emit, then Vite bundles. |
| Server state | [useIssues](../../../web/src/api/issues.ts#L17-L27) | TanStack Query keys define cache identity. If key inputs are wrong, UI can show stale data. |
| Mutations | [useMoveIssue](../../../web/src/api/issues.ts#L84-L129) | Optimistic update changes cache first, then rolls back on error and invalidates on settle. |
| Auth bootstrap | [getToken](../../../web/src/api/http.ts#L3-L17) | Browser obtains a development JWT and stores it in localStorage. This is convenient but not production-grade. |
| UI state | [App](../../../web/src/ui/App.tsx#L11-L28) | React component state drives current view, filters, and modals; effects synchronize URL query string. |

## Verified Commands

See [command cheatsheet](../08-reference/command-cheatsheet.md). Only frontend build was verified in this session.
