# Learning Rubrics

## Junior

Observable behaviors:

- Can run verified frontend build.
- Can trace [useIssues](../../../web/src/api/issues.ts#L17-L27) to [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49).
- Can make a UI-only change without changing API contracts.
- Can explain why [Issue.Rename](../../../src/NetLinear.Domain/Issues/Issue.cs#L53-L61) exists even though FluentValidation exists.

Self-assessment:

- [ ] I can name each project in [NetLinear.sln](../../../NetLinear.sln#L5-L13).
- [ ] I can explain loading/error/empty states in [App](../../../web/src/ui/App.tsx#L71-L81).
- [ ] I can add one domain unit test following [IssueDomainTests](../../../tests/NetLinear.Tests/IssueDomainTests.cs#L6-L32).

## Mid-Level

Observable behaviors:

- Designs a cross-layer issue feature with API, handler, domain, EF, UI cache, and tests.
- Can spot stale cache key risks in [useIssues](../../../web/src/api/issues.ts#L17-L27).
- Can reason about EF translation in [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57).
- Can write a resource-authorization test before implementation.

Self-assessment:

- [ ] I can explain `IQueryable` vs materialized data in the filter flow.
- [ ] I can defend direct DbContext or repository for this repo.
- [ ] I can debug a 409 optimistic update failure.

## Senior

Observable behaviors:

- Separates confirmed evidence from hypotheses.
- Identifies who pays for a design choice: users, maintainers, operators, security reviewers.
- Proposes migrations with rollout and rollback.
- Turns risks such as missing authz and lost notifications into testable work.

Self-assessment:

- [ ] I can defend or reject the outbox migration using [NotificationFanOutWorker](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L10-L64).
- [ ] I can design membership authorization around [CurrentUser](../../../src/NetLinear.Api/Services/CurrentUser.cs#L6-L19).
- [ ] I can review a PR for behavior, blast radius, migration safety, and operability.
