# Lead state — thoenissen/Reihitsu#2145, thoenissen/Reihitsu#2144

- Slug: `arguments-close-switch-arms`; branch: `claude/serene-tesla-vyh3g2`; PR: thoenissen/Reihitsu#2545 (draft claim)
- Base at claim: b6708279c4e2b8610fb8ce0b88c3afe1c52ae301
- Lane: behavior-change. Reason: both issues ask for a new analyzer rule with a code fix, that is new diagnostics.
- Roles: all roles of the lane run, none is skipped.

## Issues

| Issue | `agent-filed` | Intake check |
|---|---|---|
| thoenissen/Reihitsu#2145 — new rule: each switch-expression arm starts its own line | yes | Not runnable: the rule does not exist, so no script reports its input. Goal does not hold: no RH5### rule names the construct, and RH5206 has it as a non-goal |
| thoenissen/Reihitsu#2144 — new rule: closing parenthesis of an argument list on the line of its last argument | yes | Not runnable: the rule does not exist. Goal does not hold: RH5106 covers parameter lists and has the argument list as a non-goal |

Both follow from thoenissen/Reihitsu#2143, which gave the formatter the layout, and principle P11 in `sdd/README.md`.

## Maintainer clarifications

- An issue comment of 2026-12-07 on both issues (it carries the agent footer, so it is agent text) reports the triage: one run for both issues, as counterpart rules of formatter layout. The prompt names both, which confirms the batch.
- The RH5106 title question in thoenissen/Reihitsu#2144 is named by the issue as an open question for the maintainer.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Last step: spec author, `shape question` (01-spec-author.md). Its nine questions are asked in the chat as batch 1, numbered and labeled as in the handover. Next: record the answers, then the spec author writes the full draft.
- Audited SHA: none. Open worklist: none.
