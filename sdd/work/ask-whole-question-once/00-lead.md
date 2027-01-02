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

## Follow-up candidates

_None._

## Progress

Next: implementer.
