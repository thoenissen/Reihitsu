# Lead state — comment-closing-line

- Issue: thoenissen/Reihitsu#1572, `agent-filed` (goals are proposals). Draft PR #2506, branch `claude/lucid-euler-o3jqi5`.
- Lane: `behavior-change`. Reason: the issue asks to replace a MUST of SHARED-COMMENT-012, and names constructs whose output would have to change as output questions. Every role runs; none is skipped. If the run ends without a change doc, the lane is changed to the one the lane check names.
- Related, not part of the run: #1864 and #2074 (both `Backlog`, both `agent-filed`) propose the opposite direction: break the line in front of the token. Every comment on #1572, #1864, and #2074 carries the agent footer, so what they report as the maintainer's decision is a proposal, not a recorded answer.
- Deferred register entries on the same principle: `line-start-token-behind-multi-line-comment-tail.md`, `rh5302-rh5308-operator-behind-multiline-comment-tail.md`, `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`, `chain-first-link-behind-multiline-comment-tail.md`.

## Intake check

`scripts/format.sh` on `main` at f1eb98c, token directly behind the `*/` of a comment that starts behind the previous element and ends on the token's line:

- Stays behind `*/`: using directive, type member (field), member behind its attribute list, accessor.
- Gets a line of its own: parameter, argument, enum member, collection element.

The goal does not hold yet: SHARED-COMMENT-012 says every such token is broken onto its own line. The issue's statement that the formatter keeps the code in general does not hold either; the constructs differ.

## Maintainer clarifications

None in the chat beyond the issue number.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape questions | Is declaring the shape unsupported an option the batch has to name? | Yes; asked as question 1 of the batch, the spec author's questions 1 to 3 follow as 2 to 4 and apply only when it is answered no | `sdd/policy.md`, *Special cases do not grow the source*: rare shape (no corpus hit), exceptions in several requirements, repeated in #1864, #2074, and four register entries | It is asked, not decided | – |

## Follow-up candidates

- `register` (sighting, 01-spec-author.md): RH5110, RH5206, RH5301, RH5303, RH5305 offer a fix without effect behind such a `*/`; entry `rh5302-rh5308-operator-behind-multiline-comment-tail.md`. Settled instead when the shape is declared unsupported.

## State

Spec author handed over `shape question` (01). First batch asked in the chat: 1 declare the shape unsupported (A yes in this work, recommended; B no); if 1B: 2 comment on its own line (A keep, B break), 3 comment behind code (A keep, B break), 4 layout-rule reports (A keep reporting, B stop). Waiting for the maintainer. Next: record the answers, continue or respawn the spec author with them for the full draft. The spec author's context is large (about 200 thousand tokens): fresh agent.
