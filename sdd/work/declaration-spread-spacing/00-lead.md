# Lead: declaration-spread-spacing

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2357 (`agent-filed`), thoenissen/Reihitsu#2358 (`agent-filed`) |
| Branch / PR | `claude/exciting-brahmagupta-seufr1` / #2425 |
| Lane | behavior-change |
| Lane reason | #2357: new formatter output for declarations, types, attributes. #2358: new formatter output behind `..`. Both change `HorizontalSpacingPhase` and `horizontal-spacing.md` |
| Roles | all roles of the lane; none skipped |

## Intake check (`scripts/format.sh` on main 277d685)

- #2357: goal does not hold; every gap in front of `(`/`[` of the issue's input is kept.
- #2358: goal does not hold; `[.. items, ..arr]` and `[1, ..var rest]` are kept.

## Maintainer answers

The maintainer answered these in the 1.9.0 question round of 2026-12-20. The decision log on the `coordinator` branch (`sdd/work/coordinator/state.md`) records both, and so do the comments on the issues. They count as maintainer answers.

1. #2357, answer 1A: no space in front of the `(` or `[` of a declaration, a type, or an attribute. Complete list:
   - every array rank specifier in a type or an array creation (`int[]`, `int[][]`, `(int, int)[]`, `new int[3]`, `stackalloc int[3]`);
   - an indexer declaration's `[`;
   - an attribute's argument list;
   - the parameter list of a method, constructor, destructor, local function, operator, conversion operator, delegate, record or class primary constructor, extension block, and anonymous method (`delegate(int x)`).

   Unchanged: `stackalloc [] { 1, 2 }` keeps its space, `new (int, int)[2]` keeps the space behind `new`, `operator +` keeps the space between keyword and symbol.
2. #2358, answer 2A: one space behind the `..` of a spread element in a collection expression and of a slice pattern with a pattern behind it: `[.. items, .. arr]`, `[1, .. var rest]`, `[1, .. [2, ..]]`. The list is complete. Unchanged: a slice pattern with nothing behind it (`[.., var last]`, the inner `..]`), a range operator, which stays tight (`arr[..1]`), and the spread of a range (`[.. ..5]`).

Batch 1 (blocks in `01-spec-author.md`), answered in the chat "as recommended": 1A, 2A, 3A.

3. Q1 (#2357), A: a struct's primary constructor and a union's list of case types are tight too: `struct S(int a)`, `union U(int, string);`. The list of additions is complete.
4. Q2 (#2357), A: the `[` of a fixed-size buffer and of a function pointer's calling convention are tight: `_b[4]`, `unmanaged[Cdecl]`. The list of additions is complete.
5. Q3 (#2358), A: the spread of a range with a left operand gets one space like every other spread: `[.. 1..n]`, `[.. ^3..^1]`; the range itself stays tight.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Do the issue comments, which carry the agent footer, count as the maintainer's answers? | Yes; not asked again | The coordinator's decision log records both answers | The maintainer decided both outputs | this file |

## Follow-up candidates

- `01-spec-author.md`: positional pattern `o is R (1)` keeps its space. No damage, no corpus hit: `register`.

## State

Last step: spec author, shape question. Batch 1 answered. Next: spec author, full draft.
