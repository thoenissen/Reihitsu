# Lead: section-block-comment

- Issue: thoenissen/Reihitsu#1563, `agent-filed` (its goals are proposals), no comments, no maintainer clarifications.
- Branch: `claude/lucid-hawking-jpqygj`. PR: thoenissen/Reihitsu#2491 (draft claim).
- FMT-BREAK-008 and FMT-BREAK-033 to FMT-BREAK-035 are in `sdd/specs/formatter/line-breaks-statements.md`, not in `line-breaks.md` as the issue says.

## Intake check

`scripts/format.sh`, LF, two runs, on `main` at c0c1e29. Method body only; the second run changed nothing.

| Input | `{` after formatting |
|---|---|
| `case 1: /** d */ /* c */ { A(); } break;` | own line; both comments stay on the label's line |
| `case 1: /** d */ {`, `case 1: /* c */ {`, `case 1: // c` + line break + `{` | own line; the comment stays on the label's line |
| `case 1:` + line break + `/** d */ {` or `/* c */ {` | stays behind the comment: `/** d */ {` |
| `case 1: /* a */` + line break + `/* c */ {` | stays behind `/* c */`; `/* a */` stays on the label's line |
| `case 1: /* a` + line break + `b */ {` | stays behind the `*/` |
| `case 1:` + line break + `/* a` + line break + `b */ {` | stays behind the `*/` |
| `A();` + line break + `/* c */ {` (block statement) | stays behind the comment |
| `if (x == 1)` + line break + `/* c */ {` | stays behind the comment |
| `switch (x)` + line break + `/* c */ {` | stays behind the comment |

The outputs the issue reports are today's, except that the block is indented one level below the label. FMT-BREAK-008 does not state them. The text goal does not hold yet, so the run goes on.

## Lane

`behavior-change`, provisional: the issue would be a tests run, but it names an output question. If the run ends without a change doc, the claim changes to the lane `scripts/lane-check.sh` names.

Roles: spec author, skeptic, test implementer, implementer (only when production code changes), cleaner, spec checker, auditor, validator.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next: spec author.
