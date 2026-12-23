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

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Do RH6003-001, RH6008-001, RH6011-001, and RH6012-001 report a run that "directly follows the token", or one that follows code on the same line? | "Follows code on the same line" for RH6003, RH6011, RH6012; for RH6008-001, `main`'s text without its comment clause | The narrower text drops a form feed in the gap, which nobody asked for | It keeps what is reported today | spec amendment, pending |
| 2 | Skeptic | Do the `/** */` commas go into the change doc's RH6002 blocks? | Yes | Today's fix output differs for them | The output itself is the open question 3 below | spec amendment, pending |
| 3 | Skeptic (architecture finding) | About twelve places need the same check "does the whitespace next to this token end at a comment", seven of them private copies of one loop | One shared decision that the analyzers and the fixes of RH6002, RH6016, and RH6021 read; no copy per rule. The shared spec's code owner then names it | A copy per rule is one rule stated twelve times; it is analyzer code, so neither refusing the class nor escalation 9 applies | Structure only | implementation, pending |
| 4 | Skeptic | Issue text "matching the formatter, which keeps that whitespace" | Dropped as a reason; the PR states it | The formatter keeps it on one side of the comment only | No output depends on the reason | PR text |
| 5 | Skeptic | Deferred register entry `rh6003-semicolon-behind-line-starting-comment.md` | Delete it in the commit that writes the run's note | Answer 1 decides it | Answered by the maintainer | note commit, pending |

## Follow-up candidates

None yet.

## State

Skeptic done (03-skeptic.md, 29aea53): premise real, proceed. Second batch asked in the chat, waiting for the answer:

3. RH6002, a comment on one side of the comma and wrong spacing on the other: 3A (recommended) the fix corrects only the side without the comment, as answer 2 decides for RH6016 and RH6021; 3B the fix writes both sides as on `main`.

Next, with the answer: one fresh spec author for the amendment (decisions 1 and 2, the answer, `Status: Accepted`), then the test implementer (reads 02, 03, 04).

The maintainer has not picked an option for 3 yet: they asked that it fits thoenissen/Reihitsu#2445 (open; one space behind a comment that follows an opening bracket or `->`) and whether the aim is that a comment touches neither the comma nor the variable. Checked with that branch's formatter: it changes no comma output (`M(a ,/* c */b)` gives `M(a,/* c */ b)` on both), and `git merge-tree` shows no conflict with this branch. A third option was added and asked: 3C, the RH6002 fix also puts one space on each side of the comment (`M(a, /* c */ b)`). When #2445 merges, merge `main` before the auditor.

The maintainer answered question 3 with a rule of their own, not an option; it is not confirmed yet, so nothing is built on it:

- Comma rule (RH6002): it is about the whitespace between code; a comment counts like whitespace.
- Comment rule (thoenissen/Reihitsu#1160, not this run): a comment does not touch code, with exceptions "such as" `(` and `,`; a `,` directly behind a comment is fine.
- Code without an error of either rule looks like column 3C: `M(a, /* c */ b)`, `M(a /* c */, b)`, `M(a, /** c */ b)`.

Asked back in the chat: 4A (recommended) the RH6002 fix corrects only the comma's side without the comment and the comment rule writes the rest, or 4B the RH6002 fix writes the 3C result itself; 5A (recommended) `M(a /* c */ , b)` is not reported, or 5B RH6002 reports and removes the space between the comment and the comma, as an exception to answer 1.

Follow-up candidate for thoenissen/Reihitsu#1160 once confirmed: its text expects `M( /* c */ 1)`, the maintainer's rule accepts `M(/* c */ 1)`, which thoenissen/Reihitsu#2445 also writes.
