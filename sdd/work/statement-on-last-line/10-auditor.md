Role: auditor
Commit: 4fb2094208de026e7ec0d4cc255dfc753093dd00
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `4fb2094208de026e7ec0d4cc255dfc753093dd00` equals the checkout and the branch on `origin`; base `origin/main` `2c9067ff4694755edb8b75b6a9dbcd249e801226` equals `git ls-remote` and is the merge base. The diff is what the handovers describe: two production files, eight test files, five specs, the change doc, the rule page. `scripts/lane-check.sh behavior-change`: `confirmed`.

The merge of `main` brought one source change, in the RH5110 analyzer. On the merged tree: `--project analyzer --filter "FullyQualifiedName~RH5103"` 221 passed, `--project architecture` 368 passed.

Executed on 20 fixtures outside the repository, LF and CRLF, with `scripts/apply-fix.sh RH5103`; on 12 of them also with `--diagnostics-only`, before and after `scripts/format.sh`, which ran twice. Three were not judged, because they do not parse (`#!`, `#:`, and deliberate syntax errors); one was refused by the formatter as unsupported. No result was `not-converged`, `invalid-result`, or an analyzer failure.

Requirements of thoenissen/Reihitsu#1156:

| Goal | Result |
|---|---|
| Statement on the predecessor's last line reported and fixed | holds: lambda argument, `if`/`else`, `lock`, `using`, `foreach`, `checked`, local function with and without attributes, array initializer, switch expression, verbatim and raw string, braced section, accessor and constructor bodies |
| Top-level statements reported and fixed | holds, also for `using var`, `await`, deconstruction, `unsafe`, `extern` and attributed local functions, a label, and a statement in an `#else` branch |
| `M(1);⏎M(2);` not reported | holds |
| Both fixed in one application | holds, tests assert one Fix All iteration |
| Change doc, RH5103-001, FMT-BREAK-006, regression tests | present |
| Issue comment (previous section's last statement) | decided by the maintainer, batch 1: not reported; pinned by a test |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Analyzer: is the statement reported (`AnalyzeStatements`) | end line of the closest non-empty predecessor in the list against the start line of the statement; spans without trivia, so a comment behind the predecessor does not count | formatter, FMT-BREAK-006 (`LineBreakBlockRewriter`, `MemberLineStartRewriter`) | formatted output holds no reported pair, except across an empty statement, as SHARED-DIAG-010 now states | agrees |
| Fix: which statement is the predecessor (`GetPreviousStatement`) | same three lists, same skip of empty statements | `AnalyzeStatements` | same lists and skip; a disagreement would only withhold the fix | agrees |
| Fix: which node is reported (`FindNode`, innermost for a tie) | the statement inside a `GlobalStatementSyntax` | the location the analyzer reports, the statement's span | also for attributed, `async`, and `extern` local functions at top level | agrees |
| Fix: gap (`HasEditableLeadingGap`) | last token of the predecessor to the first token of the statement | RH5103-004 | an empty statement, a comment, or a type between the two withholds the fix | agrees |
| Fix: brace line (RH5103-005, unchanged) | line of `{` against the line on which the predecessor starts | column of SHARED-STMT-007, taken from the line of `{` | withheld for a spanning predecessor on the brace's line in a lambda, method, accessor, and `if` block | agrees |
| RH5103-006 at the compilation unit | the compilation unit has no enclosing interpolation, so the guard never skips the top-level list | `StringInterpolationUtilities` | blocks inside an interpolation are still judged on their own node | agrees |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Predecessor of a statement, empty statements skipped | `RH5103…Analyzer.AnalyzeStatements`, `RH5103…CodeFixProvider.GetPreviousStatement` | two owners since before the run, no input on which they differ; decision 5 in `00-lead.md` (cleanup for the register) |
| Preceding statement, empty statements counted | `GetPreviousStatement` in the RH5019, RH5021, and RH5029 analyzers | another policy, not changed |
| Column of a moved statement | `BlankLineCodeFixUtilities.GetMovedStatementIndentation` | one owner; its summary already names top-level statements |
| An empty top-level statement and its neighbour | `MemberLineStartRewriter.IsEmptyGlobalStatement` | one owner, formatter, not changed |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…PredecessorLastLineTests`, reported and fixed (spec examples, nine predecessor kinds, comment on an earlier line, directive, brace on an earlier line) | exact diagnostics, exact text, LF and CRLF | another span, column, or line ending | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine`; both also compare the raw text | adequate |
| `…PredecessorLastLineTests`, withheld (empty statements, comments, shared-line comment, brace line) | diagnostics reported and no action registered | a missing diagnostic or an offered action | `VerifyNoCodeFixIsOffered`, `…InEveryDocumentationMode` | adequate |
| `…PredecessorLastLineTests`, not reported (own line, leading `;`, previous section, C# 10) | no diagnostic | any diagnostic | `Verify` | adequate; the C# 10 row turns compiler diagnostics off only for CS8967, and the C# 11 row is its other side |
| `FixAllMovesAStatementInsideAndBehindAReportedStatementThatSpansLines` | one Fix All equals the single fixes in order | a second iteration or other text | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `…TopLevelStatementTests` | as above for the top-level list | a missing fix, or a column other than 0 | private `VerifyTopLevelCodeFixes`: one Fix All iteration, and every single fix on the raw text | adequate |
| `ManyTopLevelStatementsAreAnalyzedInLinearTime` | linear analysis of the top-level list, with the expected count | quadratic growth or a missing diagnostic | `AnalysisCostVerifier` | adequate |
| `FormatterSplitsAStatementOffThePredecessorsLastLine`, `FormatterSplitsTopLevelStatements` | formatter output is free of RH5103 | a remaining diagnostic or other text | `VerifyFormatter`, LF and CRLF, second pass | adequate |
| `FormatterKeepsAStatementBehindAnEmptyStatementThatStaysReported` | the kept line stays reported | the formatter splits it, or it is not reported | `VerifyFormatterKeepsReportedShape` | adequate |
| `SpecExampleTopLevelStatementsSharingALineAreSplit` | FMT-BREAK-006 example | other text or an unstable second pass | `AssertRuleResult` | adequate |

Visible output is decided for every added or changed expected value: thoenissen/Reihitsu#1116 (Q1, Q3) and batches 1 and 2 for the diagnostics and the rule page; the unchanged RH5103-004, RH5103-005, SHARED-FIX-007, SHARED-FIX-017, SHARED-STMT-007, and FMT-INDENT-002 for the fixes; the unchanged formatter for its tests. The rule page holds the accepted text.

## Failure classes dismissed

Reached and traced or constructed without a defect: FC-001, FC-002, FC-003, FC-004, FC-005, FC-007, FC-008, FC-009, FC-013, FC-015, FC-016, FC-017, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-031, FC-032, FC-034, FC-046. Matrices checked: *Trivia in a gap*, *Parents of the handled node* (the three statement lists), *Picking the last element*, *Cost on the analyzer path* (one walk per file; the fix walks the list once, as for a block).

- FC-006, FC-018, FC-023, FC-024, FC-025, FC-028, FC-029, FC-036, FC-045 — the fix writes whitespace in one gap, reads no name or type, and does not call the formatter.
- FC-010, FC-011, FC-012 — no formatter code changes; the fixtures were stable in a second run.
- FC-014 — FMT-BREAK-006 owns the concern for all three lists.
- FC-030 — only the gap changes.
- FC-033, FC-035 — the tests write the shapes as the issue gives them, with LF and CRLF; the expected values follow from the specs, and the columns of the fix results here were read against SHARED-STMT-007.
- FC-037 — no text-only claim is made.
- FC-038 to FC-043 — no shape is declared unsupported.
- FC-044 — no result of another component is modelled.

## Architecture findings
_None._

## Hints

- An empty first top-level statement behind a using or an extern alias directive stays on the directive's line: `using System; ;` gives `using System;;`. FMT-BREAK-007 asks for its own line and excepts only the statement next to a `;`, and the sentence this run adds to FMT-BREAK-006 ("the first top-level statement starts its line as every member of the compilation unit does") repeats that. Pre-existing in the formatter, which the run does not change. Structural cause: none, the guard in `EnsureMembersStartOnSeparateLines` exempts every empty global statement whatever stands in front of it.
- In a lambda's block whose `{` stands on the declaration's line, the fix is withheld for the first statement behind the predecessor, but offered for the next one when the predecessor starts on a later line: in `Action a = () => { M(1,⏎2); M(3, 4); M(5, 6); };`, `M(5, 6);` moves to the column one level below `Action`. This is what the unchanged RH5103-005 states, and by reading its code, `main` does the same (not run).

## Follow-up candidates

- Extends the recorded candidate on a type behind an empty top-level statement; one class, an empty top-level statement next to something that is not a top-level statement. Failing members: a type behind `;` (recorded), `;` behind a using directive, `;` behind an extern alias directive. Holding member: `;` behind a file attribute list, which starts its own line. Damages no code; no corpus hit in `src/` for the two new members (Scruffy not searched). By the filter: `register`.
