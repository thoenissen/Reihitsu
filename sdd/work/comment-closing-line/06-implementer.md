Role: implementer
Commit: e1d71dcebb5d0b5ba9a8ce6d502c966eef41a466 (production code; this handover is the commit behind it)
Verdict: tests pass

My session carried background lines ("declare the shape unsupported in this work", "as recommended"). I did not use them; I worked from `00-lead.md`, the change doc, and the specs.

## Changes

| File (`src/`) | What changed | Requirement |
|---|---|---|
| `Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.CommentClosingLine.cs` (new part of the existing class), `PrecheckPhase.cs` | The check, its reason, and its place in the order of precedence: behind every other shape a comment forms, in front of FMT-UNSUP-023 | FMT-UNSUP-026 |
| `Reihitsu.Core/SyntaxTriviaUtilities.cs` | `IsMultiLineDelimitedComment`, `EndsOnClosingLineOfComment` | SHARED-COMMENT-012, FMT-UNSUP-005 |
| `Reihitsu.Core/SyntaxTokenPositionUtilities.cs` | `IsBehindMultiLineCommentTail` calls the new helper; its answers do not change | SHARED-COMMENT-012 |
| `Reihitsu.Core/GetOnlyMemberExpressionBodyRewriteUtilities.cs` | Line break between the comment and what stood behind the removed brace | FMT-STRUCT-012, FMT-STRUCT-015, FMT-UNSUP-005 |
| `.../Core/Utilities/BlockWrapTriviaUtilities.cs`, `.../ControlFlowBraceTransform.cs` (comments only) | Line break in front of the inserted `}` | FMT-STRUCT-026, FMT-UNSUP-005 |
| `.../UsingTrailingTriviaBuilder.cs`, `.../UsingDirectiveOrderingRewriter.cs` | Line break behind a new last directive when code follows on the line; between two directives the sort brings together, a line break inside a comment no longer counts | FMT-USING-005, FMT-USING-007, FMT-UNSUP-005 |
| `.../LineBreaks/**`, `ReihitsuFormatter.SplitField.cs` | Deletions, below | FMT-BREAK-006, -019, -033 to -035, -065, -103, FMT-PIPE-029 |
| `.../TokenGapUtilities.cs`, `.../BlankLines/**`, `GenericConstraintLineBreakRewriter.cs`, `DeclarationBraceLineBreakRewriter.cs`, `LineBreakContainedBlockRewriter.cs` | Documentation comments only | FMT-BLANK-018, -020, FMT-BREAK-037, -055, -073, -074 |

## Policy owners

- `rg -n "MultiLineCommentTrivia" src --type cs`: whether a delimited comment spans lines and code stands behind it was stated once, in `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail`. That statement moved to `SyntaxTriviaUtilities`, and the precheck and the three writing places read it there. The other hits decide something else.
- `rg -n "HasLineBreakBetween|AreSeparatedByEndOfLine" src`: `AreSeparatedByEndOfLine` is the formatter's only count now. `HasLineBreakBetween` has three callers left, all in `BlankLineCodeFixUtilities`.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 26 files changed, 232 insertions(+), 259 deletions(-). Net 27 lines fewer. No new type; one new file, a part of `PrecheckPhase`.

## Deleted special cases

| Change-doc entry | Deleted |
|---|---|
| Second placement of a statement | The `else if (requiresBlankLine)` branch of `EnsureStatementsStartOnSeparateLines` |
| Section, label, first statement, brace of a section's block | `TokenGapNormalizer.EnsureTokenStartsLine` as a whole: without the comment case it did the same as `NormalizeGapBeforeToken`, which its callers use now (a switch expression's arms included). With it, the `BracePlacer.NormalizeContainedBlock` overload that took the brace placement as a parameter |
| Chain link | The `IsBehindMultiLineCommentTail` branch of `ChainLineBreakRewriter.EnsureLineBreak` |
| Enum member, constraint, `this`/`base` | The search for the line's first content in `StartLineOfToken`; the constraint and the `this`/`base` clauses had no code of their own, only comments |
| Embedded statement, `while` of a `do` | No code of their own; comments corrected |
| Two kinds of line breaks in a gap | Every use of `HasLineBreakBetween` in the formatter's phases |
| Comment glued from an earlier line (FMT-BLANK-018, -021) | No code of its own: the classification reads line-break trivia and serves the other comments as well; comments corrected |
| Gap of the field split | The second layout in `FormatSplitFieldInContext` |
| Formatter's rule in SHARED-COMMENT-012 | Spec text only |

The second layout of the field split ran only when a member shared the target's line without a line break and the phases still left the field there. The line-break phase starts the line of every member that no line break separates (FMT-BREAK-007), so only the refused shape reached it. This is read from the code; the field-split tests pass without it.

## Tests run

Before the change (Debug), the handover's commands: formatter 115 of 218 failed, analyzer 37 of 437, CLI 1 of 1. 05 gives 44 for the analyzer over all changed classes; its command selects fewer.

After (Debug, `--no-build` behind one build with 0 warnings):

- Formatter, every changed test class and the classes on using directives, accessors, get-only members, control-flow braces, field split, precheck, unsupported shapes, line breaks, chains, switch sections, token gaps: 10186 passed, 0 failed
- Analyzer, every changed test class and RH3209, RH3210, RH5114, RH5201, RH5405 to RH5407, RH720x: 3067 passed, 0 failed
- CLI, `CliCommentClosingLineEndToEndTests`: 1 passed
- Core, `SyntaxTrivia`, `TokenPosition`, `GetOnly`: 101 passed
- `scripts/test.sh --project architecture`: 368 passed

After these runs I formatted two files, rewrapped a comment, and split one expression in `UsingDirectiveOrderingRewriter` into a local. Rerun on the committed code: formatter `UsingDirective|ClosingLine` 595 passed, analyzer `RH720|RH5114` 664 passed. The architecture run is from before the split of that expression.

The formatter filter is wide, about two thirds of the project, because the deletions reach every line-break rewriter. The whole projects were not run.

By hand, through `scripts/format.sh`: 15 small files with such comments next to tokens a phase creates, moves, or removes (trailing commas, switch braces, a semicolon behind a brace, attribute lists, an `if` at the end of the file). No output held the shape. I ran the formatter a second time on 13 of them; none changed. Four of the 15 say nothing about a phase: three were refused for shapes in the input, and one was left as written, most likely for a syntax error of mine.

## Disputed tests or scope

- `TargetWriteBackUtilities.StartsLineInLayout` and `GetTokenBehind` seem to answer `true` always now, by the same reasoning as the second layout. I kept them: FMT-PIPE-029 still says the entry point reads this from the laid-out context and that a member "keeps its place when neither does", and it is not in the change doc's list. Removing them needs that clause changed first; about 40 lines.
- Two public methods are new in `Reihitsu.Core` (`SyntaxTriviaUtilities`), because Core, the formatter, and the analyzer's helper read the same rule.

No test is disputed.

## Architecture findings

_None._ The two counts of a line break in the formatter (decision 4) are one now.

## Follow-up candidates

_None._
