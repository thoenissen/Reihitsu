Role: implementer
Commit: 21d522bd525788159b1d1e6733256124eb7e0fdc
Verdict: tests pass

Repair round 2, decision 9 of `00-lead.md`: finding 2 of `16-auditor.md` (FC-046).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider.cs` | The new method `HoldsConditionalDirective` replaces the recursive `GetFirstDirective`. It searches with `DescendantTrivia`, which does not recurse, enters only nodes that contain directives, and keeps the verdict per syntax tree in a `ConditionalWeakTable`, as `ReihitsuCodeFixProviderBase` does for its own | RH8401-009, FC-046 |

The conditions that offer or withhold a fix, and the text a fix writes, are unchanged. The verdict is taken from the document's own tree, also in documentation mode `None`, where the comments are read from a second parse: that parse differs only in its documentation comments, not in its directives.

## Policy owners
- Which directives are conditional: `rg "IsConditionalDirective" src`; owner `SyntaxTriviaUtilities.IsConditionalDirective`, reused.
- Whether a tree holds one: `rg "GetFirstDirective|ConditionalWeakTable" src`; no shared owner. `RH8201InheritdocShouldBeUsedCodeFixProvider` asks for `#if` only, with the recursive call; left as it is, already in the follow-up register.

## Production diff size
Run: 3 files changed, 109 insertions(+), 12 deletions(-). This round: 1 file changed, 26 insertions(+), 1 deletion(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8401"`: 4 failed, 72 passed, as handed over. The red cost test was not run again before the change.
- After it, the same command: 76 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH8401"`, run alone: 2 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/format.sh` on the changed file: nothing to format.

Not run: the self-hosting tests, because this round changes no rule page or package README.

## Disputed tests or scope
- Adjacent-fix candidate, not made: in documentation mode `None`, `RegisterCodeFixesCoreAsync` parses the document again for every diagnostic (`DocumentationAnalysisUtilities.GetRootWithParsedDocumentation`), so registering the fixes of many remarks costs time in proportion to diagnostics times document size. `main` has the same call; traced, not run. The new cost test parses with the default mode and does not cover it. Size: a few lines, a second result kept per tree.

## Architecture findings
_None._

## Follow-up candidates
_None._
