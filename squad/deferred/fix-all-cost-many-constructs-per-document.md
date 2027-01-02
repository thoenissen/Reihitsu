# Fix All over thousands of reported parameter lists in one document: the cost grows quadratically

| | |
|---|---|
| Kind | rare shape |
| Component | `DocumentOrderFixAllProvider`, `ReihitsuCodeFixProviderBase.MayOfferFixesAsync`; RH5105 to RH5109 code fixes (SHARED-FIX-002) |

## Input

One class with N methods, each with one reported parameter list (RH5108):

```csharp
internal class C
{
    void M0(
        int a,
        int b)
    {
    }

    // … N methods in all
}
```

The corpus holds at most 68 parameter lists and 282 argument lists in one file.

## Output today

One Fix All in document scope for RH5108, Release, one cold run each (including JIT):

| Reported lists | Time |
|---|---|
| 400 | 3.1 s |
| 800 | 3.6 s |
| 1,600 | 8.9 s |
| 3,200 | 37.0 s |

Doubling from 1,600 to 3,200 lists multiplies the time by about 4.2. The output was not checked list by list; the issue reports it correct. Many diagnostics in one construct are a different input with a cost of their own: `fix-all-uncached-construct-guard-cost.md`.

Measured on `main` at `e2e198d0` with a file-based harness that references `Reihitsu.Tooling`, reports RH5108 through `CompilationWithAnalyzers`, and runs the provider's `GetFixAllProvider()` with a `FixAllContext` over all diagnostics. RH5105 to RH5107 and RH5109 were not re-measured; the issue reports 14 to 15 s and 67 to 68 s for RH5109 at 1,600 and 3,200 lists in Debug.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2306 | #2296 |
| 2027-01-01 | spacing-token-pairs, for RH6009, which needs `DocumentOrderFixAllProvider` because two adjacent braces share one gap: 1,000 reported braces take about 20 s, against 3.4 s with the batch fixer before; RH6016 takes as long | #2570 |
| 2027-01-01 | switch-label-own-line, for RH5122, which needs `DocumentOrderFixAllProvider` because the column of a label of a nested `switch` depends on the label moved before it: 800 and 1,600 labels behind another label take 4.1 s and 15.2 s, against 1.1 s and 2.4 s with the batch fixer | #2572 |
| 2027-01-01 | nested-initializer-rules, for RH5301, which needs `DocumentOrderFixAllProvider` because the fix of a misplaced member lays out an initializer that can hold other diagnostics; its time was not measured | #2583 |
