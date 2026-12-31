Role: implementer
Commit: 94b66b03
Verdict: tests pass

Repair round 1, decisions 14 and 15. Both needed only a cheap syntactic check.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTriviaBoundaryRewriter.cs` | `EnsureBlankLineBeforeFirstComment` inserts nothing when the gap holds skipped text (`GapSeparationPoints.HoldsSkippedText`) and the token starts a member, a header element, or a switch section (new private `StartsMemberHeaderElementOrSwitchSection`) | FMT-BLANK-026, FMT-BLANK-011 |
| `src/Reihitsu.Analyzer/Base/HeaderElementBlankLineAnalyzerBase.cs` | `HasSyntaxError` reads the errors of the `namespace` keyword, the name, and the `;` of a head instead of those of the whole namespace, which hold its members' errors too | SHARED-HEADER-006 |

Why the old output depended on what else the gap held: everything above the skipped text, directives and comments included, is trivia inside the skipped text's own token, so the blank-line phase does not see it.

The check stops at the gaps the specs name. Gaps in front of a statement, between two top-level statements, and between two enum members are unchanged: FMT-BLANK-021 leaves the last two out of its members, and the statement gaps are the follow-up candidate of `18-spec-author.md`.

## Policy owners

- `rg -n "HoldsSkippedText" src`: `GapSeparationPoints.HoldsSkippedText` stays the one owner for these gaps; the rewriter calls it. `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText` answers another question (`15-implementer.md`).
- Which element a token starts: `DocumentingCommentUtilities.GetDeclarationStartingWith` is the nearest helper, but it answers for documentable declarations only (enum members in; namespaces, header elements, and switch sections out), so it was not reused. The walk up the parents follows its pattern.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 21 files changed, 1266 insertions(+), 398 deletions(-). This round: 2 files changed, 50 insertions(+), 4 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug, on the final code. Before the change, 17 of 89 cases of `SkippedTextBlankLineTests` and 2 of 217 of RH5053 failed, as handed over.

- `--project formatter`, filter `~BlankLine|~UsingDirective|~HeaderElementLineStart`: 1832 passed.
- `--project analyzer`, filter `~Formatting.RH505|~RH5020|~RH8303`: 1040 passed.
- `--project architecture`: 375 passed.

A disposable program outside the repository, deleted afterwards:

- Old and new error reading on 268,465 random namespace heads whose gap holds no skipped text, C# 9 and preview: they differ on 7,918, and every error no longer counted is CS1031 located directly behind the `;`, the case of decision 14.
- The formatter before and after this change on random gaps, 62,775 files with skipped text and no syntax error: 4,448 outputs differ, each only by blank lines left out. No statement gap and no file without skipped text changes, and no second pass changes anything.

## Disputed tests or scope

No test is disputed. One reading for the lead:

- **Between two using directives, a comment below skipped text still gets its blank line**, as on `main`: `using System;` / `#pragma foo` / `)` / `// c` / `using System.Text;`. The using phase writes it, not FMT-BLANK-011's code (run on that phase alone). By FMT-BLANK-011's wording, "in front of a header element", the gap is covered; FMT-BLANK-026 says "in these gaps", and it asks for no blank line between two using directives. Between two extern alias directives the comment now gets none in either case. No test pins either gap. If this gap is meant too, the using phase needs the check as well; otherwise the wording of FMT-BLANK-011 needs narrowing.

## Architecture findings

_None._

## Follow-up candidates

- **Two or more blank lines above skipped text are not reduced to one:** `using System;` / (blank) / (blank) / `// c` / `#pragma foo` / `)` / `class C;` keeps both; `main` does the same (run). They stand inside the skipped text's token, as explained above, which likely also explains the `#region` candidate of `18-spec-author.md`. No code damaged, no corpus hit known. Mark: `register`, with that entry.
