# Review Katas

Each kata is a review of code already on `main`. Read the anchors, write your review comment, then use the **Check** to grade yourself. No build is needed; all three can be answered statically.

## Kata 1: The Version Check That Is Not The Whole Story

**Goal:** Decide what HTTP status a client gets when two requests move the same issue at the same moment.

**Read:** [ChangeIssueStateCommandHandler.Handle](../../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L23-L41), [ConfigureAuditable](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L149-L154), [exception mapping](../../../src/NetLinear.Api/Program.cs#L70-L94).

**Check:** There are two guards. The handler compares `issue.Version` with `request.Version` and throws `InvalidOperationException` (lines 28-31), which Program.cs maps to **409**. If both requests pass that check before either saves, the second `SaveChangesAsync` (line 41) fails on the `xmin` row version (`IsRowVersion()` at AppDbContext.cs:152) with `DbUpdateConcurrencyException`. The switch at Program.cs:75-83 has no case for that type, so the client gets **500**. A strong review asks for `DbUpdateConcurrencyException` to map to 409 as well.

## Kata 2: Issue Key Reservation Under Concurrency

**Goal:** Explain what stops two concurrent creates from both getting the same `ENG-n` key.

**Read:** [Team.ReserveIssueKey](../../../src/NetLinear.Domain/Organizations/Team.cs#L23-L28), [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L37-L61), [Team mapping](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L37-L43), [Issue indexes](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L75).

**Check:** `Team` is an `AuditableEntity`, so `ConfigureAuditable` gives it an `xmin` concurrency token. The handler loads the team tracked, increments `NextIssueNumber`, and saves. The losing request's `UPDATE` matches zero rows and throws `DbUpdateConcurrencyException`, which becomes a **500** (same gap as Kata 1). The unique index on `(TeamId, Key)` is a second backstop. Neither guard retries, so the user sees an error, not a duplicate key.

## Kata 3: Who Can Call Dev Login?

**Goal:** Decide whether `POST /api/v1/auth/dev-login` is reachable outside Development.

**Read:** [AuthController](../../../src/NetLinear.Api/Controllers/AuthController.cs#L9-L36), [Program environment gate](../../../src/NetLinear.Api/Program.cs#L112-L119), `src/NetLinear.Api/appsettings.json`.

**Check:** It is reachable in every environment. `AuthController` has no `[Authorize]` and no environment check. The only `IsDevelopment()` call in `src/` is at Program.cs:112, and it gates Swagger only. `MapControllers()` at line 119 maps the endpoint unconditionally. The endpoint signs tokens with `Jwt:SigningKey` from the base `appsettings.json`, not a Development-only file. Your review comment should name both fixes: gate the endpoint and move the key out of committed config.
