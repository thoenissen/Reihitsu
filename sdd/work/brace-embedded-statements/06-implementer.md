Role: implementer
Commit: e74a000991791023aed5f487d9cd40946f50169e
Verdict: test disputed

Every handed-over test passes; one existing test, which the handover left out, still pins the old layout.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs` | One override per owner (`if`, `else`, `while`, `do`, `for`, both `foreach` nodes, `using`, `lock`, `fixed`), all through the new `BraceBody`; `CanWrap` also states the `else if` exception; the token behind an inserted `}` is found for every owner (`GetTokenBehindBody`, `GetTokenBehindOwner`), the `while` of a `do` included | FMT-STRUCT-001, FMT-STRUCT-002, FMT-STRUCT-003, FMT-STRUCT-026, FMT-BREAK-044 |
| `src/Reihitsu.Cli/Abstractions/DefaultFileSystem.cs` | Formatted: braces around a nested `using` | FMT-STRUCT-001 |
| `CliMaxLineLengthEndToEndTests`, `CliMaxParallelismEndToEndTests`, `FormatCommandHandlerMaximumLineLengthTests`, `PipelineTraceCommandMaximumLineLengthTests` (`tests/Reihitsu.Cli.Test`), `LaneCheckCommandTests`, `TriviaFreeCommandArgumentTests` (`tests/Reihitsu.Tooling.Test`) | Formatted: braces around nested `using`s only; no assertion, input, or expected value changed | FMT-STRUCT-001 |

`scripts/format.sh --check src tests scripts` named exactly the six test files before they were formatted (`DefaultFileSystem.cs` was formatted already).

## Policy owners
- Bracing a body: `rg "WithStatement\(|SyntaxFactory.Block\(" src/Reihitsu.Formatter src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core` finds `ControlFlowBraceTransform` as the only one that wraps a body; the other two blocks belong to `ExpressionBodyToBlockConverter` and `SwitchCaseBraceRewriter`.
- Which statements own a body: `rg "GetEmbeddedStatement\(SyntaxNode" src` finds two private lists that existed before, in `LineBreakContainedBlockRewriter` and `SyntaxIndentationUtilities` (Core, which adds `if` and `else`). The transform adds no third list function; its owners are its visitor overrides.

## Production diff size
 2 files changed, 143 insertions(+), 83 deletions(-); no new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
All with `--configuration Debug`. The red state was not run again before the change; it rests on `05-test-implementer.md`.

- formatter, the handover's filter widened by `IdempotencyTests`, `DocumentationComment`, `StructuralTransform`, `ControlFlowBrace`, `SwitchCaseBrace`, and the guard classes the handover names: 3196 passed, 1 failed (below).
- formatter, `ControlFlowBrace|EmbeddedStatement|StructuralTransform|DocumentationCommentOrdinaryTwin|LineBreaks|SwitchCase|BlankLine`: 5788 passed.
- formatter, after the last edit (comments only), `ControlFlowBrace|EmbeddedStatement|StructuralTransform|PhaseLineBreakOwnership`: 315 passed, the same 1 failed.
- analyzer, `RH5011|RH5204|RH5205|RH5102|RH5113|RH5303|RH5305|RH540|RH3202|RH3102|FixBracesTheBodyOfALoop`: 2663 passed.
- cost, `LongExpressionCost`: 41 passed.
- cli, `FileSystem|DeepNesting`: 27 passed; the four formatted classes and `FileSystem`: 155 passed. tooling, the two formatted classes: 75 passed.
- architecture: 368 passed; run before the six test files were formatted.
- By hand: 400 nested `while (a)` around a body with an unbalanced `#if` group, which stays unbraced at every level, formats in the same time as 400 nested `if (a)` (2.1 s and 2.2 s with start-up).

## Disputed tests or scope
- **Disputed test:** `PhaseLineBreakOwnershipTests.CommentBehindIfConditionInLoopBodyIsKeptInOneRun` (FMT-PIPE-026) asserts that `while (b)` with an unbraced `if (a) // why { … }` is kept unchanged. The FMT-PIPE-026 example in the spec now shows the `if` inside the braces of the loop, and FMT-STRUCT-001 demands them; the formatter gives exactly that spec example. The input constant `CommentBehindIfInLoopBody` or the expected value has to change; for the test implementer. `05-test-implementer.md` names the constant as the example's input, but not this test as one to change.
- **Scope:** the six test files above are more than the one source `02-spec-author.md` names; the change alters their layout in the same way.

## Architecture findings
_None._

## Follow-up candidates
_None._ For the deferred register at most: the two private lists of body owners under *Policy owners*, a cleanup that existed before.
