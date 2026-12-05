# Lead — unowned-gap-joins

- Branch: `claude/ecstatic-einstein-q562n8` (designated by the session)
- PR: thoenissen/Reihitsu#2100 (draft, claim)
- Base at claim: `origin/main` c9a7d5d
- Slug: `unowned-gap-joins`
- Lane: **behavior change**

## Issues

All four carry `agent-filed`: their goals, target behavior, and recommended options are proposals.

| Issue | agent-filed | Lane on its own | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1927 | yes | behavior change | Asks whether to join line breaks in gaps no rule owns (`foreach … in`, `from x in`, `on x equals`, relational `>⏎1`, prefix unary operator, `return⏎;` / `throw⏎;`); a new join is changed visible output with a change doc |
| thoenissen/Reihitsu#1905 | yes | behavior change | Asks whether to join a qualified name split at its `.`; new join, change doc |
| thoenissen/Reihitsu#1875 | yes | behavior change | Asks whether to join a postfix `++`/`--` written below its operand; new join, change doc |
| thoenissen/Reihitsu#1876 | yes | behavior change | Asks whether to join `new int⏎[3]` and `stackalloc⏎[]` brackets; new join, change doc |

Shared mechanism: each asks whether the line-break phase joins a line break in a gap that no requirement owns yet, following the scheme of FMT-BREAK-041 (join an empty gap, refuse a gap holding a comment or directive).

Roles the lane runs: spec author → skeptic → (output questions) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Clarifications on the issues (summarized)

No maintainer-written clarification exists; every comment is agent text (coordinator notes, triage notes), i.e. proposals:

- #1927: coordinator note says the issue's Before is outdated — since FMT-INDENT-034 all six gaps stay as continuation lines (the issue's option B); a new Before is needed.
- #1905: triage note — planned for the run on joins no phase owns; the comment-held split's column follows the general continuation rule (FMT-INDENT-034). Agent note: a qualified name wrapped behind its dot is already joined inside a constraint and inside list elements (FMT-BREAK-015), not in a member/local type, using alias, namespace name, explicit interface specifier, cast, `typeof`, `default`, object-creation type, base type. A comment-held line in a qualified name is a rare input (RH5044, RH5046, RH5104 report it). Coordinator note: Before outdated (now the continuation column, option B for a plain break).
- #1876: coordinator note — `new⏎[]` is already joined (FMT-BREAK-041); only `new int⏎[3]` and `stackalloc⏎[]` remain.
- #1875: no comments.

## Maintainer answers

1. Escalation 8 (16 issues named): the maintainer chose to run #1927 together with #1905, #1875, #1876 in this session; the other issues of the prompt go to later runs.
2. First batch (shape questions 1–9 of `01-spec-author.md`, 9 = escalation 10): the maintainer answered "as recommended", i.e. **1A, 2B, 3A, 4A, 5B, 6A, 7A, 8A, 9A**:
   - 1A: join the line break in front of a `foreach`'s `in`; a break between `var` and the loop variable's name stays.
   - 2B: join every gap next to a query keyword (behind `from`, `join`, `where`, `orderby`, `select`, `group`, `into`; both sides of `in`, `on`, `equals`, `by`, `ascending`, `descending`); wraps inside a clause's expression, `orderby y,⏎-y`, and an `into` continuation starting its own line stay.
   - 3A: join a relational pattern's value onto `<`, `<=`, `>`, `>=`, wherever the pattern stands.
   - 4A: join the operand onto every prefix operator `+ - ! ~ ++ -- ^ & *`, wherever it stands.
   - 5B: join the terminating `;` of every statement; an empty statement and the `;` of a `for` header are out.
   - 6A: join a line break on either side of `.` or `::` inside every name (qualified, alias-qualified, explicit interface specifier), in every position.
   - 7A: join a postfix `++`/`--` onto its operand; a list split only by it is laid out as the one-line list it becomes.
   - 8A: join every array rank specifier onto the token in front of it wherever the array type stands, plus `stackalloc⏎[]` and the type behind `stackalloc`; `int⏎?` stays.
   - 9A: declare a comment, directive, or disabled text in any of the newly joined gaps unsupported, in this work (escalation 10).
3. Second batch (Q10, Q11 of `02-spec-author.md`; Q12, Q13 of `03-skeptic.md`; Q14 reason texts): the maintainer answered "as recommended", i.e. **10A, 11A, 12B, 13A', 14A**:
   - 10A (narrowed by 12B and 13A'): declare a **comment** in front of the `;` of an expression body unsupported, in this work, only for members the formatter converts into a block (methods, constructors, finalizers, operators, conversion operators); RH3202/RH3203 keep reporting, their fix is withheld there.
   - 11A: also join `let⏎n`, `equals b⏎into g`, and `descending⏎, -n` (keyword-adjacent gaps inside one clause); `orderby n⏎, -n` and `select x⏎into z` stay.
   - 12B: a directive or disabled text (conditional group, `#pragma` pair) in front of a statement's `;` stays supported; the `;` stays on its own line below the group, as on `main` (FMT-INDENT-034 statement case restored). A comment there stays refused. Hence a directive in front of an expression body's `;` also travels into the created statement as on `main` (FMT-STRUCT-007 unchanged for directives).
   - 13A': a comment in front of the `;` of an expression-bodied property, indexer, or accessor stays supported (not refused).
   - 14A: the change doc's reason-text table as shown, with the `;` rows' wording adjusted to the narrowed shapes (e.g. "a comment in front of the ; of a statement").

4. Output question 15 (`foreach` deconstruction `in`): the maintainer answered "as recommended", i.e. **15B**: the formatter writes a space in front of a `foreach`'s `in` that follows `)` — for the join (`foreach (var (a, b)⏎in ps)` → `foreach (var (a, b) in ps)`) and for code already on one line (`foreach (var (c, d)in ps)` → `foreach (var (c, d) in ps)`). A new spacing rule.

5. Output question 16 (query keyword next to punctuation after the join): the maintainer answered "as recommended", i.e. **16A**: the formatter writes one space on each side of a query keyword, for the join and for code already on one line (a new spacing rule): `where⏎!bb` / `where!bb` → `where !bb`; `orderby F(x)⏎descending` / `F(x)descending` → `F(x) descending`; `select⏎(x, x)` / `select(x, x)` → `select (x, x)`; `on F(x)⏎equals F(y)` → `on F(x) equals F(y)`; `select⏎-x` → `select -x`.

6. Output question 17 (query keyword at a clause boundary): the maintainer answered "as recommended", i.e. **17B**: a keyword that starts a clause or a query continuation also gets one space in front of it (`where (x > 0)select x` → `where (x > 0) select x`, `select F(x)into z` → `select F(x) into z`, `F(x)where` → `F(x) where`, `bs[0]select` → `bs[0] select`); the token in front of a query's first `from` stays as today (`new[] {from …}`, `$"{from …}"` unchanged; `(from` stays tight).
7. **Standing instruction (with answer 17):** the maintainer said the lead has understood the scheme and should not ask further output questions. For the rest of this run, an output question that follows the run's established scheme (join an empty gap, refuse a comment there, space a joined or one-line gap the same way, keep what the answers did not touch as on `main`) is decided by the lead on the role's recommendation and recorded under *Decisions taken* with "standing instruction (answer 7)"; the PR's Review notes name such decisions. A safety-rail defect is still never shipped (escalation 2 stays).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 2 | Spec author follow-up | Continue the spec author or spawn fresh for the full draft | Fresh agent | `scripts/usage.sh`: context growth 114,810 tokens, above the cold-cache number (last response >4 min old) | Process only | — |
| 3 | Skeptic | Query predicate: keyword of the innermost clause by token kind or by token parent | Parent reading, as the draft words it | Skeptic's recommendation; differs only in nested queries, pinned by tests | Both readings give the same output for every input the maintainer was shown; nested-query cells follow 2B's principle | 0c6f070 |
| 4 | Spec author amend | Wording of the expression-body `;` reason text under 14A | Accept `a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator` | Answer 14A said the `;` rows' wording is adjusted to the narrowed shapes; this is that adjustment | Covered by answer 14A | a21f7f4 |
| 5 | Spec author amend | Transform-level tests (`ExpressionBodiedTransformTests.PreservesCommentLeadingSemicolonIn*`, `ExpressionBodiedLocalFunctionTransformTests.PreservesCommentLeadingSemicolonInLocalFunction`) whose inputs every entry point now refuses | Test implementer retires a test whose input no caller can pass any more (sdd/policy.md, Supported inputs) and covers the refusal at the entry point instead; a test whose input a caller still reaches stays | No caller reaches a refused input; refusal is the specified output | Refusal decided by 10A/9A | — |
| 6 | Spec author amend | Change doc acceptance | Accepted (Status: Accepted set by the spec author) after skeptic and amendment | lead.md section 4 | Process | a21f7f4 |
| 7 | Test implementer | Finding 9: FMT-BREAK-048's example joins `group y⏎by y⏎into⏎z` to one line, but the `y⏎into` break lies between two clauses | The break in front of a query continuation's `into` stays; the gap behind `into` joins: `group y by y⏎into z`. Spec author fixes the example, test implementer fixes `QueryClauseKeywordJoinTests.SpecExampleEveryKeywordGapIsJoined` | Maintainer answer 2B/11A: "`into` that starts its own line (`select x⏎into z`) stays" | Covered by answers 2B and 11A | — |
| 8 | Test implementer | Finding 5: RH3209 example B `get { return _value /* d */; }` — which node the fix checks | SHARED-FIX-010 as written: the fix is withheld only when its formatted node holds the shape; the fix's output `get => _value /* d */;` holds no refused gap (13A'), so the fix stays offered and `DelimitedCommentTrailingTheExpressionStaysBehindIt` stays unchanged | Unchanged requirement SHARED-FIX-010 decides it | Unchanged requirement decides | — |
| 9 | Test implementer | Findings 1–4, 6–8: spec text and examples contradicting the accepted change (FMT-UNSUP-011, FMT-UNSUP-017 'These gaps only', FMT-PIPE-013, RH3207 example, FMT-STRUCT-012, RH5419-004, SHARED-USING-004/009) | Route to a fresh spec author as one worklist; examples swapped to inputs the change keeps supported, wording aligned with the answers | Spec consistency; outputs decided by answers 9A–14A | Covered by the answers; the spec author reports any example whose new output no answer covers | — |
| 10 | Test implementer 07 | FMT-STRUCT-012 wording nit introduced by a6fd4e0 | Fix in this run (not a follow-up), batched with the spec checker's findings | PR-introduced text | Wording only; no output differs | — |
| 11 | Implementer 08 | RH3209 property B `get { return _value /* d */; }`: fix offered (decision 8) or withheld | **Revises decision 8:** withheld. Unchanged SHARED-GETONLY-006 (no fix when the getter as written holds a refused shape) decides it; SHARED-GETONLY-003 example B becomes a no-fix case; test implementer updates `DelimitedCommentTrailingTheExpressionStaysBehindIt` | Unchanged requirement decides; decision 8 had not weighed SHARED-GETONLY-006 | Unchanged requirement; withholding a fix for a refused (rare) shape | — |
| 12 | Implementer 08 | `ExpressionBodyToBlockConverter.ExtractSignificantTrivia` still carries a comment from in front of an expression body's `;` — dead under 10A | Delete the comment half (keep the directive half for 12B); spec author removes the matching clause, implementer deletes the code | sdd/policy.md: the declaring change deletes every special case the shape makes unnecessary | The comment input is refused before the converter runs | — |
| 13 | Implementer 08 | Stale summary in `BaseTypeListContributor.cs` ("an enum's underlying type") | Adjacent text fix taken in; cleaner | Comment-only, component the run touches the spec of | Comment only | — |
| 14 | Repair round 1 | Run the cleaner after a spec-text-only repair | Skip: no C# or build file changes in the round; the spec checker re-runs | Nothing to format or build | Process only | — |
| 15 | Spec checker 13 | The observation on decision 11 (no `Decisions` entry in the change doc) | Route to the spec author with the findings | Change doc completeness | Text only | — |
| 16 | Audit 1 | FMT-BREAK-015 now requires joining the gap behind a postfix operator (`xs[i++⏎..j]`), code keeps it as on `main` | Restore the postfix exception in FMT-BREAK-015's text (keeps `main`'s output); spec author | Auditor's suggestion; joining would be an output change no answer covers | Keeps `main`'s output | — |
| 17 | Audit 1 | Change doc *Code fixes* omits RH5419's newly offered fix for `int I.⏎this[…]` / `int I⏎.this[…]` | Add the sentence; spec author | Output already decided by answer 6A and RH5419-004 | Text only | — |
| 18 | Spec author 18 | Comment in a gap between clauses (`where (x > 0)/*c*/select x`) | Supported; space between comment and keyword: `where (x > 0)/*c*/ select x` | Standing instruction (answer 7), role's recommendation; FMT-SPACE-013 | Decided under standing instruction (answer 7) | b36fe5f |
| 19 | Spec author 18 | Postfix operator in front of a clause keyword (`arr[0]++where`, `s!into`) | Gets the space: `arr[0]++ where`, `s! into` | Standing instruction (answer 7), role's recommendation; follows 17B | Decided under standing instruction (answer 7) | b36fe5f |
| 20 | Implementer 20 | New public member `JoinedGapUtilities.IsQueryKeywordGap` on an internal class | Accept: it keeps one owner for FMT-BREAK-048's gaps (spacing rule, line-break phase, precheck) instead of a copy | FC-015 / single owner | Internal API | 7aaf591 |
| 21 | Audit 2 | Hint 1: the `values[index!⏎..end]` row of `RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` does not compile (CS0029) | Keep as is | The decision is syntactic, the row still pins FMT-BREAK-015; changing it is a compiled change after the audit for no behavioral gain | Test fixture only | — |
| 22 | Audit 2 | Hint 2: `sdd/formatter-architecture.md` does not say the spacing phase also reads `JoinedGapUtilities` | Spec author adds it; proven with `verify-text-only.sh --base ab53104` | Audit passed with a documentation hint only (lead.md section 7) | Text only | — |
| 1 | Claim | GitHub MCP tools are not available in this session | Roles read issues with `gh api repos/thoenissen/Reihitsu/issues/<N>` and `.../comments` (read-only); the lead writes the PR through `gh api` | Only `gh api` reaches GitHub here | Tooling only | — |

## Follow-up candidates

From `01-spec-author.md` (outside the run; each stays as today in every option of the run):

1. A declaration's type and its name on two lines (`int⏎x`, `foreach (var⏎y`) — 01-spec-author, #1927 FC1
2. `yield⏎return` / `yield⏎break` — 01-spec-author, #1927 FC2
3. Range operator `1⏎..⏎2` outside a list — 01-spec-author, #1927 FC3
4. `orderby y,⏎-y` orderings after a comma — 01-spec-author, #1927 FC4
5. Other gaps inside a type: `int⏎?`, `int⏎*`, `List⏎<int>` — 01-spec-author, #1876 FC5
7. A member's or directive's `;` on its own line (`using System⏎;`, `abstract void M()⏎;`, `record R(int X)⏎;`), outside 5B — 03-skeptic, #1927
8. Possible analyzer rules for the new joins (statement `;` beside RH5113, postfix `++`/`--` beside RH5116) — 03-skeptic, #1927 (new rule: carries the question)
9. `from x in xs where (x > 0)/** c */ select x`: the `/** */` comment is moved onto its own line behind a blank line, also on `main` c9a7d5d — 19-test-implementer
6. `int Get() => 42; // why` becomes `} // why` — possibly against FMT-STRUCT-006 "carried into the block"; unchecked — 02-spec-author

## State

- Last step finished: spec author handover `01-spec-author.md` (a5823dc), verdict shape question for all four issues; questions 1–9 (9 = escalation 10) posted to the maintainer as the first batch.
- Spec author full draft done: `02-spec-author.md`, commit 0c6f070. Open output questions for the batch before the test implementer: Q10 (escalation 10: comment/directive in front of an expression body's `;`, drafted on A) and Q11 (`let⏎n`, `equals b⏎into g`, `descending⏎, -y`, drafted on A).
- Skeptic done: `03-skeptic.md` (9f21d6e). #1927 output question (Q12, Q13); #1905, #1875, #1876 proceed. No architecture findings.
- Second batch posted to the maintainer: Q10, Q11 (02-spec-author), Q12, Q13 (03-skeptic), Q14 = confirm the CLI reason-text table of the change doc (skeptic's internal choice, visible surface). Query predicate: decided as parent reading (decision 3).
- Spec amended to all answers: `04-spec-author.md` (a21f7f4), change doc Accepted. No output question open.
- Tests written: `05-test-implementer.md` (35ede72); formatter 380 / analyzer 18 failing as expected.
- Spec contradictions fixed: `06-spec-author.md` (a6fd4e0), no output question.
- Tests aligned: `07-test-implementer.md` (d56d245).
- Open worklist: FMT-STRUCT-012's new sentence says behind `return` the phase meets "only a directive or disabled text", but FMT-UNSUP-017 refuses those there too (07-test-implementer) — PR-introduced spec wording; route to the spec author with the spec checker's findings (decision 10).
- Implementer done: `08-implementer.md` (8aa2eef production, 3454427 handover). Formatter 2 / analyzer 1 failing: disputed tests. Decisions 11–13.
- Output question 15 answered: 15B (Maintainer answers, item 4).
- Spec author pass done: `09-spec-author.md` (8a2bca8): FMT-SPACE-029 added; decisions 10–12 specified.
- Tests for 15B and decisions 11, 12: `10-test-implementer.md` (4d7cb1f); failing only on the missing FMT-SPACE-029 space.
- Implementer done: `11-implementer.md` (70cefaf production, a467dc6 handover). Formatter 8508/8508, analyzer 13865/13865, architecture 282/282.
- Open worklist for the spec author (with the spec checker's findings): code-owner line for `ForEachInSpacingRule` in `horizontal-spacing.md` (and `sdd/specs/README.md` if it lists spacing rule types); decision 10 is done (09-spec-author).
- Cleaner done: `12-cleaner.md` (1e0c38c), clean, Release build 0 warnings.
- Spec checker: `13-spec-checker.md` (8d46cd2), findings 1 (code owner) and 2 (Affected requirements), plus an observation (decision 11 in the change doc's Decisions). Repair round 1 (spec text only): spec author `14-spec-author.md`, then fresh spec checker `15-spec-checker.md`; cleaner skipped for this round (decision 14).
- Repair round 1 resolved: `15-spec-checker.md` (a7e43a4), consistent. Branch is not behind `origin/main`; no output question open.
- Audit 1 at fcb5679 (main c9a7d5d): `16-auditor.md` (458dc99). #1905, #1875, #1876 pass; #1927 findings: (1) high, undecided output — query-keyword join glues keyword to punctuation (`select(x, x)`, `where!bb`, `F(x)descending`) → output question 16 asked at once; (2) medium — FMT-BREAK-015 text dropped the gap *behind* a postfix operator, code keeps `main`'s output → decision 16; (3) low — change doc Code fixes omits RH5419 → decision 17.
- Q16 answered 16A (Maintainer answers, item 5). Repair round 2 started: spec author `17-spec-author.md` (828d10f): FMT-SPACE-030 added (in-clause gaps), decisions 16, 17 done; open output question Q17 (query keyword at a clause boundary / in front of the first `from`), answered 17B (item 6), plus a standing instruction (item 7). Spec author 18 done (b36fe5f), decisions 18, 19. Test implementer 19 done (5327097): 58 new FMT-SPACE-030 tests fail on missing spaces only. Implementer 20 done (7aaf591), all tests pass. Spec author 21 (dd210fe), cleaner 22 clean (6521e50), spec checker 23 consistent (1c888bf; observation on decision 19 not in change-doc entry 17 accepted as is — output follows 17B). Audit 2 passes (`24-auditor.md`, 295f62a). **Audited SHA: ab531045139d19e711dfce59288ef2ee54e18db1.** Next: spec author for hint 2 (`25-spec-author.md`), text-only proof, validator (`26-validator.md`), then publish (issue manager for follow-ups 1–9), implementer, cleaner, spec checker, auditor (repair only), validator.
- Plan: repair round 2 — spec author (Q16 answer, decisions 16, 17), test implementer, implementer if needed, cleaner, spec checker, auditor (repair only), validator. (Original plan: one spec-author pass (Q15 answer, decision 11 example B, decision 12 clause, decision 10 wording), one test-implementer pass (Q15 tests, RH3209 test), implementer (decision 12 code and Q15 if spacing), cleaner (decision 13 + formatting).)
- Follow-up issues filed (`27-issue-manager.md`, 257c719): #2102 (1), #2103 (2), #2104 (3), #2105 (4), #2106 (5), #2107 (6), #2108 (7), #2109 + #2110 (8), #2111 (9, bug). Spec author 25 (9409f04) text-only proof PASS against ab53104. Validator 26 running.
