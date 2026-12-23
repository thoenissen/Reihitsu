Role: implementer
Commit: 2d09472fb28ddc14e691844a6ce46081621061fb
Verdict: tests pass

No prompt or handover carried an intended fix that I used. Decisions 2 and 8 of `00-lead.md` were followed as structure decisions.

F2 is **not** closed by this change: `a++; /** d */ // b`, a blank line, `}` keeps its blank line after `scripts/format.sh`, and RH5024 reports it (LF and CRLF). No code was added for it.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/TokenGapAnalysis.cs` | New `TryFindOpeningBraceLineEnd`: the one decision whether an opening brace ends its line and where the line directly below starts, read from the brace's trailing and the next token's leading trivia | SHARED-BLANK-010 |
| `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs` | `GetLineIndicesEndingWithToken`, whose callers all asked for `{`, replaced by `GetOpeningBraceLineEndIndices`, which maps that decision to line numbers | SHARED-BLANK-010 |
| `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs` | `RemoveDirectiveLines` reads the shared decision; private `IsLastTokenOfLine` deleted; the exemption's parameter renamed and described anew | SHARED-FIX-007, SHARED-BLANK-005 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer.cs` | Reads the shared decision | RH5022-001, RH5022-003, RH5022-004 |
| `src/Reihitsu.Analyzer/Base/RegionDirectiveBlankLineAnalyzerBase.cs`, `src/Reihitsu.Analyzer.CodeFixes/Base/RegionDirectiveBlankLineCodeFixProviderBase.cs` | Read the shared decision | RH5031-001, RH5031-003 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs` | The insertion in front of a region directive is exempt exactly where the directive starts the line directly below the brace | SHARED-BLANK-005, FMT-BLANK-010 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTokenCleanupRewriter.cs` | `RemoveBlankLinesBelowOpeningBrace` replaces `RemoveLeadingBlankLines` and the case distinction in `VisitToken`; it removes the run that starts on the line directly below the brace | FMT-BLANK-007 |
| `src/Reihitsu.Formatter/Data/PrecedingTokenFacts.cs` | `HasTrailingComment` deleted; its only reader is gone | none |

## Policy owners

- Line directly below an opening brace: `rg -n 'TryFindOpeningBraceLineEnd|GetOpeningBraceLineEndIndices' src` finds the one owner, `TokenGapAnalysis.TryFindOpeningBraceLineEnd`, its line-number form, and its readers: RH5022, the region-directive analyzer base, its code-fix base, `RemoveDirectiveLines`, and, from the trivia, `BlankLineEditor` and `BlankLineTokenCleanupRewriter`. `rg -n 'GetLineIndicesEndingWithToken|HasTrailingComment|IsLastTokenOfLine' src sdd/specs` finds nothing.
- Blank line in front of a region directive: `rg -n 'IsMissingRequiredBlankLineBefore' src` finds the one Core owner, unchanged in its place.

## Production diff size

9 files changed, 132 insertions(+), 116 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug, on the committed production code:

- `scripts/test.sh --project analyzer --filter` with the test implementer's classes and RH5032: 546 passed, 0 failed (before the change, without RH5032: 82 of 530 failed, as handed over).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLine"`: 1049 passed, 0 failed. The filter matches the namespace `Regression.BlankLines`, so it includes the handed-over classes (before the change, in the test implementer's filter: 26 of 172 failed, as handed over).
- `scripts/test.sh --project core --filter "FullyQualifiedName~TokenGapAnalysis|FullyQualifiedName~FormattingTextAnalysis|FullyQualifiedName~Region"`: 68 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- `scripts/build.sh --configuration Debug`: 0 warnings. `scripts/format.sh` changes none of the 9 files.

Runs outside the tests, through `scripts/format.sh`, second pass stable, RH5022 and RH5031 silent on the result:

- `{ /// a`, `/// b`, two blank lines, `#region R` in a type without members: one blank line stays above the directive.
- `{ /** a */ /* b⏎ c */ /// d` in front of blank lines and a field: the `///` comment moves to its own line, and no blank line stays.

A search of `src/` for a comment behind `{` followed by a blank line finds no file, so the wider RH5022 should report nothing new there. The Release build was not run.

## Disputed tests or scope

- `Reihitsu.Core` gains one public member, `TokenGapAnalysis.TryFindOpeningBraceLineEnd`, and one is replaced (`GetLineIndicesEndingWithToken` by `GetOpeningBraceLineEndIndices`). No direct Core test covers them; `06-test-implementer.md` names this under *Not covered*. All readers are tested.
- RH5032 shares the analyzer base and computes the brace lines without using them, as before.

## Architecture findings

_None._ Decisions 2 and 8 are carried out.

## Follow-up candidates

_None_ beyond F2, which stays a candidate for the deferred register.
