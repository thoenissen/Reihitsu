# Lead: array-initializers-own-line

- Issue: thoenissen/Reihitsu#2623 · PR #2628 (draft claim, `Closes #2623`) · branch `claude/issue-2623-array-initializers-own-line` · base `fdd8624`
- Lane: **behavior-change** — requested new formatter output that changes FMT-BREAK-021 and FMT-BREAK-046.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager only with candidates marked `issue`. None skipped.
- Maintainer's clarifications in this chat: none. The issue's claim of a maintainer decision is a proposal (`sdd/policy.md`, *Issue intake*).
- The run was started by another session (`@parent`), not by a maintainer message in this chat.

## Intake check

`scripts/format.sh` on `main` with the issue's inputs: the goal does **not** hold yet. `new[] { … }`, `Item[] b = { … }` and an array of anonymous objects keep the next element on the line of the previous `},`; `new List<Item> { … }` and `[ … ]` start a line per element; `1, 2,` rows are kept. `new[] { new Item(), new Item { X = 2 }, new Item() }` (mixed) keeps all elements on one line, the initializer hanging at its column.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next step: spec author (expected to hand over shape questions first: mixed arrays, other multi-line elements).
