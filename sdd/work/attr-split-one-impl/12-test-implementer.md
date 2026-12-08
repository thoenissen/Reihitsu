Role: test implementer
Commit: b4d8f30
Verdict: tests written

Repair round 1, second pass. The worklist is decision 10 in `00-lead.md`: the two outside-edge rows that `11-implementer.md` left untested. My prompt named only these inputs and pointed me to the spec. It carried no intended fix or verdict. Expected values come from SHARED-ATTR-025 ("A syntax error outside the list ... does not withhold the fix, which is then offered as SHARED-ATTR-017 states") and from SHARED-ATTR-017 (what follows the list on its line stays behind the last list, and what stands in front of it stays in front of the first). No observed output violates a requirement, so I have no findings.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5514…AnalyzerTests.SplitFixIsOfferedForAListWithATokenSkippedBehindItsClosingBracket`: `[method: A, B])`, `[method: A, B] )`, `[method: A, B] ) ;`, each followed by `void M()` on the next line, × LF/CRLF. Results: `[method: A]` ⏎ `[method: B])`, `… [method: B] )`, `… [method: B] ) ;` | SHARED-ATTR-017, SHARED-ATTR-025 | Premise asserts: the `]` trailing trivia holds `SkippedTokensTrivia`, and the list's `ContainsDiagnostics` is true. Then `Verify` with `CompilerDiagnostics.None` (exact span, fix, Fix All), plus `ApplyCodeFixAsync` compared on the raw text | pass |
| `RH5514…AnalyzerTests.SplitFixIsOfferedForAListBehindAMalformedDocumentationComment`: `/// <summary>M</sum>` and `/** <summary>M</sum> */` in front of `[A, B]`, × LF/CRLF, under `DocumentationMode.Diagnose`. The comment stays in front of `[A]` ⏎ `[B]` | SHARED-ATTR-017, SHARED-ATTR-025 | Premise assert: under Diagnose, the list's `ContainsDiagnostics` is true. Then the existing `VerifySplitFixInDocumentationMode(…, DocumentationMode.Diagnose, …)` | pass |

Both tests sit on the outside edge of the condition `HoldsSyntaxError`. In each one, the premise assert shows that the error is visible through the list's `ContainsDiagnostics`, so a guard on the untrimmed list would withhold the fix. To prove this, I temporarily replaced line 164 of `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` with a plain `attributeList.ContainsDiagnostics`. All 10 new rows then failed. I restored the file with `git checkout`, and nothing in production is changed or committed. On the real head all 10 pass, and so do the RH5514 class (149) and the architecture tests (282).

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `[method: A, B] )` and similar, a skipped token behind `]` | LF, CRLF | code fix RH5514 | fix offered | as SHARED-ATTR-017 states |
| Malformed `///` and `/** */` doc comment in front of the list, Diagnose mode | LF, CRLF | code fix RH5514 | fix offered | as SHARED-ATTR-017 states |
| `[A, B] )` without a target specifier, and likewise with `]`, `;`, `,` behind the list (probe, not kept as a test) | LF | analyzer RH5514 | not reported | The parser makes the list an `IncompleteMember` of its own, and the method follows as a separate member. Without a `method:` specifier the list has no method target, so RH5514 is out of scope. This is no finding against SHARED-ATTR-025, which applies only where the diagnostic is reported. |

## Not covered, and why
- A skipped token in the leading trivia of `[`: `09-spec-author.md` and `11-implementer.md` both probed `) [A, B]` and found the token attaches to the preceding token, not to the list. That shape cannot reach the list's leading trivia, so there is no test.
- Unspecified lists with a skipped token behind `]`: not reported by RH5514 (see *Scenarios*), so no fix path exists to test.
- Other split-mode rules: same shared base, as `10-test-implementer.md` argues (`rg -l "TargetAttributeListShapeCodeFixProviderBase" src/Reihitsu.Analyzer.CodeFixes`).
- Failure classes: FC-003 now has both sides of the trimmed-trivia condition. The rest is as stated in `10-test-implementer.md`.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~SplitFixIsOfferedForAListWithATokenSkippedBehindItsClosingBracket|FullyQualifiedName~SplitFixIsOfferedForAListBehindAMalformedDocumentationComment"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._
