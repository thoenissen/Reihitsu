Role: implementer
Commit: 29e19e0 (production changes and handover committed on top)
Verdict: tests pass

The five conditions of FMT-STRUCT-003 replace the former ones. Every red test passes, apart from the tests of decision 17, which the test implementer removed during this run. The prompt carried no intended fix or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs` | `CanWrap`: one search for a conditional directive from behind the owner's first token to the end of the body covers the header and the body; `IsFollowedByIfDirective` together with the existing `EndsInContinuableStatement` covers the `#if` behind the body; `CanBeFooterOfDo` covers the `while (…) ;` | FMT-STRUCT-003 |
| `src/Reihitsu.Formatter/Utilities/ReihitsuFormatterHelpers.cs` | New `StartsConditionalGroup`: an active `#if` in front of a token. An `#if` nested in a later branch of the body's group is not active, so no group is counted | FMT-STRUCT-003, FMT-PIPE-024 |
| `src/Reihitsu.Formatter/Data/FormattingContext.cs`, `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | The fact is `IsRootFollowedByIfDirective` now (*Followed by an `#if`*); both node-in-document entry points compute it with the helper | FMT-PIPE-024 |

The fact about the statement in front of the root is not built (decision 17); `CanBeFooterOfDo` reads the root's own tree.

## Policy owners
- Bracing a body: unchanged, `ControlFlowBraceTransform` (`06-implementer.md`).
- Whether a span holds a conditional directive: `rg "ConditionalDirective|ConditionalCompilationBoundary" src/Reihitsu.Core/SyntaxTriviaUtilities.cs`; the transform reuses `ContainsConditionalCompilationBoundary`. That method also reports disabled text, which never stands in the span without a directive of its group.
- Whether an `#if` starts behind code: `rg "IfDirectiveTriviaSyntax" src` finds one owner of this question, `StartsConditionalGroup`; the other hits in `Reihitsu.Core` pair directives.

## Production diff size
Against `origin/main`: 5 files, 288 insertions, 109 deletions. This round: 4 files, 90 insertions, 106 deletions. No new type and no new public member of a public type.

## Deleted special cases
No shape is declared unsupported. Code of the withdrawn conditions that is gone: `IsFollowedByDisabledTextOfLaterGroup` with its group counting, `ContainsDisabledTextThatCanEndIt`, the use of `ContainsUnbalancedConditionalDirectives`, and the flag `IsRootFollowedByDisabledTextOfLaterGroup`. The over-refusal of decision 12 went with them.

## Tests run
All with `--configuration Debug`.

- Before the change, formatter, `EmbeddedStatement|StructuralTransformSeparator|DirectivePreservation|ReihitsuFormatterNodeBraceTests`: 18 of 161 failed, the ones the handover names without the two of decision 17. The red RH5403 test was not run before the change.
- formatter, `EmbeddedStatement|StructuralTransform|ControlFlowBrace|DirectivePreservation|ReihitsuFormatterNodeBraceTests|EmptyType|PhaseLineBreakOwnership|DetachedRoot|LayoutOnlyMode|NonVerbatimInterpolation|Idempotency|LongExpressionCost|DocumentationComment`: 2711 passed, on the final code and with the tests of 182ade2.
- analyzer, `RH5403|RH5205|RH5204|RH5102|RH5111|RH5405|RH5406|RH5407`: 1413 passed. architecture: 368 passed. Both ran before the formatter moved line breaks and spaces in two of the changed files; no code changed after them.
- `scripts/format.sh --check src`: 0 of 1070 files need formatting.
- By hand, cost, one run each of `scripts/format.sh` including its start: 400 nested `while` in front of a group with 3000 statements 3.0 s (`17-implementer.md` measured 7.0 s for a like input). A row of 1000 `while (N());` 9.7 s, against 7.1 s for 1000 `while (N()) N();`: `CanBeFooterOfDo` walks the row back for every member, so its cost grows faster than the row. I accept it, because such a row is not real code.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
