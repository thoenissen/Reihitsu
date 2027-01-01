# Run: pattern-combinator-line

- Issue: thoenissen/Reihitsu#1930 (`agent-filed`; its goals are proposals). No comments, so no clarifications by the maintainer. Milestone 1.12.0.
- Branch: `claude/issue-1930-pattern-combinator-line`, from `f3add54`; pull request #2566 (draft, claim).
- Intake check: the diagnostic does not exist on `main`, so no script can report it. The formatter part holds today: `scripts/format.sh` turns the issue's input into the issue's desired output. No accepted change doc found that decides against the rule.
- Lane: behavior change / new rule. Reason: the issue asks for a new analyzer rule with a code fix. Every role runs; none is skipped.
- The issue states that the maintainer still has to decide whether the rule exists; that is asked with the first batch of output questions.
- Rule ID: the coordinator (`@parent`) assigns it, before the test implementer starts.

## Maintainer answers

Batch 1 (questions 1 to 4 as in `01-spec-author.md`, 5 and 6 as below): the maintainer chose the recommended option, A, for all six.

1. The rule exists: a warning, enabled by default, with a Fix All code fix; it covers `and` and `or` wherever a pattern stands (behind `is`, in a `case` label, in a switch-expression arm, inside another pattern; complete list). A chain on one line is not reported.
2. A combinator alone on its line is reported, and the fix joins it with its pattern. Not reported: the combinator the formatter itself leaves alone above the `{` of a multi-line pattern.
3. A combinator that starts its line in another column than the formatter's is reported.
4. A combinator in the middle of a line is reported when its chain is wrapped at another combinator.
5. A combinator that ends its line with a comment behind it (`x is 1 or // one`, `2` on the next line) is reported, and no code fix is offered.
6. A wrapped chain in a `for` header or a tuple is reported, and the fix writes it on one line (`x is 1 or 2`), as the formatter does.

Batch 2 (numbered as in the message; the handover question behind each in parentheses): the maintainer chose the recommended option for all five, 1B, 2A, 3B, 4A, 5A.

1. (question 3, skeptic's version) B: the fix formats the code inside the patterns of the chain as well.
2. (question 1, skeptic's version) A: a combinator in the middle of a line next to a pattern that spans several lines is reported. Complete list of patterns that count: a property, list, positional, or parenthesized pattern that spans several lines, also behind one `not`. Not reported: the same on one line, and such a chain in a tuple or a `for` header.
3. (question 2) B: in a tuple or a `for` header, a combinator that starts its line in the right column, followed by its pattern, is not reported. A misplaced one there is reported and fixed to one line, as answered in batch 1.
4. (question 5, skeptic) A: a combinator alone above the brace of a multi-line pattern is not reported in a tuple or a `for` header either. With `{ A: 1 }` on one line below it, it is reported; in a `case` label it is reported above a multi-line brace too.
5. (question 4) A: the texts as drafted, with the Description ending "aligned with the `is` keyword or, where there is none, with the pattern in front of it".

Escalation 9: the maintainer chose A. The two new shared types, `PatternChainUtilities` and `JoinedConstructScopeUtilities`, stay in `Reihitsu.Core`. They were built before the question was asked; the run's note says so.

Batch 3 (the question of `11-spec-author.md`): the maintainer chose A. With a comment over several lines between a combinator and its pattern (`x is 1 or /* one⏎two */ 2`, also with the `or` starting its line in its column), the combinator is not reported. `x is 1 or // one` with `2` on the next line stays reported without a fix.

With that answer, the maintainer said to do everything further in this run as recommended. An output question or escalation that comes up from here on is therefore decided by its recommended option without a stop, recorded here with its input and output, and listed in the PR so the maintainer can overrule it. This does not extend to merging, or to anything outside the run.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | The spec author's full draft: continue the first agent or spawn fresh? | Fresh | Context growth about 102 thousand and a cold cache | Process only | - |
| 2 | spec author | A combinator alone above the `(` of a multi-line parenthesized pattern | Not reported, like the one above `{` | Follows maintainer answer 2, whose reason (the formatter itself writes it) gives one output. List it in the PR as an answered-pattern case: input and output | Answered pattern of answer 2 | e5083bc |
| 3 | skeptic | Finding 1 (architecture finding): the fix cannot put the combinators under the `is` when the tested expression spans lines | Refuse the class by its cause: withhold the fix when the `is` is not on the line on which the tested expression starts; no new formatter fact. Name the class under the PR's `Review notes` | Cheap syntactic check; the shape is rare (no such chain in `src/`) | Withholding for a rare input class (`sdd/policy.md`, *Code-fix coverage*) | d64d939 |
| 4 | skeptic | Architecture finding: the analyzer needs the FMT-BREAK-022 condition that `PatternLineStartUtilities` in the formatter owns | One owner: share the condition through `Reihitsu.Core` where the spec needs it, no copy in the analyzer; expected well below 100 lines | A copy would be a second owner (FC-015) | Internal structure, no output changes | d64d939 |
| 5 | skeptic | Requirement wording: RH5309-007 states its cause (the formatter refuses the node); "in a `for` header and in a tuple" uses the joined-construct condition of FMT-PIPE-024 once; RH5309-004 refers to "wrapped" as FMT-BREAK-017 means it; FMT-BREAK-017 names the single `not` in front of a multi-line pattern | As the skeptic recommends | States causes, not lists | Wording of today's formatter behavior and of answered cases | d64d939 |
| 6 | skeptic | Amend the draft before or after batch 2? | After, in one pass with the answers | The answers change the same requirements; no question depends on the amendment | Order of work only | - |
| 7 | spec author | `} or null or Q` behind a multi-line property pattern: is the second `or` reported too? | Yes, both `or` are reported | Follows answer 4 of batch 1 and answer 2 of batch 2, whose reason (the formatter gives the combinator a line of its own in a wrapped chain) holds for the second `or` alike and gives one output. List it in the PR: input and output | Answered pattern | d64d939 |
| 8 | test implementer | Three fix examples of the spec (RH5309-006 second pair `b`; RH5309-007 last pair `b` and the `N(…)` line) show a fix that SHARED-FIX-017 withholds | The spec is wrong, the tests stay: amend the examples and the sentence in RH5309-006 | SHARED-FIX-017 is unchanged and applies in addition to other requirements about comments | An unchanged requirement decides the output | 627a632 |
| 9 | implementer | The change doc lies under `2026-12`, and the run publishes in January 2027 | Move it to `sdd/changes/2027-01/` and change its date, by the spec author, before the spec checker | `sdd/README.md`: by the month of the merge | File location only | dab2e81 |
| 10 | spec checker | `x is 1 /* a⏎b */ or 2`, one combinator, nothing else wrapped: reported today by the new analyzer, covered by no RH5309 requirement | The code is wrong, not reported: the spec refers to SHARED-COMMENT-012, a test pins it, the implementer corrects the analyzer | SHARED-COMMENT-012, last sentence of its second item: a token behind code on the comment's first line is judged as the rule judges a token behind code on its line; that gives one output | An unchanged requirement decides the output | 9bed035 |
| 11 | test implementer | The analyzer's check of a wrapped chain grows faster than linearly (FC-046); the cost tests show it only sometimes at `BaseSize` 100 | Same requirement, part of this round: `BaseSize` of the RH5309 cost tests becomes 300, and the implementer makes the check linear | A test that fails in 3 of 4 runs is no reliable signal; a defect the change introduces is repaired in the run | Running time only | 9bed035 |
| 12 | spec checker | Repair round 2 changes only spec and change-doc text: which roles run again? | Spec author, then the spec checker and the auditor at the same time; no cleaner | No C# or build file changes, and neither role changes the tree | Order of work only | - |
| 13 | auditor | Finding 1 and its architecture finding: the fix of a chain behind a one-line tested expression that the formatter spreads over several lines does not converge | Refuse the whole class by its cause: the `is` would not keep its column when the formatter lays out the `is` expression. RH5309-008 states that cause, which covers decision 3 as one member; the guard is a cheap check on it or reads a computed result, never the auditor's list of members. No new formatter fact. Name the class under the PR's `Review notes` | The refusal of decision 3 covered only the members found then; the shape is rare | Withholding for a rare input class | 370f2c4 |
| 14 | auditor | Finding 2: the check is quadratic in the number of wrapped chains in one condition | Repair, with a cost test that varies the number of sibling chains | PR-introduced, FC-046 | Running time only | 370f2c4 |
| 15 | auditor | Finding 3: the fix for a first pattern that opens its multi-line `{` or `(` on the line of the `is` is not recorded or pinned | Keep the output for both, record it in RH5309-006 and the change doc, and pin it with tests; list both in the PR with input and output | FMT-INDENT-026, FMT-PIPE-017 and FMT-PIPE-018, and RH5309-006 give exactly this output; the auditor's first recommendation | Unchanged requirements decide the output | a969454 |
| 16 | auditor | Hint: the joined-construct fact for a lambda's block inside a tuple that is itself the formatting target | No change, no follow-up | No output depends on it, in any caller | No effect | - |
| 17 | spec author | RH5309-008 also withholds the fix in a tuple and a `for` header, where it would converge behind a one-line `switch` expression | Keep it: one condition without an exception | The shape is rare, and an exception would add a case to the guard | Withholding for a rare input class | a969454 |
| 18 | implementer | `JoinedConstructScopeUtilities` gains the public member `DecideFromParent` for the linear check | Accept | One member of a type the maintainer accepted; the alternative is a second copy of the conditions | Internal structure | 370f2c4 |
| 19 | auditor | Finding 4 and its architecture finding: inside an interpolated string the fix is also withheld behind a tested expression that holds a query, although the document's layout would keep the `is` in its column | Keep the refusal and state its cause in RH5309-008 and the change doc: the layout that decides is that of the `is` expression taken by itself. One test row. No guard change | Repeats the class of finding 1, so the class is refused, not modelled; rare, and no user code is damaged | Withholding for a rare input class | f52413c |
| 20 | auditor, spec checker | The third round is used up, and findings remain: finding 4, finding 5 (a cost test that measures stored answers), finding 6, and the spec checker's finding (text) | One final round as `repairs.md` prescribes for narrowing: the refused class of finding 4 stays out of the fix, and only spec text and tests change, no production code. Then the cleaner, the spec checker, and the auditor on this delta | No finding asks for a production change; nothing goes back to `main`'s behavior and no answered output changes, so escalation 7 does not hold | No output changes | - |
| 21 | lead | Cleaner in the final round | Skipped: the delta holds only Markdown and three test files, which the formatter leaves unchanged, and the test implementer's Release build has no warnings | The cleaner's two checks are done | Process only | - |
| 22 | lead | The self-hosting row of RH2010 fails: five test methods of the run hold more than 10 data rows (14, 13, 13, 24, 24). The validator's rows do not cover that rule, so it surfaced before publishing only because the lead ran it | Split the methods without losing a case; then a small audit of that delta and the validator with the whole self-hosting project. The form of tests alone changes, so it is not a fourth repair round of behavior | CI would fail on it | No output changes | pending |

## Follow-up candidates

- A combinator behind a double `not` in front of a multi-line pattern stays in the middle of a line in formatter output (`03-skeptic.md`). No damage, no corpus hit: `register`.
- The line-break phase, run alone on formatted output with a tuple whose pattern holds a comment, leaves a trailing space (FMT-PIPE-027; `05-test-implementer.md`). Whole output is stable, no damage; the corpus was not searched for the shape, so it counts as rare: `register`.
- RH5302 reports `||` in `a /* x⏎y */ || b`, which SHARED-COMMENT-012 judges as standing in the middle of the line (`10-spec-checker.md`; run with `scripts/apply-fix.sh`). The formatter refuses the file; no damage, corpus not searched: `register`.

## State

- Batch 2 answered. The coordinator assigned RH5309 to this run (the draft number, so nothing is renumbered); no other run holds a lower RH53## number, and there is no merge to wait for. If the run ends up not using it, tell the coordinator.
- Spec amended and change doc `Accepted`: `04-spec-author.md`, commit d64d939. Its output question 1 is decided as decision 7.
- Tests written: `05-test-implementer.md`, commits a316cd7 and 0354499.
- Decision 8 carried out: `06-spec-author.md`, commit 627a632.
- Implementer done: `07-implementer.md`, commit c411b58; its focused tests and the architecture tests pass.
- Escalation 9 answered: the shared types stay.
- Decision 9 carried out: `08-spec-author.md`, commit dab2e81.
- Cleaner done: `09-cleaner.md`, commit 4064dff. `origin/main` d50842a merged; the Release build is green on the merge.
- Spec checker: 2 findings (`10-spec-checker.md`, commit e82dd1e). Repair round 1 of 3, worklist:
  1. Spec author: record decision 7 in the change doc's `Decisions`, and cover the case in RH5309-004; refer to SHARED-COMMENT-012 where decision 10 needs it (`11-spec-author.md`).
     Done: commit e710e98. Amended for batch 3 (A) in RH5309-001, RH5309-003, and the change doc: `12-spec-author.md`, commit b8a9ed8.
  2. Test implementer: tests for decision 10 and batch 3, on each side of the boundary, and the two rows that batch 3 changes (`13-test-implementer.md`).
     Done: commits b5893a4 and 273b969; decision 11 adds the larger cost input.
  3. Implementer: decisions 10 and 11, and batch 3 (`14-implementer.md`).
     Done: commit 9bed035.
  4. Cleaner done: `15-cleaner.md`, commit 03b7667. Spec checker: 2 new text findings (`16-spec-checker.md`, commit a30f04f); those of round 1 are resolved.
- Repair round 2 of 3, worklist, both for the spec author (`17-spec-author.md`):
  1. RH5309-007 and `Uses`: a comment over several lines in front of a combinator that stands behind its end withholds the fix (FMT-UNSUP-026).
  2. The change doc states the batch 3 case without its conditions (RH5309-002, RH5309-004).
  Done: `17-spec-author.md`, commit 2202ee6.
  3. Test implementer: two existing tests pin the new withheld example of RH5309-007 and lack its tag, as `17-spec-author.md` names them (`18-test-implementer.md`).
  Done: commit 4c17674; the Release build is green there.
- Spec checker: consistent (`19-spec-checker.md`, commit 164b46d). Auditor: 1 high, 2 medium (`20-auditor.md`, audited SHA e04d4f0).
- Repair round 3 of 3, worklist; a block after it is resolved by narrowing:
  1. Spec author: decisions 13 and 15 in RH5309-008, RH5309-006, and the change doc (`21-spec-author.md`). Done: commit a969454.
  2. Test implementer: tests for decisions 13 (both sides of the boundary, every member the auditor names), 14, and 15 (`22-test-implementer.md`). Done: commit 50b1f4d.
  3. Implementer: decisions 13 and 14 (`23-implementer.md`). Done: commit 370f2c4.
  4. Cleaner done: `24-cleaner.md`, commit cddb1df. Running at the same time: the spec checker (`25-spec-checker.md`) and the auditor (`26-auditor.md`, the repair since e04d4f0 only).
- Before the RH5302 candidate is registered, compare it with `squad/deferred/rh5302-rh5308-operator-behind-multiline-comment-tail.md`, which may already settle it (`20-auditor.md`).
- Spec checker: one text finding (`25-spec-checker.md`, commit 3d4ec8e), a wrong statement about a positional pattern in RH5309-006 and in the change doc; no code or output is affected. It waits for the auditor's verdict, so the audited tree does not move, and then goes to the spec author together with any text finding of the audit, proven with `scripts/verify-text-only.sh` (`lead.md`, section 7).
- Auditor on the repair: findings 1 to 3 closed; 2 medium and 1 low new (`26-auditor.md`, commit 443b4d6, audited SHA cc0b07e).
- Final round, worklist (decision 20):
  1. Spec author: decision 19 in RH5309-008 and the change doc; finding 6 (the reason for a tuple and a `for` header, decision 17); the finding of `25-spec-checker.md` (`27-spec-author.md`). Done: commit f52413c.
  2. Test implementer: a test row for decision 19; finding 5, the cost test (`28-test-implementer.md`).
     Done: commit e141757.
  3. Running at the same time: the spec checker (`30-spec-checker.md`) and the auditor (`31-auditor.md`, the delta since cc0b07e); then the validator (`32-validator.md`).
- Auditor: pass on the delta, audited SHA b80623c (`31-auditor.md`, commits 9297872, fc104a9); all six findings closed. Spec checker: one sentence of the change doc (`30-spec-checker.md`, commit 353fa4d), which the auditor names as a hint too.
- Next: the spec author corrects that sentence (`33-spec-author.md`), proven with `scripts/verify-text-only.sh --base b80623c --head worktree`, so no second audit; then the validator (`32-validator.md`), the run's note, and publishing. No candidate is marked `issue`, so the issue manager does not run.
- Validator: pass on f937f5c (`32-validator.md`, commit e0e9913). Lane check confirmed.
- Decision 22 stops publishing: test implementer (`34-test-implementer.md`), auditor on the delta since b80623c (`35-auditor.md`), validator again with the whole self-hosting project (`36-validator.md`). Then the run's note, the register, and publishing.
