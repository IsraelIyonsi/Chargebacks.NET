# Chargebacks.NET

Card chargeback and dispute toolkit for .NET. A deterministic deadline calculator, a dispute lifecycle state machine, and typed reason-code lookups for Visa, Mastercard, American Express and Discover. Zero external dependencies.

Disputes are won or lost on dates and on process. A representment filed one day late is a loss, and a dispute pushed to a stage the network never allowed is a reconciliation bug. The deterministic core here does the arithmetic and the state rules exactly, and it never depends on a network's published numbers. Reason codes and response windows change often and differ by program, so they ship as clearly versioned, overridable defaults rather than as truth.

What it gives you:

- `DeadlineCalculator`: due dates over `DateOnly` for calendar-day and business-day windows, with caller-supplied holidays, plus `DaysRemaining` and `IsOverdue`. Pure, culture-invariant, no clock inside, overflow-checked
- `DisputeStateMachine`: one transition table for Inquiry, FirstChargeback, Representment, PreArbitration, Arbitration, and the terminal Won, Lost and Accepted
- `DisputeReasonCodes`: a curated, non-exhaustive set of high-value reason codes per network (Visa VCR, Mastercard, Amex, Discover) with a case-insensitive lookup and category filters
- `NetworkDefaults`: default representment windows per network, documented as defaults to confirm
- `DisputeCase`: a small immutable aggregate that validates stage changes and computes its response deadline
- Culture-invariant and ordinal throughout, no reflection, AOT compatible

## Install

```
dotnet add package Chargebacks.Net
```

## Quickstart

```csharp
using Chargebacks;

var opened = new DateOnly(2026, 3, 2);

// Your window, your numbers: the calculator uses whatever you pass.
var window = ResponseWindow.Business(10);
var holidays = new HashSet<DateOnly> { new(2026, 3, 9) };
DateOnly due = DeadlineCalculator.DueDate(opened, window, holidays); // 2026-03-17

int left = DeadlineCalculator.DaysRemaining(new DateOnly(2026, 3, 10), due); // 7
bool late = DeadlineCalculator.IsOverdue(new DateOnly(2026, 3, 18), due);    // true
```

A window of `Days` business days counts working days after the start date, skipping Saturdays, Sundays and any holiday you supply. A zero-day window returns the start date. Calendar-day windows ignore holidays. Windows are capped at `ResponseWindow.MaxDays` and a result past `DateOnly.MaxValue` throws `ArgumentOutOfRangeException`.

### Lifecycle

```csharp
DisputeStage stage = DisputeStage.FirstChargeback;

DisputeStateMachine.CanTransition(stage, DisputeStage.Representment); // true
stage = DisputeStateMachine.Transition(stage, DisputeStage.Representment);

DisputeStateMachine.AllowedNext(stage); // PreArbitration, Won, Lost
DisputeStateMachine.IsTerminal(DisputeStage.Won); // true

DisputeStateMachine.Transition(DisputeStage.Won, DisputeStage.Lost);
// throws InvalidDisputeTransitionException: Cannot move a dispute from Won to Lost.
```

The model: Inquiry to FirstChargeback; FirstChargeback to Representment or Accepted; Representment to PreArbitration, Won or Lost; PreArbitration to Arbitration, Won or Lost; Arbitration to Won or Lost. It is deliberately generic and does not encode network-specific shortcuts.

### Reason codes

```csharp
if (DisputeReasonCodes.TryGet(CardNetwork.Visa, "10.4", out ReasonCode r))
{
    Console.WriteLine($"{r.Code} {r.Title} ({r.Category})");
    // 10.4 Other Fraud - Card-Absent Environment (Fraud)
}

DisputeReasonCodes.TryGet(CardNetwork.Discover, "ua01", out _); // true, case-insensitive
IReadOnlyList<ReasonCode> mcFraud = DisputeReasonCodes.ByCategory(CardNetwork.Mastercard, DisputeCategory.Fraud);
```

`DisputeCategory` is the cross-network grouping: Fraud, Authorization, ProcessingError, ConsumerDispute. Visa VCR groups 10, 11, 12 and 13 map to those four in order; Mastercard Fraud, Authorization, Point-of-Interaction Error and Cardholder Disputes map onto them. Lookups are exact apart from case and surrounding whitespace, so "10.04" does not match "10.4".

### Default windows and a case

```csharp
ResponseWindow visa = NetworkDefaults.DefaultResponseWindow(CardNetwork.Visa); // 30 calendar days

var dispute = new DisputeCase(CardNetwork.Visa, null, DisputeStage.FirstChargeback, opened)
    .WithStage(DisputeStage.Representment);

DateOnly deadline = dispute.ComputeResponseDeadline(window, holidays); // your window wins
```

## Reference data is a default, not the rulebook

`DisputeReasonCodes` and `NetworkDefaults` both expose `RulesEdition`: "Reference data current as of 2026-10; verify against each network's current operating rules before relying on it." The code set is curated and non-exhaustive, and a code was left out where its current form was not certain. Default windows (Visa 30, Mastercard 45, American Express 20, Discover 30 calendar days) vary by program, region, reason code and processor agreement. Confirm both against current network rules and your acquirer or processor agreement, and pass your own `ResponseWindow` to `DeadlineCalculator` to ignore the table entirely. The deadline calculator and state machine never read this data.

## License

MIT. Copyright (c) 2026 Israel Iyonsi.
