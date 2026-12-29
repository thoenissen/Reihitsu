Role: implementer
Commit: 7da4a6b
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | New `BeginsPartAtScopeLevel(SyntaxToken)` with its private helpers `IsScopeToken`, `IsScopePart`, and `IsFirstTokenBehindAttributeLists`, moved from the formatter (decision 6). `GetChildIndentLevel` reads a child's start only where the parent has a scope range (decision 9) | RH5204-001, FMT-INDENT-034 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5204…Analyzer.cs` | `StandsAtScopeLevel` replaces `ShouldAnalyzeToken`: the shared predicate, plus the attribute lists of the file. A comment at the end of the file is aligned to column 0. The skip of lines that hold a literal is deleted | RH5204-001, RH5204-002, RH5204-004 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/ContinuationLineContributor.cs` | Calls the shared predicate; keeps only its own difference, the `;` behind a closing brace (`IsKeptSemicolonBehindClosingBrace`) | FMT-INDENT-034, FMT-INDENT-040 |
| `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs` | `GetStringLineIndices` is private (decision 7); body unchanged | none |
| `src/Reihitsu.Core/TokenGapAnalysis.cs` | `StartsLineAtLeadingTriviaIndex` answers at once when a line break stands directly in front of the trivia; same result | FC-046, see *Disputed tests or scope* |

The code fix is unchanged; it reads the analyzer's map.

Two details of the move:

- **Braces.** The formatter's copy listed the brace owners; the shared predicate asks `IsIndentingScope`, as the analyzer did, so the list of brace scopes exists once. They differ only for a scope with a missing brace, which is a syntax error. The document entry points decline such input (FMT-PIPE-005); `FormatNode` does not check it, and I did not test it there.
- **Walk.** The predicate and the contributor compare `FullSpan.Start` instead of `SpanStart`, whose cost grows with the depth of the node. They differ only for a node that starts with a token without text; I know of no valid code with one.

## Policy owners
- `rg -n "IsScopePart|BeginsPartAtScopeLevel" src`: one owner, `SyntaxIndentationUtilities`; users are the analyzer and `ContinuationLineContributor`.
- `rg -l ElseClauseSyntax src`: the other files that name the clause are the statement-brace helpers, RH5037, RH5403, `ReihitsuFormatterHelpers`, and the playground. I judged them by file name and did not open them.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 5 files changed, 177 insertions(+), 129 deletions(-). No new type. One new public member, `BeginsPartAtScopeLevel` (decision 6).

## Deleted special cases
_N/A._

## Tests run
Before the change: the RH5204 filter gave 42 failed, 118 passed, as handed over. After it, in Debug:

| Command | Result |
|---|---|
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5204\|TestCategory=SHARED-BLANK-008\|TestCategory=SHARED-COMMENT-011\|FullyQualifiedName~RH7304"` | 264 passed, both cost tests included |
| `scripts/test.sh --project formatter --filter "TestCategory~FMT-INDENT\|FullyQualifiedName~Indentation\|TestCategory=SHARED-BLANK-008\|TestCategory=SHARED-COMMENT-011"` | 1286 passed |
| `scripts/test.sh --project core --filter "FullyQualifiedName~FormattingTextAnalysisUtilitiesTests\|FullyQualifiedName~SyntaxIndentation\|FullyQualifiedName~TokenGapAnalysis"` | 57 passed |
| `scripts/test.sh --project architecture` | 368 passed |

Formatter output, old against new: 700 repository files without raw strings, every line given a random indentation of 0 to 9 spaces, formatted with the CLI built before and after the change. All 700 were formatted and the results are byte-identical. RH5204 reports nothing on 200 of the formatted files (LF and CRLF). This does not cover raw strings (an earlier run did, on the files that still parsed, before the last two edits) or the node-level entry points.

`scripts/format.sh` on the five files changes nothing. No Release build was run.

## Disputed tests or scope
- **Fifth production file: `TokenGapAnalysis.cs`.** A run of comment lines took quadratic time, because every comment read the whole gap in front of it. `main` has this for comments above a token; reading the comments at the end of the file would have added a new path to it. `scripts/apply-fix.sh --diagnostics-only RH5204` (both line endings, start-up included) on 16,000 `//` lines behind the last brace: 44.6 s before the edit, 5.4 s after; above a class: 47.5 s and 7.2 s. The helper has other consumers. No test pins the cost of a comment run.
- **No direct test of `BeginsPartAtScopeLevel`** in `Reihitsu.Core.Test`; 05 left it out because the member did not exist. The analyzer and formatter tests cover it.

## Architecture findings
_None._ The finding of 03 is resolved by decision 6.

## Follow-up candidates
_None._
