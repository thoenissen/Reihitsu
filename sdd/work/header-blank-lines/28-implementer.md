Role: implementer
Commit: f03f6ee8
Verdict: tests pass

Repair round 2, findings 2 and 3 of `25-auditor.md` as decisions 20 and 21 settle them. Both needed only a cheap syntactic check. The change for finding 2 is the check the audit suggests; its assumption was checked separately (below).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/HeaderElementGapUtilities.cs` | `IsBlankLineMissing` misses nothing when the element's last token and the next token with text are not adjacent, because a token without text then holds skipped text between them. The four rules and their fixes share it | SHARED-HEADER-006 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTriviaBoundaryRewriter.cs` | `StartsMemberHeaderElementOrSwitchSection` counts a using directive only when it is the first of its block | FMT-BLANK-011, FMT-BLANK-026 |

A using directive formatted as a root without a parent does not count either, so it is laid out as on `main`.

## Policy owners

- `rg -n "HoldsSkippedText|HeaderElementGapUtilities" src`: `GapSeparationPoints.HoldsSkippedText` stays the owner for the trivia of the two outer tokens, and `IsBlankLineMissing` is the one method the rules and the fixes ask. The new check stands there and not in `GapSeparationPoints`, which receives trivia lists and no tokens.
- The usings of a block: `UsingDirectiveOrderingUtilities.GetUsings`, reused.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 21 files changed, 1276 insertions(+), 398 deletions(-). This round: 2 files changed, 13 insertions(+), 3 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug. Before the change, 54 of 958 cases of RH5050 to RH5053 and 32 of 138 of `SkippedTextBlankLineTests` failed, as handed over. On the final code:

- `--project analyzer`, filter `~Formatting.RH505|~RH5020|~RH8303`: 1139 passed.
- `--project formatter`, filter `~BlankLine|~UsingDirective|~HeaderElementLineStart`: 1881 passed.
- `--project architecture`: 375 passed.

A disposable program outside the repository, deleted afterwards:

- **Text between the two tokens is always skipped text:** in about 1,389,000 random gaps, most with syntax errors, behind the four kinds of element, 403 had two tokens that are not adjacent, and in all 403 a token between them held skipped text.
- **Between two using directives, the output is that of `main`** (`368f1a38`): 23,095 random files without a syntax error, LF and CRLF, in a file and in a file-scoped namespace, 3,019 of them with skipped text: no difference.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
