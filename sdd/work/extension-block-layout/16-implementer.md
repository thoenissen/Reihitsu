Role: implementer
Commit: fcfea97
Verdict: tests pass

Repair round 2, for auditor finding 1 on thoenissen/Reihitsu#1636 (`13-auditor.md`), lead decision 11, requirement RH5110-006. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 11.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs` | `AnalyzeConstraintClauses` returns without a report when `CommentPositionUtilities.TryGetLineStartComment(declaration.GetFirstToken(), true, out _)` holds: a delimited comment in the first token's leading trivia, with only whitespace and further comments between it and the token, that starts its line, including a multi-line comment that starts an earlier line and ends on the token's line. The one guard sits in the shared method, so every registered owner kind gets it. The method's `<summary>` names RH5110-006 and why (FC-031). | RH5110-006 |

How the existing helper's condition matches the spec's: a comment in a token's leading trivia always follows the line break that ends the previous token's trailing trivia, so "a comment in the leading trivia with no line break before the token" and "a comment that starts the token's line, or starts an earlier line and ends on it" are the same set. A `//` comment cannot stand in front of a token on its line. A `///` comment carries its own line break and stops the walk, as does a directive or an end-of-line trivia. A comment in the previous token's trailing trivia (`{ /* c */ class`) is not in the leading trivia and is still reported, as RH5110-006 says.

## Policy owners
- `rg -n "TryGetLineStartComment|GetLineStartColumn" src`: the owner of "a comment starts the token's line" (SHARED-COMMENT-011) is `CommentPositionUtilities.TryGetLineStartComment`. Its callers are RH7304, RH5305, `InitializerLayoutAnalysisUtilities`, and `GetLineStartColumn` (RH5110's own `where`-column check, RH5201-adjacent rules RH5203, RH5205, RH5206, RH5302, RH5308). RH5201 has a private `GetLineStartColumn` that predates this run and is untouched. I reused the owner and added no copy.
- The formatter's line-start anchor is `LineStartIndex.TryGetLineStartColumn` (FMT-INDENT-017), unchanged. RH5110 does not predict it; it refuses the input class instead (decision 11).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 31 insertions(+), 12 deletions(-). This round: 1 file, 8 insertions(+), 3 deletions(-). No new type or member.

## Deleted special cases
_N/A._ No shape is declared unsupported.

## Tests run
All Debug. `scripts/format.sh` on the changed file: formatted 0 of 1.

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
```
Passed! Failed: 0, Passed: 123, Total: 123 (18 failed before the change, as `15-test-implementer.md` says).

Full projects:
- analyzer: Passed! Failed: 0, Passed: 13229, Total: 13229.
- formatter: Passed! Failed: 0, Passed: 7978, Total: 7978.
- architecture: Passed! Failed: 0, Passed: 282, Total: 282.

## Disputed tests or scope
_None._

## Architecture findings
_None new._ The column mismatch between RH5110-001 (anchored at the first token) and FMT-INDENT-017 (anchored at the line start) remains in the code for this input class by decision 11, which refuses the class rather than aligning the anchors.

## Follow-up candidates
_None._
