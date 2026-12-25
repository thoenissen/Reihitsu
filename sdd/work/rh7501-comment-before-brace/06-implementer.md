Role: implementer
Commit: 3a7f835
Verdict: tests pass

A background note of unknown author that came with my prompt named an outcome for the fix. I did not use it; the change follows RH7501-004 and maintainer answer 1 in `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider.cs` | `CanMoveBreak` requires that the closing brace starts its line (`SyntaxTokenPositionUtilities.StartsLine`). This replaces the check that the `break` statement does not end on the brace's line: without a line end between the two, the brace does not start its line. The XML summaries of `CanMoveBreak` and `GetIndentationTrivia` state the condition | RH7501-004, SHARED-BLANK-008 |

## Policy owners
`rg -n 'StartsLine\(' src` and `rg -n 'IsNullOrWhiteSpace|char.IsWhiteSpace' src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core -g '*.cs'`:

- `SyntaxTokenPositionUtilities.StartsLine` in `Reihitsu.Core` is the owner of SHARED-BLANK-008 and is reused here unchanged.
- `AttributeTargetUtilities` has a private `StartsLine(SyntaxToken)`, and `FormattingTextAnalysisUtilities`, `RH3004`, and `RH5104` test the text in front of a position for whitespace. I saw these only in the search output and did not compare their behavior with the owner's.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`:  1 file changed, 8 insertions(+), 6 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7501"`: 214 run, 193 passed, 21 failed, the counts of `05-test-implementer.md`.
- After the change, the same command: 214 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
