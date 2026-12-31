Role: implementer
Commit: 4126be3b
Verdict: tests pass

Repair round 3, finding 5 of `33-auditor.md` as decisions 25 to 27 settle it. Both items needed only a cheap syntactic check. The prompt named the audit's suggested change without asking for it; the check is derived from SHARED-USING-009 and comes to the same condition.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/UsingDirectiveOrderingSafety.cs` | `CanSafelyReorder` also answers `false` when the trailing trivia of a token of the block holds a preprocessor directive. The two branches for the leading trivia became one condition, because the method otherwise exceeds the complexity limit of RH2009. Summary extended | SHARED-USING-009 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTriviaBoundaryRewriter.cs` | `StartsMemberHeaderElementOrSwitchSection` counts every using directive; the exception, its call of `GetUsings`, and its sentence in the summary are gone | FMT-BLANK-011, FMT-BLANK-026 |
| `src/Reihitsu.Formatter/Pipeline/UsingDirectives/Rewriter/UsingDirectiveOrderingRewriter.cs` | Comment only: the summary of `SeparateDirectivesSharingALine` said that leading trivia holds every preprocessor directive | FMT-USING-004 |

## Policy owners

- `rg -n "CanSafelyReorder" src -g '*.cs'`: one owner, `UsingDirectiveOrderingSafety`. The using phase, RH7207, and `UsingDirectiveCodeFixUtilities` (the fixes of RH7201 to RH7207) ask it, so none of them changed.
- `rg -n "HoldsSkippedText" src -g '*.cs'`: `GapSeparationPoints.HoldsSkippedText` stays the owner for these gaps. The method of the same name in `TargetAttributePlacementCodeFixProviderBase` is on `main` and reads other gaps.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 23 files changed, 1284 insertions(+), 410 deletions(-). This round: 3 files changed, 13 insertions(+), 17 deletions(-). No new type.

## Deleted special cases

_N/A._ No shape is declared unsupported. The exception of decisions 17, 21, and 23 is deleted, as decision 26 asks.

## Tests run

Debug. Before the change, 72 of 649 formatter, 19 of 660 analyzer, and 4 of 70 core cases failed, as handed over. On the final code:

- `--project core`, filter `~UsingDirectiveOrderingSafetyTests`: 70 passed.
- `--project formatter`, filter `~BlankLine|~UsingDirective|~HeaderElementLineStart`: 1931 passed.
- `--project analyzer`, filter `~RH720|~Formatting.RH505|~RH5020|~RH8303`: 1802 passed.
- `--project architecture`: 375 passed.

A disposable program outside the repository, deleted afterwards, formatted random headers without a syntax error twice, on this code and, where the second pass changed something, on `main` (`368f1a38`). LF and CRLF; a file, both namespace forms, extern alias directives, file attribute lists. Two runs, 218,786 files, 107,627 with skipped text, 95,524 with a directive in the trailing trivia of a using block:

- **Second pass here, stable on `main`: none.** Three files need two passes, on `main` too. The two that were read are the registered `///` comment that leaves the line of skipped text. Without skipped text, none needs two.
- **Order:** no using directive moved in a block with such a directive.
- **Text:** in the second run, 770 of these blocks lost text. The 20 shortest were read, and in all of them the region phase writes the text behind an `#endregion` anew, which this repair does not touch. The other 750 were not read.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

- **An empty type loses its braces above a disabled `;` when skipped text stands below it**, the same on `main` (run on both). `EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsBracesForSemicolon` states the same premise as finding 5: the closing brace's trailing trivia "never holds disabled text". `class C { }` / `#if NEVER` / `;` / `#endif` / `#pragma foo` / `)` / `class D { }` becomes `class C;` / …; without `#pragma foo` and `)`, the braces stay. It damages user code: in a build with `NEVER` defined, the input compiles and the output does not (CS8805, CS8937; `scripts/compile-fixture.sh` on that build's text). No corpus hit known; the corpus was not searched. The comment there was left unchanged, because correcting it alone would describe a defect. It is outside the components of this run.
