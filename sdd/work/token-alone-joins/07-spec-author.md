Role: spec author
Commit: 186dc72
Verdict: spec written

The prompt carried no intended fix or verdict beyond the three findings; worked from 00-lead.md (answers 8A, 11A, 15A; decisions 10 and 11), 05-test-implementer.md (spec findings 1–3), and the accepted change doc.

## Changed requirements

- FMT-SPACE-014 — A comment the right token carries is not moved — clarified (example and Why only). The two properties `int P => 1 /** x */;` and `int Q => 1 /** y */ ;` (a comment in front of a kept expression body's `;`, now refused by FMT-UNSUP-017, answer 15A) are replaced by two argument lists whose comma carries the comment: `Math.Max(b /** x */, b)` and `Math.Max(b /** y */ , b)`. A comment in front of a comma on the element's line is supported (FMT-UNSUP-009, "Nor is a comment in front of a comma on the element's line"), and in documentation modes `Parse`/`Diagnose` the `/** */` is the comma's leading trivia, the same mechanism the old `;` relied on. The Why now quotes the `,` decision (`b/** x */,`); the closing note names FMT-SPACE-004 for the comma and bracket gaps.
- FMT-STRUCT-015 — Get-only members that keep their accessor list — clarified. "before the getter's semicolon" now keeps the list only for a directive or disabled text (still supported there, answer 8A); a comment before the getter's `;` — of an accessor's expression body or of a getter block's `return`/`throw` — is named as refused (FMT-UNSUP-017).
- SHARED-GETONLY-003 — A member whose comment the formatter keeps is reported without a fix — clarified. The same stale clause stood here ("in the leading trivia of the getter's semicolon", and "a single-line comment in the trailing trivia of the getter expression's last token" as a reason to keep the list). Every comment in front of the getter's `;` is now stated once, by its cause: it stands in front of a `;` FMT-UNSUP-017 refuses, so the member is reported without a fix under SHARED-GETONLY-006. Output unchanged (reported, no fix), only the requirement that decides it moved.
- RH5408-005 — The fix puts the declaration on one line — changed. The fix is not offered when the formatter refuses the property (SHARED-FIX-010), such as a comment in front of the initializer's `;` on its line (FMT-UNSUP-017); new negative example. `Uses` gains FMT-UNSUP-017 and SHARED-FIX-010. The code already asks `ReihitsuFormatter.FindUnsupportedSyntax` (RH5408 code fix provider), so this writes down the outcome of answer 11A, not new code. Rule page left alone: a withheld fix in a corner case.
- Change doc `sdd/changes/2026-12/token-alone-joins.md`: Affected requirements gain FMT-SPACE-014, FMT-STRUCT-015, RH5408-005; question 11's section gains the RH5408 before/after; the Decisions paragraph on questions 8/11/15 states that RH5408's fix is among the fixes 11A withholds (lead's decision 10). Status stays Accepted — nothing visible changes beyond what answer 11A already shows ("every code fix that formats the property holding the comment is no longer offered").

## Examples for the tests

- FMT-SPACE-014 — `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` must assert exactly this:

Input:

```csharp
using System;

class C
{
    [Obsolete /** why */ ]
    int M(bool c, int b)
    {
        var g = Math.Max(b /** x */, b);
        var h = Math.Max(b /** y */ , b);
        var d = b /** sum */+b;
        var e = b /** sum */   + b;
        var f = b  /** sum */+ b;

        return c ? b /** yes */:b;
    }
}
```

Output:

```csharp
using System;

class C
{
    [Obsolete /** why */]
    int M(bool c, int b)
    {
        var g = Math.Max(b /** x */, b);
        var h = Math.Max(b /** y */, b);
        var d = b /** sum */ + b;
        var e = b /** sum */ + b;
        var f = b  /** sum */ + b;

        return c ? b /** yes */ : b;
    }
}
```

- RH5408-005 — the new negative example is the input of the existing `VerifyGenericInitializerWithACommentInFrontOfTheSemicolonIsReportedWithoutAFix` (in class `C` instead of `RH5408`); no new test needed.
- FMT-STRUCT-015, SHARED-GETONLY-003 — no new example; the existing refusal tests (`GetOnlyMemberExpressionBodyTests.…IsRefused`, the SHARED-GETONLY-003 examples) cover them.

## Examples checked

None run. The lead's prompt forbids any build or test while the implementer builds in parallel, and `scripts/format.sh`, `scripts/apply-fix.sh`, and `scripts/compile-fixture.sh` all build through `dotnet run`. Checked by reading instead:
- FMT-SPACE-014: the unchanged lines (`[Obsolete …]`, `d`, `e`, `f`, `return`) are the old example's, whose test passes today; the new lines `g`/`h` use `Math.Max(int, int)` under `using System;` and should compile. The gap behind a comma-carried comment follows the same code path as the old `;` (FMT-SPACE-004, "no space before commas and semicolons"). The test implementer's updated test is the first real run — if it shows a different output, that is a finding against this example, not the code.
- RH5408-005: the example is the test implementer's converted test input, which compiles in the analyzer test.
- `scripts/test.sh --project architecture` not run (a `Uses` row changed in RH5408.md); the validator or the next test run covers it.

## Output questions

_None._

## Internal choices

- FMT-SPACE-014's replacement right token is a comma in an argument list (alternative: the `;` of a `for` header, `for (; i < 3 /** x */; i++)`, which FMT-UNSUP-017 also leaves supported; rejected as a rarer, harder-to-read shape).
- SHARED-GETONLY-003's stale clauses fixed in the same pass (not named in finding 2, but the same dead clause; alternative: leave it to an audit finding).
- Change doc stays Accepted with the addition, because 11A already states the RH5408 outcome (decision 10); alternative: back to Draft for re-acceptance.

## Follow-up candidates

_None._
