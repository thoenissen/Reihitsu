Role: auditor
Commit: bdc69b590a0f59f12ed6366dd9c16251a5da79d4
Verdict: findings

## Scope

Full audit of `origin/main...HEAD`. Head bdc69b590a0f59f12ed6366dd9c16251a5da79d4, base `origin/main` 448730e32f79bccf2f9d18b5d4480ce673e84d5b, merged into the branch; the working tree was clean. The diff is what the handovers describe: two rules with fixes, the column of a moved label in the fixes of RH5011 and RH5405 to RH5407, specs, rule pages, tests. `scripts/lane-check.sh behavior-change`: confirmed. First audit of the run; the prompt carried no intended fix, suspected cause, or hoped-for verdict.

Executed, besides tracing, with a throw-away harness outside the repository on the cleaner's Release assemblies (built at 4f6e520; only handovers changed since):

- About 1,300 generated `switch` statements (nested up to three deep; random gaps with no space, spaces, line breaks, blank lines, `/* */`, `//`, stray `;`; bodies of `if`/`else`; inside a one-line `while` or `if`; LF and CRLF). For RH5122, RH5123, RH5011, RH5405, RH5406, and RH5407: the reported spans of the two new rules equal an independent computation; the fixes keep every token (braces aside), every comment, and the line ending; repeated Fix All equals the single fixes applied in document order; the fixes of all these rules with RH5103, RH5403, RH5204, and RH3102 run in turn reach a fixed point; without comments, no RH5122 or RH5123 report is left there. No failure.
- Every fixable rule over 8 further fixtures with labels behind code (comments, regions, one-line blocks, `else if`, object creation): only RH5122 and RH5011 put a label at the start of a line there, which agrees with the scope of RH5122-004. Of the brace rules, no reported body in these fixtures had both a label behind it and an offered fix.
- `scripts/apply-fix.sh` RH5122 and RH5123 over `$"` and `$"""` strings on one line, LF and CRLF: results compile.
- Fix All timings (finding 1).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `StatementBracesCodeFixProviderBase.GetFixAllProvider` (RH5405, RH5406, RH5407); `RH5123…CodeFixProvider.GetFixAllProvider` | FC-046 (*Cost on the analyzer path*: "grows no faster than in the code the change replaces") | – | PR-introduced | Fix All of the brace rules changed from the batch fixer to `DocumentOrderFixAllProvider`, which re-parses and re-walks the document for every diagnostic. RH5405 on ordinary code, with no `switch` and identical output (table below): 400 bodies take 3.8 to 6.3 s instead of 0.6 to 0.9 s, 800 take 9.6 s instead of 1.4 s, 1,600 take 39 s instead of 3.7 s; doubling the count multiplies the time by 4, before by 2.6. The result differs from the batch fixer only where a label behind a body belongs to a `switch` whose `{` stands on a line that starts with code outside that `switch` (`return 2; case 2: switch (y) { case 5: …`), a rare class: RH5122 reports every such label. No handover names the cost, and no test measures a Fix All. RH5123 uses the same provider with no need at all: see finding 2. Members: RH5405 measured, RH5406 and RH5407 by the shared base; RH5123 measured. Not in the finding: RH5011 (used the provider before) and RH5122 (its nested example needs document order; same growth, see *Follow-up candidates*) | Refuse the class: give the brace rules the batch fixer back, and withhold their fix when a label stands behind the body and the line of its `switch`'s `{` starts with code outside that `switch`, a cheap check on one line. SHARED-BRACE-003 would state it, decision 6 would fall away, and the three `FixAllMovesTheLabelsOfNestedSwitchesBehindTheBodiesInDocumentOrder` tests would assert the refusal. RH5123: the batch fixer |
| 2 | low | `RH5123…CodeFixProvider.GetFixAllProvider`, comment | FC-031 | – | PR-introduced | "A moved statement is indented from the line on which its section's first label starts, which an earlier fix can move" is false. An RH5123 fix changes the start of a line only behind a break it writes in front of a statement; a first label on that line stands behind that statement, so RH5123-006 withholds its section's fix. In 300 generated documents, and on the nested `switch` of `FixAllMovesTheFirstStatementsOfNestedSwitches`, the batch fixer gave the same text every time (128 changed results, no difference) | Falls away with finding 1; otherwise correct the reason |
| 3 | low | `sdd/specs/shared/code-fixes.md`, header row `Uses` | – | – | PR-introduced | Two spaces behind the cell separator, left by the merge; no other header row has them | Remove one |

Fix All in document scope, Release, same process, batch fixer against the shipped provider, in milliseconds; the first column of each pair includes JIT at 100 and is left out there:

| Input | 200 | 400 | 800 | 1,600 |
|---|---|---|---|---|
| RH5405, N `if` statements in one method, batch / own | – | 632 / 3,812 | 1,383 / 9,581 | 3,662 / 38,648 |
| RH5405, N methods with one `if` each, batch / own | 322 / 2,712 | 896 / 6,253 | 3,230 / 24,696 | 10,750 / not read |
| RH5123, N sections `case 1: return 1;`, batch / own | 297 / 922 | 289 / 2,017 | 1,624 / 7,397 | 4,450 / 31,492 |

At 100 diagnostics both take about a second, so files of usual size are not affected noticeably. `squad/deferred/fix-all-cost-many-constructs-per-document.md` records the provider's cost for other rules and, for RH6009, the same change from the batch fixer; the lead may weigh that, but RH5405 reports code far more common than those.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5122 reports a label (`StandsBehindOtherCode`) | line of the token in front (`{`, `:`, `;`, or `}`, each one character) against line of the keyword | the fix's gap, from that token's end to the label | The analyzer's walk and `Keyword.GetPreviousToken()` give the same token, a missing colon included | ok |
| RH5122 fix, stray `;` | parent of the token in front is an empty statement of a section | RH5122-005; RH3102-003 removes the same `;` | `while (b) ;`, `if (b) ;`, `K: ;` do not withhold, as the spec states | ok |
| RH5122 fix, comment | text of the whole gap | SHARED-FIX-017 in the base, for the line | The gap check also covers interpolated strings that span lines | ok |
| RH5122 fix, one-line code | every statement ancestor of the `switch`, itself included | RH5120-008, same helper | same span | ok |
| RH5123 reports a statement | colon of the last label against the first token of the first statement that is not `;` | RH5103's skip of `;`; FMT-BREAK-035 | agree | ok |
| RH5123 fix, gap | from the last label's end to the statement, every `;` between them included | RH5123-005 | agree | ok |
| RH5123 fix, first label | `StandsBehindOtherCode(Labels[0])` | RH5122-001, same predicate | agree; also decides one-line blocks, as RH5123-006 says | ok |
| A label above gives the column (`StartsLine`) | text from the line start to the label | RH5122-001 | differs on purpose: a label behind a comment is not reported and gives no column (RH5122-004, tested) | ok |
| RH5011 and brace fixes, label behind the code | `nextToken.Parent is SwitchLabelSyntax` | RH5122-004 | every label kind; a `goto` label is none (tested) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Column of a moved label | `BlankLineCodeFixUtilities.GetMovedLabelIndentation`, used by the fixes of RH5122, RH5011, and `StatementBracesCodeFixProviderBase` | one |
| Column of a moved statement | `GetMovedStatementIndentation`, unchanged | one |
| A label stands behind other code | `RH5122…Analyzer.StandsBehindOtherCode` | one |
| Code reported for standing on one line | `ReportedSingleLineCodeUtilities.IsInsideCodeReportedForOneLine` | one |
| Interpolation before C# 11 | `StringInterpolationUtilities.IsInsideSingleLineInterpolation` | one |
| Statement of the label's column in the specs | RH5122-004; RH5011-010, SHARED-BRACE-002, SHARED-FIX-007 refer to it | one |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5122 and RH5123 analyzer tests | exact set and span of the reports, both sides of each line boundary, every kind of label and statement | an extra, missing, or shifted report | `Verify` | adequate |
| RH5122 column, gap, nesting, and order tests | exact text under LF and CRLF, in one Fix All, in six orders, and for a single inner fix | another column, line, or iteration | `VerifyFixAllInOneIterationWithEndOfLine`, `ApplyCodeFixesAtInOrderAsync`, `TryApplyCodeFixAtAsync` | adequate |
| RH5123 fix tests | exact text, later lines and literals unchanged | any other changed line | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| Withheld-fix tests of both rules and RH5011-006 | reported, and no action | an offered action | `VerifyNoCodeFixIsOffered` | adequate; each has an offered counterpart |
| RH5011, RH5405, RH5406, RH5407 label tests | exact column with and without a label that starts its line; nested in document order | the old column | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `EmbeddedStatementRuleOrderTests`, two new tests | one layout in every order of the Fix Alls | an order with another text | `VerifyEveryOrderAsync` | adequate |
| `EmbeddedStatementRuleCostTests`, nine new tests | linear analysis and registration | ratio over 20 | `LinearCostVerifier` | adequate for what they name; Fix All is not measured (finding 1) |
| Formatter tests of both rules | formatter output is clean and exact | a report on the output | `VerifyFormatter` | adequate |

Every added expected value is decided: the change doc's items 1 to 7 and 10 by the two answered batches, the nested results by SHARED-FIX-002 with answer 5A and answer 1 of the second batch (decisions 1 and 6), the C# 10 cases by SHARED-DIAG-011, the tab cases by SHARED-FIX-016, and the withheld fixes as rare classes (decisions 2 and 3). The two rule pages agree with the answers.

## Failure classes dismissed

- FC-001, FC-002, FC-003: checked, see *Guard scope*; both sides of each boundary are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: the fixes replace whitespace only; a directive or `//` ends the line, so nothing is reported; comments are refused.
- FC-006, FC-022 to FC-025: no token or literal changes; results of generated inputs keep every token.
- FC-007, FC-008, FC-009, FC-026: Fix All converges, equals the single fixes, and every offered action changes the text. What the fixes leave for RH5103, RH5203, and RH5204 is answer 4A.
- FC-010, FC-011, FC-012, FC-013, FC-014: no formatter phase changed; the formatter gives every label and every first statement but `;` its own line, and no fix order differs.
- FC-015, FC-016: one owner each; the four fixes that share the column use it, and the sweep found no fifth.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*; expected values come from the specs.
- FC-018, FC-036, FC-045: no rename, no type is read.
- FC-027: parents, nesting, kinds, and multi-line forms are tested and generated.
- FC-028, FC-029, FC-030: no node is formatted.
- FC-031: finding 2; the other changed summaries describe the code.
- FC-032: the cleaner and the spec checker ran after the last compiled change.
- FC-037: no text-only claim.
- FC-038 to FC-043: no shape is declared or checked.
- FC-044: no result of another component is modelled; RH5122-007 asks the rules' own predicates.
- FC-046: finding 1. The analyzers and the registration of one fix are linear.

## Architecture findings

_None._ The three owners of the label column found by the skeptic are one now.

## Hints

_None._

## Follow-up candidates

- `squad/deferred/fix-all-cost-many-constructs-per-document.md`, a sighting for RH5122: Fix All over 800 and 1,600 labels behind another label takes 4.1 and 15.2 s (batch fixer 1.1 and 2.4 s). The nested example of RH5122-004 needs the document-order provider. No damage to user code, no corpus hit — register.
