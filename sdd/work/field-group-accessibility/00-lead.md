# Run field-group-accessibility

- Issue: thoenissen/Reihitsu#2362 (`agent-filed`; its goals are proposals)
- Branch: `claude/focused-meitner-6o1kgv`; PR: thoenissen/Reihitsu#2548 (draft claim)
- Lane: `behavior-change` — the issue asks for new formatter output and leaves the output itself open to the maintainer.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when candidates exist. None skipped.

## Intake check

`scripts/format.sh` on the issue's input writes no blank line between `A` and `_b` nor between `S` and `_t`, and one between `_b` and `S`: the behavior the issue asks to evaluate does not exist on `main` yet. `sdd/changes/2026-12/blank-lines-members-types.md` (Decisions) records that accessibility starts no group, and that separating the groups by accessibility may be considered later, so the goal does not contradict that change doc: it reopens what the doc left open.

## Clarifications

- The issue is an idea to evaluate. The boundaries are the maintainer's to decide before any change: whether each accessibility starts its own group, how `protected internal` and `private protected` count, and the interaction with `readonly`. Keeping today's groups is one of the outcomes.
- The issue's one comment carries the agent footer, so it is no maintainer clarification. It says the issue was scheduled for 1.12.0 and goes before thoenissen/Reihitsu#2543.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Next: spec author, shape questions first.
