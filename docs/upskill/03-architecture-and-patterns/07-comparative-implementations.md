# Comparative Implementations

Senior engineering is often choosing between workable designs. Each card compares what this repo does against a credible alternative.

## Comparison 1: Controllers Plus MediatR Vs Minimal APIs

**The decision this repo made:** Controllers bind HTTP details and delegate to MediatR - [IssuesController.Create](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L57-L72).

**The alternative:** Minimal APIs map endpoints directly in `Program.cs`.

```csharp
// Illustrative: not from this repo
app.MapPost("/api/v1/teams/{teamId:guid}/issues",
    async (Guid teamId, CreateIssueRequest request, ISender sender, CancellationToken ct) =>
        Results.Created($"/api/v1/issues/{id}", await sender.Send(command, ct)));
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | More files and attributes, clearer grouping. | Less ceremony, endpoints can crowd `Program.cs`. |
| Testability | Controller can be tested, but main value is handler tests. | Same handler testability; endpoint filters can be tested differently. |
| Performance characteristics | Controller overhead is usually irrelevant. | Slightly leaner pipeline, rarely decisive. |
| Coupling & blast radius | Route changes stay in controller files. | Route changes may touch composition root. |
| Failure modes unique to it | Controllers can accumulate business logic. | Minimal endpoints can become anonymous lambdas with hidden complexity. |
| Migration cost in this repo | Moderate: move controller routes to endpoint extension methods. | N/A |

**What each choice commits you to / who pays:** Controllers commit maintainers to class-based API organization; juniors pay some ceremony cost but gain discoverability.

**Verdict for this repo:** Right call. The app already uses MediatR and Swagger; controller grouping is teachable and adequate.

**Switch signal:** Revisit if APIs become many tiny endpoints where controller classes add no structure.

**Drill:** Implement the list endpoint as an illustrative minimal API in a scratch branch and compare request binding, auth, and OpenAPI output.

**Self-grade:** Basic: name tradeoffs. Solid: preserve auth/rate limiting. Strong: compare generated OpenAPI.

## Comparison 2: Direct DbContext In Handlers Vs Repository Layer

**The decision this repo made:** Handlers use `IAppDbContext` directly - [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57).

**The alternative:** Repository interface per aggregate/query.

```csharp
// Illustrative: not from this repo
public interface IIssueRepository
{
    Task<PagedResult<IssueDto>> SearchAsync(Guid teamId, FilterDefinition filter, int page, int pageSize, CancellationToken ct);
}
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | Low; queries are visible where used. | Higher; repository abstractions can become pass-through wrappers. |
| Testability | Handler tests need fake/in-memory context or integration DB. | Easier to mock, but mocks can hide EF translation failures. |
| Performance characteristics | Full access to `IQueryable`; easier to tune SQL shape. | Repository may hide query composition or force premature materialization. |
| Coupling & blast radius | Application layer knows EF concepts through `DbSet`. | Application layer depends on repository contract. |
| Failure modes unique to it | LINQ can grow complex inside handlers. | Leaky repository abstractions, duplicated query methods. |
| Migration cost in this repo | Medium: introduce repositories for issue reads/writes and refactor handlers. | N/A |

**What each choice commits you to / who pays:** Direct context commits application developers to knowing EF Core. That is acceptable here because the app is EF-centric and query translation matters.

**Verdict for this repo:** Defensible. Add repositories only when multiple handlers duplicate complex query logic.

**Switch signal:** Three or more handlers duplicate the same include/filter/projection logic or non-EF persistence is planned.

**Migration drill:** Plan a move to `IIssueReadRepository`.

1. Add repository interface in Application.
2. Move [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57) query logic into Infrastructure implementation.
3. Keep `IssueFilterEngine` reusable or move it with query implementation.
4. Add integration tests to catch EF translation.
5. Refactor handler to call repository.
6. Rollback by keeping old handler query behind a feature branch; no schema change needed.

**Self-grade:** Basic: interface and implementation named. Solid: tests protect SQL translation and paging. Strong: explains why mocks alone are insufficient.

## Comparison 3: In-Process Notification Channel Vs Durable Outbox

**The decision this repo made:** After save, handlers enqueue domain events to an in-process channel - [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L60-L66), consumed by [NotificationFanOutWorker.ExecuteAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L15-L28).

**The alternative:** Transactional outbox table processed by a worker.

```csharp
// Illustrative: not from this repo
db.OutboxMessages.Add(OutboxMessage.From(domainEvent));
await db.SaveChangesAsync(ct);
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | Very low. | Requires table, serializer, polling/locking, retries. |
| Testability | Easy unit tests; hard crash-safety tests. | Integration tests can prove message stored transactionally. |
| Performance characteristics | Fast in memory. | Slight DB overhead; scalable with batching. |
| Coupling & blast radius | Events tied to app process lifetime. | Worker can move out of process later. |
| Failure modes unique to it | Lost event between DB commit and enqueue; lost queue on crash. | Poison messages, duplicate delivery, outbox backlog. |
| Migration cost in this repo | High but localized: handlers, DbContext, worker, migrations. | N/A |

**What each choice commits you to / who pays:** In-process channel commits support engineers to accepting occasional notification loss. Outbox commits backend engineers to operational complexity but buys reliability.

**Verdict for this repo:** Fine for training scaffold, questionable for real assignment/state-change notifications.

**Switch signal:** Notifications become user-facing commitments, emails are added, or audit/regulatory expectations appear.

**Drill:** Design idempotency key fields for assignment and state-change notifications.

## Comparison 4: JWT In localStorage Vs HttpOnly Cookie

**The decision this repo made:** Client gets a JWT and stores it in localStorage - [getToken](../../../web/src/api/http.ts#L3-L17); API validates JWT bearer tokens in [Program](../../../src/NetLinear.Api/Program.cs#L51-L66).

**The alternative:** Server sets HttpOnly, Secure, SameSite cookie and API authenticates cookie session.

```csharp
// Illustrative: not from this repo
Response.Cookies.Append("netlinear_session", token, new CookieOptions
{
    HttpOnly = true,
    Secure = true,
    SameSite = SameSiteMode.Lax
});
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | Simple for SPA/API local dev. | Needs CSRF strategy and cookie domain setup. |
| Testability | Easy to inject Authorization header. | Browser/integration tests must handle cookies. |
| Performance characteristics | Similar per request. | Similar per request. |
| Coupling & blast radius | Frontend owns token storage. | Server/session config owns auth transport. |
| Failure modes unique to it | XSS can steal token from localStorage. | CSRF risk if SameSite/anti-forgery are wrong. |
| Migration cost in this repo | Medium: change [api](../../../web/src/api/http.ts#L19-L36), auth config, CORS/credentials. | N/A |

**What each choice commits you to / who pays:** JWT localStorage commits frontend and security reviewers to XSS hardening. Cookies commit backend/security to CSRF controls.

**Verdict for this repo:** Acceptable only as development stub. For production, revisit.

**Switch signal:** Real users, persistent sessions, or sensitive data.

**Drill:** Write a migration checklist from bearer localStorage to cookie auth, including CORS and CSRF tests.
