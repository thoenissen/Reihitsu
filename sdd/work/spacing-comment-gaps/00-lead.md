# Lead — spacing-comment-gaps

- Issue: thoenissen/Reihitsu#1078 (`agent-filed`: goals are proposals)
- Branch: `claude/upbeat-lovelace-i6of8l`; draft PR thoenissen/Reihitsu#2440
- Lane: `behavior-change` — the issue asks that diagnostics reported today are no longer reported; needs a change doc.
- Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator).

## Intake check

Run on `main` (1787428) with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike. The goal does not hold yet:

- Issue body: RH6003, RH6006, RH6007, RH6011, RH6012 — every named input is reported.
- Comment 1 (agent text): RH6013, RH6014, RH6015, RH6016 (all three forms), RH6017, RH6018, RH6019, RH6020, RH6022 — the same-line input of each is reported; the `after a comment line` variants were not run.
- Comment 2 (agent text): RH6021 — `class G :/* c */ B` is reported; so is `class H /* c */: B`.
- RH6004, RH6023, and RH6024 report nothing on the fixture; other rules were not run.

## Clarifications

- The issue body records a maintainer decision (2026-10-18): whitespace between a comment and the token a spacing rule checks is not reported. The body and both comments are agent-written; the comments carry the agent footer and are proposals: the first names more rules of the same shape, the second extends the decision to a missing space next to a comment (RH6021) and says thoenissen/Reihitsu#1160, a separate open issue for a new rule, takes over that missing space.

## Maintainer answers

1. Which spacing rules stop reporting a gap that touches a comment (question 1 of 01-spec-author.md): **1A** — every spacing rule, RH6001 to RH6024 (complete list), in both directions (whitespace that should not be there, and missing whitespace). A gap without a comment, and whitespace that a line break separates from the comment, stay reported. Accepted with it: RH6001, RH6002, RH6005, RH6009, and RH6010 lose the fixes they offer next to a comment today, no rule reports the missing space until thoenissen/Reihitsu#1160 is built, and the formatter does not change.
2. RH6016 and RH6021 (complete list), a comment on one side of the token and wrong spacing on the other: **2A** — the token stays reported for the side without the comment, and the fix is offered and corrects only that side (`class D:/* c */ B` gives `class D :/* c */ B`; `s . /* c */ Length` gives `s. /* c */ Length`).
3. The general rule, confirmed by the maintainer with a table of inputs (they replied "looks good" to it and to the recommended options 4A and 5A; the lead told them it reads this as choosing both):
   - A spacing rule is about the whitespace between code; a comment counts like whitespace. `M(a,/* c */b)` is therefore no error of RH6002.
   - That a comment does not stick to code is the separate rule of thoenissen/Reihitsu#1160, not part of this run. A comment directly behind `(` and a `,` directly behind a comment are its exceptions.
   - Code without an error of either rule: `M(a, /* c */ b)`, `M(a /* c */, b)`, `M(/* c */ a, b)`.
4. RH6002, a comment on one side of the comma and wrong spacing on the other: **4A** — the comma is reported, and the fix corrects only the side without the comment: `M(a ,/* c */b)` gives `M(a,/* c */b)`, `M(a ,/** c */b)` gives `M(a,/** c */b)`.
5. RH6002, a space between a comment and the comma: **5A** — `M(a /* c */ , b)` is not reported, and `M(a /* c */ ,b)` is reported for its right side and the fix gives `M(a /* c */ , b)`. The formatter still writes `M(a /* c */, b)`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Do RH6003-001, RH6008-001, RH6011-001, and RH6012-001 report a run that "directly follows the token", or one that follows code on the same line? | "Follows code on the same line" for RH6003, RH6011, RH6012; for RH6008-001, `main`'s text without its comment clause | The narrower text drops a form feed in the gap, which nobody asked for | It keeps what is reported today | 7ae30bc |
| 2 | Skeptic | Do the `/** */` commas go into the change doc's RH6002 blocks? | Yes | Today's fix output differs for them | The output itself is the open question 3 below | 7ae30bc |
| 3 | Skeptic (architecture finding) | About twelve places need the same check "does the whitespace next to this token end at a comment", seven of them private copies of one loop | One shared decision that the analyzers and the fixes of RH6002, RH6016, and RH6021 read; no copy per rule. The shared spec's code owner then names it | A copy per rule is one rule stated twelve times; it is analyzer code, so neither refusing the class nor escalation 9 applies | Structure only | ec329b7 |
| 4 | Skeptic | Issue text "matching the formatter, which keeps that whitespace" | Dropped as a reason; the PR states it | The formatter keeps it on one side of the comment only | No output depends on the reason | PR text |
| 5 | Skeptic | Deferred register entry `rh6003-semicolon-behind-line-starting-comment.md` | Delete it in the commit that writes the run's note | Answer 1 decides it | Answered by the maintainer | note commit, pending |
| 6 | Implementer | 17 red cases: a fixture that does not compile, single-fix helpers on several diagnostics, a Fix All helper that applies single fixes | The test implementer corrects the fixtures and helpers and keeps every asserted output and the raw CRLF check | The implementer ran the whole focused set green with such corrections, reverted since | No asserted output changes | 3b68b5b |
| 7 | Implementer | Do the three new public `Reihitsu.Core` methods get direct tests? | Yes, in `AdjacentTokenSpacingUtilitiesTests` | The one shared decision deserves its own tests in the project that owns it | Internal API | 3b68b5b |
| 8 | Spec checker | SHARED-SPACING-001 does not open with its normative sentence | The spec author reorders it, same meaning | The spec format asks for it | Wording only | 3ba1541 |
| 9 | Spec checker | No added or newly tagged test carries SHARED-WS-002 or SHARED-GAP-001 | No change | Unchanged tagged tests pin the changed examples (10-spec-checker.md), and `squad/coverage-first.md` asks for no new test then | Tests only | none |
| 10 | Auditor | Finding 1: the shared comment check costs quadratic time in the number of siblings | Repair in this run, cost test first | PR-introduced | No diagnostic changes (the auditor's differential run) | e19e10b |
| 11 | Auditor | RH6002 is quadratic in list length on `main` too, without comments | Taken in as an adjacent fix, with its own cost test | A few lines in a component the run changes, same symptom as finding 1, cheaper here than alone | No diagnostic changes | e19e10b |
| 12 | Auditor | `squad/deferred/horizontal-whitespace-skip-copies.md` is out of date after this run | Corrected in the note commit | The run moved the code it names | Internal register | note commit, pending |

## Follow-up candidates

- `issue` (the maintainer asked for it; answer 3) — extend thoenissen/Reihitsu#1160 with the confirmed exceptions: a comment directly behind `(` and a `,` directly behind a comment are not reported. Its text expects `M(/* c */ 1)` to become `M( /* c */ 1)`; the maintainer's rule accepts `M(/* c */ 1)`. Other exceptions, such as `[`, are open there.
- `register` (cleanup, no defect; 18-auditor.md) — `AnalyzeAsync` and the body of `AssertAnalysisGrowsLinearlyAsync` in `SpacingAnalysisCostTests` repeat those of `RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests`.

## State

Audit passed: audited SHA 1327224265c47f5d61fd5a5d475ecf20e62a5a27 (18-auditor.md), no finding. Running in parallel: the validator (19-validator.md) and the issue manager (20-issue-manager.md). Then publish (squad/lead.md, section 8), with the note commit carrying rows 5 and 12 and the register entry.

thoenissen/Reihitsu#2445 is open and changes the formatter's spacing behind a comment that follows an opening bracket or `->`. Checked with that branch's formatter: no comma output changes, and `git merge-tree` shows no conflict. When it merges, merge `main` before the auditor.
