# Architecture Critique

Synthetic repo warning: this scaffold is clean, but clean scaffolds hide missing product constraints. Treat this page as a risk review, not a teardown.

## Strong Choices

| Choice | Evidence | Why it is strong |
| --- | --- | --- |
| Layered project split | [NetLinear.sln](../../../NetLinear.sln#L5-L13) | Clear ownership boundaries make code-reading and testing teachable. |
| Thin controllers | [IssuesController.Create](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L57-L72) | Business orchestration is outside HTTP. |
| Domain behavior methods | [Issue.MoveToState](../../../src/NetLinear.Domain/Issues/Issue.cs#L88-L109) | Workflow mutation is centralized. |
| Typed dynamic filters | [IssueFilterEngine.ApplyTerm](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L23-L44) | Avoids string-built SQL. |
| Optimistic UI with rollback | [useMoveIssue](../../../web/src/api/issues.ts#L84-L129) | Gives fast UX while preserving server authority. |

## Main Risks

| Priority | Risk | Evidence | Recommendation |
| --- | --- | --- | --- |
| P0 | Missing per-resource authorization | `[Authorize]` exists in [IssuesController](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L10-L13), but handlers query by passed `TeamId` in [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L23) without visible membership checks. | Add team membership model and authorization behavior; write cross-team rejection tests. |
| P0 | Notification loss on process crash | Issue saved before in-process enqueue in [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L60-L66). | Use transactional outbox table; worker drains outbox with idempotency. |
| P1 | Workflow transitions are not truly configurable | Handler accepts any state in same team in [ChangeIssueStateCommandHandler.Handle](../../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L33-L40); domain validates against that set in [Issue.MoveToState](../../../src/NetLinear.Domain/Issues/Issue.cs#L99-L102). | Add transition table/policy and tests for invalid category jumps. |
| P1 | Dev auth can be mistaken for real auth | [AuthController.DevLogin](../../../src/NetLinear.Api/Controllers/AuthController.cs#L13-L36) issues hard-coded claims. | Gate by environment and implement production auth or explicit stub warnings. |
| P2 | Filter text query may not scale | [IssueFilterEngine.ApplyText](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L123-L130) lowercases columns and uses contains. | Measure SQL, add PostgreSQL full-text index or trigram search when data grows. |

## If I Owned This For Three Months

1. Add team membership and resource authorization. Migration: `TeamMember` table, policy requirement, handler guard. Tests: list/create/change-state reject non-member. Rollback: feature flag policy enforcement while data is backfilled.
2. Replace in-process fan-out with transactional outbox. Migration: `OutboxMessages` table. Tests: save issue and outbox in same transaction; worker idempotently processes message. Rollback: worker can read both channel and outbox during transition.
3. Formalize workflow transition graph. Migration: `WorkflowTransition` table keyed by team/from/to. Tests: allowed and rejected transitions. Rollback: default transition policy allows all states until configured.
4. Add integration coverage for list/create/change-state. Evidence today is only domain tests and health smoke in [IssueDomainTests](../../../tests/NetLinear.Tests/IssueDomainTests.cs#L6-L32) and [ApiSmokeTests](../../../tests/NetLinear.Tests/ApiSmokeTests.cs#L21-L40).

## Confirmed Vs Hypothesis

| Item | Status |
| --- | --- |
| Frontend build passes | Confirmed by `npm run build`. |
| Backend compiles | Unverified; no .NET SDK on PATH. |
| Missing resource auth | Possible risk based on opened code; no membership model found in read files. |
| N+1 issue in list projection | Investigate; EF may translate subqueries, but generated SQL was not captured. |
