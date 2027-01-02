# Lead — constraint-clause-colon-spacing

- Issue: thoenissen/Reihitsu#1638 — `agent-filed` (its goals are proposals). Blocker #1631 is closed.
- Branch: `claude/issue-1638-constraint-clause-colon-spacing`; draft PR: #2590.
- Intake check: none. The goal is a diagnostic of a rule that does not exist yet, so no script runs its input; the skeptic keeps the premise check.
- Lane: **behavior-change** — a new rule. Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); none skipped.
- Maintainer clarifications: none. The one issue comment carries the agent footer, so it is a proposal: it says the issue runs on its own, not together with #1637.
- The new rule ID comes from the coordinator (session `@parent`), asked for after the output questions and before the test implementer.

## Maintainer answers

All on the recommended option, 2027-01-02:

- **1A** — every side without exactly one space is reported, missing or too wide; the fix changes only the spaces, never the line breaks or the position of the clause.
- **2A** — each side is judged on its own. A comment or directive on one side leaves the other side reported and fixed; `where T :/* c */ class` is not reported; `where T:/* c */ class` and `where T:class // note` are reported without a fix until the comment stands on a line of its own.
- **3A** — title and message "Generic type constraint colons must be spaced correctly", fix title "Fix generic type constraint colon spacing", and the page text as drafted.
- **4A** — a colon that is not written is not reported (`where T{}`); a written colon with a missing constraint is (`where T:{}`), and the fix gives `where T : {}`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does the fix delegate to the formatter, as the issue proposes, or write only the gaps? | It writes only the two gaps | RH6021 does the same; formatting the clause would also move it and join wraps, which RH5110 and the formatter own | The fix result is shown to the maintainer as an output question; this row settles the mechanism only | a504310 |
| 2 | Skeptic | Do RH6021 and the new rule copy or share the gap check and the fix? | They share one owner; the implementer picks the form | A line-for-line copy would become an architecture finding (FC-015) | RH6021's reports and fix results stay, pinned by its tests | |
| 3 | Skeptic | RH6028-005 reads as if a comment on the colon's own line kept the fix | The spec author adds an example that is reported without a fix, or the amendment the answer to question 2 needs | SHARED-FIX-017 already decides it; the wording was unclear | The behavior itself is part of output question 2 | |

## Follow-up candidates

- RH6002: the fix moves code where the parser filled in a missing comma (`M(a 2)` becomes `M(a2 )`) — 02-skeptic.md — `issue`: it damages user code.

## State

- Done: claim, lane, spec author (01; draft ID RH6028, change doc Draft, three output questions open: which gaps, comment/directive on one side, texts and page). Skeptic done (02, verdict output question). Maintainer answered output questions 1-4 (1 gaps, with option D; 2 comment or directive on one side; 3 texts and page; 4 colon not written). After the answers: spec author amends the spec and the change doc (also decision 3), then the rule ID from `@parent`, then the test implementer.
