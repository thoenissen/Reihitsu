Role: test implementer
Commit: f1f68e9
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decision 3, which this stage carries out. There is no bug to reproduce: the run deletes a dead pass-through method.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Core.Test.SyntaxIndentationUtilitiesTests.ComputeIndentLevelCountsInlineExplicitSwitchSectionBlock` (renamed from `ComputeStatementIndentLevelCounts…`; now calls `ComputeIndentLevel`) | FC-017 (no assertion lost); no requirement — Core is internal, untagged as before | direct call, `CoreSyntaxTestHelper.GetSingleNode` | Pass (5), unchanged input and expected value |
| `Reihitsu.Core.Test.SyntaxIndentationUtilitiesTests.ComputeIndentLevelCountsUnbracedEmbeddedAncestor` (renamed; now calls `ComputeIndentLevel`) | FC-017; no requirement | direct call | Pass (4), unchanged input and expected value |

Both tests pass on this head and keep passing after the implementer deletes `ComputeStatementIndentLevel`, since the tests no longer reference it. No test can fail before the change: a deletion of an unreferenced method has no red state, and the test file now compiles without the method.

## Scenarios (bug fix)
_N/A_ — no reported misbehavior; dead-code deletion (decision 3, `00-lead.md`).

## Not covered, and why
- New inputs: none needed. The skeptic listed no new candidate input; the two existing shapes are kept.
- Matrices for every change, formatter idempotency/CRLF, code-fix convergence, Fix All: not reached — no rewrite, formatter phase, or code fix changes. The formatter callers of `ComputeIndentLevel` (`ReihitsuFormatter.cs` lines 141, 575, 883) are untouched.
- FC-031 (stale crefs at `SyntaxIndentationUtilities.cs` lines 71 and 211): doc text, decision 4, the implementer's; the Release build (`TreatWarningsAsErrors`) decides whether a dangling cref is caught.
- Existing tests asserting changed outputs: `rg "ComputeStatementIndentLevel" tests` now finds nothing; no output changes.

## Commands
```shell
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.SyntaxIndentationUtilitiesTests"   # 15 passed
scripts/test.sh --project architecture                                                                              # 331 passed
```

## Follow-up candidates
_None._
