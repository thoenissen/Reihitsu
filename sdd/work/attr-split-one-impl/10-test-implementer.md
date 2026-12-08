Role: test implementer
Commit: 4902f71
Verdict: reproduced

Repair round 1. The worklist is decision 9 in `00-lead.md` (finding #1 of `08-auditor.md`). My prompt named the lead's decision: withhold the split fix when the reported list holds a syntax error. That is the decision I test, not a hoped-for verdict. Expected values come from SHARED-ATTR-025 (commit `4902f71`) and its examples, and from SHARED-ATTR-017 for the side where the fix is kept.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5514…AnalyzerTests.SplitFixIsWithheldForASyntaxErrorInsideTheList`: 7 shapes × LF/CRLF. The shapes are a missing `]` before the method on its line (`[A, B void M()`); the same behind a specifier (`[method: A, B void M()`); the same behind an argument list (`[A(1), B(2) void M()`); a missing `]` before a line break; a missing attribute between two commas (`[A,, B]`); an error inside an argument list (`[A(1 +), B]`); a skipped token (`[A, B ) ]`) | SHARED-ATTR-025 | new `VerifySplitFixIsWithheldForASyntaxErrorInTheList`: asserts that the first list's `ContainsDiagnostics` is true, then `VerifyNoCodeFixIsOffered` with `CompilerDiagnostics.None` (the RH5514 span is still checked exactly) | fail: a fix is offered (all 14 rows) |
| `RH5506…AnalyzerTests.SplitFixIsWithheldForAListWhoseClosingBracketIsMissingInFrontOfTheClass` (LF, CRLF), `[A, B class D` | SHARED-ATTR-025 | premise assert plus `VerifyNoCodeFixIsOffered` with `CompilerDiagnostics.None` | fail: a fix is offered |
| `RH5514…AnalyzerTests.SplitFixIsOfferedForAListWithoutASyntaxErrorInAFileWithOne`: an error in the method's own parameter list (`void M(int)`, the counter-side example of SHARED-ATTR-025), and an unclosed `void N(` in another method; × LF/CRLF | SHARED-ATTR-017, SHARED-ATTR-025 | asserts that the file has a syntax error and the list has none, then `ApplyCodeFixAsync` compared on the raw text to `[A]` ⏎ `[B]` | pass |
| `RH5514…AnalyzerTests.SplitFixIsOfferedForAListWithATrailingComma`: `[A, B, ]`, `[A, B,]`, `[method: A, B, ]` × LF/CRLF, giving `[A]`/`[B]` and `[method: A]`/`[method: B]` | SHARED-ATTR-017 | `VerifySplitFix` (verifier with compiler errors on, so the input is proven to parse cleanly; Fix All; raw sequential apply) | pass |

Test-only additions: the constant `OptionalArgumentAttributeDeclarations` (`A(int x = 0)` and `B(int x = 0)`, so the only error in each input is the syntax error under test), the helper above, and `using Microsoft.CodeAnalysis.Testing;` in the RH5514 class.

Run on head `4902f71` (production code unchanged since `89dfb95`): the 16 withheld rows fail with `No code fix may be offered for the diagnostic at …`, which is the finding's own difference. The 10 kept-fix rows pass. All other tests in the RH5514 and RH5506 classes pass (177 total, 161 passed before this retag run). Architecture tests: 282 passed, including `EveryRequirementOfAnEnforcedSpecIsCovered`, now that SHARED-ATTR-025 is tagged.

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `[A, B void M()` (auditor counterexample, PR-introduced) | LF, CRLF | code fix RH5514 | reproduced | fix offered (auditor: writes `[Bvoid M()`) vs no fix |
| `[method: A, B void M()` | LF, CRLF | code fix RH5514 | reproduced | fix offered vs no fix |
| `[A(1), B(2) void M()` (behind `)`) | LF, CRLF | code fix RH5514 | reproduced | fix offered vs no fix |
| `[A, B class D` | LF, CRLF | code fix RH5506 (another split-mode rule on the same base) | reproduced | fix offered vs no fix |
| `[A, B` ⏎ `void M()` (broken on base too: the line is joined) | LF, CRLF | code fix RH5514 | reproduced | fix offered vs no fix |
| `[A,, B]` (broken on base too: writes `[]`) | LF, CRLF | code fix RH5514 | reproduced | fix offered vs no fix |
| `[A(1 +), B]`, `[A, B ) ]` (SHARED-ATTR-025 examples) | LF, CRLF | code fix RH5514 | reproduced | fix offered vs no fix |
| Formatter on any of these | — | formatter | not reachable | FMT-PIPE-005 leaves a tree with a syntax error unchanged (auditor; SHARED-ATTR-025 `Why:`) |

The reported span of a list whose `]` is missing ends at the missing token: behind `B`'s trailing space, or behind the line break when the list ends its line (`{|RH5514:[A, B⏎|}    void M()`). The markup pins that span, as the spec example does.

## Not covered, and why
- Fix All over a document that mixes a list with a syntax error and a valid list: Fix All collects the same per-diagnostic registration (`TargetAttributeListShapeCodeFixProviderBase`). `VerifySplitFix`'s Fix All also runs on documents with compiler errors switched on, so such a mix cannot be tested through the verifier without disabling compiler diagnostics. I left it out because the guard sits in the per-list check the auditor names, `TryGetFixableAttributeList`. If the implementer puts the guard elsewhere, the auditor should ask for this test.
- Other split-mode rules beyond RH5514/RH5506 (RH5502 … RH5531): they share `TargetAttributeListShapeCodeFixProviderBase`. `rg -l "TargetAttributeListShapeCodeFixProviderBase" src/Reihitsu.Analyzer.CodeFixes` lists 17 files: the base and the 16 list-shape providers, which all derive from it, and the split path is the base's `ApplySplitCodeFixAsync`. One second rule (RH5506) checks that the guard is in the base.
- A skipped token in front of the list on its line (`) [A, B]`) attaches outside the list (`09-spec-author.md`, probed). That is the outside side of the boundary, and the `void N(` and `void M(int)` rows already cover it. No separate test.
- Failure classes: FC-006 and FC-001 are the finding itself (covered). FC-003 has both sides: an error inside the list versus an error in the declaration's parameter list and in another member. FC-017: the withheld rows check the exact RH5514 span, and the kept rows check exact text. The rest of the catalog is as dismissed in `04-test-implementer.md` and `08-auditor.md`, because this repair adds only a withholding condition.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~SplitFixIsWithheldForASyntaxErrorInsideTheList|FullyQualifiedName~SplitFixIsWithheldForAListWhoseClosingBracketIsMissing|FullyQualifiedName~SplitFixIsOfferedForAListW"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests|FullyQualifiedName~RH5506ClassAttributeListsMustFollowShapeRulesAnalyzerTests"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._
