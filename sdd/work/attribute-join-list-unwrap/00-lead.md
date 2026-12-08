# Lead — attribute-join-list-unwrap

- Issue: thoenissen/Reihitsu#2148 (`agent-filed`; goals are proposals). FMT-BREAK-012: a parameter list whose only line break is inside a parameter's attribute list (`[A]⏎int a`), which the line-break phase joins into the line, stays wrapped today; the issue proposes that the list returns to one line (option A) or keeps today's output (option B). It is itself an open output question and names an open point: the pinned test `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` (`([A]⏎[B] int x, int y) => x` wraps both lists) — whether that case goes with this one.
- Maintainer clarification (issue comment, triage 2026-12-07, agent footer — so agent text, recorded as context only): milestone 1.8.0, own run, before #2149 and #2146, because its answer decides the one case a single judgment of "element spans lines" would change.
- Slug: `attribute-join-list-unwrap`. Branch: `claude/dreamy-knuth-bztiej` (session-designated). Draft PR: thoenissen/Reihitsu#2167.
- Lane: behavior change — requested changed formatter output. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (f487f27) in `/tmp/intake`: output equals the issue's "Today's output" (`void P([A] int a,⏎int b)`, `M(([A] int a) => a,⏎y);`). Merged-lists case `M(([A]⏎[A] int x, int z) => x, y)` gives `M(([A, A] int x,⏎int z) => x,⏎y);`. The goal does not hold yet; the run goes on.

## Maintainer answers

- Question 3 (auditor finding 1, asked at once): **3A** — a lambda whose own attribute list has a `param:`/`typevar:` target followed by a line break: the formatter joins the list onto the lambda's line and the surrounding argument list returns to one line (`M([param: A] (int a) => a, y);`); a plain `[A]`, `return:`, `method:` own list stays as on `main`. No further code; spec and change doc corrected.
- Batch 1 (shape questions from 01-spec-author.md): **1A** — a parameter list whose only line break stands behind a parameter's attribute list (joined into the line) returns to one line, for the complete list of parameter-list kinds in the question (method, constructor, operator, local function, delegate, parenthesized lambda, primary constructor of class/struct/record) and every argument list around such a lambda at any depth; neighbours shown (break inside attribute arguments, inside one attribute list, between parameters, comment after `[A]`) keep one parameter per line. **2A** — the same holds when the line break stands between two attribute lists of one parameter (merged or different targets); the pinned test `LineBreakBetweenMergedListsWrapsALambdaParameterList` changes its expected value.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author with the answer, or spawn fresh? | Fresh agent | `scripts/usage.sh`: context growth 90k, last response >5 min old (cold) — above the 50k cold threshold | Process only | — |
| 2 | spec author | Code-fix results of RH5101, RH5110, RH5111 change through the formatter (change doc, Visible output changes) — ask? | Decided by answered pattern 1A: the list returns to one line exactly as whole-document formatting does | Answer 1A's reason (nothing left wraps the list once `[A]` joins the parameter's line) gives exactly one output for these inputs; listed in the PR's Review notes | Covered by answer 1A | 670176a |
| 3 | spec author | FMT-STRUCT-029: keep "MUST keep one line break in the stretch" or relax to MAY | Keep MUST | Smallest spec change; deleting the code is a cleanup outside the issue's purpose | No output depends on it any more (02-spec-author.md) | 670176a |
| 4 | spec author | Line break behind a lambda's own attribute list | Left outside the run | Not a parameter's attribute list; unchanged in every option (01-spec-author.md) | Unchanged output | 670176a |
| 5 | spec author | Collection expression between a list and the lambda | Judged on written lines (FMT-BREAK-022), as FMT-BREAK-061 | Follows precedent | Unchanged output | 670176a |
| 6 | skeptic | Indexer argument list around a lambda (`this[([A]⏎int x, int z) => x, y]`) becomes one line — ask? | Decided by answered pattern 1A; route to spec author to add to FMT-BREAK-062 and the change doc | 1A's reason: the lambda's list returns to one line, so nothing wraps the list around it; FMT-BREAK-014 unchanged | Covered by answer 1A | (spec amendment) |
| 7 | skeptic | Blank line behind a parameter's `]` | Follows 1A (it is a joined line break): one line | Same reason as 1A | Covered by answer 1A | (spec amendment) |
| 8 | skeptic | FMT-BREAK-062 third bullet too broad (line breaks the phase removes inside attribute arguments) | Narrow to line breaks the phase keeps; today's one-line output stays | Unchanged output; avoids asserting an undecided wrap | Output unchanged from `main` | (spec amendment) |
| 9 | skeptic | Five existing tests change expected values, not one | Record all five in the change doc; decided by 1A/2A | 03-skeptic.md | Covered by answers 1A, 2A | (spec amendment) |
| 10 | skeptic | Design: three judgments of "element spans lines" | Narrow fix here adding no fourth judgment (reuse the existing later-joins judgment where it fits); unification stays in #2149/#2146 | Already filed; maintainer ordered this run first | Internal | — |
| 11 | implementer | Disputed test `LineBreakInsideTheFirstMergedListStillWrapsTheParameterList` (`[A,⏎C] [B] int x, int y`) | Test is wrong: expected value becomes one line `[A, C, B] int x, int y` | Answer 2A showed this exact shape (`S`) with one-line After | Decided by answer 2A | (repair) |
| 12 | implementer | Disputed test `LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListStillWrapsTheParameterList` (`[A⏎] [B] int x, int y`) | Test is wrong: final layout `void U([A, B] int x, int y)` | Answered pattern 2A: every attribute list ends on the parameter's line, nothing wraps the list | Covered by answer 2A | (repair) |
| 13 | implementer | `[A⏎] [B]` needs two passes (`[A, B        ]` first) — on `main` too, but this run changes that output | Not shipped as-is (safety rail, idempotency): route as repair — test asserts the final layout after one pass, enumerating the class (whitespace/line break in front of a parameter attribute list's `]`, merged or single); implementer repairs with a cheap check or reports for a refusal/escalation 2 | lead.md *Never*: no safety-rail defect kept in an output the run changes | Output decided by 2A; idempotency is a rail, not a choice | (repair) |
| 14 | test implementer | `BlankLineInFrontOfTheClosingBracketOfTheFirstMergedListLeavesTheParameterListOnOneLine` — output this run does not change (stable, non-destructive, same on `main`) | Remove the test; drop, no follow-up | Blank line in front of an attribute list's `]` is a rare input class (policy, *Code-fix coverage*); stable output, no rail hit | Output unchanged from `main` | (repair) |
| 15 | test implementer | Indexer / type-parameter merged `[A⏎] [B]` needs two passes on `main` too; run does not change it | Keep the test as an adjacent-fix candidate for the implementer's decision-13 repair (same merge, same requirement); if it needs more than the same cheap repair, the test leaves the run and it becomes a `bug` follow-up named first in Review notes | Idempotency is a safety rail; same component | Output decided by FMT-STRUCT-029 | (repair) |
| 16 | implementer | Decision 15 outcome | Indexer/type-parameter two-pass fixed by the same merge change; test stays as adjacent fix | Same cheap check in `MergeAttributeListGroup` covers it (09-implementer.md) | Output demanded by FMT-STRUCT-029 | cbf06a6 |
| 17 | implementer | Side effect: `[A⏎⏎    ] [B] int x, int y` now gives `void U([A, B] int x, int y)` in one pass (was a stable wrap on `main`) | Accept; list in the PR's Review notes as a case of answer 2A; no test (rare class, decision 14) | Answered pattern 2A and FMT-STRUCT-029 give exactly this output | Covered by answer 2A | cbf06a6 |
| 18 | spec checker | Finding 1 (one-pass `]` cleanup in the merge unstated in FMT-STRUCT-029 / change doc) | Repair round 1: same requirement, route to spec author; cleaner skipped for a Markdown-only repair; spec checker re-runs | `repairs.md` | Output decided (decisions 12, 17) | (repair) |
| 19 | spec author (repair 1) | Final layout change: indexer `int this[[A⏎ ] [B] int i, int j]` (wrapped on `main`) and `V` (blank line) now one line — covered? | Covered: indexer returns to unchanged FMT-BREAK-058 (bug fix toward an unchanged requirement); `V` is decision 17 (answer 2A). Both listed in the PR's Review notes | `maintainer.md`: a fix toward an unchanged requirement puts nothing in question | Unchanged requirement / answer 2A | b429cc2 |
| 20 | spec author (repair 1) | Single unmerged `[A⏎    ] int a` unspecified? (08, 12) | No action: FMT-BREAK-062's third bullet names a kept line break in front of `]`, and `LineBreakKeptInFrontOfTheClosingBracketKeepsOneParameterPerLine` pins it | Spec already decides it | Unchanged output | — |
| 21 | auditor | Repair round 2 worklist | Finding 1 per answer 3A → spec author (state the join by its cause in FMT-BREAK-012/062, correct change doc *Unchanged* and *Visible output changes*, record 3A) + test implementer (pin 3A: `param:`, `typevar:`, explicit return type, with the `[A]`/`return:` neighbours); finding 2 (comment) → cleaner; then spec checker, auditor on the repair, validator | `repairs.md` | Decided by answer 3A | (repair) |
| 22 | auditor (round 2) | Lambda's own `param:`/`typevar:` list followed by a modifier (`static`, `async`, `static int`) or another own `param:`/`typevar:` list: argument list now one line (wrapped on `main`) | Covered by answered pattern 3A (the list is joined onto the lambda's line, nothing wraps the list); listed in the PR's Review notes; spec author states the position by cause (finding 3) | 3A's reason gives exactly one output | Covered by answer 3A | (text cleanup) |
| 23 | auditor (round 2) | Pass with text findings 3, 4 | Route to spec author; prove with `scripts/verify-text-only.sh --base 95002260 --head worktree`; no second audit | lead.md section 7 | Text only | (text cleanup) |

## Follow-up candidates

- Extend thoenissen/Reihitsu#2149: its body names `IsMultiLineAfterLaterIndexerParameterJoins` (now `IsMultiLineAfterLaterJoins`) and describes `HasElementSplitSignal` as this run changes it (03-skeptic.md).
- Extend thoenissen/Reihitsu#2146: FMT-BREAK-012's list of joins that do not count omits the one behind the opening parenthesis of a nested single-line list (03-skeptic.md).
- Whole-document formatting cost grows superlinearly with the depth of argument lists nested in lambda bodies; exists on `main` (05-test-implementer.md).

## State

- Last step: spec author handed over `shape question` (01-spec-author.md, c49f49a); asked questions 1 and 2 as the run's first batch.
- Answer received: 1A, 2A.
- Spec author wrote change doc + spec (02-spec-author.md, 670176a); lane check confirmed behavior-change.
- Skeptic: proceed, three spec corrections (03-skeptic.md, 6e7c75d).
- Spec author amended, change doc Accepted (04-spec-author.md, b732cb0); lane check confirmed. No open output questions.
- Test implementer: tests written (05-test-implementer.md, 9c975c8/b19032e); 28 formatter + 6 code-fix + cost test fail on today's code as intended; lane check confirmed.
- Implementer: test disputed (06-implementer.md, fix 091423e, handover 75682ec); all handed tests pass; two older tests dispute.
- Next: test implementer (fresh) for decisions 11–13, spec author (fresh) adds the two tests to the change doc list; then implementer for 13.
- Spec author: change doc lists seven tests (08-spec-author.md, fab3e75); notes the single-list `[A⏎] int a` position may be a spec gap if the phase removes that line break.
- Test implementer: tests written (07-test-implementer.md, b072a84/2e945d5): 4 failing — decision-13 class (run changes output), blank-line (decision 14: remove), indexer/type-param (decision 15).
- Blank-line test removed (e681e12). Implementer repair: tests pass, all projects green (09-implementer.md, cbf06a6/78bed74).
- Cleaner: clean (10-cleaner.md, e736c65); RH2008 resolved by extracting `BuildMergedList`.
- Spec checker: findings (1) (11-spec-checker.md, 0430a5d). Repair round 1 of 3.
- Spec author repaired finding 1 (12-spec-author.md, b429cc2).
- Spec checker: consistent (13-spec-checker.md, f15eeb7). Section 6: branch up to date with origin/main; build green.
- Auditor: findings (14-auditor.md, 482c070) on audited SHA 186f055: 1 undecided output (lambda's own `param:`/`typevar:` list joined → list one line); 2 comment (FC-031).
- Asked output question 3 (lambda's own `param:` list) at once. Answer: 3A. Repair round 2 of 3 (decision 21).
- Test implementer: 8 tests pin 3A, pass on head (16-test-implementer.md, c9bb34d/c2848b4). Spec author: 3A in FMT-BREAK-012/027/062 and change doc (15-spec-author.md, df88b6d); one change-doc before (lambda as later argument) derived, not run on `main` — auditor to confirm. Cleaner: clean, finding 2 fixed, text-only proof PASS (17-cleaner.md, b7c88d7).
- Spec checker: consistent (18-spec-checker.md, 11294ac); later-argument before confirmed by 16's `main` run.
- Auditor round 2: pass, text cleanup (19-auditor.md, a97ecfc). **Audited SHA: 95002260c8500c718202de0b80397377f33cec5c.**
- Spec author: findings 3, 4 fixed (20-spec-author.md, 4faf73b). Text-only proof vs audited SHA: PASS. Lane check confirmed.
- Next: validator; then publish (issue manager, note, trigger).
