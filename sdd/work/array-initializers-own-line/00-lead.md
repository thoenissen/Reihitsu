# Lead: array-initializers-own-line

- Issue: thoenissen/Reihitsu#2623 · PR #2628 (draft claim, `Closes #2623`) · branch `claude/issue-2623-array-initializers-own-line` · base `fdd8624`
- Lane: **behavior-change** — requested new formatter output that changes FMT-BREAK-021 and FMT-BREAK-046.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager only with candidates marked `issue`. None skipped.
- Maintainer's clarifications in this chat: none. The issue's claim of a maintainer decision is a proposal (`sdd/policy.md`, *Issue intake*).
- The run was started by another session (`@parent`), not by a maintainer message in this chat.

## Intake check

`scripts/format.sh` on `main` with the issue's inputs: the goal does **not** hold yet. `new[] { … }`, `Item[] b = { … }` and an array of anonymous objects keep the next element on the line of the previous `},`; `new List<Item> { … }` and `[ … ]` start a line per element; `1, 2,` rows are kept. `new[] { new Item(), new Item { X = 2 }, new Item() }` (mixed) keeps all elements on one line, the initializer hanging at its column.

## Maintainer answers

- Batch 1: the maintainer answered `Rest: as recommended` and named no option. This accepts the **standing offer** for the rest of the run and settles batch 1 on the recommendations:
  - **1A** — in an array initializer, every element that spans several lines, whatever it is, starts its own line and sends the element behind it to the next line.
  - **2A** — when one element does, every element of that array starts its own line.
  - **3A** — RH5310 reports what it reports today; the `}` of an inner array creation in front of the next element is not reported.
- Row numbers as asked: question 1 has 19 rows (1 creation forms, 2 row 1 inside a larger element, 3 lambda/delegate with block, 4 switch expression, 5 query, 6 nested conditional, 7 inner array or `[ … ]` holding row 1, 8 inner array or collection expression the author wrapped, 9 any other expression whose line break the formatter keeps, 10 multi-line string or `// c` inside, 11 comment behind the comma, 12 comment in front of the comma, 13 row 1 inside a row of `X[,]`; unchanged: 14 wrapped row moves the next row, 15 line break the formatter removes, 16 no multi-line element, 17 only a comment/directive/`#if` between elements, 18 `for` header or too-long array, 19 `$"{…}"` before C# 11). Question 2 has 7 rows (1 mixed, also in a tuple; 2 value rows; 3 rows of `int[,]`; 4 labelling comment stays behind the previous comma; 5 inactive `#if` part stays as written, active elements each on their own line; 6 only multi-line element in an inactive part: as before; 7 none: as before). Inputs and outputs: `01-spec-author.md` and `02-skeptic.md`.
- The maintainer was told: these answers replace their earlier one that left line breaks between array elements to the author; RH5310's fix and every fix formatting a whole member write the new layout; the new wording of the RH5310 rule page's sentence on distributing elements follows with the draft (the standing offer covers it).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Table check | Is "spans several lines" judged on the lines as written or on those the other requirements leave? | On the lines the other requirements leave (`01`, *Internal choices*) | Same reading as FMT-BREAK-046 and FMT-BREAK-013 | Shown to the maintainer as batch 1, question 1, row 15 | – |
| 2 | Batch 1 | Questions 1, 2, 3 | 1A, 2A, 3A | Recommendations of spec author and skeptic | standing offer | – |

## Follow-up candidates

None yet.

## State

Batch 1 answered. Next step: spec author writes the full draft, then a fresh skeptic.
