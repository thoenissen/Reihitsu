Role: auditor
Commit: 674a320
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## Scope

- Repair round 1: the delta `8964209..674a320` against the first audit (`10-auditor.md`, on `8964209`), for thoenissen/Reihitsu#1442.
- The checkout is `674a320`. `origin/main` is `47eb0e4913d9aa164765a7d071d97a008a88779e`, as the prompt said, and it is an ancestor of the head, so it is merged.
- The delta is what the handovers 11 to 14 describe and nothing more:
  - 2 new tests in `NestedConditionalListLayoutTests` and 2 rewritten tests in `ParenthesizedNestedConditionalLayoutTests`;
  - the change doc `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` (the *What* bullet, two *Visible output changes* blocks, and the *Decisions* paragraph);
  - one comment line in `ContinuationJoinRewriter.cs`;
  - the run's work files.
- No production code, spec, or rule page changed, so scope did not grow. This is a delta audit. Evidence from the first audit about the production code is reused, because that code is byte-identical.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Two `AssertRuleResult` tests now pin the accessor-attribute cell, bare and parenthesized, on the first pass. They are tagged FMT-BREAK-018, FMT-BREAK-024, and FMT-PIPE-004. I recomputed the columns from FMT-INDENT-020: `T` is at 11, the outer `?` at 15, the bare inner `?` at 19, and the parenthesized inner `?` at `F` + 4 = 22. The layout (braces and accessors on their own lines, the attribute list above `set;`) is FMT-BREAK-024's second sentence plus FMT-BREAK-027. |
| 2 | closed | Both tests now use `AssertRuleResult(input, expected)`, which checks LF and CRLF, the second pass, and each phase run alone. Tuple: `: 3, 4);` stays on the conditional's last line, per the *Non-goals*. Array: the braces are at `new`'s column 16 and the element at 20, per FMT-BREAK-046 and FMT-INDENT-022, and `: 3, 4` keeps the author's layout. Comments: `( /* e */b`, with `b` at 31 and the inner `?` at 35, and `: 2 /* f */)`, per FMT-SPACE-013. I recomputed every column by hand. |
| 3 | closed | The change doc lists the accessor cell (`Q` and `R`, before and after) and a new section, *A container that keeps the author's layout of its elements* (tuple, array initializer, one-line switch arms). Its *Decisions* paragraph names the accessor attribute and FMT-BREAK-024. I formatted the container block's input twice on the head: the output equals the *after* block, and the second pass changes nothing. |
| 4 | closed | The remark now says "before the list, binary-operator, and chain rewriters and the conditional rewriter's second run". This matches `LineBreakPhase.CreateRewriters`: `TernaryLineBreakRewriter(…, true, …)` runs at line 42 and `(…, false, …)` at line 58, and the second `ContinuationJoinRewriter` run is at line 48. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | low | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ParenthesizedNestedConditionalLayoutTests.cs`, lines 1–2 | – | – | PR-introduced | The repair replaced the last uses of `System.Linq` (`Select`, `Where`) and `System` (`StringComparison`) in this file with `AssertRuleResult`. That leaves `using System;` and `using System.Linq;` unused.<br>I confirmed it by building `Reihitsu.Formatter.Test` in a temporary worktree of `674a320` with both directives (and the blank line behind them) removed: 0 warnings, 0 errors.<br>The build does not flag it, because test projects do not set `EnforceCodeStyleInBuild`. Only the three `src` projects do.<br>This is dead code in the source, not a comment, so it does not qualify as `text cleanup`. | Remove the two `using` directives and the blank line behind them (cleaner, form-only). |

## Guard scope
_N/A — the repair adds or changes no predicate, guard, or exemption. The production delta is one comment line. The guard table in `10-auditor.md` still holds, because the code it traced is unchanged._

## Policy ownership
_N/A — the repair changes no policy and adds no owner. The ownership table in `10-auditor.md` still holds._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NestedConditionalListLayoutTests.AccessorListWhoseAccessorAttributeHoldsABareNestedConditionalIsLaidOutOverSeveralLinesInOnePass` | FMT-BREAK-024/-027 multi-line accessor list, FMT-BREAK-018 and FMT-INDENT-020 columns, on the **first** pass (FMT-PIPE-004) | `main`'s first pass (`int Q { get; [A(T⏎…⏎: 3)] set; }`); any other line or column; a second-pass change | `AssertRuleResult` (pass 1 against expected, LF and CRLF, pass 2, each phase alone) | adequate |
| `…HoldsAParenthesizedNestedConditional…InOnePass` | as above, for the parenthesized form (answer 2A) | `main`'s one-line output; the inner operators at the outer stair's columns | `AssertRuleResult` | adequate |
| `ParenthesizedNestedConditionalLayoutTests.ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpreadAndTheirElementListsKeepTheirLayout` | Tuple keeps `, 4` on the last line (*Non-goals*). Array braces on their own lines at `new`'s column (FMT-BREAK-046, FMT-INDENT-022), element list as written. | `4` moved to its own line; braces left on the `new[]` line; a wrong column | `AssertRuleResult` | adequate |
| `…CommentsInsideTheParenthesesOfASpreadNestedConditionalStayBehindTheirTokens` | `/* e */` stays behind `(` and `/* f */` behind `2`, with FMT-SPACE-013 spacing and FMT-INDENT-020 columns | a comment moved to another line (FC-004); a space changed; a column changed | `AssertRuleResult` | adequate |

Check 10, visible output decided:
- **Accessor cells.** Demanded by FMT-BREAK-018 with answer 2A, together with the unchanged FMT-BREAK-024 (second sentence) and FMT-BREAK-027.
- **Tuple and switch-arm cells.** Demanded by the line-breaks *Non-goals*, which are unchanged.
- **Array cell.** Demanded by the unchanged FMT-BREAK-046 and FMT-INDENT-022.
- **Comment cell.** Demanded by the unchanged FMT-SPACE-013.

No expected value is undecided, and no rule page changed.

## Failure classes dismissed

- **FC-001, FC-002, FC-015, FC-044:** no guard, predicate, owner, or modelled result changed in the repair.
- **FC-004, FC-005, FC-019–FC-021:** the trivia matrix is unchanged since the first audit. The new comment test now pins the comment lines exactly.
- **FC-006–FC-009, FC-011, FC-013, FC-014, FC-018, FC-022–FC-030, FC-036, FC-038–FC-043:** no compiled change. The text-only proof for the comment edit is recorded in `13-cleaner.md` (PASS).
- **FC-010, FC-012:** every new test runs LF, CRLF, and the second pass through `AssertRuleResult`.
- **FC-016, FC-027:** the accessor-list member of finding #1 is now tested. The first audit's enumeration of the class's other members stands.
- **FC-017:** finding #2 closed; see *Assertion adequacy*.
- **FC-031:** finding #4 closed. The changed remark matches the rewriter order.
- **FC-032:** no compiled change in the repair.
- **FC-033, FC-035:** I recomputed every expected column myself, and the change doc's container *after* block equals the head's output.
- **FC-037:** the cleaner's text-only claim is backed by `scripts/verify-text-only.sh`.

## Architecture findings
_None._

## Hints

- **`ContinuationJoinRewriter.cs` line 42.** The changed line is 153 characters long, and the cleaner did not rewrap the paragraph around it. No convention is broken (`src` holds 262 doc-comment lines over 140 characters), so this is not a finding. If the cleaner touches the tree again for #5, it could rewrap the paragraph at the same time.

## Follow-up candidates
_None._
