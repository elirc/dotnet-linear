# Exercises in rejection order and recovery

Exercise one: extend the invalid-values handler test with a title containing only tab and newline characters. Before running it, identify the exact method that should reject the request and the observable state that must remain unchanged. Check both the tracked counter and a new context's persisted counter. Include a valid trimmed title control so an implementation that rejects every title cannot pass your proposed test.

Exercise two: add a valid same-state reorder case. Create an issue, then move it to its current state with a different SortKey and current Version. Assert that the new order persists without a state-change notification. Now pass a target belonging to another team and require rejection before reordering. Explain why the domain method validates the target before its same-state early return, even though today's handler already scopes the destination query.

Exercise three: design a test for two handlers allocating numbers for one team from separate contexts. Make both contexts observe the same team version before either saves. Predict whether the team xmin check or the unique TeamId/Key index wins in your concrete schedule. Assert that the losing handler never enqueues and that the database retains unique issue keys. Do not call every possible provider exception a conflict merely to make the assertion convenient.

Exercise four is a design task rather than an implemented feature: propose a transactional outbox. Identify the table, message identity, worker claim mechanism, retry policy and consumer idempotency rule. Explain which current crash window it closes and which duplicate-delivery window still exists. Include a migration and backward compatibility plan before treating that proposal as deployable code.

Keep each exercise in the appropriate existing test class. Use fresh IDs and fixture-owned databases. Never point a destructive cleanup step at the application's database connection. Record the executed test result separately from the expected answer and preserve a failing run when it reveals a real missing invariant.

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
