# Chargebacks.NET v0.1 plan

- [x] Read Nacha.NET and DoubleEntry.NET conventions (csproj, global.json, workflows, test project, guard style)
- [x] Scaffold: sln, src and test csproj, global.json, ci.yml, publish.yml, .gitignore, LICENSE
- [x] RED: tests for DeadlineCalculator and ResponseWindow (calendar, business, holidays, weekend landing, zero day, month/year/leap, overflow, DaysRemaining, IsOverdue boundary)
- [x] RED: tests for DisputeStateMachine (all 64 pairs against an independent table, exact AllowedNext, terminals, undefined values)
- [x] RED: tests for reason codes (counts, membership, bucket integrity, no duplicates, anchors, case-insensitivity, misses), NetworkDefaults, DisputeCase, Guard
- [x] Confirm RED (test project failed to compile against missing API)
- [x] GREEN: Enums, Constants, Guard, ResponseWindow, DeadlineCalculator, state machine and exception, ReasonCode and data, lookups, NetworkDefaults, DisputeCase
- [x] README, CHANGELOG
- [x] dotnet build -c Release and dotnet test -c Release green
- [x] Mutation check: Visa default 30 to 31 fails 3 tests
- [x] ASCII scan clean

## Review

- Build: 0 errors, 2 warnings (SourceLink, no git repository).
- Tests: 284 passed, 0 failed.
- Reference data is curated; Discover NA, EX, AW and others omitted for lack of confidence in current form.
- Not done by design: git init, commit, push, publish.
