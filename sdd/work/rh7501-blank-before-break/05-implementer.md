Role: implementer
Commit: 43dc7ff
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond pointing at decisions 2, 4, 7, and 8 of `00-lead.md`. The change follows RH7501-004 and the tests of 0896ce1.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider.cs` | New `SplitLeadingTrivia` splits the `break`'s leading trivia into lines (`SplitIntoLines`, line ends through `SyntaxTriviaUtilities.EndsLine`) and cuts at the last blank line (`TokenGapAnalysis.IsBlankLine`). The lines in front of the run of blank lines that ends there stay. `ApplyCodeFixAsync` puts them in front of the closing brace's leading trivia, as written. The run is dropped. The rest moves with the `break`. | RH7501-004 (blank lines, comment split); maintainer answers Q1, Q2 |
| same | `UpdateLeadingTriviaIndentation` reads a line end through `SyntaxTriviaUtilities.EndsLine` instead of `EndOfLineTrivia` only. A `break` behind a `///` line now lines up with `}`. | RH7501-004 (`///` alignment); decision 2 |
| same | `CanMoveBreak` gains the third condition. The fix is withheld when a comment that moves spans several lines (`SpansSeveralLines`, which ignores the line break ending a `///` trivia). Those are the comments on the moving lines and the comments inside or behind the `break` statement, but not the keyword's leading trivia that stays. The fix is also withheld when two moving lines in a row each hold a `///` line read as text (`HoldsConsecutiveDocumentationCommentLines`, `IsDocumentationCommentLine`), whatever the documentation mode. | RH7501-004 (multi-line condition); decisions 4, 7, 8 |
| same | XML summaries of `ApplyCodeFixAsync`, `CanMoveBreak`, and `UpdateLeadingTriviaIndentation` describe the new code (FC-031). | — |

## Policy owners

- Line end: `rg -n "static .*EndsLine" src` → `SyntaxTriviaUtilities.EndsLine` (Core). Reused in the split and in the indentation update (decision 2).
- Blank line: `rg -n "static .*IsBlankLine" src` → `TokenGapAnalysis.IsBlankLine(IReadOnlyList<SyntaxTrivia>)` (Core, the trivia-line owner, reused) and `FormattingTextAnalysisUtilities.IsBlankLine(SourceText, int)` (text-line form, not applicable to a trivia split).
- `///` line read as text: `rg -n '"///"' src` → `DocumentationAnalysisUtilities.IsDocumentationLine` (Analyzer, internal, visible to CodeFixes). Reused. `DocumentationCommentUtilities.DocumentationExterior` is only a constant. `RH8303…Analyzer` has a local `IndexOf`.
- Line terminator in text: `LineEndingUtilities.ContainsLineTerminator` / `IsLineTerminator` (Core). Reused in `SpansSeveralLines`. `SyntaxTokenPositionUtilities` (Core, line ~104) holds a similar inline check for `/* */` comments in leading trivia. It is scoped to a token's position and does not cover `///`, so I did not reuse it.
- Splitting trivia into lines: `rg -n "List<List<SyntaxTrivia>>" src` → a private loop in `Formatter/Pipeline/BlankLines/Rewriter/BlankLineCollapser.CollapseBlankLinesInTrivia` (formatter-internal, also uses `EndsLine` semantics). There is no shared owner. `SplitIntoLines` in the provider is a second private loop of about ten lines. See *Disputed tests or scope*.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 183 insertions(+), 12 deletions(-). No new type. New private methods: `HoldsConsecutiveDocumentationCommentLines`, `IsDocumentationCommentLine`, `SplitIntoLines`, `SplitLeadingTrivia`, `SpansSeveralLines`.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks|FullyQualifiedName~RuleDocumentation"` → Passed! Failed: 0, Passed: 95, Total: 95.
- `scripts/test.sh --configuration Debug --project analyzer` → Passed! Failed: 0, Passed: 14626, Total: 14626. This ran before the last edit, which swapped the private `///` text check for `DocumentationAnalysisUtilities.IsDocumentationLine`. The focused run above is after that edit.
- `scripts/test.sh --configuration Debug --project architecture` → Passed! Failed: 0, Passed: 282.
- `scripts/build.sh --configuration Debug` → 0 warnings, 0 errors. `scripts/format.sh` on the file → 0 changed.

## Disputed tests or scope

- Scope note, line splitting: `SplitIntoLines` is a private trivia-to-lines loop next to the formatter's `BlankLineCollapser` loop. Both read line ends through the Core owner (`EndsLine` / `EndsWithLineBreak`), so the line-end rule is not copied. Only the list-building loop is. Moving it to Core (`SyntaxTriviaUtilities`) would add a public member with two consumers. I left that to the lead.
- Adjacent-fix candidate (pre-existing, in the component I changed, untouched by this run): a `break` on the line where a multi-line comment behind the token in front of it ends (`A(); /* about` / `A */ break;`) gets the fix. The result joins `}` onto the comment's last line: `A */                 }`, then `break;` on the next line. I reproduced it with `scripts/apply-fix.sh RH7501` under LF and CRLF. The cause is that the `break`'s leading trivia is empty (Roslyn gives everything up to the `break` to the trailing trivia of `;`), so the closing brace keeps only its whitespace. RH7501-004 permits the shape ("a comment may" precede the `break` on its line). The likely fix is about 5 lines: insert a line break in front of the closing brace when the token in front of the `break` does not end its line. Alternatively, withhold the fix for this rare shape, which needs a spec clause.

## Architecture findings

_None._

## Follow-up candidates

_None_ beyond the adjacent-fix candidate above.
