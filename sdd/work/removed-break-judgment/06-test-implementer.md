Role: test implementer
Commit: b44a124
Verdict: #2149: tests written (three collection-expression tests removed); #2146: tests written (unchanged)

The prompt asked for the removal that `00-lead.md` decision 12 decides. It carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2149

### Tests

Removed: the whole file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/CollectionExpressionAttributedLambdaTests.cs`. It held only these three tests, so nothing else left with it. `git grep CollectionExpressionAttributedLambda` outside `sdd/work/` finds nothing after the removal. No other test changed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CollectionExpressionWithAnAttributedLambdaGetsOneElementPerLineInOnePass` | FMT-BREAK-022, FMT-PIPE-004; FC-010 | `AssertRuleResult` | removed (failed on b44a124; follow-up) |
| `CollectionExpressionArgumentWithAnAttributedLambdaGetsOneElementPerLineInOnePass` | FMT-BREAK-022; FC-010, FC-027 | `AssertRuleResult` | removed (failed on b44a124; follow-up) |
| `CollectionExpressionWithAnAttributedLambdaInsideAnIndexKeepsTheIndexListWrapped` | FMT-BREAK-014, FMT-BREAK-022; FC-010 | `AssertRuleResult` | removed (failed on b44a124; follow-up) |

The other tests from `04-test-implementer.md` stay as they were.

#### Removed tests, verbatim, for the follow-up issue

All three ran in a class deriving from `Reihitsu.Formatter.Test.Helpers.FormatterTestsBase` and used `AssertRuleResult(input, expected)`. That helper checks the first pass, a second pass, and the per-phase stability check under LF and CRLF. The class summary read:

> Full-pipeline tests for a collection expression whose later element is a lambda with an attribute list the line-break phase puts on its own line (FMT-BREAK-022): the line break the phase writes inside the element counts as one the author wrote, so the collection expression gets one element per line in the first pass, also as an argument and inside a list that holds an index, where it spans several lines and keeps the index list wrapped (FMT-BREAK-014)

Observed on `main` and on b44a124 (`04-test-implementer.md`, `05-implementer.md`): the first pass gives `[null, [A]⏎    (int x) => x]` (in the index cell, `], 1]`). The second pass then spreads the collection one element per line.

1. `CollectionExpressionWithAnAttributedLambdaGetsOneElementPerLineInOnePass` — `[Requirement("FMT-BREAK-022")]`, `[Requirement("FMT-PIPE-004")]`

Input:

```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int>[] g = [null, [A] (int x) => x];
    }
}
```

Expected:

```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int>[] g = [
                                 null,
                                 [A]
                                     (int x) => x
                             ];
    }
}
```

2. `CollectionExpressionArgumentWithAnAttributedLambdaGetsOneElementPerLineInOnePass` — `[Requirement("FMT-BREAK-022")]`

Input:

```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        P([null, [A] (int x) => x], 1);
    }

    void P(Func<int, int>[] f, int i)
    {
    }
}
```

Expected:

```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        P([
              null,
              [A]
                  (int x) => x
          ],
          1);
    }

    void P(Func<int, int>[] f, int i)
    {
    }
}
```

3. `CollectionExpressionWithAnAttributedLambdaInsideAnIndexKeepsTheIndexListWrapped` — `[Requirement("FMT-BREAK-014")]`, `[Requirement("FMT-BREAK-022")]`

Input:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int>[] f, int i] => i;

    void M(C m)
    {
        _ = m[(Func<int, int>[])[null, [A] (int x) => x],
            1];
    }
}
```

Expected:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int>[] f, int i] => i;

    void M(C m)
    {
        _ = m[(Func<int, int>[])[
                                    null,
                                    [A]
                                        (int x) => x
                                ],
              1];
    }
}
```

Where the expected outputs come from: see `04-test-implementer.md`. Cells 1 and 2 expect today's second-pass output, which is stable on a third pass and is the shape FMT-BREAK-022 gives. Cell 3 expects reading (a) of decision 9.

### Scenarios (bug fix)

None run in this pass.

### Not covered, and why

The three cells above leave the run under decision 12 and go to the `bug` follow-up (the first follow-up candidate in `00-lead.md`). Nothing else is left out in this pass.

### Commands

```shell
scripts/test.sh --configuration Debug --project formatter
# Passed! - Failed: 0, Passed: 9175, Skipped: 0, Total: 9175 (after the removal, on b44a124 plus this commit)
```

### Follow-up candidates

- The collection-expression idempotency `bug` that `00-lead.md` already lists first. Its tests and expected outputs are above, verbatim.

## thoenissen/Reihitsu#2146

Nothing to do in this pass. The FMT-BREAK-063 tests from `04-test-implementer.md` are unchanged and pass in the run below.

## Whole run

The full formatter test project passes after the removal: `scripts/test.sh --configuration Debug --project formatter`, Failed 0, Passed 9175, Total 9175. None of this run's tests fails.
