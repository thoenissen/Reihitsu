Role: auditor
Commit: 5b7ca0f57c5dedba55b08bbfc1abcd9fb0e3886d
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Scope

Full audit of thoenissen/Reihitsu#1521 (`agent-filed`), behavior-change lane.

- Head: `5b7ca0f57c5dedba55b08bbfc1abcd9fb0e3886d`. `git rev-parse HEAD` gives this commit, and the working tree is clean.
- Base: `origin/main` at `962b68507a97ccf02a999346765886985fb5e46e`, which is an ancestor of the head (`git merge-base --is-ancestor`).
- `git diff --shortstat origin/main...HEAD -- src` gives 4 files, +58/-4. Under `tests` it gives 2 files, +1083/-6. The files are the ones `06-implementer.md` and `05-test-implementer.md` name.
- `scripts/lane-check.sh behavior-change` confirmed the lane.

Reads: `squad/README.md`, `failure-classes.md`, `sdd/policy.md`, `findings.md`, `sdd/formatter-architecture.md`, `lanes.md`, `maintainer.md`, `00-lead.md`, `03-skeptic.md`, and `04` through `08`. I also read the spec diff (FMT-PIPE-017, -023, -024, -036, RH5403-003), the change doc `sdd/changes/2026-12/else-if-target-under-else.md`, and the production and test diffs.

Counterparts I opened outside the diff:
- `LayoutComputer.Compute`, to check phase order: the shift runs, then the alignment sweeps, comments, and `KeptPartLayout.Place`.
- `LayoutModel.ShiftRange`.
- `ContinuationLineContributor.TryGetLineColumn`.
- `KeptPartLayout.RecordRawStringLinesLeftOfTarget` and `PlaceLine`, the two readers of the line-start column.
- `ReihitsuFormatter.FormatNodeInDocumentAsync` (both overloads).
- `RH5403…CodeFixProvider.ApplyCodeFixAsync` and `GetOwnBlocks`.
- Every `FormatNodeInDocumentAsync` caller in `src/Reihitsu.Analyzer.CodeFixes`. Only RH5403 passes an `IfStatementSyntax`. RH5302 passes a `BinaryExpressionSyntax`, RH5111 an assignment, declarator, property, parameter, or enum member, and `BlankLineCodeFixUtilities` passes members.
- `StatementBracesCodeFixProviderBase.FindLineAnchor` with SHARED-BRACE-002/003.
- `SyntaxIndentationUtilities.GetEmbeddedStatement`.

Fixtures are outside the repository, in `/tmp/aud1521/in`, `in2`, `in3`, and `in4`; their outputs are in `out` and `doc`.
- `scripts/compile-fixture.sh` compiled every fixture.
- `scripts/apply-fix.sh RH5403` over all four directories gave 30 fixed under LF and CRLF, with 0 invalid-result, 0 line-ending-drift, 0 not-converged, and 0 no-progress. One fixture, `d_raw_body`, gave no-diagnostic, as intended: its block spans lines.
- Inputs and outputs, all on the target side of FMT-PIPE-036:

  | Fixture | Input | Fix output |
  |---|---|---|
  | `a_lambda_cond` | a statement-lambda block in the `else if` condition | the lambda block keeps its alignment under `i =>`; braces in column 8 |
  | `b_raw_cond` | a multi-line raw string in the condition | content and closing quotes unmoved; braces in column 8 |
  | `c_switch_cond` | a switch expression in the condition | its braces stay aligned; braces in column 8 |
  | `h_initializer_cond` | an array initializer in the condition | its braces stay aligned; braces in column 8 |
  | `g_wrapped_nonaligned` | `&& z` on a continuation line | `&& z` aligned under `y`; braces in column 8 |
  | `e_cuddle_else` | `} else if (y) { … } else { … }` | braces in column 8; trailing `else` in column 8 |
  | `f_comment_linestart` | `/* c */ else if` | braces in column 8, the line-start column |
  | `i_tab_inside` | a tab inside the target | braces in column 8 |
  | `in2/a_unbraced_then` | `else if (y) M(y, y); else { … }` | the switch-case/brace transform braces the then-branch; both blocks in column 8 |
  | `in2/b_chain_oneline` | a three-link chain on one line | every link in column 8 |
  | `in2/c_unbraced_then_own_line` | the then-branch on its own line | both blocks in column 8 |
  | `in2/d_nested_in_switch` | the chain inside a switch section | braces in column 16 |
  | `in3/a_multiline_part`, `in3/b_multiline_part_elseif` | a multi-line kept part next to the reported block | the kept part does not move |
  | `in4/a_raw_trailing`, `in4/b_cuddle_raw_trailing` | a multi-line raw string in an already laid-out trailing `else` | the trailing `else` and the raw string do not move |

- `scripts/format.sh` over the LF outputs changed only these:
  - the final newline;
  - `e_cuddle_else`, where whole-document formatting breaks `} else`, which is outside the fix's target (answer 2B);
  - `d_raw_body`, which is unchanged input.
- `scripts/apply-fix.sh --diagnostics-only` ran on the outputs for RH5101, RH5103, RH5201 to RH5206, RH5302, RH5401 to RH5419, RH5026, RH5036, RH5037, and RH5039. Only two diagnostics were found, and both are pre-existing ones that the input already has:
  - RH5402 on the unchanged `d_raw_body`;
  - RH5037 on `/* c */` in front of `else` in `f_comment_linestart`.

  RH5204 found nothing on any output (FC-007).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, the `<remarks>` of the public `FormatNodeInDocumentAsync(Document, SyntaxNode, CancellationToken)` (lines 171–177) | FC-031 | – | PR-introduced | The remarks list the facts captured before the phases run: depth, first-token column, line-start column, and the construct. They say the target's first token keeps its column "and the target's other lines are laid out from that column (FMT-PIPE-017, FMT-PIPE-018)". This method's behavior changed for the `if` of an `else if` on its `else`'s line, whose lines placed by the depth are now laid out from the line-start column (FMT-PIPE-036). The remarks name neither that exception nor the new else-if-line fact. The in-body comment of the four-argument overload was updated (line 236); this public documentation was not. | Add one sentence that names the exception and the fact, for example: "for the `if` of an `else if` on its `else`'s line, the lines placed by the depth are laid out from the start of that line instead (FMT-PIPE-036)". |
| 2 | low | `sdd/specs/formatter/pipeline.md`, FMT-PIPE-018, second paragraph | FC-031 (spec text) | – | same requirement | The paragraph still says "the indentation phase lays out the target's other lines from that column, which the first-token column gives it for a target of `FormatNodeInDocumentAsync` (FMT-PIPE-017, FMT-PIPE-024)". FMT-PIPE-017 now names the FMT-PIPE-036 exception, but FMT-PIPE-018 states the unqualified rule. A reader of FMT-PIPE-018 alone gets column 13 for the `else if (y)` braces, where FMT-PIPE-036 gives column 8. | Qualify the sentence with the exception, for example "…for a target of `FormatNodeInDocumentAsync`, apart from the lines FMT-PIPE-036 lays out from the line-start column…". |
| 3 | low | `sdd/changes/2026-12/else-if-target-under-else.md`, `Decisions` and `Alternatives considered` | – | – | same requirement | The maintainer's batch-3 reply is not in the change doc. The reply covered `while (b) if (x) { } else if (y) { … }`: no special handling for this shape, the output is what the general mechanism gives. Decision 10 applied it as column 8, the line start. The rejected column-12 option is not listed either. `00-lead.md` records the answer, but `sdd/work/` is deleted before publishing. `maintainer.md` (*Escalations*, last paragraph) has the answer recorded where it takes effect, the change doc's `Decisions` or the spec, and the spec states only the general rule. The output that the test `FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts` pins is decided, through `00-lead.md` *Maintainer answers*; only its record in the change doc is missing. | Add a `Decisions` subsection for the batch-3 answer, and list column 12 under `Alternatives considered` as rejected by that answer. |

Why `pass, text cleanup`:
- Finding 1 is an XML documentation comment, with no compiled behavior, diagnostic, or rule metadata.
- Findings 2 and 3 are Markdown under `sdd/`.

None of them changes a column the code produces.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Else-if-line fact (`ReihitsuFormatterHelpers.ComputeElseIfLine`) | The root's kind (`IfStatementSyntax`), its parent's kind (`ElseClauseSyntax`), and the document line of `elseClause.ElseKeyword.SpanStart` against the line of `ifStatement.GetFirstToken().SpanStart` | The two conditions of FMT-PIPE-036: the `if` of an `else` clause, and the `else` and `if` keywords on one line. The first token of a compiling `if` statement is its `if` keyword. | Agree on both sides of each condition. These cases give `true`: `else if`, `else /* c */ if`, `} else if`, `if (x) { } else if`, and the loop header. These give `false`: `else // c` ⏎ `if`, `#pragma` between `else` and `if`, `else /* a` ⏎ `b */ if`, `else while`, `a++; if`, and `L: if`. Each case is pinned by a test, which `05-test-implementer.md` lists. | ok |
| Split of the root shift (`LayoutComputer.ShiftToRootFirstTokenColumn`) | Model lines `0..firstTokenLine` get the first-token delta, and lines `firstTokenLine+1..` get `rootLineStartColumn - placedColumn` | FMT-PIPE-036 / FMT-PIPE-017: the `if` keyword keeps its column, and lines placed by the depth go from the line start. A detached `else if` root has nothing in front of its `if` (`else` and its trailing trivia are outside it), so only the first token is placed on the first line. `ShiftRange` touches only placed lines. Later passes override the shift where they own a line: alignment contributors (FMT-PIPE-017 *anchor*), `CommentIndentationContributor`, and `KeptPartLayout.Place`. | Agree. Fixtures `a_lambda_cond`, `b_raw_cond`, `c_switch_cond`, `h_initializer_cond`, and `d_anchor` keep their anchored lines. | ok |
| Continuation line from the first line (`ContinuationLineContributor.TryGetLineColumn`) | The first-token line reads `RootLineStartColumn`; other lines read the model | FMT-INDENT-034, unchanged. FMT-PIPE-036 keeps it. | Agree. In `g_wrapped_nonaligned`, `&& z` is aligned by the binary-operator alignment, and the braces stand in column 8. | ok |
| Kept-part bound (`KeptPartLayout.PlaceLine`, `RecordRawStringLinesLeftOfTarget`) | A kept line, or a raw-string line, left of `RootLineStartColumn` makes the part fail | The new shift moves lines left, to the line start, but never left of it: the body is at line start + 4, and the trailing `else` at line start. | Agree. `in3` and `in4` keep their multi-line parts and raw strings unmoved. | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The else-if-line fact | `rg -n "ElseClauseSyntax" src`. The only owner of "the `if` of an `else` on the `else`'s line" is `ReihitsuFormatterHelpers.ComputeElseIfLine`. The other hits decide other questions: `SyntaxIndentationUtilities` (level), `ControlFlowBraceTransform` (the token behind the `if`), `StatementBracesCodeFixProviderBase` (the brace anchor), `ContinuationLineContributor`, `StatementBlockParentPolicy`, RH5037, and RH5204. | one owner |
| Line-start column | `ReihitsuFormatterHelpers.ComputeDocumentLineStartColumn`, reused. Its readers are the new shift, `ContinuationLineContributor`, and `KeptPartLayout`. | one owner |
| Column of the braces of an `else if` body | Whole-document formatting: `SyntaxIndentationUtilities.GetEmbeddedStatement` (`ElseClauseSyntax { Statement: IfStatementSyntax } => null`) with the indentation phase. Node-level `FormatNodeInDocumentAsync`: FMT-PIPE-036 (new). Manual brace fixes RH5405/RH5406/RH5407: `StatementBracesCodeFixProviderBase.FindLineAnchor` (SHARED-BRACE-002/003, pre-existing; it does not route through the formatter). | The three agree wherever more than one produces output: the `else` that starts its line, and `}` in front of the `else`. The brace fixes withhold where other code or a comment stands in front, and that is a supported end state. The run adds no copy; it removes a disagreement. See *Hints*. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 15 RH5403 target-side tests in `05-test-implementer.md`: `…ElseIfPutsTheBracesUnderTheElse`, `…TrailingElse…`, `…ChainOfOneLineElseIfs…`, `…ThirdLink…`, `…BehindAClosingBrace…`, `…BehindAWholeIfOnOneLine…`, `…BehindALoopHeader…`, `…BehindAReportedIfOnOneLine…`, `…CommentBetweenElseAndIf…`, `…WrappedCondition…`, `…IndentedWithTabs…`, `…InALambdaBody…`, `…EmbeddedStatementOfALoop…`, `…HoldingAReportedIf…` | The exact fix output, byte for byte with line endings, under LF and CRLF; Fix All; no RH5403 left after the fix | A brace, body, or trailing-`else` column other than the line start; a moved anchored line; a CRLF drift; a leftover diagnostic. Every target-side test failed on `main` on the column alone (05). | `VerifyCodeFixWithEndOfLine`; the stepwise cells add `TryApplyCodeFixAtAsync` and `Verify`, or `VerifyEachCodeFixWithEndOfLine` | adequate |
| The four formatter-clean RH5403 tests (`a_elseif`, `b_chain`, `h_trailing_else`, `v_two_elseif`) | The fix output is a whole-document fixed point (SHARED-FIX-007) | Whole-document formatting changes the output | `AssertFormattingChangesNothing` | adequate. `r_cuddle` and `c_sameline` are correctly left out, because whole-document formatting breaks `} else` there, outside the fix. |
| The 7 RH5403 other-side tests (`a++; if`, `while (b) if`, `L: if`, `else while`, `else // c`, `#pragma`, `else /* a⏎ b */ if`) | Each output keeps its braces under its keyword (FC-003 boundary) | Braces move to the line start | `VerifyCodeFixWithEndOfLine` | adequate |
| Detached-root F tests: two updated, two new | `FormatNodeInDocumentAsync` output for the `else if` target, and for the `if` on its own line below `else // c` | A column other than the expected one; instability on the second pass; tab or CRLF variance | `AssertFormatsTarget`: LF and CRLF, a space and a tab inside the target, and a second pass | adequate |

## Failure classes dismissed
- FC-001, FC-002: the guard states both qualifiers of FMT-PIPE-036 as explicit conditions, and its span matches them (*Guard scope*).
- FC-004, FC-005, FC-019, FC-020, FC-021: the change joins, collapses, and moves no token or trivia. The trivia gaps between `else` and `if` are all tested: a block comment on one line, a line comment, a directive, and a multi-line comment. `in2/a_unbraced_then` and `f_comment_linestart` keep their comments.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-045: the syntax the fix writes is unchanged, and only columns move. Raw strings in the condition (`b_raw_cond`) and in a kept trailing block (`in4`) are unmoved and compile.
- FC-007: RH5204 and the other layout rules I ran report nothing new on the outputs (*Scope*).
- FC-008: Fix All over chains and nested ifs is tested (`v_two_elseif`, `k_fixall_chain`, `t_nested`).
- FC-009, FC-018, FC-030, FC-036: no new action, no rename, and the formatted node is unchanged.
- FC-010, FC-011, FC-012: no phase loop or new edit. `AssertFormatsTarget` checks the second pass, and the formatter-clean tests check whole-document stability.
- FC-013, FC-014: no new rule. The outputs are RH5204-clean, and the cuddled `} else` that whole-document formatting breaks is outside the target.
- FC-015, FC-016: see *Policy ownership*. The sibling statement on the `else`'s line (`else while`) is decided as the other side. The context entry point is undecided by spec, with no caller (`sdd/policy.md`, *Supported inputs*). `FormatNode` already gives column 8 and is pinned (FC-028).
- FC-017: see *Assertion adequacy*.
- FC-026, FC-027: chain links 1 to 3, a nested `if`, and these parents: a block, a lambda body, a loop's embedded statement, and a switch section (`in2/d_nested_in_switch`).
- FC-028: the change brings `FormatNodeInDocumentAsync` in line with `FormatNode`, both column 8, and the existing tests pin both.
- FC-029: no key/value layout.
- FC-031: two places are left over, findings 1 and 2. The changed method summaries (`ShiftToRootFirstTokenColumn`, `RootElseIfLine`, `ComputeElseIfLine`) and the in-body comment in `ReihitsuFormatter` describe the new code.
- FC-032: the implementer's project runs came after the compiled change.
- FC-033, FC-034, FC-035: the tests apply the fix to raw text under both line endings. The expected values come from the spec, written before production code, and failed on `main`.
- FC-037: no text-only claim.
- FC-038 to FC-043: no unsupported shape is declared or touched.
- FC-044: the fact is a document fact that the entry point reads, not a model of a later phase's column. The indentation phase still decides every column.
- FC-046: one constant-cost check per call, on a cached `SourceText`, with no walk.
- The *Tab width* matrix: these cells are tested: a tab in front of the target (`o_tabs`: two tabs count as two columns, braces behind two spaces, as FMT-PIPE-017 counts), and a tab inside the target (the F tests, `i_tab_inside`). The whole-document cell is unchanged.
- Other matrices: these do not apply, because the change has no declaration move, list pick, type read, built token pair, ordering move, or anchor computed by both an analyzer and the formatter: *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Converted type*, *Cost*, *Anchor token*, and *Ordering*.

## Architecture findings
_None._ No defect has a structural cause.

The braces of an `else if` body are stated in three places (*Policy ownership*), and all three agree. Only a defect makes an architecture finding (`findings.md`), so this is a hint.

## Hints
- **Three statements of the brace column of an `else if` body, all pre-existing apart from FMT-PIPE-036.**
  - SHARED-BRACE-002 (`StatementBracesCodeFixProviderBase.FindLineAnchor`) states the column for the manual brace fixes.
  - The indentation phase decides it for whole-document formatting.
  - FMT-PIPE-036 now decides it for the node-level target.

  They agree today. A later change to any one of them, for example the 2A follow-up on `while (b) if`, has to check the other two.
- **`o_tabs` output.** In a tab-indented file the fix writes the `else if` braces with two spaces under `→→else`. That is correct by FMT-PIPE-017's one-column-per-tab count, which is pre-existing and decided. An editor with a tab width of 4 shows the braces left of the `else`. `main` wrote seven spaces, so this is not a regression. I note it only so the PR's reviewer is not surprised.

## Follow-up candidates
_None_ beyond those already recorded in `00-lead.md`.
