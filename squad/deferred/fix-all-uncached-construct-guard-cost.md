# Fix All on one construct with thousands of diagnostics: the cost grows faster than the diagnostic count

| | |
|---|---|
| Kind | rare shape |
| Component | code fixes registered with `DocumentOrderFixAllProvider.Create` whose analyzer reports several diagnostics in one construct (measured: RH5303 and RH5117; also named by the issue: RH5101, RH5111, RH5113, RH5305, RH5306, RH5307, RH5308) |

## Input

One collection initializer whose braces are aligned and whose N elements share one line, so RH5303 reports every element but the first (N - 1 diagnostics in one construct), fixed with one Fix All:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var l = new List<int>
                {
                    0, 1, 2, 3 /* … N elements … */
                };
    }
}
```

The issue's model is the RH5107 Fix All cost test on a growing parameter list, which measured a ratio of 47 to 75 against a bound of 20 before the guard's verdict was cached per list. The largest collection initializer in the corpus has 29 elements.

## Output today

The fix result puts every element on a line of its own. One Fix All in document scope, Release, one cold run each (including JIT):

| Elements | Diagnostics | Time |
|---|---|---|
| 100 | 99 | 379 ms |
| 200 | 199 | 590 ms |
| 400 | 399 | 776 ms |
| 800 | 799 | 1,463 ms |
| 1,600 | 1,599 | 3,720 ms |
| 3,200 | 3,199 | 12,336 ms |

Doubling from 1,600 to 3,200 elements multiplies the time by about 3.3. Which step dominates was not isolated: the per-construct guard this entry is about, or the per-fix whole-document cost that `fix-all-cost-many-constructs-per-document.md` records. By reading their analyzers, RH5101, RH5102, RH5113, RH5305, RH5306, RH5307, and RH5308 report at most one diagnostic per construct, so this shape does not reach them; RH5111 reports per variable of a declaration and was not measured.

Measured on `main` at `e2e198d0` with a file-based harness that references `Reihitsu.Tooling`, reports RH5303 through `CompilationWithAnalyzers`, and runs the provider's `GetFixAllProvider()` with a `FixAllContext` over all diagnostics; the diagnostics and the fix on a 4-element initializer were checked with `scripts/apply-fix.sh --diagnostics-only RH5303 <fixture-dir>` and `scripts/apply-fix.sh RH5303 <fixture-dir>`.

RH5117 reports every arm but the first of a switch expression on one line, so it has the same shape. One Fix All over N arms took 0.4 s for 83 arms, the largest switch expression in the corpus, 4 s for 800, 15 s for 1,600, and 70 s for 3,200. This was measured in Debug, before the rule existed, with a trial fix that calls the same shared layout code.

RH5310 reports the misplaced braces of every row of one array, so it reaches the shape too. Here the time grows with a further fact: a comment on a line of code anywhere in the file makes one Fix All much slower.

| Rows of one array, RH5310 | With such a comment | Without |
|---|---|---|
| 200 | 13 s | 0.5 s |
| 400 | 59 s | 1.2 s |

RH5303 took 15 s for 400 diagnostics in the same situation.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2267 | #2255 |
| 2026-12-30 | issues #2145, #2144 | #2545 |
| 2027-01-01 | issue #2001 | #2571 |
