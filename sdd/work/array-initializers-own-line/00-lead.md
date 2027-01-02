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
| 1 | Table check | Is "spans several lines" judged on the lines as written or on those the other requirements leave? | On the lines the other requirements leave (`01`, *Internal choices*) | Same reading as FMT-BREAK-046 and FMT-BREAK-013 | Shown to the maintainer as batch 1, question 1, row 15 | – |

## Follow-up candidates

None yet.

## State

Batch 1 asked in the chat (from `01-spec-author.md`, corrected and extended by `02-skeptic.md`), waiting for the maintainer:

1. Which array elements get lines of their own: 1A every element that spans several lines (recommended), 1B only creations with an initializer, anonymous objects, `with`.
2. The other elements of such an array: 2A each on its own line (recommended), 2B keep the author's line breaks.
3. Only with 1A: RH5310 on the `}` of an array creation in front of the next element: 3A not reported (recommended), 3B reported.

The batch ends with the standing offer; not accepted yet. To ask with the draft: the new wording of the sentence "You decide how the elements are distributed ..." in `documentation/rules/RH5310.md`.

Next step once answered: record the answer above, continue or re-spawn the spec author for the full draft (`lead.md`, section 4), then a fresh skeptic.
