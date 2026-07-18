# Good First Tickets

This is a simulated OSS workflow because the repository is synthetic. The learner role-plays contributor; the maintainer expects small blast radius, tests where feasible, and clear risk notes.

## Ticket 1: Improve Filter Empty State Copy

**Difficulty:** Easy  
**Time:** 30-45 minutes  
**Skills:** React conditional rendering, build validation

**Story:** As a user, I want empty states to distinguish no data from no filter matches so that I know what action to take.

**Why it is a good contribution:** Small UI-only change around [App async states](../../../web/src/ui/App.tsx#L71-L81).

**Acceptance criteria:**

- [ ] When `query` is non-empty and no results return, copy says the filter matched no issues.
- [ ] When `query` is empty and no results return, copy says the team has no issues yet.
- [ ] `npm run build` passes.

**Read first:** [useIssues](../../../web/src/api/issues.ts#L17-L27) - understand why no API change is needed.

**Files likely touched:** [App.tsx](../../../web/src/ui/App.tsx#L71-L81)

**Implementation plan:**

1. Introduce derived boolean `hasFilter`.
2. Branch empty-state copy only.
3. Run `npm run build`.

**What could go wrong:** Adding a new query key or changing API parameters unnecessarily.

**Review questions:** Is this purely presentational? Did it preserve loading/error branches?

## Ticket 2: Add Domain Test For Same-State Sort Move

**Difficulty:** Easy  
**Time:** 45-60 minutes  
**Skills:** xUnit, domain invariants

**Story:** As a maintainer, I want proof that moving within the same state updates sort order without emitting state-change events.

**Why it is a good contribution:** Extends existing domain test style in [IssueDomainTests](../../../tests/NetLinear.Tests/IssueDomainTests.cs#L6-L32).

**Acceptance criteria:**

- [ ] Test creates issue with initial state.
- [ ] Calls [Issue.MoveToState](../../../src/NetLinear.Domain/Issues/Issue.cs#L88-L109) with same state and new sort key.
- [ ] Asserts `SortKey` changed.
- [ ] Asserts no `IssueStateChangedDomainEvent` was added.

**Files likely touched:** [IssueDomainTests.cs](../../../tests/NetLinear.Tests/IssueDomainTests.cs#L6-L32)

**What could go wrong:** Testing private internals instead of public behavior.

## Ticket 3: Return Structured Validation Details

**Difficulty:** Medium  
**Time:** 1-2 hours  
**Skills:** ASP.NET ProblemDetails, FluentValidation

**Story:** As a frontend developer, I want field-level validation details so forms can show precise messages.

**Why it is useful:** Current exception handler maps validation to generic ProblemDetails in [Program](../../../src/NetLinear.Api/Program.cs#L70-L94).

**Acceptance criteria:**

- [ ] Validation errors include field names.
- [ ] Existing status code remains 400.
- [ ] Add or describe integration test for invalid create issue.

**Files likely touched:** [Program.cs](../../../src/NetLinear.Api/Program.cs#L70-L94), [CreateIssueCommandValidator](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L21-L30)

**What could go wrong:** Leaking internal exception types or breaking the existing client error parser in [api](../../../web/src/api/http.ts#L30-L36).

## Ticket 4: Add Priority Filter Control

**Difficulty:** Medium  
**Time:** 2-3 hours  
**Skills:** React state, query strings, API query conventions

**Story:** As a user, I want to filter by priority from the toolbar.

**Why it is good:** Backend already accepts `priority` in [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L21-L46), and filter engine handles it in [IssueFilterEngine.ApplyTerm](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L32-L41).

**Acceptance criteria:**

- [ ] UI control serializes selected priorities to URL.
- [ ] Query key includes priority values.
- [ ] Empty/loading/error states still work.
- [ ] `npm run build` passes.

**Files likely touched:** [App.tsx](../../../web/src/ui/App.tsx#L11-L99), [issues.ts](../../../web/src/api/issues.ts#L17-L27)

**What could go wrong:** Forgetting priority in query key, causing stale cached results.

## Ticket 5: Add Health Check Documentation To README

**Difficulty:** Easy  
**Time:** 30 minutes  
**Skills:** Docs, API operations

**Story:** As a developer, I want a documented health endpoint for local smoke testing.

**Read first:** [Program health mapping](../../../src/NetLinear.Api/Program.cs#L118-L119), [ApiSmokeTests](../../../tests/NetLinear.Tests/ApiSmokeTests.cs#L21-L40)

**Acceptance criteria:**

- [ ] README mentions `/healthz`.
- [ ] Notes that DB health depends on PostgreSQL connection.

**What could go wrong:** Claiming the command was verified if not run locally.
