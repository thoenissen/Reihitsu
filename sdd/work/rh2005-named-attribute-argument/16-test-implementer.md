Role: test implementer
Commit: 3ce4b57
Verdict: tests written

Repair round 2, 15-auditor.md finding 2, for RH2005-008. Expected values come from RH2005-008. The prompt's statement that the production code already meets the requirement was checked by the run below, not taken over.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateConditionalDirectiveTests.cs`, each under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForADeclarationBetweenTwoModifiers` (2 rows, new): the input of finding 2, two modifiers | RH2005-008 | `VerifyNoCodeFixIsOffered` | passes |
| `VerifyNoFixIsOfferedForAConditionalDirectiveAnywhereInsideTheDeclaration` (2 new rows): `public` / group / `static volatile`, without and with `NEVER` | RH2005-008 | `VerifyNoCodeFixIsOffered` | passes |
| the same test (2 new rows): `static` / group / `volatile public`, without and with `NEVER` | RH2005-008 | `VerifyNoCodeFixIsOffered` | passes |

The last pair is a further member of the same boundary that finding 2's table does not list: the group stands behind the first modifier, in front of `public`, and not next to `public`, so RH2005-005 does not refuse it.

Run with a wrong lower boundary in place of `Modifiers[0].Span.End`, in two worktrees outside the repository, both removed; filter `FullyQualifiedName~RH2005`, 407 tests:

| Boundary | Failed | Which |
|---|---|---|
| end of the last modifier | 6 | all six new rows, no other test |
| end of `public` | 2 | the two `static` / group / `volatile public` rows, no other test |

On the unchanged production code, the class passes (62 tests).

## Not covered, and why

- The other members of finding 2's table are pinned, as it states; no new test.
- No other dimension: the repair changes no production code.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005FieldsMustBePrivateConditionalDirectiveTests"`: 62 passed
- `scripts/test.sh --project architecture`: 375 passed

## Follow-up candidates

_None._
