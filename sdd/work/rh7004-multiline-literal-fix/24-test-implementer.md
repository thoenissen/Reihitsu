Role: test implementer
Commit: 1f2b2f7
Verdict: tests written

Repair round 3, decision 23 (option a) on audit finding 3 of `22-auditor.md`: no-fix tests for the shift-0 cell of RH3004-008 condition 3. The prompt named the worklist only and carried no intended fix beyond decision 23, which I read from `00-lead.md`.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxMovedStringsAndCommentsTests.cs` (now 1532 lines), placed after `BlockOverSeveralLinesDeeperInAHoleOfAnInterpolatedStringWithholdsTheFix`. Each asserts LF and CRLF in one test, like its neighbours.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleBlockOverSeveralLinesInAHoleWithItsBracesInTheLambdaColumnWithholdsTheFix` (`$"`, braces and `}` in column 23 under `delegate`, the new spec example) | RH3004-008 | `VerifyNoCodeFixIsOffered` (LF, CRLF) | pass |
| `BlockOverSeveralLinesInAHoleOfADollarAtStringWithItsBracesInTheLambdaColumnWithholdsTheFix` (`$@"`, column 24) | RH3004-008 | `VerifyNoCodeFixIsOffered` (LF, CRLF) | pass |
| `BlockOverSeveralLinesInAHoleOfAnInterpolatedRawStringWithItsBracesInTheLambdaColumnWithholdsTheFix` (`$"""`, column 18 under `delegate`) | RH3004-008 | `VerifyNoCodeFixIsOffered` (LF, CRLF) | pass |

The tests pin behavior the head already has (the guard exists), so they pass on this head. That they test the shift-0 cell and not a nonzero shift was checked on the base `962b685`, in a temporary worktree removed afterwards: `scripts/apply-fix.sh RH3004` over the three fixtures (markup removed) gives `fixed`, LF and CRLF, with only `delegate ()` → `() =>` changed and every other line unchanged. That is the change doc's "before" output. On the head, the same fixtures give `no-fix-offered`, LF and CRLF.

## Scenarios (bug fix)

_Not a bug-fix pass._

## Not covered, and why

- Coverage check: `rg` over the RH3004 test classes for fixtures that open a `{Run(…delegate ()` hole found only fixtures whose braces stand in the `return` statement's column (nonzero shift). No test pinned the shift-0 cell, as the auditor reported.
- `@$"` at shift 0: the auditor listed only `$"`, `$@"`, and `$"""` as members. `@$"` and `$@"` take the same path through the provider. Both are verbatim interpolated starts (`InterpolatedVerbatimStringStartToken`), and the nonzero-shift tests for `@$"` already exist. I wrote no fourth test.
- Positive tests (a fix offered at shift 0): none. Decision 23 chose option (a), refusal.
- Formatter, idempotency, and Fix All: no fix is offered, so none apply. RH7004 is not affected. It always shifts by +4 (auditor, finding 3).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxMovedStringsAndCommentsTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~InTheLambdaColumnWithholdsTheFix"
```

## Follow-up candidates

_None._
