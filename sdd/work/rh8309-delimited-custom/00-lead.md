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

First batch, before the test implementer; the maintainer answered all seven as recommended. The numbers and labels are those of the batch: questions 1, 2, 6, 7 in `02-skeptic.md`, questions 3, 4, 5 in `01-spec-author.md`.

| # | Case | Answer |
|---|---|---|
| 1 | `/** */` comments | 1C: reported, and the fix sorts them as it sorts `///`; the fix is withheld where it is for `///` today (behind code, a later comment of the declaration, text beside the elements, an element without its own end tag). This departs from the issue, which asks for no fix |
| 2 | Where the fix puts a custom element | 2A: it moves with the element before it; several in a row stay together |
| 3 | A custom element that opens the comment | 3A: it stays at the front |
| 4 | A blank line next to a custom element | 4A: one between an element and its custom element moves with them; any other stays between the groups |
| 5 | Rule page | 5A: unchanged. This departs from the issue's "Done when" |
| 6 | A comment that documents nothing | 6C: not reported, in `///` and `/** */` alike. This takes the RH8309 part of thoenissen/Reihitsu#1341 into the run |
| 7 | Tag names in another case or namespace in `/** */` | 7A: compared as in a `///` comment, so reported |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | The session does not know the role types of `.claude/agents/`, because the repository was attached after the session started; how are the roles spawned? | Each role is a fresh `general-purpose` agent that reads its wrapper and role file, with the wrapper's model and effort passed as arguments and its tool list stated in the prompt | The role files are agent-neutral; the wrapper adds only model, effort, and tools. The tool list is an instruction here, not enforced | Internal process | - |
| 2 | Skeptic | Which check decides that a comment documents nothing? | The existing one, `CommentPositionUtilities`; no new check in RH8309 | It already decides SHARED-COMMENT-001 | Structure only | - |
| 3 | Skeptic | Which tag names does RH8309-010 cover? | Those RH8309-001 covers; one clause says so | The requirement could be read to include `<Remarks>` | Spec wording; no output changes | - |
| 4 | Spec author | May IDs that only this branch introduced be renumbered? | Yes | The ledger check compares with the base branch only; no merged text names them | Requirement IDs are internal | 875fcfe |

## Follow-up candidates

- `issue` (tracker upkeep, not a new find; caused by answer 6C): thoenissen/Reihitsu#1341 lists RH8309 among its rules; its RH8309 part is done by this run, so the issue is extended with that note.

## State

The first session was stopped on the maintainer's request, because it had started without the repository; a new session continues this run on the same branch and pull request.

- Done: claim, intake check.
- Interrupted: the spec author, before its handover. Its unfinished, unreviewed draft is committed (`sdd/specs/analyzer/RH8309.md`, `sdd/specs/requirement-ids.txt`, `sdd/changes/2026-12/rh8309-delimited-comments-and-custom-elements.md`). There is no `01-spec-author.md`.
- Decision 1 applied to the first session only: the new session spawns the roles by their `subagent_type`.

- Second session: the maintainer approved taking over the claim, so it is no escalation; the branch and pull request stay the ones above. The role types of `.claude/agents/` are available. The round 8 decisions are known only from agent-written text and go into the first batch of output questions.

- Done: spec author (`01-spec-author.md`), skeptic (`02-skeptic.md`, verdict `output question`).
- Done: first batch of output questions, answered.

- Done: the answers are in the spec and the accepted change doc (`03-spec-author.md`, which has the table of renumbered IDs).

- Done: tests (`04-test-implementer.md`).

- Done: production code (`05-implementer.md`).

- Done: cleaner (clean), spec checker (consistent), full audit (pass, no findings) of 8f20259. Repair rounds: 0.

Next: the validator (`09-validator.md`) and the issue manager (`10-issue-manager.md`), then publish (`squad/lead.md`, section 8).
