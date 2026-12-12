Role: auditor
Commit: f8d11ad097e878bc1ef6d46ef520db8266259079
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head: f8d11ad097e878bc1ef6d46ef520db8266259079, checked out with a clean tree.
- Base: `origin/main` is 8a963c36810cd0efb2ad26c66dfec579be5a971f, the same as `git ls-remote origin refs/heads/main`, and it is merged into the branch.
- Audit: a full audit of `8a963c3...HEAD`. The diff matches the handovers:
  - production: the three providers, `ConstructPartsCodeFixUtilities`, the RH5107 and RH5109 providers, and the deleted `CollapseTokenGapCodeFixProviderBase`;
  - specs, the change doc, and three rule pages;
  - four test files and the new cost test file.
- `scripts/lane-check.sh behavior-change`: confirmed.
- Probes ran in temporary worktrees and fixture directories under `/tmp`, all deleted afterwards. They used `scripts/apply-fix.sh`, `scripts/format.sh`, and one throwaway focused test for Fix All timing, run on HEAD and on main.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider.ApplyCodeFixAsync`. It joins the text first, then calls `FormatAroundPartsAsync` on the joined document | FC-027, FC-016, FC-003 | – | PR-introduced | A parameter that starts on the line of the moved `(` and spans lines does not move as one piece with its first token. This breaks RH5105-003, which refers to RH5108-003 ("a parameter that spans lines moves as one piece with its first token"), and SHARED-FIX-013. Cause: the text join moves the first line, and the layout-only mode then sees the part already at its final column, so it moves the later lines by 0. Counterexample, `apply-fix.sh RH5105`, identical under LF and CRLF: input `    void N⏎        (int a = 1 +⏎                 2,⏎        int b)`. Output: `    void N(int a = 1 +⏎                 2,⏎           int b)`. `1` moves from column 17 to 19, but `2` stays at 17, so it is no longer under `1`. Members of the class:<br>**Fail:**<br>• join shifts the line right (`N`, +2);<br>• join shifts the line left: `O`, `(` at column 24, `1` moves from 33 to 19 and `2` stays at 33;<br>• a list of one such parameter (same path, traced);<br>• the later lines are the content and closing lines of a raw-string default (`void N⏎        (string s = """`…): the opening quotes move +2, the content and closing lines keep column 12. It still compiles and the value is unchanged, but the parameter is not moved as one piece.<br>**Hold:**<br>• a later parameter that shares the `(` line and spans lines: `int b = 3 +⏎4` in `O` lands at 19/19, offset kept;<br>• every parameter that starts a later line;<br>• a verbatim-string line, which keeps its column by FMT-PIPE-035 anyway;<br>• a comment line (withheld by RH5105-004);<br>• the RH5106 and RH5108 fixes, which make no text edit before formatting. The same shapes hold for them: the RH5108 multi-line first parameter and raw-string default were probed, and RH5106 with a raw-string or verbatim last parameter was probed.<br>**No test covers it:** every RH5105 test has a first parameter on one line. | The owner re-derives the fix. Option: refuse the class by its cause. Withhold the RH5105 fix when a parameter that starts on the line of the opening parenthesis spans lines. This is a cheap check, and the shape is rare: a multi-line first parameter behind a `(` that starts a line. Record the withholding in RH5105-003 or -004. Add tests for a right and a left shift, with an ordinary later line and a raw-string later line, under LF and CRLF. Also add the holding boundary: a single-line first parameter followed by a multi-line parameter on the same line. If the lead prefers a structural fix instead, see *Architecture findings*. |
| 2 | medium | `GetFixAllProvider` of the RH5105, RH5106, and RH5108 providers, which now use `DocumentOrderFixAllProvider.Create`. On `main` they used `BatchFixer` | FC-046, FC-017 | – | new mechanism | Fix All over many reported lists in one document now grows quadratically, while the code it replaces grew about linearly. Throwaway probe, Debug, one Fix All in document scope with pre-computed diagnostics, one 2-parameter reported list per method, wall-clock times:<br>• RH5108 on HEAD: 400 lists 3.7 s, 800 lists 3.8 s, 1600 lists 12.1 s, 3200 lists 56.0 s.<br>• RH5108 on `main`: 400 lists 0.5 s, 800 lists 0.3 s, 1600 lists 0.8 s, 3200 lists 5.7 s.<br>• RH5109 on the same shape, same code on HEAD and `main`: 1600 lists 14–15 s, 3200 lists 67–68 s.<br>So the new cost matches the existing RH5107/RH5109 mechanism. Each fix makes a new tree, so the per-tree caches in `ReihitsuCodeFixProviderBase.MayOfferFixesAsync` (`HoldsHidingCarrier`, `HasSyntaxErrors`) and the formatter call each run once per fix. I did not isolate which step dominates. The skeptic named this cell under *Breaking inputs*: "a document with many reported lists, under Fix All, compared with RH5109's Fix All". The new cost tests measure only one fix on one long list, and `05-test-implementer.md` does not list the cell under *Not covered*. No corruption: outputs are correct. | Lead's decision: <br>• accept the parity with the RH5107/RH5109 Fix All as the cost of SHARED-FIX-002's document-order Fix All, record the decision, and file the provider's per-fix whole-document cost as a follow-up (see *Follow-up candidates*); or <br>• cover the cell. In either case, record the cell as decided rather than leave it silently untested. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A comment, directive, or disabled text in the list withholds the RH5105/RH5106/RH5108 fix (RH5105-004, RH5106-004, RH5108-004) | `LeadingAndInteriorContainsCommentOrDirective(parameterList)`: from `(`'s full-span start (its leading trivia) to `)`'s span end. `)`'s trailing trivia is excluded | The spec span, "from the opening parenthesis's leading trivia through the closing parenthesis's leading trivia". RH5107/RH5109 use the same helper through `MayLayOutParameterList` | Same span. The trailing trivia of the token in front of `(` and of `)` lie outside, as the spec states. Both sides are tested: `SpecExampleCommentsOutsideTheListKeepTheFix` and `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` against the withheld rows | holds |
| The RH5105 gap in front of `(` | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previous, "(")` | The RH5105 analyzer's SHARED-JOIN-001 check, which calls the same predicate | Same predicate and same tokens. In the fix it is a re-check against stale diagnostics | holds |
| Tab in front of a moving line of a part (SHARED-FIX-013) | `HoldsTabInFrontOfALineOfAPart` over `GetParameterParts`. RH5105 evaluates it on the text before the join | RH5107/RH5109 (same helper) and SHARED-FIX-013 *Withholding* | Same. Every later line of a part has identical text before and after the RH5105 join | holds |
| Formatter refuses the list (SHARED-FIX-010) | `FindUnsupportedSyntax(parameterList)`. RH5105 asks about the list before the join | The node the formatter receives: for RH5105, the joined list | The two differ only in whitespace in `(`'s leading trivia. Every directive there is already refused by the comment/directive guard, so no FMT-UNSUP answer can differ (FC-043) | holds |
| Syntax error withholds (SHARED-FIX-011, RH5108-005) | `FormatsThroughFormatter => true`, which makes the base check the whole tree | SHARED-FIX-011. RH5105 and RH5106 report nothing in such a file (SHARED-JOIN-002) | Agree | holds |
| Which list the RH5108 fix lays out | `token.Parent?.FirstAncestorOrSelf<ParameterListSyntax>()` from the first token of the first parameter | RH5108-002, the location on the first token, `[` included | A function-pointer parameter list is another type. Tuple types and attribute lists are not parameter lists, so the nearest list is always the reported one | holds |
| Which list the RH5105/RH5106 fix lays out | `token.Parent as ParameterListSyntax` on `(` or `)` | The analyzers register on `SyntaxKind.ParameterList` only | Agree | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a fix may lay out a parameter list (comment/directive, tab, unsupported) | `ConstructPartsCodeFixUtilities.MayLayOutParameterList`, called by RH5105, RH5106, RH5107 (via `MayOfferFix`), RH5108, and RH5109. `rg "LeadingAndInteriorContainsCommentOrDirective\("` finds otherwise only RH5101/RH5102, which handle argument lists, a different construct (already a follow-up candidate in `00-lead.md`) | one owner |
| The parts of a parameter list | `ConstructPartsCodeFixUtilities.GetParameterParts`. `rg "Parameters\.Select\("` finds no other layout copy | one owner |
| The gap in front of `(` | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (Reihitsu.Core), used by the analyzer and the fix | one owner |
| The layout of the list | `ReihitsuFormatter.FormatNodeInDocumentAsync` in layout-only mode, via `FormatAroundPartsAsync`. No layout code in the providers | one owner, except the RH5105 text join, which is finding 1 |
| `CollapseTokenGapCodeFixProviderBase` | `rg CollapseTokenGap` outside `sdd/work/`: no hits. The class and its code-owner entries are gone together | clean |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5108 `SpecExampleFixLaysOutTheWholeParameterList`, RH5105/RH5106 `SpecExampleFixLaysOutTheParameterList` | Whole-list layout equal to the formatter's, in one application, every fix | Any column differs, a second fix is needed, or formatting the result changes it | `VerifyEachCodeFixWithEndOfLine` (each fix, exact text, line endings) + `AssertFormattingChangesNothing` | adequate |
| RH5108 `SpecExampleFixKeepsTheCodeOfEachParameter` | Part code kept, joins made, multi-line part moves as one piece | `2` not under `1`, `int  b` respaced, blank line lost | `VerifyCodeFixWithEndOfLine` (exact, LF/CRLF) | adequate for RH5108. There is no RH5105 counterpart with a multi-line first parameter (finding 1) |
| `…WithholdsTheFix` rows (all three rules, documentation modes, DEBUG on and off) | No action is registered and the diagnostic stays | An action is registered for any row | `VerifyNoCodeFixIsOffered` (markup diagnostics asserted, actions counted) | adequate |
| `CommentsOutsideTheListKeepTheFix`, `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` | Boundary on the other side of the comment guard | Fix withheld, or the comment moved | Exact-text code-fix helpers | adequate (FC-003, both sides) |
| `SpecExampleNoFixIsOfferedInADocumentWithASyntaxError`, `NoFixIsOfferedOnceASyntaxErrorIsAdded` | No action in a broken document, Fix All leaves it unchanged, the action exists without the error | An action is offered, or the document changes | `VerifyNoCodeFixIsOffered` + `Verify(src, src)` + `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | adequate |
| `FixIsWithheldForATab…` / `FixAlignsAParameterOnOneLineWithATab…` | SHARED-FIX-013, both sides | The wrong side is offered or withheld | Exact helpers | adequate |
| `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` | Refused code outside the list does not withhold, and stays as written | Fix withheld, or the body is reformatted | Exact helper | adequate. The refused-list cell is unreachable, as the test implementer argued: every FMT-UNSUP shape in a list holds trivia RH5108-004 withholds first |
| `FixAll…OnALineTheFixOfAnEarlierListMoves` (RH5105, RH5106), `GetFixAllScenario` (3) | Fix All equals the single fixes in document order, in one iteration | A different output, or more iterations needed | `VerifyFixAllInOneIterationWithEndOfLine`, `FixAllCorrectsEveryDiagnostic` | adequate |
| `ParameterListLayoutCodeFixCostTests` (3) | One fix on one long list is linear, output exact | Ratio above 20 at ×8 length, or wrong output | Ratio harness copied from RH5109, parsing excluded, minimum of CPU and wall-clock time | adequate for one fix. The Fix-All-over-many-lists cell is uncovered (finding 2) |
| `RH5115…SpecExampleFixJoinsAnIndexAccessToTheExpressionOfAReturnStatement` | The new SHARED-WS-003 example | Output differs | `VerifyCodeFixWithEndOfLine` | adequate |

## Failure classes dismissed

- FC-001, FC-002: the guard spans match the spec's span and the counterpart predicates (*Guard scope*).
- FC-003: both sides of the comment guard and of the tab guard are tested. The missing side of the multi-line-first-parameter boundary for RH5105 is in finding 1.
- FC-004, FC-005, FC-019, FC-020, FC-021: any comment, directive, or disabled text in the list withholds the fix. The gap the RH5105 fix deletes holds none, by the analyzer's SHARED-JOIN-001 check and the fix's re-check. Comments behind `)` and behind the token in front of `(` are restored by FMT-PIPE-017 and tested. The *Trivia in a gap* cells are covered by the withheld rows: `/* */`, `/** */`, `#pragma`, `#if` with and without the symbol, `#if false`, and end-of-line `//`, in each gap and inside a parameter.
- FC-006: the only token-level edit is deleting whitespace in front of `(`, and `(` combines with no token in front of it.
- FC-007: `apply-fix.sh` on every probe fixture converged: 0 not-converged, 0 no-progress, 0 invalid-result. Test outputs are formatter-clean.
- FC-008: there is one diagnostic per list. The overlapping case, a lambda or anonymous-method list on a line an earlier fix moves, is tested for RH5105 and RH5106. RH5108 reports no list that can lie inside another reported list.
- FC-009: every probe changed the document. RH5106 with a raw-string or verbatim last parameter joins `)` behind it.
- FC-010, FC-011, FC-012: no formatter phase changed.
- FC-013, FC-014: no new rule, and every laid-out output equals `format.sh` apart from the part code that SHARED-FIX-013 keeps.
- FC-015, FC-016: one owner (*Policy ownership*). The sibling fixes RH5107 and RH5109 share the helper.
- FC-017, FC-033: LF and CRLF in every code-fix test, all three documentation modes for comments, and DEBUG defined and undefined.
- FC-018, FC-036: no rename.
- FC-022: raw and verbatim strings were probed for RH5106 and RH5108 (hold). For RH5105 the raw-string member is in finding 1.
- FC-023, FC-024, FC-045: no guard reads identifiers, partial-ness, or types.
- FC-025: expression-bodied methods and operators are tested for all three rules.
- FC-026: RH5105 finds `(` again by its position (`gapStart`), not by text.
- FC-028: only the document-scoped entry point is used.
- FC-029: no key/value layout.
- FC-030: each fix formats the parameter list only. The RH5105 text edit is limited to the reported gap.
- FC-031: the summaries of the three providers, `MayLayOutParameterList`, `GetParameterParts`, and RH5107 `MayOfferFix` describe the new code. The removed RH5109 inline comment is now in `MayLayOutParameterList`'s summary.
- FC-032: no earlier result was relied on. Every probe was built from HEAD or main.
- FC-034: the issue's shape, `void M(⏎int a,⏎int b)`, is RH5108-003's example `N`, tested.
- FC-035: expected values come from the spec examples, cross-checked against `format.sh` on the unchanged formatter.
- FC-037: no comment-only claim.
- FC-038 to FC-042: nothing is declared unsupported (batch-2 answer 2B).
- FC-043: analyzed under *Guard scope*. It holds.
- FC-040: documentation comments are tested in Parse, Diagnose, and None.
- FC-044: no guard models a computed result.

## Architecture findings

Finding 1 has a structural cause. Two components decide the column move of one part:

- the RH5105 fix's text join, which moves the first line of every parameter on the `(` line;
- the formatter's layout-only mode (FMT-PIPE-035, through `FormatNodeInDocumentAsync`), which moves the part's later lines by the part's shift as measured on the joined text. That text no longer shows the join's shift.

Input: `    void N⏎        (int a = 1 +⏎                 2,⏎        int b)` gives `2` at column 17 under a `1` that moved to column 19. Lead decision 3 accepted the join-then-format shape for the gap itself, but the part's later lines were not considered. Under `findings.md`, the class is rare (a multi-line first parameter behind a `(` that starts a line), so *Refuse the class first* applies. The lead decides.

## Hints

- `RH5105…ApplyCodeFixAsync` returns `joinedDocument` without layout when `FindToken(gapStart).Parent` is not a `ParameterListSyntax`. That branch is unreachable: after the deletion, `(` starts at `gapStart`. It serves only the nullable type narrowing.
- `ParameterListLayoutCodeFixCostTests` is the fourth near-copy of the RH5101/RH5107/RH5109 cost harness. This matches the repository's existing one-harness-per-rule pattern and is not a finding.
- Check 10: every new or changed expected value is decided. The layout outputs follow RH5105-003, RH5106-003, and RH5108-003 (answers 1A and 2A). Each "no fix" follows RH5105-004, RH5106-004, and RH5108-004 (batch-2 answer 1A), or SHARED-FIX-011, SHARED-FIX-013, or RH5108-005. The kept `(` line of `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` follows RH5108-003 ("on the line on which the parenthesis stands"). The three rule pages carry exactly the sentences of change doc section 6 (batch-2 answer 3A). Check 9: the RH5107/RH5109 refactor and the RH5115/RH5116 and SHARED-WS spec edits are lead decisions 4 and 5. The lane check confirms behavior-change.

## Follow-up candidates

- `DocumentOrderFixAllProvider` (shared by every formatter-based fix): Fix All over N constructs in one document costs about N × document size. Each fix produces a new tree, so the whole-tree checks cached per tree in `ReihitsuCodeFixProviderBase.MayOfferFixesAsync`, and the formatter call, run once per fix. Measured on `main` for RH5109: 1600 lists 14 s, 3200 lists 67 s. The structural cause is per-fix work proportional to the whole document inside a sequential Fix All. This applies only if the lead does not settle finding 2 inside the run.
