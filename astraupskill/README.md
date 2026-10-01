# Issue commands, PostgreSQL conflicts and notification boundaries

NetLinear is a .NET 8 issue tracker with a React client. This course follows issue creation and movement through its domain model, command handlers, EF Core persistence and HTTP error boundary. The finished change prevents rejected inputs from consuming a tracked team counter, rejects foreign project and cycle references, preserves PostgreSQL optimistic concurrency, and makes stale writes return a conflict response. It also fixes duplicate EF navigation discovery that previously prevented the production model from initializing.

Begin with basic C# records, async methods, LINQ and relational transactions. An aggregate here is the Issue together with its activity collection. A command handler coordinates reference checks, aggregate mutation, persistence and notification enqueue. A concurrency token identifies the version last read; PostgreSQL supplies the xmin token used by this project. A domain event describes a successful in-memory change but does not itself guarantee durable message delivery.

Restore NetLinear.sln using a .NET 8 SDK. Run dotnet test with Docker available for the default Testcontainers fixture, or use `python scripts/test-local.py --postgres-bin "C:/Program Files/PostgreSQL/18/bin" --dotnet dotnet` with locally installed PostgreSQL binaries. The helper creates its own temporary cluster and the fixture creates a uniquely named test database. It does not reuse the application's configured database. Read VERIFICATION before interpreting the results or changing environment variables.

Read the codebase map, concepts and worked change first. Then reproduce the handler tests, attempt the practice tasks, and compare your reasoning with the solutions. The trace lab separates a stale screen from a concurrent database update. Keep those two failure modes distinct when reviewing a UI retry policy. The source links and excerpts refer to this delivered project, so you can follow each claim without another checkout.

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
