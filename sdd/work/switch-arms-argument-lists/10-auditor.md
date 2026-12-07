Role: auditor
Commit: bf96b88368cbe1a4d99058716ca8bbec283f9100
Verdict: pass, text cleanup

My prompt named the issue, the slug, the branch, the head and base SHAs, and the files to read. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `bf96b88368cbe1a4d99058716ca8bbec283f9100` (checked out, clean tree). `origin/main` is `2647cdfc736082b263e7c343b1007b903ce7cf89` (fetched; matches the prompt) and is an ancestor of the head. The diff matches the handovers:
- production: `AttachedPartLineStartRewriter` and `LineBreakInitializerRewriter`, 71+/13-;
- tests: the two new regression files, seven changed formatter tests, and the RH5101, RH5102, and RH5206 analyzer and formatter tests;
- specs, the change doc, the RH5206 rule page, `sdd/formatter-architecture.md`, and `sdd/work/`.

`scripts/lane-check.sh behavior-change`: confirmed.

Read in full: the issue (thoenissen/Reihitsu#956, `agent-filed`), `00-lead.md` (answers 1A to 7A, decisions 1 to 11), handovers 01 to 09, FMT-BREAK-001/008/012/038/039/059/060, the FMT-BLANK-019, FMT-PIPE-014, and indentation non-goal diffs, the RH5101, RH5102, and RH5206 spec diffs, the change doc's *Decisions*, and the policy, findings, lanes, maintainer, failure-classes, and formatter-architecture files.

Counterparts opened outside the diff:
- `LineBreakPhase.CreateRewriters` (rewriter order);
- `LineBreakListRewriter.CollapseCloseParenToParameterLine`;
- `LineBreakTriviaUtilities.JoinGaps`, `CollapseSeparatorsToPreviousElementLine`, and `WouldJoinAcrossUnjoinableTrivia` → `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`;
- `TokenGapNormalizer.EnsureTokenStartsLine`;
- `LineBreakBlockRewriter.VisitSwitchExpression`;
- `TernaryLineBreakRewriter` (first pass);
- `ListElementInteriorJoinRewriter.IsOwnedGap`;
- the RH5101, RH5102, RH5106, RH5203, RH5206, and RH5030 analyzers, and the RH5101, RH5102, and RH5206 fixes.

Probes: fixtures in `/tmp/aud956/{a..e}`. Each was formatted with `scripts/format.sh` twice; the second pass changed nothing in every probe. The CRLF probe compiled (`scripts/compile-fixture.sh`) and kept 59 of 59 CRLF line endings. Every output matched FMT-BREAK-059 and FMT-BREAK-060:
- `)` behind `///` and `#pragma` kept on its own line;
- `} // c⏎)` kept on its own line;
- `Foo(Bar(1⏎)⏎)` → `Foo(Bar(1))`;
- tuple element: `Foo((1, 2⏎)⏎)`, where the tuple keeps its `)` line and the outer `)` joins behind it;
- `typeof(C⏎)` kept (not an argument list);
- query clauses, `nameof`, `if` condition, object creation with an initializer, conditional branches, `$@"{Foo(4⏎)}"`, and lambda and accessor attributes;
- the FMT-BREAK-059 query-clause and `stackalloc` cells: `Foo(from x in xs … select Bar(x⏎), 2)` → `Foo(from x in xs … select Bar(x), 2)`, and `Span(stackalloc int[] { Bar(1⏎) }, 2)` → `Span(stackalloc int[] { Bar(1) }, 2)`;
- switch arms: `/** c */` and a multi-line `/* a⏎b */` behind a comma, `#if DEBUG` disabled arms staying as written, the switch expression as a last argument with comma-first arms and a trailing comma (`});`), and an arm whose value needs both joins.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer/Rules/Layout/RH5206SwitchExpressionBracesShouldBeAnchoredAnalyzer.cs:95-96` | FC-031 | – | PR-introduced | The inline comment justifies checking only arms that start a line with "arms that share a line with a previous arm are never split, so checking their column would flag shapes the formatter leaves intact". After FMT-BREAK-060 the formatter splits every such arm, so the stated reason is false. The analyzer's behavior is still right: RH5206 *Non-goals* exclude whether arms share a line. The test implementer already corrected the same claim in the summary of `VerifyNoDiagnosticForArmsSharingALine`, but not here. Comment only; cannot reach compiled behavior or diagnostics. | Restate the reason as the rule's non-goal: whether arms share a line is not RH5206's question (the formatter splits them, FMT-BREAK-060), so only arms that start a line are checked for their column. |
| 2 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakTriviaUtilities.cs:147-150` (summary of `CollapseSeparatorsToPreviousElementLine`); `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs:13-21` (class summary) | FC-031 | – | PR-introduced | The helper's summary lists the lists whose commas it moves: parameter, argument, and attribute argument lists, initializers, collection expressions, and patterns. It now also serves switch-expression arms (new `LineBreakInitializerRewriter.VisitSwitchExpression`, FMT-BREAK-038 extended), and the summary does not name them. The phase's class summary lists what the phase handles and names neither one arm per line nor the `)` join, which `sdd/formatter-architecture.md` now names for the phase. Both are incomplete rather than false. XML documentation only; cannot reach compiled behavior. | Add the arms of a switch expression to the helper's list, and add one arm per switch-expression line and the closing-parenthesis join of an argument list to the phase summary. |

Why `pass, text cleanup`: both findings are confined to an inline `//` comment and XML documentation comments. Neither reaches compiled behavior, a diagnostic, or rule metadata. No other finding was confirmed.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether the `)` of an argument list or an attribute argument list joins (FMT-BREAK-059, FMT-BREAK-001) | `previousToken.TrailingTrivia` + `)`.LeadingTrivia: the whole gap (`SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`; comments including documentation comments, directives, and disabled text) | `LineBreakListRewriter.CollapseCloseParenToParameterLine` (FMT-BREAK-011) uses the same `WouldJoinAcrossUnjoinableTrivia` on the same gap. Its line-break test is `TokenGapUtilities.HasLineBreakBetween`, where the new code uses `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`; the two differ only where a comment or a directive carries the line break, and both refuse those gaps | Agree on every joinable gap | ok |
| Which `)` tokens the join selects (`IsArgumentListCloseParenthesis`) | `CloseParenToken` whose parent is `ArgumentListSyntax` or `AttributeArgumentListSyntax` | The spec scope is every parenthesized argument list (invocation, object and implicit object creation, constructor initializer, primary-constructor base, `with(…)`) plus attribute argument lists. FMT-BREAK-014 owns the bracketed list; tuples and `typeof`/`default`/`checked` keep their lines | Agree. Probed: `typeof(C⏎)` and the tuple kept; `nameof(Bar⏎)` joined | ok |
| The join stays inside the formatting root | `root.FullSpan.Contains(previousToken.Span)` | Same condition as the attached-part gaps. The RH5101 and RH5102 fixes format the `ArgumentListSyntax`, so `(` is inside the root | Agree | ok |
| The fix side of the `)` join (RH5101, RH5102) | `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(argumentList)`: wider than the gap | The formatter guard above | The fix withholds itself before the formatter could meet a comment in the `)` gap, so a fix is never offered that changes nothing (FC-009) | ok |
| Which arms get a line break (FMT-BREAK-060) | Arms with index 1 and up; `EnsureTokenStartsLine` judges the line start with `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex` (SHARED-BLANK-008 counting) | Index 0: `LineBreakBlockRewriter.VisitSwitchExpression` → `BracePlacer.EnsureFirstContentOnNewLine`. RH5206's `IsFirstTokenOnLine` counts by line numbers, so a `/* a⏎b */` in front of an arm counts there but not here | The arms are split between two owners with no gap or overlap. The analyzer difference only decides which arms RH5206 checks for column, and after formatting every arm is aligned on its own line (probed) | ok |
| The comma move between arms (FMT-BREAK-038) | `HasLineBreakBetween(arm.GetLastToken(), comma)` | Precheck FMT-UNSUP-009 refuses a comment, directive, or disabled text between an arm and a comma on a later line. Pinned by `UnsupportedListSeparatorCommentTests` "Switch expression arms" and reproduced in my probe (refused) | Agree: the helper's "gap holds only whitespace" precondition holds | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A closing parenthesis joins its last element | `LineBreakListRewriter.CollapseCloseParenToParameterLine` (parameter lists, FMT-BREAK-011) and `AttachedPartLineStartRewriter.CanJoin` (argument and attribute argument lists, FMT-BREAK-059): `rg -n "CloseParenToken" src/Reihitsu.Formatter/Pipeline/LineBreaks` | Two requirements with deliberately different counting points: answer 5A ties FMT-BREAK-059 to FMT-BREAK-039's `(` join, which lives in this rewriter. Both use the one trivia guard and the one join writer (`CreateJoinedTrailingTrivia`, `RemoveLeadingEndOfLineAndWhitespace`). No private copy; ok |
| Trivia guard for joins (FMT-BREAK-001) | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (Core), forwarded by `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` | One owner; ok |
| Comma that starts a line moves behind the element (FMT-BREAK-038) | `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine`, called by the list and initializer rewriters (now also for arms): `rg -n "CollapseSeparatorsToPreviousElementLine" src` | One owner; ok (summary gap is finding #2) |
| Each switch-expression arm starts its line (FMT-BREAK-060) | `LineBreakInitializerRewriter.VisitSwitchExpression` (arms 1 and up); `LineBreakBlockRewriter.VisitSwitchExpression` (braces, first arm); `SwitchExpressionContributor` (columns only): `rg -n "SwitchExpression" src/Reihitsu.Formatter/Pipeline/LineBreaks`, `rg -n "\.Arms" src` | Split by position with no overlap; the line-start fact is the shared `EnsureTokenStartsLine` / `TokenGapAnalysis`; ok |
| How a removed line break counts for the surrounding construct | Rewriter order in `LineBreakPhase.CreateRewriters` plus FMT-BREAK-012/014/018/022/039/040/041/047/058/059 | Pre-existing architecture finding from the skeptic, already decided (`00-lead.md` row 7: narrow fix plus follow-up). The `)` join sits in the same rewriter and pass as the `(` join, so it adds no new order point |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ArgumentListClosingParenthesisJoinTests` (17 methods, 19 data rows across the `[DataRow]` methods) | FMT-BREAK-059 exact output, all parents, last-argument shapes, trivia matrix, counting rule | Any `)` kept or wrongly joined, any change of the surrounding list, conditional, or collection layout | `AssertRuleResult`: exact text, LF and CRLF, second pass, phase stability | Strong. The query-clause and `stackalloc` cells named in FMT-BREAK-059 are not pinned for `)`. I probed both and they hold; the interpolation-hole and array-initializer rows pin the same counting point (hint) |
| `SwitchExpressionArmLineStartTests` (13 `AssertRuleResult` methods) | FMT-BREAK-060 and FMT-BREAK-038 exact output, parents, interpolation versions, conditional groups | An arm left behind another, a comma left at a line start, a C# 10 non-verbatim interpolation changed | `AssertRuleResult` (C# 10 and 11 parse options where relevant) | Strong |
| `SwitchExpressionArmLineStartTests.MultiLineDocumentationCommentBehindTheCommaOfAnArmIsStable` | Idempotency only | A second pass changing the output | `AssertSecondPassIsStable` | Adequate for its stated purpose: the blank line in front of the relocated `/** */` is the pre-existing question dropped in `00-lead.md` row 9, and it carries no requirement tag. The arm split itself is pinned elsewhere |
| RH5101, RH5102, and RH5206 `Fix…` tests | RH5101-003, RH5102-003, and RH5206-003 results, converging in one fix (FC-007) | A different fix result, or a diagnostic left after the fix | `VerifyCodeFixWithEndOfLine` under LF and CRLF: the verifier also requires a fixed state with no diagnostics | Strong |
| `FixAll…` (RH5102 nested and separate lists, RH5206 nested switches) | FC-008 on nested spans | A Fix All result that differs or does not converge | `Verify` (iterative and Fix All), LF and CRLF | Strong |
| `RH5206…FormatterTests.VerifyFormatterPutsEachArm…`, `RH5102…FormatterTests.VerifyListWrappedOnlyInFrontOfClosingParenthesisIsJoinedWithoutAReport` | FC-013: the formatter output is not reported | A diagnostic on the formatter output | `VerifyFormatter(source, fixed)` | Strong |
| Changed existing tests (PrefixChainAnchor, StrandedDocumentationLineStart, ArrayInitializerBraceLine, AssignmentInsideArgumentList ×2, NonVerbatimInterpolationLineBreak, ThrowOperandPrecedence, PositionalPatternClosingParenthesisBlankLine) | Unchanged requirements, applied to the new `)` and arm layout | A changed column or line | `AssertRuleResult` | Strong; each new expected value follows from 1A, 3A, or 5A and the unchanged requirement it tags. SHARED-CHAIN-007 gives the `.Self()` column one to the right, because `2).Next.Next` is one character longer than `).Next.Next` |

Visible output (check 10): every added or changed expected value in a test of a visible surface (formatter output and code-fix results) follows from answers 1A, 2A, 3A, 4A, or 5A. Those answers are recorded under *Maintainer answers* in `00-lead.md` and in the change doc's *Decisions*. Values outside them follow from unchanged requirements:
- FMT-BLANK, the blank line in front of a comment that starts its line;
- SHARED-CHAIN-007;
- FMT-BREAK-022.

The RH5206 rule page holds the 7A wording.

## Failure classes dismissed
- FC-006: only trivia changes; the joins use `CreateJoinSeparator`, and `)` never merges with the token in front of it. The arm split inserts a line break only between tokens.
- FC-011: no loop until stable; the arm loop is bounded by the arm count.
- FC-012: no later phase inserts a line break in front of `)` or removes one in front of an arm. The array-brace rewriter places `}` in front of a joined `)` (`})`), which is the intended layout.
- FC-014: no new rule.
- FC-018, FC-036: no rename.
- FC-023, FC-024, FC-025, FC-029: no identifier, member-kind, or key/value logic.
- FC-032: the implementer's default run is at 99ff0c3. The commits since then touch only text under `sdd/` and `documentation/`; the validator re-runs the default run.
- FC-033, FC-034, FC-035: the tests were written before the production change, from spec examples and from today's output of the pre-joined input. The issue's own `Foo(a, b⏎)` shape is a spec example. The helper covers both line endings.
- FC-037: no text-only claim.
- FC-038: neither join carries a comment (the `)` join refuses), and the arm split leaves every comment on its side. Every probe's second pass was neither refused nor changed.
- FC-039, FC-041, FC-042, FC-043: no unsupported shape is declared or changed.
- FC-044: no compiler-computed result is modelled.
- Matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, and *Tab width*: no token is removed or built, no declaration moves, and no column is computed.

Checked and holding (not dismissed): FC-001, FC-002, FC-003, FC-004, FC-005, FC-019, FC-020, FC-021 (*Trivia in a gap*: none, `/* */`, `/** */` in Parse and None, `#pragma`, `#if` with disabled text, `//`, on the line and on a line of its own), FC-007, FC-008, FC-009, FC-010, FC-013, FC-015, FC-016, FC-017, FC-022, FC-026, FC-027 (*Parents*, *Picking the last element*), FC-028 (node-level reached through the fix tests; the root condition is the same for `FormatNode` and the document path), FC-030, FC-031 (findings #1 and #2), FC-040.

## Architecture findings

_None._ The run's existing finding (the counting rule for removed line breaks is held by rewriter order and nine spec statements; `00-lead.md` row 7) stands as its follow-up. This change adds no new order point: the `)` join sits in the same rewriter and the same pass as the `(` join it is tied to.

## Hints
- `AttachedPartLineStartRewriter` now also owns a gap that is not an attached part. The class summary and remarks say so explicitly, and the placement is what gives the `)` join the same counting point as FMT-BREAK-039 (answer 5A), so this is not a finding. One detail of `06-implementer.md`'s reasoning is inaccurate: it rejects the list rewriter because it "would decide it after the first ternary pass", but this rewriter also runs after the first ternary pass. Parity with the `(` join is the reason that holds.
- The query-clause and `stackalloc` cells of FMT-BREAK-059 have no `)` test (probed above; they hold). A row in `RemovedLineBreakDoesNotCountForTheConstructAround` would pin them, but the interpolation-hole row already falsifies any move of the join's counting point.
- `ArgumentListClosingParenthesisJoinTests.BlockCommentInTheGapKeepsTheParenthesisOnItsOwnLine` locks a blank line in front of a `/* */` that starts its line (`b⏎⏎/* c */⏎)`). That output is pre-existing (the test passed on the unchanged code), and FMT-BLANK decides it, not this run.

## Follow-up candidates

_None new._ The three candidates in `00-lead.md` stand.
