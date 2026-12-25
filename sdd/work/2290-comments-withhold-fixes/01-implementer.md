Role: implementer
Commit: 5d54ef3
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs` | `GetDiagnosticsWithoutCommentLineChangeAsync` gets the action of a diagnostic from the new private method `GetFirstActionAsync`, which registers the fixes into a list and returns the first one or `null`, and tests it for `null` instead of testing `actions.Count == 0`. No behavior change: the same registration, the same first action, and a diagnostic without a fix still stays. | SHARED-FIX-017 |

### Proof for S2583

The pinned `SonarAnalyzer.CSharp` 10.38.0.16364 cannot report S2583: its assembly does not contain the rule. The check ran in a throwaway copy outside the repository with version 9.32.0.97167, which still has the symbolic-execution engine, and with S2583, S2589, S4158, S2259, S3949, and S3655 set to `warning`. Both runs built `Reihitsu.Analyzer.CodeFixes` and its dependencies in Release with `--no-incremental`:

| Code | Warnings | In `ReihitsuCodeFixProviderBase.cs` |
|---|---|---|
| Before | 11 | S2583 at (315,17), "Change this condition so that it does not always evaluate to 'True'. Some code paths are unreachable.", the finding of SonarCloud |
| After | 10 | none |

The diff of the two warning lists is exactly the S2583 line. The other 10 warnings are in other files and the same in both runs.

Limits: SonarCloud runs a newer engine than 9.32, which was not run here. It gave the same finding at the same place, but only CI proves the gate.

Other places of this branch with the same pattern: `RegisterCodeFixesAsync` in the same file also fills a list (`registrations`) through a callback, but only enumerates it and tests no condition on it. Neither SonarCloud nor the run above (S4158, enumerating an empty collection, included) reports it, so it is unchanged. The branch adds no other `CodeFixContext` callback.

## Policy owners
`rg "new CodeFixContext\(" src`: `ReihitsuCodeFixProviderBase` (twice), `DocumentOrderFixAllProvider.GetFirstMatchingActionAsync`, and `FixtureRunner` in the tooling. `GetFirstMatchingActionAsync` has the same shape but is no reusable owner here: it goes through the public `RegisterCodeFixesAsync`, which already withholds fixes, and selects by equivalence key.

## Production diff size
Run:  11 files changed, 794 insertions(+), 122 deletions(-). This round: 1 file changed, 22 insertions(+), 8 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter ...` over the tests of RH3002, RH7101, RH7303, RH7310, RH8205, the attribute-list shape rules (all with a per-diagnostic Fix All), `TargetAttributeListShape`, and the comment-line tests of RH5103 and RH3208: 1909 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~CommentOnChangedLineCheckCostTests"`: 4 passed, 0 failed (all in the analyzer tests; the formatter project has no match).
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
