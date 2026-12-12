Role: implementer
Commit: 1da5784
Verdict: tests pass

Follow-up pass for audit finding #1 (`09-auditor.md`), as lead decisions 7 and 9 in `00-lead.md` state it. This is not a repair round. The prompt named the change asked, which is the lead's decision. It carried no suspected cause or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider.cs` | New private `HoldsParameterThatSpansLinesFromTheParenthesisLine(SourceText, ParameterListSyntax)`. It is a cheap syntactic check that walks the parameters on the `(` line and returns true when one of them ends on a later line. `RegisterCodeFixesCoreAsync` now skips the diagnostic when this check is true, so the fix is withheld and the diagnostic stays. The class summary now names RH5105-005. | RH5105-005 |

`ApplyCodeFixAsync` is unchanged (see decision 9 below).

## Decision 9: the fallback branch in `ApplyCodeFixAsync`
I kept the branch. It cannot be removed without a null-forgiving operator or a throw. In detail, the branch reads `if (joinedRoot?.FindToken(gapStart).Parent is not ParameterListSyntax joinedParameterList) return joinedDocument;` and has two halves:
- **The `ParameterListSyntax` half is unreachable**, as the auditor says. After the gap is deleted, `(` starts at `gapStart`, and its parent is the list.
- **The null half is the compiler's type narrowing.** `Document.GetSyntaxRootAsync` and `SyntaxToken.Parent` are nullable, and the repository uses no `!` anywhere in `src` (`rg` finds none). This is the same null check every other provider makes after `GetSyntaxRootAsync`, for example RH7101.

What I tried: I replaced the text join with a tree edit, `root.ReplaceSyntax` plus an annotation on the list, so the list could be found with no nullable API. That made 23 RH5105 tests fail, among them `SpecExampleFixLaysOutTheParameterList`, because the list stayed unlaid. `Document.WithSyntaxRoot` clones the root into the document's new tree. The annotated node I held was therefore not in the document's tree, and `FormatNodeInDocumentAsync` needs a node from that tree. Getting the node back from the document means calling `GetSyntaxRootAsync` again, which brings back the same nullable branch. So I reverted the attempt.

Removing the branch would need either `!`, which has no precedent in `src`, or a throw, which needs a requirement and a test (`sdd/policy.md`, *Special cases do not grow the source*). The lead decides whether either is wanted. I chose neither.

## Policy owners
- `rg -n "SpansLines|StartsOnLineOf|GetLineFromPosition\(.*Span\.End\)" src --glob '*.cs'` found no owner of the decision "a part on the opening token's line spans lines". The hits are formatter-internal `SpansLines` checks in `ListElementInteriorJoinRewriter` and `LineBreakListRewriter`, which concern list joins in the line-break phase, plus unrelated line lookups. RH5105-005 is RH5105's own withholding, so its check sits in the RH5105 provider next to the rule's other guard, `WouldJoinAcrossUnjoinableTrivia`.
- The shared guard `ConstructPartsCodeFixUtilities.MayLayOutParameterList` is unchanged. RH5106 and RH5108 do not withhold for this class (RH5105-005 concerns only RH5105's text join), so the check does not belong in the shared helper.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 7 files changed, 295 insertions(+), 114 deletions(-).
- This pass alone: 1 file changed, 32 insertions(+), 2 deletions(-).
- No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests"`: Passed, 81/81. Before the change: 71 passed, 10 failed, as `11-test-implementer.md` states.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed, 16136/16136.
- `scripts/test.sh --configuration Debug --project architecture`: Passed, 295/295.
- `scripts/format.sh` on the changed file formatted 0 of 1 files.

## Disputed tests or scope
- Decision 9: the branch is kept, for the reason given above. The lead decides whether `!` or a throw is wanted instead.

## Architecture findings
_None._ The structural cause, the text join and the layout-only mode both deciding a part's column move, remains. It is refused by its cause, as decision 7 chose.

## Follow-up candidates
_None._
