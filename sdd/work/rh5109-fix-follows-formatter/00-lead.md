# Lead — rh5109-fix-follows-formatter

- Issue: thoenissen/Reihitsu#2150 — RH5109-003: the fix lays out a parameter list wrapped only inside a parameter, while the formatter joins it. Label `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/compassionate-darwin-r6vb2v` (session-designated). Draft PR: thoenissen/Reihitsu#2197.
- Slug: `rh5109-fix-follows-formatter`.
- Lane: **behavior-change**. Reason: the issue asks to change a code-fix result that an unchanged spec requirement (RH5109-003) records as today's behavior; that is a visible output change and needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH5109` on the issue's input (LF and CRLF): the fix keeps the wrap inside the first parameter and puts every parameter on its own line (`fixed (1 action(s), 2 iteration(s))`), exactly as the issue reports. The goal does not hold yet; the run goes on.

## Clarifications

- The only issue comment (triage, 2026-12-07) is under the maintainer's account but carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text, not a maintainer clarification. It says the issue was given milestone 1.8.0 as a run of its own, with the note that the code-fix layout should follow the formatter. The issue's options A/B are therefore still an open output question for the maintainer.

## Maintainer answers

- Output question 1 (RH5109 fix result for a parameter that spans lines; inputs P, Q, N, O in `01-spec-author.md`): the maintainer chose **A** — the fix lays out the list the way the formatter does; each parameter keeps its own code apart from the formatter's joins, and a parameter that spans lines moves as one piece (as RH5102 does). P, Q, N go onto one line; in O the later line moves with the parameter.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 02 | The O block of option A shown in question 1 put the moved `2` in the wrong column; under the chosen rule (a multi-line parameter moves as one piece) it shifts with `int b` | Covered by the answered pattern 1A: the answer's reason gives exactly one column; spec examples use the corrected shift; tell the maintainer with the next batch and list in the PR | The rule the maintainer chose admits one output | Decided by answer 1A | 0662db9 |

## Follow-up candidates

(none yet)

## Progress

- Claimed; intake done.
- Spec author 01: `shape question` (797483d). Output question 1 (boundary P/Q/N/O, options A/B/C) sent to the maintainer as the run's first batch. Answer: 1A.
- Spec author 02: full draft, change doc Draft (0662db9). Lane check: confirmed behavior-change. Visible output changes 1-6 in the change doc; spec author treats all as covered by 1A — lead to check before the test implementer. Next: skeptic (03).
