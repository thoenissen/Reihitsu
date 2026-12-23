# Lead — rh8309-delimited-custom

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1352 (`agent-filed`: its goals are proposals) |
| Branch | `claude/issue-1352-rh8309-delimited-custom` |
| Pull request | thoenissen/Reihitsu#2457 (draft claim) |
| Lane | behavior-change |

**Lane reason.** Requested new behavior: a new diagnostic in `/** */` comments and a different fix result for custom elements; a change doc is required.

**Roles.** Runs: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.

## Intake check

Run on `main` (dedcf313) with `scripts/apply-fix.sh`, LF and CRLF alike:

- `/** <remarks>R</remarks>⏎ * <summary>E</summary> */` on a field: no diagnostic. The goal does not hold yet.
- summary, remarks, custom, param b, param a, returns (one `///` line each): fixed to summary, param b, custom, param a, returns, remarks. The goal does not hold yet.

## Maintainer's clarifications

On the issue's content, none from the maintainer directly; the maintainer asked that the two decisions below be put to them in the first batch of output questions, before they count as answers. The issue and an agent-written bookkeeping comment on thoenissen/Reihitsu#912 report that the maintainer chose, in round 8, item 18: report the order in `/** */` and offer no fix; item 19: a custom element moves with the element before it. The open questions they answer are Q2 and Q7 of thoenissen/Reihitsu#1314.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | The session does not know the role types of `.claude/agents/`, because the repository was attached after the session started; how are the roles spawned? | Each role is a fresh `general-purpose` agent that reads its wrapper and role file, with the wrapper's model and effort passed as arguments and its tool list stated in the prompt | The role files are agent-neutral; the wrapper adds only model, effort, and tools. The tool list is an instruction here, not enforced | Internal process | - |

## Follow-up candidates

None yet.

## State

The first session was stopped on the maintainer's request, because it had started without the repository; a new session continues this run on the same branch and pull request.

- Done: claim, intake check.
- Interrupted: the spec author, before its handover. Its unfinished, unreviewed draft is committed (`sdd/specs/analyzer/RH8309.md`, `sdd/specs/requirement-ids.txt`, `sdd/changes/2026-12/rh8309-delimited-comments-and-custom-elements.md`). There is no `01-spec-author.md`.
- Decision 1 applied to the first session only: the new session spawns the roles by their `subagent_type`.

- Second session: the maintainer approved taking over the claim, so it is no escalation; the branch and pull request stay the ones above. The role types of `.claude/agents/` are available. The round 8 decisions are known only from agent-written text and go into the first batch of output questions.

Next: a fresh spec author, which checks and completes or replaces the draft and writes `01-spec-author.md`. No question has been put to the maintainer yet.
