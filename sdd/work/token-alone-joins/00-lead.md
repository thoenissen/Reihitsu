# Run token-alone-joins — lead record

- Issues (prompt order): thoenissen/Reihitsu#2103, thoenissen/Reihitsu#2104, thoenissen/Reihitsu#2108 — all three carry `agent-filed`; their goals are proposals.
- Branch: `claude/kind-planck-3e4mgj` (designated by the session). Draft PR: thoenissen/Reihitsu#2382.
- Slug: `token-alone-joins`.
- Lane: behavior change, for every issue. Each asks for a changed formatter output (a join of a line break that leaves a token alone on its line), a visible output that needs a change doc. Shared mechanism: the line-break phase's joins (`sdd/specs/formatter/line-breaks.md`). One change doc may cover all three (shared cause).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when candidates are marked `issue`. None skipped.

## Issues

- #2103 — `yield⏎return 1;` and `yield⏎break;`: should the two keywords be joined?
- #2104 — a range operator `..` on its own line outside an index/list (`var r = 1⏎..⏎2;`): joined on both sides, a continuation line starting with `..`, or kept.
- #2108 — the `;` of a member or directive on its own line (`using System⏎;`, `abstract void M()⏎;`, `record R(int X)⏎;`): joined onto its declaration's line. Done-when includes a comment or directive in front of the `;`.

## Intake check (scripts/format.sh on main a3b5b25, fixtures in /tmp/intake)

- #2103: goal does not hold — both second keywords stay on their own line.
- #2104: goal does not hold — `..` stays on its own line.
- #2108: goal does not hold — all three `;` stay on their own line.

## Clarifications on the issues

Each issue has a comment (maintainer's account, agent footer) recording a "maintainer decision, 1.9.0 question round": #2103 → join (option A); #2104 → join both sides, tight (`1..2`; question 6 row f makes the range operator tight everywhere); #2108 → join each `;` (option A). By `sdd/policy.md`, *Issue intake*, a comment with the agent footer is agent text, not a maintainer clarification, so these are recorded proposals; each issue's main question is asked again in the first output batch (precedent: run async-arrow-join, where the maintainer confirmed such a recorded answer). A third comment on each records the triage decision to run the three together.

## Maintainer answers

First batch (questions 1–8 of `01-spec-author.md`, asked in chat 2026-12-21), the maintainer answered every question with A, as recommended:

- 1A — `yield⏎return 1;` / `yield⏎break;` are joined to `yield return 1;` / `yield break;` (a blank line between them too).
- 2A — `goto⏎case`, `goto⏎default`, `extern⏎alias`, `global⏎using`, `using⏎static`, `using⏎X =` are all joined (complete list).
- 3A — a comment or directive between those keywords is declared unsupported in this work (refused on any line), with the reason naming the pairs.
- 4A — a range's `..` outside a list is joined tight on both sides in every wrapped position (`1..2`, `..2`, `1..`, `(1..2)`).
- 5A — the `..` of a spread element and of a slice pattern joins what follows (`..xs`, `..var rest`); the list's own layout is unchanged.
- 6A — a comment or directive next to a range's `..` is declared unsupported in this work, on any line (also `1 /* c */ ..2`).
- 7A — every row a–h is joined: using directives, extern alias, file-scoped namespace, method without a body, constructor/finalizer/operator/conversion without a body, type declared with `;`, the `;` behind a kept expression body (RH5401 and RH5419 then offer their fix there), extern local function.
- 8A — a comment in front of such a `;` is declared unsupported (also on one line, also for a delegate); a directive or conditional group in front of it stays supported, the join stops there and the `;` keeps its line below it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | One change doc or three | One change doc for the three issues | They share one cause: a line break that leaves a token alone on its line, joined by the line-break phase (`several-issues.md`, *Change docs*) | Change-doc structure is internal | — |
| 2 | spec author | Is `else⏎if` a neighbour of question 1 | No | The `if` is a statement of its own, not a keyword of the `else` | Leaves today's output unchanged; no output of the run changes it | — |

## Follow-up candidates

- `case⏎1:` and `default⏎:` stay split today (02-spec-author.md). Outside the run's issues, damages no code, no corpus hit → `register` (passes no condition of the follow-up filter).

## State

- Last step: spec author 01 handed over `shape question` (questions 1–8; 3, 6, 8 hold escalation-10 options).
- First batch answered (all A). Spec author 02: change doc `sdd/changes/2026-12/token-alone-joins.md` (Draft) and spec diff, commit 2316ee0. Lane check confirmed behavior-change.
- Open for the batch before the test implementer: questions 9 (join behind a directive's / goto's head keyword), 10 (three CLI reason texts), 11 (comment in front of a property initializer's or bodyless accessor's `;`) from 02-spec-author.md; and the three cases 02 treated as covered by an answer (`using⏎unsafe` by 2A; `xs[i++⏎..j]`, `i!⏎..j` by 4A; a bodyless accessor's `;` in a multi-line accessor list by 7A) — the lead decides whether each follows an answered pattern.
- Next: skeptic (03).
