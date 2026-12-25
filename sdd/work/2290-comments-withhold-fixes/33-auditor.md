Role: auditor
Commit: 45c6b23b439daf2951fd21725c76a507eae2935c
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against ec92cac: the tests of decision 27, 7 test files, no production code and no spec. Head 45c6b23, base `origin/main` da0ea35; both match the remote, and the base is merged. The diff is what `32-test-implementer.md` describes.

Reads only, as the prompt asks: no build, test, or mutation was run. That the 17 cases pass, and that each fails without its guard, rests on `32`; I traced each input against the guard, the requirement, and SHARED-FIX-017 and found nothing that contradicts it.

### Finding 5 of `31-auditor.md`

**Closed.** Every row of its table has a test with the input shown there, the `/** */`, `#pragma`, and mirrored variants included. `StatementBracesCodeFixProviderBase`, which `31` did not mutate, has a test for each of its refusals because of a comment. A member that finding 5 did not name is finding 6.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | medium | tests of RH5402-003 and SHARED-GAP-001 in `RH5402BracesForMultiLineStatementsMustNotShareLineAnalyzerTests` | FC-017, FC-016 | #5 | PR-introduced | No test isolates any more that RH5402 checks the gap it replaces for a comment. If that is lost, the fix deletes the comment. See *Finding 6* | One no-fix test with the input below. No source change |

### Finding 6

`RH5402BracesForMultiLineStatementsMustNotShareLineCodeFixProvider.TryGetReplacement` sets `guardSpan` to the gap in front of the brace, the same span it replaces. The only comments in a gap in the RH5402 tests are the two `if (a) /* note */ {` in ordinary code (`VerifyFixMovesBraceToOwnLineUnlessCommentSitsInGap`, LF and CRLF). RH5104 reports that comment and the fix changes its line, so SHARED-FIX-017 withholds the fix there whatever `guardSpan` is. Both tests are unchanged from da0ea35, where they isolated it.

The guard still decides inside an interpolated string that spans lines:

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M(int a) => $"""
        {N(() =>
        {
            if (a > 0) /* note */ {|RH5402:{|}
                a++;
            }
            return a;
        })}
        """;
}
```

The head is right: no fix is offered. With `guardSpan` empty, the fix would replace the gap with a line break and delete `/* note */`.

- **Shared part:** the check itself, in `CommentSafeSpanReplacementCodeFixProviderBase`, is pinned by RH6006 and others. The span is RH5402's own, so decision 27's "one rule per shared guard" does not cover it.
- **Not run:** this follows from the code. A mutation run would confirm it: `guardSpan = default` in the RH5402 provider, then the RH5402 test class.
- **Weight:** the shape is as rare as the last three rows of finding 5, and no user sees a defect today.

The class was enumerated again: every comment check in `src/Reihitsu.Analyzer.CodeFixes`, found by `rg` and compared with the lists of `19`, `31`, and `32`. The members none of them names:

- **RH5402** fails, as above.
- **RH6016, RH6021** hold: they skip a side that touches a comment, so the replaced gap holds none.
- **RH6003, RH6007, RH6008, RH6011, RH6012, RH6014, RH6015, RH6017** hold: check and span are both in shared base classes, which the tests of RH6006, RH6013, and RH6018 to RH6020 pin with a comment on a line of its own.
- **RH7303, RH7310** hold: their check is about a comment on a line of its own above code, which RH5104 does not report.

## Guard scope

_N/A — the delta changes no predicate, guard, or exemption._

## Policy ownership

_N/A — the delta changes no policy._

## Assertion adequacy

`VerifyNoCodeFixIsOffered` checks the reported diagnostics and fails when an action is registered or nothing is reported. All tests run LF and CRLF.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5413 `VerifyDocumentationOfTheNextDeclarationBehindTheSemicolonWithholdsTheFix` | SHARED-EMPTY-012; the comment documents `E`, so RH5104 does not report it | an offered fix | parsed modes and `None` | adequate |
| RH7102 `DocumentationOfTheNextFieldBehindTheConstantWithholdsTheFix` | SHARED-ORDER-009; the comment documents `_b` | an offered move | parsed modes; in `None` the requirement lets the comment travel | adequate |
| RH3209 `MultiLineDocumentationOfAMemberBehindTheMemberWithholdsFix`, `MultiLineDocumentationOfTheMemberBehindAMemberWithholdsFix` | SHARED-GETONLY-008, one side of the member each | an offered fix | parsed modes | adequate; `None` is untested, and no known host passes it to a fix (`sdd/policy.md`, *Supported inputs*) |
| RH3102 `DocumentationCommentBehindTheStatementInsideAnInterpolatedStringWithholdsTheFix` | RH3102-004 | an offered fix | every mode | adequate |
| RH3103 `CommentBehindTheTypeInsideAnInterpolatedStringWithholdsTheFix` | RH3103-005, both tokens that can hold the comment | an offered fix | every mode | adequate |
| RH7004 `DocumentationCommentBehindALastUsingDeclarationInAnInterpolationWithholdsTheFix` | RH7004-007, fifth shape; nothing moves, so the interpolation check does not refuse | an offered fix | parsed modes; the requirement excludes `None` | adequate |
| RH5407, the three tests of a body below its header | SHARED-BRACE-003, a comment in front of the owner, behind `}`, between `else` and `if` | an offered fix; the comment's line stays, so SHARED-FIX-017 does not apply | every mode | adequate |
| RH5407 `NoFixIsOfferedForABodyWhoseCommentContinuesOntoALaterLineInsideAnInterpolatedString` | SHARED-BRACE-003, first case | an offered fix | every mode | adequate for `/* */`; see *Hints* for `/** */` |
| RH5402 `VerifyFixMovesBraceToOwnLineUnlessCommentSitsInGap` and its CRLF twin (unchanged) | SHARED-GAP-001 for RH5402's gap | an offered fix for the brace behind `/* note */` | exact result | weaker than before the change (finding 6) |

- **Tags:** each names the requirement that states the expected value.
- **Check 10:** every expected value follows from an existing requirement. No undecided output.
- **Checks 8 and 9:** the summaries describe the tests; no `TODO`, no tracker number, no edit outside the scope.

## Failure classes dismissed

- FC-001 to FC-015, FC-018 to FC-030, FC-036, FC-038 to FC-046 — the delta holds no production code. FC-016 and FC-017 are finding 6.
- FC-031 — the new summaries match the tests.
- FC-032 — no compiled production code changed since the results of `32`.
- FC-033, FC-034 — the inputs are those of finding 5, in modes and line endings where the guard decides.
- FC-035 — the expected values come from the requirements; the clone without guards served only to falsify.
- FC-037 — no text-only claim is made.

## Architecture findings

_None._ Finding 6 repeats the class of finding 5, so the lead decides it under `squad/findings.md`. As there, no two components disagree; only a test is missing.

## Hints

- `StatementBracesCodeFixProviderBase` treats a `/** */` comment that spans lines behind the body as it treats `/* */`, through the leading trivia of the next token. No test holds that shape, and none did on da0ea35, so the change does not cause it. By the code, the fix is withheld as SHARED-BRACE-003 states.

## Follow-up candidates

_None._
