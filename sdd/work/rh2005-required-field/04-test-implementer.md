Role: test implementer
Commit: b9540c7
Verdict: reproduced

## Tests

All in `tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateAnalyzerTests.cs`, each run under LF and CRLF. The name in brackets is the row of `03-spec-author.md`; `added` marks an input of this role. 32 methods: 24 fail, 8 pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForARequiredField` (issue input) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForRequiredFieldsInATypeAndInAPrivateNestedType` (E1) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForARequiredFieldOfARecord` (N11) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixAllSkipsTheRequiredField` (E2) | RH2005-006, SHARED-FIX-002 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | fails |
| `VerifyNoFixIsOfferedForAnExcludedRequiredAmongTheModifiers` (E3) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnExcludedRequiredInFrontOfTheFirstModifier` (N1) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnExcludedRequiredBehindALaterModifier` (N2) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForARequiredInTheActiveBranchAmongTheModifiers` (N3) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnExcludedRequiredWithAnActiveElseBranch` (N4) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnExcludedRequiredBehindTheField` (N5) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnExcludedRequiredInABlockThatSpansTwoTypes` (N6) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnExcludedRequiredBehindACommentSplitOverTwoBlocks` (N7) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForRequiredInAnExcludedCommentOfAnotherType` (E4) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForRequiredInAnExcludedLiteralOfAnotherType` (N8) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForRequiredInAnExcludedTypeAtTheEndOfTheFile` (N9) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnExcludedVerbatimRequired` (added: excluded `@required` counts) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnActiveRequiredThatAnotherBuildGivesToTheField` (E5) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForARequiredMemberNextToAnUnrelatedConditionalDirective` (N10) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForARequiredMemberWithAConditionalDirectiveAtTheEndOfTheFile` (added: the only directives stand behind the last type) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnActiveFieldNamedRequired` (E6) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForRequiredReadInAnInitializer` (N12) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForRequiredReadInAMethodBody` (N13) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAnEnumMemberNamedRequired` (N14) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyNoFixIsOfferedForAPrimaryConstructorParameterNamedRequired` (N15) | RH2005-006 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixIsOfferedForActiveRequiredWithoutAConditionalDirective` (E7) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForActiveRequiredWithAnUnconditionalDirective` (O1) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForRequiredAsVerbatimNameInAnActiveCommentAndInALongerWord` (E8) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForRequiredInAnActiveDocumentationComment` (added: parameter name and `cref` in an active documentation comment) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForRequiredInAnActiveLiteral` (O2) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForRequiredOnDirectiveLines` (O3) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForAnExcludedWordOtherThanRequired` (added: `_required`, `required2`, `requiredÄ`, `Required` excluded) | RH2005-006 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForAnExcludedRequiredInAnotherFileOfTheType` (O4) | RH2005-006 | `Verify` with a second document | passes |

Every failing test fails on its expected difference: 23 with "No code fix may be offered for the diagnostic at ...", the Fix All test because `B` becomes `private required int B;`. The tests that pass pin the other side of each condition and must stay green.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `required public int Y;` in `public class C`, the issue's input | LF, CRLF | code fix | reproduced | a fix is offered; expected none, with the diagnostic reported |

No existing test of the class used the word `required` (`01-skeptic.md`), so none had to change.

## Not covered, and why

- The gap of decision 8 (`03-spec-author.md`, *Still uncovered*): no test is needed.
- An active `required` written with a Unicode escape, such as `r\u0065quired`: rare; `03-spec-author.md` states that it is not a modifier.
- An `#if` block between an accessibility modifier behind another one and its neighbors: pinned by the RH2005-005 tests, such as `VerifyNoFixIsOfferedForAnExcludedModifierInFrontOfAPublicBehindAnotherModifier`.
- An excluded name without the word `required`, in a file with a conditional directive: also pinned by `VerifyFixIsOfferedForAFieldReadInsideItsTypeInExcludedCode`.
- The matrices for removed tokens, parents, documentation-comment ownership, built tokens, last element, converted type, anchor token, and ordering fixes: the change only adds a condition that withholds the fix, so no edit changes. *Cost on the analyzer path*: no time-bounded test; whether the implementation walks the file more than once per diagnostic is for the audit.
- The formatter and the CLI: not involved (`01-skeptic.md`, *Surfaces*).
- Each new fixture compiles without `NEVER`, as the helpers check. The four inputs marked `added` were not compiled with `NEVER` defined.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005FieldsMustBePrivateAnalyzerTests"`: 48 failed (24 methods under two line endings), 118 passed
- `scripts/test.sh --project architecture`: 375 passed; RH2005-006 is now covered

## Follow-up candidates

_None._
