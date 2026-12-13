Role: auditor
Commit: 756deed321abc938afb3e50b3f591b1ce250f98a
Verdict: pass, text cleanup

## Scope

Head `756deed321abc938afb3e50b3f591b1ce250f98a` (branch `claude/determined-planck-f2dywb`). `origin/main` is `94398a0c98130414983bda2e48042e56ade4015b`, confirmed by `git ls-remote origin refs/heads/main`, and it is an ancestor of the head. The checkout is the head with a clean tree. This is an audit of the merge 37add79 (parents dd0ddcb and 94398a0, bringing in #2296 and #2278) against the previous audit at `ff22f36`. It covers the conflict resolutions in `ConstructPartsCodeFixUtilities`, RH5105–RH5109, and the two `Uses` rows, and it also checks how FMT-PIPE-037 / SHARED-FIX-013 interact with main's parameter-list fixes and with the declaration-head unsupported shapes (FMT-UNSUP-017 additions, FMT-UNSUP-024). The diff matches `01-spec-author.md` and `02-implementer.md`, and `scripts/lane-check.sh behavior-change` confirms the lane.

Ignored: the prompt named the areas where it expected interactions. I treated those as places to look, not as expected results.

### Interaction with #2296 (RH5105–RH5109, `MayLayOutParameterList`)

- Every parameter-list fix lays out with `keepsLinesAboveParts: true` and decides whether to offer itself through `MayLayOutParameterList`, which passes the same flag. Layout and withholding agree (RH5105 l.53/123, RH5106 l.38/78, RH5107 l.50/65, RH5108 l.38/78, RH5109 l.36/75).
- The lines-above path cannot be reached for a parameter list. `TryGetLinesAbove` gives a token lines above it only when its leading trivia holds trivia other than whitespace and end-of-line in front of its line. The first conjunct of `MayLayOutParameterList` is `LeadingAndInteriorContainsCommentOrDirective(parameterList)`, which spans the `(`'s full start through the `)` and descends into trivia. It withholds the fix for every comment (documentation comments included), every directive, and so every disabled text in front of any parameter. So `LinesAboveStayWithPart` is false for every parameter of an offered list, in `HoldsTabInFrontOfALineOfAPart` and in `KeptParts` alike. Blank lines, including ones that hold only a tab, are no lines above. Main's offers and outputs for RH5105/RH5106/RH5108 are unchanged. This matches the change doc's corrected *What* sentence and RH5105-004, RH5106-004, and RH5108-004.
- RH5105 checks the original document and formats the document with the gap in front of `(` deleted. The deleted gap holds only whitespace and line breaks (`WouldJoinAcrossUnjoinableTrivia`), so each parameter's leading trivia and the target's first token `(` are the same in both documents. The fix's check and the formatter's `LinesAboveStayWithPart` see the same input.
- Cost (FC-046): the added `LinesAboveStayWithPart` call per parameter is linear in that parameter's leading trivia, and `MarkersLineUp` is only reached after `TryGetLinesAbove` succeeds. Main's `ParameterListLayoutCodeFixCostTests` passed through the merged path (`02-implementer.md`).

### Interaction with #2278 (declaration-head trivia unsupported)

- The PR's production diff (`KeptLinesAbove`, `KeptParts`, `KeptPart`, `KeptPartLayout`, `SyntaxIndentationUtilities`, `ReihitsuFormatter`, `ConstructPartsCodeFixUtilities`) holds no guard keyed to a declaration-head gap. Its only `SyntaxKind` tests are trivia kinds, so no guard of this PR serves only a newly declared shape (FC-042).
- The lines above a part are the leading trivia of a part's first token at the start of a line. Each part kind is a member, statement, element, argument, parameter, operand, or accessor-body statement, and its first token follows `{`, `;`, `}`, `,`, `(`, `[`, or an operator. None is the token behind a declaration's type, a head keyword, `this` of an indexer, or a parameter list's `(`, which are the gaps FMT-UNSUP-017 and FMT-UNSUP-024 added. So keeping these lines produces no declared shape (FC-038). Main's two new joins, `ParameterListOpenParen` and `IndexerParameterList`, never join a part onto the token in front of it.
- A comment that #2278 now refuses inside a member part (between type and name, behind a head keyword) still withholds the RH5404/RH5417/RH5403 fixes. Each provider asks `FindUnsupportedSyntax` about the target it formats (RH5404 l.98, RH5417 l.127, RH5403 l.141), so FC-043 does not apply.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/formatter/pipeline.md`, FMT-PIPE-037, the paragraph after the list ("No caller that asks for the lines above its parts has the phases join a part onto the line in front of it, …") | – (spec text) | – | PR-introduced | The sentence is literally false for several callers that pass `keepsLinesAboveParts: true` and whose layout joins a part onto the line in front of it. Already true before the merge: RH5101 (first argument behind `(`), RH5102 and RH5109 (a list put on one line), RH5107, RH5307 (the joined element-access argument list). The merge adds RH5105, RH5106, and RH5108 (first parameter directly behind `(`, RH5108-003). The conclusion drawn from it ("so a part that has lines above it starts a line in the result") still holds for every caller: a part that gets joined never has lines above it, because each such rule withholds its fix for a comment or directive in the list (RH5101-004, RH5102-004, RH5105-004 to RH5109-004) or does not report such a list (RH5306, RH5307). It holds for RH5404, RH5403, RH5417, RH5305, RH5308, and RH3005, which split or do not join a part with lines above. Only the premise is too broad. Confined to spec text, so no compiled behavior, diagnostic, or rule metadata is affected. Lead decision #3 recorded the question; this records it as a finding. | Narrow the premise to the parts that have lines above them, e.g. "No caller that asks for the lines above its parts has the phases join a part that has lines above it onto the line in front of it: a caller whose layout joins a part withholds its fix for, or does not report, a comment or directive in front of that part, so …" |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Offer of a parameter-list fix, lines-above tab part (`MayLayOutParameterList` → `HoldsTabInFrontOfALineOfAPart(…, keepsLinesAboveParts: true)`) | each parameter's first-token leading trivia lines in front of its line, through `LinesAboveStayWithPart` / `HoldsTabInFrontOfMovingLineAbove` | `KeptParts` l.133 `LinesAboveStayWithPart(partTokens[0], targetFirstToken, text)` in the layout-only mode, with the same flag passed by `FormatAroundPartsAsync` in RH5105–RH5109 | Same helper, same target first token (`(`), same flag at both call sites; for RH5105 the deleted gap changes neither span | holds |
| Comment/directive withholding of a parameter-list fix | `parameterList.FullSpan.Start` through `parameterList.Span.End`, trivia descended | the lines-above span of every parameter (subset of it) | The withholding span contains every lines-above span, so the lines-above path is unreachable for these fixes | holds |
| Unsupported-syntax withholding (SHARED-FIX-010) for the parameter-list fixes | `FindUnsupportedSyntax(parameterList)` on the original list | formatter target: `parameterList` (RH5106–RH5109), `joinedParameterList` (RH5105), which differs only by whitespace in front of `(`, outside the list's tokens | Unchanged by the merge resolution (main's design) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Parts of a parameter list | `ConstructPartsCodeFixUtilities.GetParameterParts` (only `Parameters.Select(static parameter => parameter.Span)` hit in `src`); private `GetParts` copies in RH5107/RH5109 removed by the merge | one owner |
| Offer verdict of a parameter-list layout fix | `ConstructPartsCodeFixUtilities.MayLayOutParameterList`, called by RH5105, RH5106, RH5107 (cached), RH5108, RH5109 | one owner |
| Which lines above a part stay with it | `SyntaxIndentationUtilities.LinesAboveStayWithPart` (callers `KeptParts` l.133, `ConstructPartsCodeFixUtilities` l.75); `TryGetLinesAbove` used only through it and `HoldsTabInFrontOfMovingLineAbove` | one owner |
| Whether a fix asks for the lines above | the `keepsLinesAboveParts` argument at each call: `true` everywhere except RH5303/RH5304 (`false`), matching SHARED-FIX-013, which lists only RH5303-005 and RH5304-004 as exceptions and lists no rules that opt in | consistent |

## Assertion adequacy
_N/A — the merge adds and changes no test (`02-implementer.md`, confirmed with `git show 37add79 --cc` and the diff since `ff22f36`). The tests the merge brings in from main are main's. Adding a test that the parameter-list fixes keep the lines above their parameters is not required, because no input can reach that path (see Scope)._

## Failure classes dismissed
- FC-001, FC-002, FC-003: the merge narrows or widens no guard. The parameter-list guard keeps main's spans, and the lines-above flag is unreachable there (Guard scope).
- FC-004, FC-005, FC-019, FC-020, FC-021: in a parameter list, `LeadingAndInteriorContainsCommentOrDirective` withholds every comment and directive (and so disabled text) before any lines-above logic runs. The merge moves no trivia in any other construct.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026, FC-029, FC-036, FC-045: the merge resolution rewrites no syntax and changes no literal, name, type, or position picking.
- FC-007, FC-008, FC-009: RH5105/RH5106/RH5108 outputs and offers are unchanged from main (lines-above path unreachable). Main's own convergence and Fix All tests passed after the merge.
- FC-010, FC-011, FC-012, FC-013, FC-014: no formatter phase changed in the merge resolution. The auto-merged phase files (`JoinedGap*`, `ContinuationJoinRewriter`, `LineBreakListRewriter`, `ListElementInteriorJoinRewriter`, `PrecheckPhase*`) are main's and do not overlap this PR's files.
- FC-015, FC-016: see Policy ownership. The class "fix that lays out under SHARED-FIX-013 without asking for the lines above" has members RH5101, RH5102, RH5105–RH5109, RH5305–RH5308, RH5403, RH5404, RH5417, and RH3005. All pass `true`, and RH5303/RH5304 pass `false` as their specs state.
- FC-017, FC-031: summaries checked. `MayLayOutParameterList`'s summary was extended to the lines-above check (accurate). `ConstructPartsCodeFixUtilities`' class summary and RH5107 `MayOfferFix` describe the merged code. FC-017 does not apply because there are no new tests.
- FC-018: no rename.
- FC-027, FC-039: parameter lists of every owner (methods, lambdas, anonymous methods, local functions, primary constructors) go through the same `GetParameterParts`/`MayLayOutParameterList`, so the parent kind does not affect the result.
- FC-028, FC-041: node-level only. The target and its first token are the same for the fix's check and the formatter's decision.
- FC-030: the target is the parameter list (main's choice), and the merge does not widen it.
- FC-032: the implementer's full Debug run (analyzer, formatter, core, cli, architecture) was taken on the merged tree. The commits after it are a cleaner run with 0 changes and `sdd/work` files only.
- FC-033, FC-034, FC-035: no new reproduction or expected values.
- FC-037: the merge changed compiled files, and their resolution was traced statically. Nothing here relies on a text-only proof.
- FC-038, FC-040, FC-042, FC-043: see *Interaction with #2278*. Documentation mode: in a parameter list a `///` text is a comment in both modes and withholds the fix either way. For member parts, `MarkersLineUp` already handles both modes, and the merge does not change it.
- FC-044: no guard models a computed result.
- FC-046: see *Interaction with #2296*.

## Architecture findings
_None._

## Hints
- The summary of `ConstructPartsCodeFixUtilities.MayLayOutParameterList` cites "RH5107-004, RH5108-004, RH5109-004", and that of `GetParameterParts` cites "RH5107-003, RH5108-003, RH5109-003". Neither cites RH5105 or RH5106, although both rules now use these helpers. Both summaries come from main, and the merge only added the FMT-PIPE-037 clause to the first. They are accurate but incomplete, and the cleanup is comment-only.
- In `MayLayOutParameterList`, the clause "or a moving line above a parameter has one" describes what the call checks, but it can never be true for an offered list, because the first conjunct already withholds every comment and directive. This is no defect. Passing `true` keeps the check consistent with the layout call.

## Follow-up candidates
_None._
