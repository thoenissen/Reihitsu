Role: implementer
Commit: 7577f08
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Analyzer/Base/TargetAttributePlacementAnalyzerBase.cs` | `HasViolationInFrontOfList` also covers the first list of a member, accessor, or local function behind any token except another list's end and a label's colon; new helper `SharesLineWithTokenInFront` | SHARED-ATTR-024, SHARED-ATTR-031 |
| `Reihitsu.Analyzer/Base/AttributeTargetRuleAnalyzerBase.cs` | private field `_target` is now the protected property `Target`, so RH5501 and RH5503 keep to lists of the file | SHARED-ATTR-031 |
| `Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` | one pass over the original tree instead of two; `TryGetGapInFrontToBreak` alone decides the gap in front; fix withheld for skipped text there and inside an initializer behind code | SHARED-ATTR-026, SHARED-ATTR-032, SHARED-ATTR-033 |
| `Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | `SeparateMemberAsync` replaced by `BreakGap`; `SharesLineWithSiblingMember` is public; `BreakGaps` lost a parameter that now always equalled another | SHARED-FIX-007 |
| `Reihitsu.Formatter/.../LineBreakBlockRewriter.cs` | only an empty statement itself stays on the line; the statement behind it is split off | FMT-BREAK-006, FMT-BREAK-035 |
| `Reihitsu.Formatter/.../MemberLineStartRewriter.cs` | the same for top-level code | FMT-BREAK-006, FMT-BREAK-007 |

Decision 5 is carried out: the gap in front of the list and the gap behind the member are decided in two separate places of the fix, and the trivia helpers behind `BreakGap`, which `BreakGaps` uses too, decide the side of a comment.

## Policy owners
- List behind code on its line: `rg HasViolationInFrontOfList src` — declared in `TargetAttributePlacementAnalyzerBase`; the fix asks it.
- Sibling members on one line: `rg SharesLineWithSiblingMember src` — `BlankLineCodeFixUtilities`; the fix reuses it.
- Empty statement in the formatter: `rg EmptyStatementSyntax src/Reihitsu.Formatter` — `LineBreakBlockRewriter` (statement lists, first statement of a section) and `MemberLineStartRewriter` (top-level code), as before.

## Production diff size
6 files changed, 183 insertions(+), 130 deletions(-): 53 lines net, below the limit of decision 5. No new type.

## Deleted special cases
_N/A._

## Tests run
All in Debug.

- Before the change, the handed-over filters: formatter 60 failed, 341 passed; analyzer 157 failed, 1283 passed, as 07-test-implementer.md states.
- After it, the analyzer filter of 07-test-implementer.md: 1440 passed.
- Formatter, that filter widened by `LineBreaks` and `SwitchCase`: 4268 passed.
- Formatter, `FullPipeline`, `BlankLines`, `Idempot`: 1170 passed.
- Analyzer, the rules whose fixes use `BreakGaps`, every class with `Attribute` in its name, RH3102, RH3208, RH5104: 5298 passed.
- Analyzer self-hosting tests: 16 passed. Cost, RH5517: 1 passed. Architecture: 368 passed.
- `scripts/format.sh` on the changed files changed nothing; the Debug build has no warning. No Release build with the change was tested.

## Disputed tests or scope
_None._ Nothing in the diff grew beyond the components the handovers name.

## Architecture findings
_None._

## Follow-up candidates
_None._
