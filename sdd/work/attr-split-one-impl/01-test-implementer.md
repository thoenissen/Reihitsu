Role: test implementer
Commit: 6603736 (head the tests ran on; this handover and the tests are committed on top of it)
Verdict: not reproduced

Intake reproduction pass (no spec author or skeptic handover yet, no matrix). The prompt carried no intended fix or suspected cause.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.SplitFixSettlesInOnePassWhenTheSecondAttributeStandsOnTheNextLineBehindOneSpace` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` (`Verify` with Fix All check, then one `ApplyCodeFixAsync` per diagnostic on the raw text) | pass |
| `RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.SplitFixSettlesInOnePassWhenTheCommaEndsALineWithTrailingWhitespaceAndACommentFollowsTheList` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` | pass |
| `RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.SplitFixSettlesInOnePassForALocalFunctionListWithThreeAttributesOnThreeLines` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` | pass |
| `RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.SplitFixSettlesInOnePassForEachOfTwoListsWithALineBreakBetweenTheirAttributes` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` (two diagnostics: Fix All plus two sequential single fixes) | pass |
| `RH5514MethodAttributeListsMustFollowShapeRulesFormatterTests.VerifyFormatterSplitsAListWithALineBreakBetweenItsAttributesInOnePass` | FMT-STRUCT-028 | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source, fixedSource, …)` (LF, CRLF, second pass) | pass |

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Characterization: existing `SplitFixIsOfferedForALineBreakBetweenTwoAttributesWhenEveryLineBreakIsTheDetectedOne` (`[A,` + line break + indented `B]`, method) | LF, CRLF | RH5514 code fix, one application | green on this head | `[A]` / `[B]` at the list's indentation after one fix, as SHARED-ATTR-017 specifies; it asserts the specified output, not the reported observed one |
| Issue's literal shape: `[A,` + line break + ` B]` (one space) on a method | LF, CRLF | RH5514 code fix, one application and Fix All | pass | observed = expected `[A]` / `[B]`; no whitespace between `[` and `B`, no second pass needed |
| Sibling with trivia: trailing whitespace behind the comma, `// c` behind `]` | LF, CRLF | RH5514 code fix | pass | observed = expected `[A]` / `[B] // c` |
| Sibling one level deeper: local function in a method in a class in a namespace, three attributes on three lines | LF, CRLF | RH5514 code fix | pass | observed = expected `[A]` / `[B]` / `[D2]` at the list's column |
| Two such lists in one document, one with `method:` specifier | LF, CRLF | RH5514 code fix, sequential single fixes and Fix All | pass | observed = expected `[A]`/`[B]` and `[method: A]`/`[method: B]` |
| Counterpart: `[First,` + line break + ` Second]` on a method | LF, CRLF | formatter (`VerifyFormatter`, includes second-pass stability) | pass | observed = expected `[First]` / `[Second]`, stable |
| Lead's intake check (`scripts/apply-fix.sh`) on RH5506 for a type | LF, CRLF | RH5506 code fix | 1 iteration (from `00-lead.md`) | not repeated here; existing RH5506 multi-line split tests ran green in the lead's check context |

The split code fix (`TargetAttributeListShapeCodeFixProviderBase.ApplySplitCodeFixAsync`) is shared by every split-mode provider (RH5502, RH5504, RH5506, RH5508, RH5510, RH5512, RH5514, RH5516, RH5518, RH5520, RH5522, RH5526, RH5528, RH5531): `rg -l TargetAttributeListShapeCodeFixProviderBase src` lists them all, and the split path is the one private static method, so RH5514 stands for the shared code-fix path.

## Not covered, and why
- Matrix: not written in this pass (intake reproduction only); runs after the skeptic if the lead continues the run.
- Other rules' surfaces: same `ApplySplitCodeFixAsync` call site (see above); RH5506 already checked by the lead.
- Lone CR documents: covered by existing `SplitFixIsWithheldForALineBreakInsideTheListInADocumentWhoseLineBreaksAreLoneCarriageReturns` (SHARED-ATTR-023 withholds the fix there).

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~SplitFixSettlesInOnePass|FullyQualifiedName~VerifyFormatterSplitsAListWithALineBreakBetweenItsAttributesInOnePass|FullyQualifiedName~SplitFixIsOfferedForALineBreakBetweenTwoAttributes"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5514MethodAttributeListsMustFollowShapeRules"
```
Both green on this head (11 and 76 tests).

## Follow-up candidates
_None._
