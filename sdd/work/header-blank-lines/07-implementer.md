Role: implementer
Commit: 19fa77eb
Verdict: tests pass

The prompt carried no intended fix or hoped-for verdict. It pointed to answer 19 (one shared type in `Reihitsu.Core`), which is a decision of the run.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/GapSeparationPoints.cs` | New type: reads the lines of a gap and names the places of the missing blank lines. The code moved from `BlankLineEditor`; new are the start index behind the element's line and the two extra places behind a header element (a comment directly below it, a region directive below a line that ends what stands above it) | FMT-BLANK-026, SHARED-HEADER-001 |
| `BlankLineEditor.cs` | The moved code is gone; the editor inserts at the places the shared type names | FMT-BLANK-026 |
| `BlankLineMemberSpacingRewriter.cs` | One method for all four header elements; new gaps behind the last extern alias directive and the last file attribute list | FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-027, FMT-BLANK-028 |
| `BlankLinePhase.cs` | Summary only | – |
| `Analyzer/Core/HeaderElementGapUtilities.cs` | New: whether the blank line is missing, and where the fix inserts it; read by the rules and the fixes | SHARED-HEADER-001, SHARED-HEADER-002, SHARED-HEADER-005, SHARED-HEADER-007 |
| `Analyzer/Base/HeaderElementBlankLineAnalyzerBase.cs` | New: the element's span, the end of the scope, the syntax-error check | SHARED-HEADER-003, SHARED-HEADER-006 |
| `CodeFixes/Base/HeaderElementBlankLineCodeFixProviderBase.cs` | New: inserts the line breaks as text changes, without the formatter | SHARED-HEADER-004 |
| Four analyzers and four providers, RH5050 to RH5053 | New; each names only its element, or its title | RH5050-001 to RH5053-002 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln` | Entries of the four rules, texts as in the change doc's section 8 | – |
| `sdd/specs/shared/header-blank-lines.md`, `sdd/specs/formatter/blank-lines.md`, `sdd/specs/README.md`, `sdd/formatter-architecture.md` | Code owners, index rows, and the blank-line phase's row; no requirement text | – |

`GapSeparationPoints` is a code owner of `formatter/blank-lines.md` and not of `shared/header-blank-lines.md`: `EveryTypeIsCodeOwnerOfAtMostOneSpec` allows one spec per type, and the rule it implements is FMT-BLANK-026, which the shared spec names under *Uses*. The shared spec names the other three types.

## Policy owners

- `rg -n "RestoreKeyword|EndsWhatStandsAbove|FindMissingBlankLines|separation point" src --type cs -l`: `GapSeparationPoints` owns the decision; `HeaderElementGapUtilities`, `BlankLineEditor`, and `BlankLineMemberSpacingRewriter` call it; `OrderingMoveSafety` reads the keyword for another question.
- `rg -n "IsNonConditionalDirective|IsActiveDirective" src --type cs -l`: `GapSeparationPoints` only.
- Reused: `CommentLineUtilities.CountLeadingTriviaOnPreviousLine` (which comments belong to the element's line), `DocumentingCommentUtilities` (which comment documents), `TokenGapAnalysis` (blank lines), `LineEndingUtilities.DetectEndOfLine`.
- The blank line above a region directive in general stays with `RegionDirectiveBlankLineUtilities`, and the one above a comment with `BlankLineTriviaBoundaryRewriter`. Both run before the header gaps are read, so the two extra places change no formatter output (compared below).

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 19 files changed, 1180 insertions(+), 376 deletions(-)

| Project | Added | Removed |
|---|---|---|
| `Reihitsu.Core` | 400 | 0 |
| `Reihitsu.Formatter` | 77 | 376 |
| `Reihitsu.Analyzer` | 429 | 0 |
| `Reihitsu.Analyzer.CodeFixes` | 270 | 0 |

The rows are the implementer's commit; the package README's four rows are the spec author's. New types: `GapSeparationPoints`, `HeaderElementGapUtilities`, the two base classes, and the eight types of the rules.

## Deleted special cases

_N/A._

## Tests run

Debug, on the final code.

- Before the change, in a separate worktree: `--project formatter` with `ExternAliasDirectiveBlankLineTests`, `FileAttributeListBlankLineTests`, and `HeaderElementLineStartTests`: 86 of 117 fail. The other changed formatter classes were not run before the change. The analyzer tests did not compile before it, as the test implementer's handover says; that was not run again.
- `--project formatter`, the classes under `BlankLines`, the using-directive tests, and the other classes of the test handover's command: 1491 passed.
- `--project analyzer`, `.RH505`, `RH5114`, `RH550`, `AnalyzerResourcesTests`, `AnalyzerPackageMetadataTests`: 1198 passed.
- `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed.
- `--project cost --filter "FullyQualifiedName~RH5051"`: 4 passed.
- `--project architecture`: 375 passed.

Comparison outside the repository, 9520 generated files: gaps of up to three lines (comments, documentation, switching and restoring directives, active and inactive groups, region directives, blank lines) with six kinds of comment behind the element, in front of two kinds of next element. Three-line gaps cover only the extern alias directive and the head of a namespace, with two kinds of comment.

- Formatter before and after: no difference behind using directives (1056 files) and behind the head of a namespace (3704). A second pass changes nothing in any file.
- Formatted files, LF and CRLF: each rule, run on the files of its own element, reports nothing.
- RH5051 fix on the using-directive inputs (LF, 731 fixed files): formatting the fix result gives the same text as formatting the input.

The Release build, whose analyzers treat warnings as errors, was not run.

## Disputed tests or scope

No test is disputed. Scope, all within answers 5 and 19: `GapSeparationPoints` is a new public type in `Reihitsu.Core` that is also used for the gaps between members and in front of switch sections, because these read the same separation points.

## Architecture findings

_None._ The finding of `03-skeptic.md` is resolved: the formatter, the rules, and the fixes read one owner.

## Follow-up candidates

_None._
