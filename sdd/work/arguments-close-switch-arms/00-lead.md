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

Batch 1 (questions 1 to 9 of 01-spec-author.md): the maintainer answered "as recommended", that is option A for all nine.

1. 1A — RH5117 reports only an arm that starts on the line on which another arm ends; not one behind the opening brace, nor one behind a comma that starts the line. A comment between two arms on one line changes nothing.
2. 2A — a one-line switch expression is reported by RH5206 as today and by RH5117 as well.
3. 3A — one diagnostic per arm that shares the line, on the whole arm.
4. 4A — the RH5117 fix lays out the whole switch expression; the code inside each arm stays as written.
5. 5A — RH5118 covers attribute argument lists too, next to the complete list the question names.
6. 6A — RH5118 reports an empty list and a last argument over several lines too; a parenthesis a comment holds on its line is not reported.
7. 7A — the RH5118 fix lays out the argument list; the code of each argument stays as written.
8. 8A — RH5106 title and message become `Closing parenthesis or bracket must be on line of last parameter`, also in the rule page heading and the package's rule table.
9. 9A — texts of column A for both rules; severity warning, enabled by default.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Last step: spec author, full draft (02-spec-author.md, 318b2a8). Next: skeptic (03-skeptic.md), then batch 2 with question 10 of 02-spec-author.md and whatever the skeptic adds, before the test implementer.
- Audited SHA: none. Open worklist: none.
