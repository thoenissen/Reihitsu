# RH3002: the cast pre-pass rescans left-nested pairs that are each followed by a cast operand

| | |
|---|---|
| Kind | rare shape |
| Component | RH3002 analyzer, `GetPairsThatWouldLeaveCast` and `RH3002TypeArgumentListUtilities.IsTypeShaped` |

## Input

N times `(`, then `a`, then N times ` + 1)(0)`, with `a` of type `dynamic`; no diagnostics. The issue's sizes are depths in the thousands:

```csharp
class C
{
    void M()
    {
        dynamic a = 0;
        var s = ((((a + 1)(0) + 1)(0) + 1)(0) + 1)(0);
    }
}
```

The issue reports the same class for the followers `!`, `with { }`, and `[0]` around content that starts with `(` or ends in `>`; the followers `.b` and `[0]` around identifier-led content are linear.

## Output today

No diagnostics. Wall time, start-up of 2.3 s included:

| Depth | Follower `(0)` | Follower `.b` (control) |
|---|---|---|
| 1600 | 3.9 s | 2.8 s |
| 3200 | 6.8 s to 7.3 s | 4.1 s |

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH3002 <fixture-dir>`, one fixture per directory. At depth 1600 the runner does not always parse the fixture: in about half of the repeated runs one or both line-ending arms end in `parse-error` (about 2.7 s); the times above are from runs that parsed. At depth 6400 the run does not reach the rule: Roslyn's parser overflows the stack in the runner. The issue reports 20.8 s at depth 6400 with cost tests, and about 6.2 s with the `IsTypeShaped` call replaced by `true`.

The summary of `GetPairsThatWouldLeaveCast` already states that this cost grows with the square of the nesting depth.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-10 | issue #2210 | #2190 |
