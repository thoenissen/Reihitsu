Role: implementer
Commit: b5d7c01d
Verdict: tests pass

Repair round 1: finding 1 of `10-auditor.md` and decision 13. The prompt named the audit's suggested change and said to derive the repair; it was derived from the requirements and the tests.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/GapSeparationPoints.cs` | `HoldsSkippedText` is the one check: skipped text among the top-level trivia of either side of the gap. Such a gap has no place for a blank line. The constructor takes the trailing trivia of the token in front and decides itself whether the gap starts a line, which its callers did before | FMT-BLANK-026, and through it FMT-BLANK-021, -023 to -025, -027, -028 |
| `BlankLineEditor.cs`, `BlankLineMemberSpacingRewriter.cs`, `BlankLineBreakSpacingRewriter.cs` | Hand over the token in front instead of whether it ends its line; the private `EndsLine` is gone | FMT-BLANK-026 |
| `Analyzer/Core/HeaderElementGapUtilities.cs` | A gap with skipped text misses no blank line, asked before the documentation check | SHARED-HEADER-006 |
| `Analyzer/Base/HeaderElementBlankLineAnalyzerBase.cs` | `HasSyntaxError` reads every error of the element instead of stopping at the first later one; the wrong comment is gone | SHARED-HEADER-006 |

The errors of a file-scoped namespace now include those of its members. They are read only when its blank line is missing, and a file that compiles holds one such namespace.

## Policy owners

- `rg -n "SkippedTokensTrivia|SkippedText" src`: `GapSeparationPoints.HoldsSkippedText` is the only owner for these gaps. `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText` asks about the gap around a moved attribute list (another question); `RH3001`, `DocumentationCommentCodeFixUtilities`, and `CommentBlockLines` read skipped text for others.
- `rg -n "new GapSeparationPoints" src`: `BlankLineEditor`, `BlankLineMemberSpacingRewriter`, `HeaderElementGapUtilities`; all read the same check.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 20 files changed, 1219 insertions(+), 397 deletions(-). This round: 6 files changed, 62 insertions(+), 44 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug, on the final code. Before the change, 47 of 52 formatter cases and 81 of 1142 analyzer cases failed, as the handovers say.

- `--project formatter`, `SkippedTextBlankLineTests` included, filter `~BlankLine|~UsingDirective|~HeaderElementLineStart`: 1795 passed.
- `--project analyzer`, filter `~Formatting.RH505|~Formatting.RH3202|~RH5114|~RH550`: 1544 passed.
- `--project cost --filter "FullyQualifiedName~RH5051"`: 4 passed.
- `--project architecture`: 375 passed.

A disposable program outside the repository, deleted afterwards, ran the four rules and the formatter on 1,200,000 random headers (LF and CRLF, documentation comments parsed or not):

- About 589,000 reports, none over a gap with skipped text.
- 13 reports with an error positioned in or behind the element, all of the kind under *Disputed tests or scope*.
- About 38,700 of the files hold skipped text and have no syntax error. A second formatter pass changes two of them, both listed under *Follow-up candidates*. After formatting, seven are still reported; the one traced is refused by the formatter as unsupported and so unchanged, and the other six have the same `#region` / `#endregion` shape.

## Disputed tests or scope

No test is disputed. One reading for the lead, unchanged by this round:

- `using System;` / `where` / `async` / `: x` / `class C;` is reported (RH5051). The compiler locates "Type expected" (CS1031) directly behind the `;`, so by position in the gap. The error belongs to a missing type name that starts the next element, and SHARED-HEADER-006 says an error inside the next element changes nothing. `[ "a"` as the next element behaves the same. No test pins it. If position should decide, the diagnostics of the missing tokens in front of the next token have to be read as well.

## Architecture findings

_None._

## Follow-up candidates

- **A `///` comment moved off the line of skipped text leaves a trailing blank, which only a second pass removes:** `namespace N;` / `#warning W` / `; /// <see cref="A B"/> extern alias Z;`. `main` does the same (run). The CLI reaches it; no user code is damaged; no corpus hit known. Mark: `register`.
- The using phase's two passes (`13-spec-author.md`) have a second input: `using System;` / `#pragma foo` / `) using X; [module: B]`. `main` does the same (run). It belongs to that entry.
