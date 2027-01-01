Role: implementer
Commit: ed68058
Verdict: tests pass

No prompt or handover carried a fix I had to ignore.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.cs` | New analyzer. A row is judged from the initializer around it, which knows the element behind the row, so no neighbour is searched for | RH5310-001 to RH5310-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider.cs` | New fix, built like the RH5305 fix: `FormatAroundPartsAsync`, `MisplacedCommentUtilities`, `FindUnsupportedSyntax`, `DocumentOrderFixAllProvider` | RH5310-005, RH5310-006 |
| `src/Reihitsu.Analyzer/Core/ArrayInitializerUtilities.cs` | New: what a row is, and when an initializer spans several lines; used by the analyzer and the fix | RH5310-003, RH5310-005 |
| `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | `StartsLine` extracted from `StartsLineInColumn`, which now calls it; no behavior change for RH5207, RH5305, RH5306, RH5309 | RH5310-001, RH5310-002 (SHARED-COMMENT-011, SHARED-COMMENT-012) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ArrayInitializerBraceLineBreakRewriter.cs` | Private `HoldsLineBreak` removed; `LineEndingUtilities.ContainsLineTerminator` used instead | FMT-BREAK-046, decision 3 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, package `README.MD`, `.editorconfig`, `Reihitsu.sln` | Texts of `01-spec-author.md`, README row, severity, rule page entry | new rule |

An initializer with a missing brace (unfinished code) is not reported, and neither are its rows; the spec does not decide it, and the formatter skips it too.

## Policy owners
- Line terminators, `rg "'.r'" src`: `LineEndingUtilities.IsLineTerminator`. The copy in the array rewriter is gone; see *Follow-up candidates* for one in `PrecheckPhase`.
- "Starts its line" with comments, `rg IsBehindMultiLineCommentTail src`: now `CommentPositionUtilities.StartsLine`; RH5201 asks for the tail alone, which is another question.
- Array initializer kinds, `rg ArrayInitializerExpression src`: the formatter's `ObjectInitializerContributor` has its own one-line row check and its rewriter its own multi-line check. The latter reads tokens of a detached tree, the analyzer reads the line table; both use the same five terminators.

## Production diff size
` 9 files changed, 357 insertions(+), 21 deletions(-)`; new types: the analyzer, the code-fix provider, `ArrayInitializerUtilities`.

## Deleted special cases
_N/A._

## Tests run
All in Debug.

- Before the change, `--project formatter --filter "FullyQualifiedName~ArrayInitializerBrace"`: 5 failed, 74 passed, the five of `05-test-implementer.md`. The analyzer and architecture projects were not built before the change, because the two types did not exist.
- Same command after: 79 passed.
- `--project analyzer --filter "FullyQualifiedName~RH5310"`: 112 passed.
- `--project cost --filter "FullyQualifiedName~RH5310|FullyQualifiedName~WrappedListAnalysisCost"`: 16 passed.
- `--project architecture`: 375 passed.
- `--project analyzer` with the self-hosting, package metadata, and resource tests, all RH530x, and RH5201: 1690 passed.
- `--project analyzer --filter "FullyQualifiedName~RH5207"`: 94 passed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
- Cleanup for the deferred register: `PrecheckPhase.VisitGapTrivia` tests only `\r` and `\n` for a line break in a gap, a private copy of `LineEndingUtilities.ContainsLineTerminator`. No damage found: with U+2028 behind a comment, the gap of a cast is still refused, and `N( // c⏎y)` is laid out with the comment kept. No corpus hit searched for. Outside the components of this run.
