Role: implementer
Commit: 0993289
Verdict: test disputed

`VerifyFixAllSkipsTheRequiredField` (2 cases, LF and CRLF) cannot pass with any implementation of RH2005-006. Every other test of the class passes.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2005FieldsMustBePrivateCodeFixProvider.cs` | No fix for a field declaration with the `required` modifier | RH2005-006, first condition |
| same | New private method `CanAnotherBuildRequireField`: in a file with an `#if`, `#elif`, `#else`, or `#endif`, no fix when disabled text holds the whole word `required`, or an active token is written `required`. It runs once per registration, before the loop over the diagnostics | RH2005-006, second and third condition |

The text token of an interpolated string is left out, because `$"required"` holds a token whose text is exactly `required`, and the spec says an active literal does not withhold the fix.

## Policy owners

- Conditional directive: `rg -n "IsConditionalDirective" src --type cs`. One owner, `SyntaxTriviaUtilities.IsConditionalDirective`, reused. The query over a whole root (`DescendantTrivia` of nodes with directives, then `Any`) also stands in the RH8401 code fix, where it is cached with a further condition; no shared method for it exists.
- A name in excluded code: `rg -n "DisabledTextTrivia" src --type cs`. The owner is `ExcludedCodeUtilities.HasExcludedCodeOccurrenceAsync`. Not reused: it lexes the text and counts identifier tokens only, so it misses the word in comments and literals, which RH2005-006 counts, and it looks through every document that can refer to a symbol, not one file.
- The word `required`: `rg -n "RequiredKeyword|\"required\"" src --type cs`. No other check of it for a code fix.

## Production diff size

1 file changed, 47 insertions(+), 1 deletion(-). No new type and no new public or internal member.

## Deleted special cases

_N/A._

## Tests run

- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH2005FieldsMustBePrivateAnalyzerTests"`: 48 failed, 118 passed, as handed over
- After the change, the same command: 2 failed, 164 passed; the 2 are the disputed test
- `scripts/test.sh --configuration Debug --project architecture`: 375 passed
- `scripts/format.sh` on the changed file: 0 of 1 formatted
- `scripts/apply-fix.sh RH2005`, LF and CRLF: on the input of the disputed test, `A` and `D` become `private`, `B` stays; on a file with `private string _text = $"required";` and an empty `#if` block, the fix is offered

## Disputed tests or scope

1. `VerifyFixAllSkipsTheRequiredField` in `tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateAnalyzerTests.cs`.
   - Asserts: through `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(..., 2)`, the spec's Fix All example. Its input and expected output agree with RH2005-006, and the helper's markup verification, which includes Fix All, passes.
   - Fails: in the helper's last part, the loop over the raw text (`AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`, line 293), with "No code fix action was registered for the diagnostic". The loop calls `ApplyCodeFixAsync`, which always takes the first diagnostic in document order. After `A` is fixed, that is `B`, whose fix is withheld, so the loop never reaches `D`.
   - Disagreement with the spec: RH2005-006 demands that no fix is offered for `B`, and the loop demands one. The helper works only when every withheld diagnostic stands behind all corrected ones.
   - The other callers of the helper, in the RH5405, RH5406, and RH5407 tests, were not run.
2. Test gap: no test pins the fix as offered for the word as the whole text of an interpolated string, `$"required"`, next to a conditional directive. `VerifyFixIsOfferedForRequiredInAnActiveLiteral` uses a plain string, which would pass without the exclusion in the code.

## Architecture findings

_None._

## Follow-up candidates

_None._
