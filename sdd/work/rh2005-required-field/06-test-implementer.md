Role: test implementer
Commit: 814f290
Verdict: tests written

Correction for decision 9 of `00-lead.md`. No production code and no shared helper changed.

## Tests

Both in `tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateAnalyzerTests.cs`, each run under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixAllSkipsTheRequiredField` (input and expected output unchanged) | RH2005-006, SHARED-FIX-002 | `Verify`, `ApplyCodeFixesAtInOrderAsync`, `VerifyNoCodeFixIsOffered` | passes |
| `VerifyFixIsOfferedForRequiredInAnActiveInterpolatedString` (new: `$"required"` next to an empty `#if` block) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |

What `VerifyFixAllSkipsTheRequiredField` asserts now:

- `Verify` with markup in the fixed state: one Fix All iteration, and exactly two single fixes, give the expected text, and `B` is still reported.
- The single fixes of `A` and then `D`, applied to the raw text at their own fields, give exactly the expected text, line endings included. A new private method of the test class, `GetFieldNameLocation`, selects the field.
- `VerifyNoCodeFixIsOffered` on the expected text: the analyzer reports `B` alone, and no fix is offered for it.

`VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` stays as it is for its four other calls (RH5405, RH5406, RH5407): existing helpers cover this case, so their tests were not run.

Both tests were seen failing in a throwaway worktree of `814f290` with these test files and two conditions of the code fix taken out:

| Condition taken out | Failing tests (LF and CRLF each) |
|---|---|
| The field's own `required` modifier | `VerifyFixAllSkipsTheRequiredField`, and the three other tests of a `required` field without a directive |
| The exclusion of interpolated string text | `VerifyFixIsOfferedForRequiredInAnActiveInterpolatedString` |

No other test failed there (10 failed, 158 passed), so the new test alone pins the second condition.

## Scenarios (bug fix)

_Unchanged, see `04-test-implementer.md`._

## Not covered, and why

- Verbatim and raw interpolated strings with the text `required`: their text is the same token kind, `InterpolatedStringTextToken`, which the one check reads.

## Commands

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH2005FieldsMustBePrivateAnalyzerTests"`: 168 passed
- `scripts/test.sh --configuration Debug --project architecture`: 375 passed

## Follow-up candidates

_None._
