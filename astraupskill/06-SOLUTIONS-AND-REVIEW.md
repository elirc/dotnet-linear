# Reason through the expected solutions

For exercise one, string.IsNullOrWhiteSpace in Issue.ValidateTitle rejects the whitespace-only title. CreateIssueCommandHandler calls it before loading the team or reserving a key. The test should show no newly tracked Issue or ActivityEvent, no queue item, and the unchanged persisted team counter. A valid title with surrounding spaces should still become its trimmed representation. Testing only the exception type would miss a premature mutation.

For exercise two, MoveToState first checks membership in the valid target set. With the current state present, it changes SortKey and returns without adding a state-change activity or domain event. SaveChanges still persists the reorder and advances xmin. A foreign target fails the handler's scoped query; a separate direct domain test should also reject an invalid target set. The two checks defend different entry points and should not be merged into an assumption about HTTP callers.

For exercise three, inspect the SQL and actual exception rather than predicting solely from C# ordering. Both the team row's xmin and the issue key's unique index protect invariants, but the statement sequence determines the observed failure. The current regression proves an issue update conflict, not every allocation interleaving. If you extend allocation conflict translation, match the exact provider constraint or token failure and retain unexpected storage errors as server failures.

For exercise four, persist an outbox record in the same transaction as the issue and its activity. Give the message a stable ID and make worker retries safe. A worker crash after sending but before marking delivery can still cause duplicates; the consumer must recognize the stable ID or make its effect idempotent. The current code has no durable outbox and no claimed exactly-once guarantee.

A useful review also checks the production model. The duplicate collection fix must not remove the backing-field relationship itself. Preserve the xmin column mapping, team/key uniqueness and activity foreign key while changing discovery behavior. Finally, ensure public errors do not expose a database connection string or provider diagnostic supplied by an unexpected exception.

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
