Role: implementer
Commit: 0da7257 (production changes and handover committed on top)
Verdict: tests pass

Repair round 1. All 25 red tests pass and the guards stay green. FMT-PIPE-024 needs the spec author (*Disputed tests or scope*).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs` | `CanWrap` gets the two conditions: `ContainsDisabledTextThatCanEndIt` (a `;` or a `}` in disabled text in front of a token outside every brace pair inside the body), and `IsFollowedByDisabledTextOfLaterGroup` together with `EndsInContinuableStatement`. `CanWrap`, `GetTokenBehindBody`, and `GetTokenBehindOwner` are instance methods now and stand behind the static ones; the two static methods that moved up are unchanged | FMT-STRUCT-003 |
| `src/Reihitsu.Formatter/Data/FormattingContext.cs` | New flag `IsRootFollowedByDisabledTextOfLaterGroup` | FMT-STRUCT-003 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | Both node-in-document entry points compute the flag | FMT-STRUCT-003 |

The checks read token kinds, directive kinds, and node kinds only; the disabled text is searched for the two characters, as the spec states. No `#if` condition is evaluated.

## Policy owners
- Bracing a body: `rg "WithStatement\(|SyntaxFactory.Block\(" src/Reihitsu.Formatter src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core` was run in `06-implementer.md`; no owner is added.
- Whether disabled text of a later group stands behind code: `rg "DisabledTextOfLaterGroup" src` finds one method, in `ControlFlowBraceTransform`, which the transform and both entry points call.

## Production diff size
Against `origin/main`: 4 files, 303 insertions, 108 deletions. This round: 3 files, 181 insertions, 46 deletions, of which about 40 on each side are the two methods that moved. No new type, no new public member of a public type.

## Deleted special cases
_N/A._

## Tests run
All with `--configuration Debug`.

- Before the change, formatter, `EmbeddedStatement|StructuralTransformSeparator`: 24 failed, 120 passed, the 24 the handover names. The RH5403 test was not run before the change.
- formatter, `EmbeddedStatement|StructuralTransform|ControlFlowBrace|DirectivePreservation|EmptyType|PhaseLineBreakOwnership|DetachedRoot|LayoutOnlyMode|NonVerbatimInterpolation|LongExpressionCost|Idempotency|DocumentationComment`: 2703 passed.
- analyzer, `RH5403|RH5205|RH5204|RH5102|RH5111|RH5405|RH5406|RH5407`: 1406 passed.
- architecture: 368 passed.
- `scripts/format.sh --check src tests scripts`: 0 files need formatting; `src` again after the last edit.
- By hand, `scripts/apply-fix.sh RH5403`, LF and CRLF, on a statement in front of `#else` of a group that starts in front of it (braced), and in front of a group whose compiled branch comes first and whose disabled branch holds the `else` (outer bodies unbraced). No test pins either.
- By hand, cost: 400 nested `while` in front of a group with 3000 compiled statements formats in 7.0 s, and in 3.8 s without the group; my first version, which asked each token for the next one, took 43 s. With 3 statements it is 2.4 s.

## Disputed tests or scope
- **Spec gap, FMT-PIPE-024** (`sdd/specs/formatter/pipeline.md`): it lists every fact a node-level entry point passes *and no other*. The new flag needs a row (none for `FormatNode`; the target; the context), the brace transform's use of it in the list of decisions, and a mention in *What follows the root's last token*. I did not edit the spec.
- **Why not the existing fact, which decision 10 names:** `IsRootFollowedByDisabledText` reads only the trivia directly behind the root (FMT-STRUCT-018). It would brace the body in front of a compiled branch followed by an uncompiled `else`, which breaks the other build, and it would keep a body unbraced in one branch of a group that starts in front of it, against batch 4, 1A. Using it instead would also need an edit of FMT-PIPE-024, because the list of decisions names only the empty type as its reader.
- **Known over-refusal, not reported by a test:** when a group starts behind a body, inside the formatted node, and is still open at the node's end, the body counts as followed by disabled text without a check. The one shape I see is a `do` as the target whose `while (…);` stands in a branch.
- **Test candidates** for the test implementer: the two RH5403 shapes checked by hand above.

## Architecture findings
_None._

## Follow-up candidates
_None._
