# Lead — constraint-clause-colon-spacing

- Issue: thoenissen/Reihitsu#1638 — `agent-filed` (its goals are proposals). Blocker #1631 is closed.
- Branch: `claude/issue-1638-constraint-clause-colon-spacing`; draft PR: #2590.
- Intake check: none. The goal is a diagnostic of a rule that does not exist yet, so no script runs its input; the skeptic keeps the premise check.
- Lane: **behavior-change** — a new rule. Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); none skipped.
- Maintainer clarifications: none. The one issue comment carries the agent footer, so it is a proposal: it says the issue runs on its own, not together with #1637.
- Rule ID: **RH6028**, assigned by the coordinator (final). No open run holds an RH6### number; no merge to wait for.

## Maintainer answers

All on the recommended option, 2027-01-02:

- **1A** — every side without exactly one space is reported, missing or too wide; the fix changes only the spaces, never the line breaks or the position of the clause.
- **2A** — each side is judged on its own. A comment or directive on one side leaves the other side reported and fixed; `where T :/* c */ class` is not reported; `where T:/* c */ class` and `where T:class // note` are reported without a fix until the comment stands on a line of its own.
- **3A** — title and message "Generic type constraint colons must be spaced correctly", fix title "Fix generic type constraint colon spacing", and the page text as drafted.
- **4A** — a colon that is not written is not reported (`where T{}`); a written colon with a missing constraint is (`where T:{}`), and the fix gives `where T : {}`.
- **5A** (2027-01-02) — for RH6028 and RH6021, the side behind the colon does not count when no code follows it in the file: `where T :` and `class D :` at the end of the file are not reported; `where T:` and `class D:` are reported for the left side, and the fixes write `where T :` and `class D :`. With the answer the maintainer said that code with syntax errors is of no interest: this run adds nothing for incomplete code beyond answers 4A and 5A, and no finding or follow-up is raised for it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does the fix delegate to the formatter, as the issue proposes, or write only the gaps? | It writes only the two gaps | RH6021 does the same; formatting the clause would also move it and join wraps, which RH5110 and the formatter own | The fix result is shown to the maintainer as an output question; this row settles the mechanism only | a504310 |
| 2 | Skeptic | Do RH6021 and the new rule copy or share the gap check and the fix? | They share one owner; the implementer picks the form | A line-for-line copy would become an architecture finding (FC-015) | RH6021's reports and fix results stay, pinned by its tests | 894ddc2 |
| 3 | Skeptic | RH6028-005 reads as if a comment on the colon's own line kept the fix | The spec author adds an example that is reported without a fix, or the amendment the answer to question 2 needs | SHARED-FIX-017 already decides it; the wording was unclear | The behavior itself is part of output question 2 | e997d18 |
| 4 | Auditor | Is the RH6002 candidate (missing comma) filed? | No, dropped | Its input has a syntax error, which the maintainer said is of no interest (answer 5A) | Nothing changes; the maintainer was told in the chat | |
| 5 | Auditor | How far does the repair of finding 1 go? | One cheap check for RH6021 and RH6028 alone; RH6005, which reads the same Core helper, stays unchanged | Answer 5A names the two rules as the complete list | Decided by answer 5A | 66ce1d9 |

## Follow-up candidates

- RH6002: the fix moves code where the parser filled in a missing comma (`M(a 2)` becomes `M(a2 )`) — 02-skeptic.md — dropped (decision 4).

## State

- Done: claim, lane, spec author (01), skeptic (02), output questions answered, rule ID final, spec amended and change doc accepted (03).
- Test implementer done (04, commit 7092636; its runs were in a clone, so they are missing from the timing log).
- Implementer done (05, commit 894ddc2): focused tests and architecture green in Debug.
- Cleaner done (06): formatter changed nothing, Release build without warnings.
- Spec checker done (07): consistent, no findings.
- `origin/main` bbc7731 merged (31e8c1c), Release build green.
- First audit done (08, audited 31e8c1c): one medium finding, no architecture finding.
- Output question 5 answered (5A): the colon is the last token of the file without a line break behind it (`where T :`), for RH6028 and its neighbour RH6021.
- Repair round 1 of 3 (finding 1): spec (09, f6c986a), tests (10, fa7b236), code (11, 66ce1d9) done. Cleaner (12) and spec checker (13) done, no findings. Next: auditor on the repair only (14; earlier audit 31e8c1c), validator (15), then publish.
- For the run's note: suggest that `sdd/policy.md` states the maintainer's rule that code with syntax errors is of no interest.
- For `Review notes`: in a wrapped clause aligned to its first constraint, the fix moves that constraint only (follows from answer 1A).
