Role: test implementer
Commit: 991ee74d82876487fe8db5d3ba0bb7dbed7ec1ad
Verdict: tests written

Correction for decision 5. No production code changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AnalyzerViolationReportTests.AnalyzerRowsMatchTheAnalyzersTheCompilerLoadsFromTheAnalyzerAssembly`: compares the compiler's analyzers with the rows and the exempted analyzers together, in both directions; summary and messages follow | none; escalation 6, decision 5 | new `AnalyzerSelfHostingTests.ExemptedAnalyzerNames`, which exposes `_exemptedAnalyzerNames` | pass |

The exemption stays stated once, in `_exemptedAnalyzerNames`. Any other analyzer without a row still fails: with `RH4106PrivateFieldCasingAnalyzer` temporarily filtered out of the rows, the test failed with "Analyzers the compiler loads but no row runs and no exemption names: RH4106PrivateFieldCasingAnalyzer". That edit was reverted before the full run.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- An analyzer someone adds to `_exemptedAnalyzerNames`: this test accepts it by design. `ExemptedAnalyzersStillReportViolationsOnOwnSourceCode` fails if the exemption is not needed.
- The direction "row or exemption without a compiler analyzer" was not made to fail in this pass.

## Commands
| Command | Result |
|---|---|
| `scripts/test.sh --project selfhosting` (unfiltered) | 7932 passed, 1 failed: `WorkingDocumentsDirectoryContainsNoFiles`, expected while `sdd/work/` exists |
| `scripts/test.sh --project architecture` | 368 passed, 0 failed |

`scripts/format.sh` over the two changed files: 0 formatted.

## Follow-up candidates
No new candidate. Additions to the follow-up in `00-lead.md`:

- Required: nothing further. With the RH2010 entry gone and `_exemptedAnalyzerNames` empty, the changed test demands a row for every analyzer again (by reading, not run).
- Optional, if the exemption mechanism goes as well: remove `_exemptedAnalyzerNames` and its filter in `AnalyzerNames`, `ExemptedAnalyzerNames`, and `ExemptedAnalyzersStillReportViolationsOnOwnSourceCode`, and restore the comparison with the rows alone, its summary, and its messages in `AnalyzerRowsMatchTheAnalyzersTheCompilerLoadsFromTheAnalyzerAssembly`. Leaving out the last part breaks the build, because that test reads `ExemptedAnalyzerNames`.
