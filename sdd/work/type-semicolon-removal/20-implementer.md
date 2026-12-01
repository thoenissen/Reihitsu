Role: implementer
Commit: see the commit that adds this file ("Repair-round 2: a comment that ends its line keeps one line break before a removed semicolon")
Verdict: tests pass

Repair round 2, production side of audit finding #4 (`17-auditor.md`), under FMT-STRUCT-031 as of 0f3372a (*A comment or directive that ends its line*) and answer 12 (`00-lead.md`). The prompt named the finding, the spec commit, and the tests; it held no intended fix, suspected cause, or hoped-for verdict.

Before the change (Debug, head ae9e3ec): `DeclarationClosingBraceSemicolonRemovalTests` failed 13, passed 75, as `19-test-implementer.md` says.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` | `BuildRemainingTrivia`: the branch that kept the first line break behind a `//` comment nearest in front of the `;` now applies to every trivia nearest in front that does not carry its own line break (`EndsWithLineBreak` false) — `//`, `///` under None, `/* */`, `/** */` in every documentation mode — when a line break lies between it and the `;`. A delimited comment on the `;`'s line has no such line break and keeps what follows the `;` on its line, as before. Directives and disabled text keep their existing path (`EndsWithLineBreak`). The method summary is rewritten to state the new rule (FC-031), including the auditor's wording hint (whitespace and line break go only where a line break exists). | FMT-STRUCT-031 (*A comment or directive that ends its line*) |

## Policy owners
- A trivia runs to the end of its line: `rg -n "EndsWithLineBreak|EndsLine\b" src` finds `SyntaxTriviaUtilities.EndsWithLineBreak` / `EndsLine` (Core), used by the transform and `SyntaxTokenPositionUtilities`; `UnifiedDiffWriter.EndsWithLineBreak` is a string helper for another decision. The transform's local search for the sibling `EndOfLineTrivia` behind the nearest trivia is unchanged in kind, only no longer limited to `//`. One owner per case, as the auditor recorded.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 278 insertions(+), 17 deletions(-) (with this round).
- This round's delta: 1 file changed, 9 insertions(+), 7 deletions(-). No new type or member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests"`: Passed, 88 of 88.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/format.sh` on the changed file: Formatted 0 of 1.
- Full projects (Debug): formatter Passed 7923 of 7923; analyzer Passed 13165 of 13165; core Passed 955 of 955; architecture Passed 282 of 282.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
