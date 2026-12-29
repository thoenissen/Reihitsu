# Run: anonymous-method-brace-rule

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1988 (`agent-filed`; goals are proposals) |
| Branch | `claude/optimistic-cannon-litfvm` |
| Pull request | thoenissen/Reihitsu#2536 (draft claim) |
| Lane | behavior-change: a new or widened diagnostic; every role of the lane runs, none is skipped |
| Audited SHA | none yet |

## Intake check

The goal does not hold on `main`. `scripts/apply-fix.sh --diagnostics-only RH5205` on a fixture with four misaligned anonymous-method blocks (`static delegate`, `delegate(int a)`, `async delegate`, an argument) and one misaligned `static () =>` block reports only the lambda. `scripts/format.sh` puts each anonymous-method block under `async`, otherwise under `delegate`, also behind `static` (FMT-INDENT-031).

The issue's comment carries the agent footer, so it is a proposal and no clarification of the maintainer. Its text says "under `delegate`", but its example shows the block under `static`.

## Maintainer answers

None yet.

## Open questions

- Escalation 5: whether the rule is added, and as a rule of its own (RH5207) or by widening RH5205. Asked before the spec author starts, because the answer decides the whole draft.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Anchor of a `static` anonymous method: `delegate` (text) or `static` (example of the issue's comment) | `delegate` | FMT-INDENT-031 is unchanged and states it; the maintainer decided it (`sdd/changes/2026-11/lambda-paren-hole-break.md`, answers 4 and 6) | an unchanged requirement and a recorded answer demand it | – |

## Follow-up candidates

None yet.

## Next step

After the answer: spawn the spec author.
