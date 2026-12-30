Role: auditor
Commit: 76b7b67f3fadc3a8ebb8fba1b8af52fb943f1daf
Verdict: pass

No intended fix, cause, or hoped-for verdict was in the prompt.

## Scope

Full audit. Head 76b7b67 (checkout, local branch, and `origin/claude/nice-lovelace-4bl1zu` agree); base `origin/main` 70a1e43, confirmed with `git ls-remote` and merged (merge base = 70a1e43). `scripts/lane-check.sh behavior-change`: confirmed. The diff is what the handovers describe. thoenissen/Reihitsu#1272: every goal is addressed; "no blank line before `///`" is dropped (decision 2), and FMT-INDENT-025 and FMT-BREAK-013 need no change.

What was run, all under LF and CRLF, fixtures outside the repository:

| Run | Result |
|---|---|
| `apply-fix.sh` RH5305 and RH5306, 103 fixtures each: 9 kinds of trivia (`//`, `/* */`, `///`, `/** */`, one over several lines, `#pragma`, `#if` active and inactive, `#region`) in every gap of the list, on its own line, behind code, and in front of a token | same end state for both rules in all 103: 130 fixed, 54 no fix, 22 not reported per rule (counted over both line endings); all in one iteration; none not converged or without progress. The RH5306 results were read in full and lose no trivia; for RH5305 the end states were compared, not every text |
| `apply-fix.sh`, one list in 60 expression places (RH5305) and 35 pattern places (RH5306), 7 list forms each: 445 and 257 fixtures | 646 fixed and 244 no fix; 374 fixed and 140 no fix; none not converged, none without progress, none with an invalid result; 28 results read as a sample |
| `format.sh` over the same 702 fixtures, then both rules with `--diagnostics-only`, then a second format | 702 formatted, 0 diagnostics of either rule, second pass unchanged |
| `apply-fix.sh`, 14 and 17 further shapes (tabs, lone CR, a designation behind `]`, a comma line with a comment, element and comment out of step) | no defect; see Hints 1 |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is a bracketed list laid out correctly (`BracketedListLayoutUtilities.IsLaidOutCorrectly`) | both brackets, the first token of every element, every comma | FMT-BREAK-022, FMT-BREAK-038, and FMT-INDENT-025 in the formatter | agrees: the formatter's output for 702 fixtures is not reported | holds |
| Does a token start its line in a column (`CommentPositionUtilities.StartsLineInColumn`) | the gap in front of the token, the comment that starts its line, the tail of a comment over several lines | `InitializerLayoutAnalysisUtilities` and RH7304, which count a comment that starts an earlier line, as SHARED-INIT-001 and RH7304-001 state; RH5207, which now calls it with the same three conditions | the difference is specified | holds |
| Is the fix withheld for a comment in front (`StandsBehindMisplacedComment`) | trailing trivia of the previous token and leading trivia of `[` | `CommentPositionAnalyzerBase.IsReportedComment`, which reads the tokens on both sides of the same gap | same gap, same verdict; a comment inside an outer list in place does not count against the inner one | holds |
| Which rules forbid a place (`CommentPositionRules`) | the 16 concrete rules on the base class | RH5048, not on the base class, reports only in front of a chain link's operator, never in front of `[` | agrees; the list is pinned by a test | holds |
| Which comment behind `]` withholds the fix | the lines the fix changes | SHARED-FIX-017 in `ReihitsuCodeFixProviderBase`, unchanged | agrees on both sides of the boundary | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Layout check of a bracketed list | `BracketedListLayoutUtilities` | one owner; the two former private checks are gone |
| A token starts its line in a column | `CommentPositionUtilities.StartsLineInColumn`; callers RH5207 and `BracketedListLayoutUtilities` | one owner; RH5201 combines `IsBehindMultiLineCommentTail` differently and is not a copy |
| A comment is forbidden at its place | `IsMisplaced` of each rule, read through `IsReportedComment` by the analysis and the fixes | one owner |
| Depth of one level | `SyntaxIndentationUtilities.IndentSize` | one owner |
| RH5306's former exemption | none left; `SyntaxNodeUtilities.AreAllSingleLine` keeps its caller RH5307 | removed completely |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Both `…WholeListTests`, place of elements, commas, and `]` | each element, comma, and bracket is judged on its own; one column left and right | a missing or extra diagnostic, or another fix text | `VerifyCodeFixWithEndOfLine`, LF and CRLF, exact text | adequate |
| Both `…WholeListTests`, not reported | the shapes in place stay silent, with comments and elements over several lines | any diagnostic | `Verify` | adequate |
| `TriviaOnItsOwnLineInsideTheList…`, `CommentBehindTheBracketOrAnElement…` | comments and directives keep neither report nor fix away | no report, or a result that differs from the formatter | `VerifyCodeFixMatchesFormatter`; its fixtures put comment and element in one column (Hints 1) | adequate |
| Tuple and `for` header tests | one line where the formatter joins, else one element per line | the other layout | exact text, LF and CRLF | adequate |
| `NoFixIsOfferedBehindACommentAnotherRuleForbids`, `FixIsOfferedBehindACommentNoRuleForbidsAtItsPlace`, `EveryKindOfComment…`, `…TurnedOff` | both sides of SHARED-FIX-019 | a fix offered or withheld on the wrong side | `VerifyNoCodeFixIsOffered`; exact text | adequate |
| `FixAllLeavesOnlyTheListsWhoseOwnFixIsWithheld` | Fix All corrects the rest in one application and leaves the withheld ones marked | another count or text | `Verify` with `MarkupMode.Allow`, one iteration | adequate |
| `CommentPositionRulesHoldEveryCommentPlacementRuleOnce` | no rule on the base class is missing | the missing type is named | reflection | adequate |
| `VerifyFormatterFixesElementsCommasAndCommentsOutOfPlace` | formatter output is clean and stable | a diagnostic or a second change | `VerifyFormatter` | adequate |
| `WrappedListAnalysisCostTests` | linear analysis | growth above the bound | `AssertNodeAnalysisGrowsLinearlyAsync` | adequate |

Check 10: every changed expected value and both rule pages are decided by an answer in `00-lead.md`, by the change doc's `Decisions`, or by an unchanged requirement (SHARED-FIX-017, SHARED-COMMENT-011, SHARED-COMMENT-012, FMT-UNSUP-009, -023, -026, FMT-BREAK-099, FMT-BREAK-100). Element columns, inner patterns over several lines, and directives rest on P11 and on question round 7a, which the issue names and which accepted change docs on `main` cite as the maintainer's decision; the comments that record that round carry an agent footer, as `00-lead.md` says openly.

## Failure classes dismissed

Traced and found to hold: FC-001, FC-002, FC-003, FC-004, FC-005, FC-007, FC-008, FC-009, FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-022, FC-027, FC-030, FC-031, FC-046, and the matrices *Trivia in a gap*, *Parents of the handled node*, *What stands in front of an anchor token*, and *Cost on the analyzer path*. Dismissed:

- FC-006, FC-018, FC-023, FC-024, FC-025, FC-036, FC-045 — no token, name, type, or member is built or changed; the fix writes layout only.
- FC-010, FC-011, FC-012, FC-014, FC-028, FC-029 — no formatter file changes; the layout the rules check is the one the formatter already owns. The second format pass over 702 files changed nothing.
- FC-026 — the target is found by the diagnostic's node, and nested lists on one line converge.
- FC-038 to FC-043 — no shape is declared unsupported, and both fixes still ask the precheck about the node they format.
- FC-044 — the guard reads the other rule's computed verdict; it models nothing.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the expected values follow the spec examples.
- FC-032 — the cleaner's build and tests ran on the merged tree; no `src/` file changed after them.
- FC-037 — not a comment-only change.
- *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Converted type and declared type*, *A directive in the span an ordering fix moves*, *Tab width* — their conditions do not hold; a tab in code withholds the fix (SHARED-FIX-015, observed).

## Architecture findings

_None._

## Hints

1. **A comment line in its place above an element out of its place moves with the element.** `[⏎` + 4 columns `// first⏎` + 6 columns `1,…` is newly reported by RH5305 and RH5306, and the fix writes the comment 2 columns left of the element, where whole-document formatting would put both in one column. SHARED-FIX-013 and FMT-PIPE-037, both unchanged, demand exactly this, so it is no finding; the result is not reported again. No test of the two rules pins it.
2. **`documentation/rules/general-notes.md`, *Comments that share a line with code***, says that once RH5104 has moved a comment, the other fixes are offered unless the comment stands inside the code they change. For RH5305 and RH5306 a misplaced comment in front of `[` now withholds as well. `create-rule-doc` keeps limitations of single rules out of the pages, and the advice given there (move the comment above the statement) still works.

## Follow-up candidates

_None_ beyond the two in `00-lead.md`.
