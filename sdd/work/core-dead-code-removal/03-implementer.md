Role: implementer
Commit: 43c6dd2
Verdict: #1475: tests pass; #1740: tests pass

My prompt named no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. The run has no failing test to see fail (02-test-implementer: no bug to reproduce; the handed-over tests are deletions and one retarget that already passed on the old tree). Step 1 therefore reduces to confirming that the tests no longer reference the members, which `rg 'OrderUsings\b|OrderSubset|ShiftContinuation' --glob '!sdd/work/**' .` shows (no matches after the change).

## thoenissen/Reihitsu#1475

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | Deleted the public `ShiftContinuationExteriorMarkers` and its XML summary. Its private helpers `RewriteContinuationExteriorMarkers` and `CreateExteriorTrivia` stay; `AlignContinuationExteriorMarkers` still calls both. No remaining comment names the shift | — (no spec covers the member) |

### Policy owners
No policy is touched: the deletion removes an uncalled entry point; the continuation-marker rewrite keeps its one owner, `RewriteContinuationExteriorMarkers`. `rg -n 'ShiftContinuation' --glob '!sdd/work/**' .` finds nothing.

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None_ beyond those in 00-lead.

## thoenissen/Reihitsu#1740

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/UsingDirectiveOrderingUtilities.cs` | Deleted the public `OrderUsings` and the private `OrderSubset`, whose only caller it was, with their XML summaries and `OrderSubset`'s inline trivia comment (FC-031). Every `using` directive of the file stays in use (`Microsoft.CodeAnalysis.CSharp` still supplies `SyntaxKind` and `IsKind`) | — (no spec covers the member) |

### Policy owners
- Canonical using order: `rg -n 'ComputeCanonicalOrder' src` — owner `UsingDirectiveOrderingUtilities.ComputeCanonicalOrder`, called by the RH7207 analyzer and the formatter's `UsingGrouping`; unchanged.
- Trivia that travels when directives are reordered: owned by the formatter's `UsingDirectiveOrderingPhase`. `OrderSubset`'s positional leading-trivia reassignment was a second, unreached statement of it; it is gone. `rg -n 'OrderSubset|OrderUsings\b' --glob '!sdd/work/**' .` finds nothing.

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None_ beyond those in 00-lead.

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 74 deletions(-). No new type, no new public member.

### Tests run
```shell
scripts/format.sh src/Reihitsu.Core/UsingDirectiveOrderingUtilities.cs src/Reihitsu.Core/DocumentationCommentUtilities.cs
# Formatted 0 of 2 file(s).
scripts/build.sh --configuration Debug
# Build succeeded. 0 Warning(s) 0 Error(s)   (whole solution, so every project compiling against Core still builds)
scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.UsingDirectiveOrderingUtilitiesTests|FullyQualifiedName~Reihitsu.Core.Test.DocumentationCommentUtilitiesTests"
# Passed! - Failed: 0, Passed: 79, Skipped: 0, Total: 79
scripts/test.sh --configuration Debug --project core
# Passed! - Failed: 0, Passed: 1006, Skipped: 0, Total: 1006
```
