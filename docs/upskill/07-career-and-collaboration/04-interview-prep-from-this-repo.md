# Interview Prep From This Repo

Target: mid-level interviews, with senior signals called out. Use concrete NetLinear examples; do not answer in abstractions only.

## C# / .NET Runtime

### Question: What does `async` buy this API, and where can it still fail?

**Grounding:** [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L35-L66), [NotificationFanOutWorker.ExecuteAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L15-L28)

| Level | Answer shape |
| --- | --- |
| Junior | "`async` lets DB calls not block threads." |
| Mid-level | Explains `Task`, cancellation tokens, EF async methods, and how request threads return to the pool while awaiting I/O. |
| Senior | Adds failure-mode reasoning: after-save enqueue can be lost; hosted service must create scopes; cancellation should not corrupt partially saved work. |

### Question: Why is injecting `AppDbContext` directly into `NotificationFanOutWorker` dangerous?

**Grounding:** [AddInfrastructure](../../../src/NetLinear.Infrastructure/DependencyInjection.cs#L14-L20), [NotificationFanOutWorker.HandleAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L30-L44)

| Level | Answer shape |
| --- | --- |
| Junior | "DbContext is for database access." |
| Mid-level | Knows DbContext is scoped while hosted services are singleton. |
| Senior | Names captive dependency, explains scope-per-message, disposal, concurrency, and retry implications. |

## ASP.NET Core / EF Core / React

### Question: Walk through the list issues endpoint from browser to database.

**Grounding:** [useIssues](../../../web/src/api/issues.ts#L17-L27), [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49), [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57)

| Level | Answer shape |
| --- | --- |
| Junior | Names the files and says data flows from React to controller to handler. |
| Mid-level | Explains query keys, model binding, filter terms, `IQueryable`, paging, projection. |
| Senior | Adds authorization risk, generated SQL concerns, index strategy, and test gaps. |

### Question: How does optimistic UI work here?

**Grounding:** [IssueBoard drop](../../../web/src/ui/IssueBoard.tsx#L21-L31), [useMoveIssue](../../../web/src/api/issues.ts#L84-L129), [ChangeIssueStateCommandHandler.Handle](../../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L28-L41)

| Level | Answer shape |
| --- | --- |
| Junior | "The card moves before the API returns." |
| Mid-level | Describes snapshot, cache write, rollback, invalidation. |
| Senior | Mentions version conflicts, user feedback for rollback, accessible drag/drop, and server authority. |

## Design Tradeoff Questions

### Question: This repo uses controllers plus MediatR instead of minimal APIs. Defend or reject that.

**Grounding:** [IssuesController.Create](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L57-L72), [comparison card](../03-architecture-and-patterns/07-comparative-implementations.md#comparison-1-controllers-plus-mediatr-vs-minimal-apis)

| Level | Answer shape |
| --- | --- |
| Junior | "Controllers are organized." |
| Mid-level | Compares route grouping, model binding, tests, Swagger, and handler reuse. |
| Senior | Frames switching signals and migration cost, not ideology. |

### Question: Direct DbContext in handlers or repository layer?

**Grounding:** [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57), [comparison card](../03-architecture-and-patterns/07-comparative-implementations.md#comparison-2-direct-dbcontext-in-handlers-vs-repository-layer)

| Level | Answer shape |
| --- | --- |
| Junior | "Repository hides database." |
| Mid-level | Discusses testability, `IQueryable`, mocks vs integration tests. |
| Senior | Says direct DbContext is fine until query duplication or alternate persistence appears; warns mocks can hide EF translation failures. |

### Question: In-process notification channel or durable outbox?

**Grounding:** [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L60-L66), [NotificationFanOutWorker.ExecuteAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L15-L28), [comparison card](../03-architecture-and-patterns/07-comparative-implementations.md#comparison-3-in-process-notification-channel-vs-durable-outbox)

| Level | Answer shape |
| --- | --- |
| Junior | "A queue sends notifications later." |
| Mid-level | Explains request path decoupling and worker processing. |
| Senior | Names crash window, idempotency, poison messages, backpressure, and why an outbox belongs in the DB transaction. |

## Debugging Questions

| Question | Grounding | Senior signal |
| --- | --- | --- |
| A board move returns to old state. What do you inspect first? | [useMoveIssue rollback](../../../web/src/api/issues.ts#L120-L127) | Separates client rollback from server conflict. |
| A user reports seeing another team's issues. Where is the likely missing check? | [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L23) | Distinguishes authentication from authorization. |
| List endpoint slows down with text search. What do you measure? | [IssueFilterEngine.ApplyText](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L123-L130) | Asks for SQL and `EXPLAIN`, not guesses. |

## System Design Prompts

1. Design saved views end to end. Use [SavedView mapping](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L120-L126) as the persistence clue, then propose API, UI, validation, and tests.
2. Make notifications reliable. Start from [NotificationFanOutWorker](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L10-L64), add outbox, idempotency, retry, and observability.
3. Add team membership authorization. Start from [CurrentUser](../../../src/NetLinear.Api/Services/CurrentUser.cs#L6-L19) and [IssuesController](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L10-L13); propose model, policy, tests.

## Behavioral Prompts

| Prompt | Good answer |
| --- | --- |
| "You found missing resource authorization in a scaffold. How do you raise it?" | State evidence, impact, exploit path, proposed test, and phased fix. |
| "You disagree with adding repositories everywhere." | Explain current costs, future switch signals, and a limited repository for duplicated issue search only. |
| "A reviewer blocks your optimistic UI change." | Reproduce failure, add rollback/error UX, and clarify server authority. |
