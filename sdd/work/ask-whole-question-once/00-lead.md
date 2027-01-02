# Lead — ask the whole question at once

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2594 (`agent-filed`: its goals are proposals) |
| Pull request | thoenissen/Reihitsu#2601 (draft claim) |
| Branch | `claude/issue-2594-ask-whole-question-once` |
| Slug | `ask-whole-question-once` |
| Lane | tooling — the issue changes only process files (`squad/**`, `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `.claude/**`), which the lane-check table classifies as tooling |

**Intake check.** Text goal, read on `main` at c5c7e88: it does not hold. *Issue intake* in `sdd/policy.md` counts only comments with the agent footer as agent text, and no file asks for a principle first, a table of constructs, or a standing offer.

**Roles.** Run: implementer, spec checker, auditor, validator. Skipped: spec author and skeptic (not in the lane); test implementer (no tool with tests changes); cleaner (no C# or build file changes). If the diff gains either, the skipped role runs.

**Maintainer clarifications.** None in this session's chat. The issue says the maintainer accepted its points elsewhere; that statement is issue text, so a proposal.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Is a change doc needed, and who writes it? | Yes, a process change doc under `sdd/changes/2027-01/`, written by the implementer | Earlier process changes carry one, `squad/notes/README.md` asks for it, and the tooling lane runs no spec author | Process only | |
| 2 | Lane | Points 4 and 6 both name the texts of a new rule: which part is asked? | The wording itself (what the title and message say) is asked in the first batch; the title form, message form, and severity follow the named sister rule and are listed in the pull request. Without a fitting sister rule they are asked | Otherwise the two points contradict each other | Process only | |
| 3 | Lane | Does an issue without the `agent-filed` label keep binding goals? | No. Every issue's text is a proposal; only the maintainer's words in the session's own chat decide. Departing from a goal is asked only when a visible output is in question | Point 5 names this alignment | Process only | |
| 4 | Implementer | Who checks the table of a shape question, which is asked before the skeptic runs? | The skeptic runs a short table check first; one more spawn in such runs | A missing row costs the maintainer a further stop, which is what the issue wants to avoid | Process only | da8abe80f |
| 5 | Implementer | Does the standing offer also cover escalations 4, 6, 9, and 11? | Yes, as the issue lists only 2, 3, 5, 7, and 10 as still asked; the offer's text names what it covers | The maintainer has to know what an acceptance gives away | Process only | ae7885c87 |
| 6 | Implementer | Unclear answers and rules the maintainer states, under an accepted offer | Still asked back | They are about the maintainer's own words | Process only | da8abe80f |
| 7 | Implementer | Decisions posted as issue comments, by the coordinator or in a follow-up | Proposals for the run that takes the issue | Point 5 says so without exception | Process only | da8abe80f |
| 8 | Spec checker | May the standing offer close an issue? | No. An issue is closed only by the maintainer; under an accepted offer the lead applies its recommendation to the run (test kept, `Refs`), leaves the issue open, and names the recommended close in the pull request | The playbook lets no session close an issue on its own, and a close is hard to notice | Process only | fcc1c5e |
| 9 | Repair 1 | Recommended close that leaves a run nothing to publish | Accept the text: the lead closes the draft pull request and names the recommended close in the final message | Same as the existing path when the maintainer answers with closing | Process only | fcc1c5e |
| 10 | Repair 1 | Third spec check after the one-finding correction of 5d88bd6? | No; the audit reads the corrected text with the whole diff | Two sentences changed; the auditor checks agreement between the files | Process only | 5d88bd6 |
| 11 | Before the audit | Audit depth and the Release build | Full audit: the text-only proof fails on two `.claude/commands/` files. No separate Release build: every changed path is Markdown outside `src/` and `tests/`, so the build of `main` is unchanged | `roles/auditor.md`, *Reduced audit*; `roles/validator.md`, *Run* | Process only | |

## Follow-up candidates

_None._

## Progress

Implementer done (ae7885c87). Spec checker at 78889c7: 5 findings, all same requirement or introduced by the change. Repair round 1: implementer takes findings 1 to 5 of `02-spec-checker.md` and decision 8. Done at fcc1c5e. Spec checker again: 1 finding, repaired at 5d88bd6. Next: full audit, validator.
