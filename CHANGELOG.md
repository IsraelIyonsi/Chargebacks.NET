# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.2.0

### Added

- .NET 10 support: the package now multi-targets `net8.0` and `net10.0`. Existing .NET 8 consumers are unaffected.

## 0.1.0

### Added

- `DeadlineCalculator` with `DueDate`, `DaysRemaining` and `IsOverdue` over `DateOnly`, calendar-day and business-day windows, caller-supplied holidays, overflow checks
- `ResponseWindow` value type with validation
- `DisputeStateMachine` with a single transition table, `InvalidDisputeTransitionException`
- `DisputeReasonCodes` curated reference set for Visa, Mastercard, American Express and Discover, `ReasonCode`, case-insensitive `TryGet`, `ByNetwork`, `ByCategory`
- `NetworkDefaults` default representment windows, documented as non-authoritative
- `DisputeCase` immutable aggregate with validated `WithStage` and `ComputeResponseDeadline`
- Enums `CardNetwork`, `DisputeCategory`, `DisputeStage`, `DayCountBasis`
