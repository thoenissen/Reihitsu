Role: spec author
Commit: 4a031c9
Verdict: spec written

Repair of spec findings 1 and 2 of `09-test-implementer.md` (lead decision 15), following answers 9A and 16A.

## Changed requirements

- FMT-SPACE-033 — One space behind the `case` keyword — clarified (`sdd/specs/formatter/horizontal-spacing.md`). Condition *Written on one line*: the line-break phase joins no gap of a label's `case` (`case⏎"z":` kept); the gap behind a `goto case`'s `case` is joined by FMT-BREAK-070 (`goto case⏎"x";` → `goto case "x";`). Condition *A comment in the gap*: holds for a label's `case`; a comment or directive behind a `goto case`'s `case` is refused (FMT-UNSUP-017). Second example: the `goto case/*d*/"x";` line is replaced by `return 3;` in input and output, and its lead-in names a label's gap. FMT-BREAK-070 added to the spec's `Uses` row.
- SHARED-USING-009 — clarified (`sdd/specs/shared/using-directive-ordering.md`). The second directive example has its own `Example —` lead-in and names its own refusal cause: the directive in front of the name of a using directive (FMT-UNSUP-017's row "A directive's name"), not the directive next to the `.` of a name. Output unchanged.

## Examples for the tests

FMT-SPACE-033, second example. `CaseKeywordSpacingTests.SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept` must assert:

Input:

```csharp
class D
{
    int M(string s)
    {
        switch (s)
        {
            case/*a*/"x":
                return 1;
            case /*b*/"y":
                return 2;
            case
                "z":
                return 3;
        }

        return 0;
    }
}
```

Output:

```csharp
class D
{
    int M(string s)
    {
        switch (s)
        {
            case/*a*/ "x":
                return 1;
            case /*b*/ "y":
                return 2;
            case
                "z":
                return 3;
        }

        return 0;
    }
}
```

SHARED-USING-009: no test change; the output is unchanged.

## Examples checked

Not run: the lead's prompt forbids builds and tests in this round (the cleaner builds in parallel). The FMT-SPACE-033 example only drops the line the finding names; its remaining lines are those the test already asserts and that pass except for the refused `goto case` line (09-test-implementer.md). The test implementer's run of the updated test checks it. `scripts/test.sh --project architecture` not run either; the only ID-reference change is FMT-BREAK-070 in the text of horizontal-spacing.md, added to its `Uses` row (sorted after FMT-BREAK-066). SHARED-USING-009 already lists FMT-UNSUP-017 under `Uses`.

## Output questions

_None._ Both changes follow answers 9A and 16A.

## Internal choices

- The example's `goto case` line is replaced by `return 3;` instead of `goto case "x";`: the comment example is about a label's gap, and the first example already shows `goto case"x";` → `goto case "x";`. Alternative: `goto case"x";`, which would repeat the first example.

## Follow-up candidates

_None._
