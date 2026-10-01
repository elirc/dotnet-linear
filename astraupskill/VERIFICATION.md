# Reproduce and interpret the recorded checks

Verification uses the complete .NET test project with the production PostgreSQL provider. The solution restore and build use a local .NET 8 SDK because this machine's system SDK alone does not provide the required runtime. Exact commands, exit codes and test counters are retained in the delivery evidence below. Failed attempts are preserved in the campaign checks directory and are not counted as passing validation.

The default fixture starts PostgreSQL through Testcontainers. An alternative Python helper uses installed PostgreSQL binaries, creates a uniquely named temporary data directory, starts a loopback-only server, supplies NETLINEAR_TEST_SERVER to the test process and stops its owned server afterwards. The fixture creates and drops only its generated netlinear_test database. The helper skips synchronization during initialization because its cluster is disposable test data. It does not alter the application's connection settings or migrate an existing user database.

The suite covers domain rejection, handler reference preflight, successful issue creation, a real two-context xmin conflict, HTTP exception classification and the application's health endpoint. The API error mapper is tested directly for typed and provider conflicts and for suppression of unexpected exception details. The health test supplies real database connectivity through WebApplicationFactory; it does not claim end-to-end browser authentication or deployment verification.

Notification enqueue remains in memory and occurs after commit. The failure regression confirms that a committed issue is not rolled back when enqueue fails and that event clearing happens only after success. Crash recovery, durable dispatch and exactly-once processing are outside this implementation. The existing development login and seeded demonstration identities are also not replaced by this work.

Use the before snapshots to review changed source, then rerun the commands after any subsequent edits. A historical passing TRX describes the source tested at that time; it cannot validate later unrecorded changes. Generated binaries, dependency directories and temporary databases are excluded from delivery.

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)

## Recorded command evidence

The full suite passed **14 tests**. Counts refer to tests, not commands.

| Check | Exact command arguments | Exit | Evidence |
|---|---|---:|---|
| `resume14-restore-01` | `["C:\\Users\\Owner\\Desktop\\AstraOrganized2\\astra-remaining-improvements\\toolchains\\dotnet8\\dotnet.exe", "restore", "NetLinear.sln"]` | 0 | [record](evidence/resume14-restore-01.json), [log](evidence/resume14-restore-01.log) |
| `resume14-postgres-tests-04` | `["python", "scripts/test-local.py", "--dotnet", "C:\\Users\\Owner\\Desktop\\AstraOrganized2\\astra-remaining-improvements\\toolchains\\dotnet8\\dotnet.exe", "--results", "C:\\Users\\Owner\\Desktop\\AstraOrganized2\\astra-remaining-improvements\\checks\\b2f277b889f9\\resume14-pg04"]` | 0 | [record](evidence/resume14-postgres-tests-04.json), [log](evidence/resume14-postgres-tests-04.log) |
| `resume14-web-build-01` | `["npm.cmd", "run", "build"]` | 0 | [record](evidence/resume14-web-build-01.json), [log](evidence/resume14-web-build-01.log) |

[Machine-readable test results](evidence/regression.trx).
