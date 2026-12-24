Role: spec author
Commit: 6b9b122e
Verdict: spec written

Change doc: `sdd/changes/2026-12/attribute-placement-by-owner.md` (Status: Draft; the maintainer's answers 2A, 3A, and 4A are in its Decisions).

## Changed requirements

- SHARED-ATTR-028 — A `param:` or `typevar:` list on another owner is checked by the owner's rules — changed (the ID and the half about RH5523, RH5524, RH5529 stay; "no rule checks it" is reversed)
- RH5505-001 to RH5522-001, RH5525-001, RH5526-001 — changed: the rule also checks its declarations' `param:` and `typevar:` lists
- RH5530-001 — Accessor attribute lists are on their own line — changed: `param:`/`typevar:` lists, and every declaration on one line that SHARED-ATTR-006 does not exempt
- RH5531-001 — Accessor lists outside an inline auto-property hold one attribute (title changed) — changed: the same two points, and no merge asked for there
- RH5531-002 — Accessor lists of an inline auto-property are merged — changed: whatever target the lists name
- SHARED-ATTR-014 — clarified: a list on an accessor of a one-line declaration that is no inline auto-property is reported (RH5528 does so today)
- SHARED-ATTR-001, SHARED-ATTR-015 — pointers to the changed requirements; RH5530-004, RH5531-005, RH5531-006 — examples added; RH5513-002, FMT-BREAK-027 — `Why:` only; RH5528 — a non-goal added
- Rule pages RH5530 and RH5531 — "on one line" narrowed to an auto-property on one line. No diagnostic or code-fix text changes. No new requirement ID.

## Examples for the tests

SHARED-ATTR-028 (all blocks: every owner, for placement and for shape), SHARED-ATTR-014, RH5530-001, RH5530-004, RH5531-001, RH5531-002, RH5531-005, RH5531-006, and the first requirement of each of the 20 declaration rules (no `param:` example of their own; the owner's line in SHARED-ATTR-028 is theirs).

Not in an example, but stated: each owner kind of a rule (record, union, operator, finalizer, local function, indexer, enum member, event field); `typevar:` on an accessor; `[foo: A] [foo: B] get;` unreported by RH5531.

Tests tagged SHARED-ATTR-028 that assert silence on declarations and accessors exist in the test classes of RH5505, RH5506, RH5513, RH5514, RH5530, and RH5531 (found by `rg`); they state the old behavior.

## Examples checked

Every input and output block of the requirements above and of the change doc: `scripts/compile-fixture.sh` with the attribute classes `A` and `B` (and `Compute`) declared. All compile, except the first block of RH5531-002, which predates this run and uses a third attribute `D` (CS0246 only). The behavior is not built yet, so each expected result was checked with today's rules on the same code with another specifier, LF and CRLF:

- SHARED-ATTR-028, placement and shape blocks, RH5513 and RH5514 fixes: the same code without `param:`/`typevar:` — the rules report exactly the marked lists, and the fixes write the shown layout. The formatter's output on the lists with the specifier equals its output without it.
- RH5530-001 (one line), RH5530-004, change doc section 1: the same code with `return:` under RH5527 — the marked lists, and the shown fix.
- RH5531-001 (one line), RH5531-006: with `return:` under RH5528 — the marked lists, no fix offered.
- RH5531-002, RH5531-005, change doc section 2: `int R { get; [A] [B] set; }` and `[method: A] [return: B] [method: B] get;` under RH5531 — fixed to `[A, B] set;` and `[method: A, B] [return: B] get;`; the formatter merges the `return:`, `param:`, `field:`, and `typevar:` lists of the example the same way and leaves `[foo: A] [foo: B]`.
- SHARED-ATTR-014: run as written under RH5528 — matches.
- "Before" of the change doc: run as written — matches.
- The formatter leaves the "after" blocks of change doc sections 2 to 4 unchanged, apart from the empty class bodies.

`scripts/test.sh --project architecture`: 368 passed. `RuleDocumentation` tests of the analyzer project: passed.

## Output questions

None open. Two cases the answers do not name follow from their stated reasons and need a line next to the answer in `00-lead.md`:

- `int U { [A] get; /* c */ set; }` (a comment inside the accessor list, no body): RH5530 reports `[A]`; RH5531 reports `[A, B]` there and no longer `[A] [B]`. Follows 2A: RH5527 and RH5528 report the `return:` variants, and the formatter lays the list out over several lines.
- `int T { get => 1; [param: A] set { } }` (a `param:` list on a one-line declaration with a body): RH5530 reports it. Follows 2A and 4A: the `param:` list is judged as `[A]` is there. `int P { get; [param: A] set; }` stays unreported, as 4A says.

## Internal choices

- SHARED-ATTR-028 is changed in place instead of retired and replaced: its subject and the half about the parameter rules stay.
- RH5531-002 covers every C# target, `typevar:`, `assembly:`, and `module:` included, instead of a list of accessor targets: 3A says "whatever the target".
- One example per owner in SHARED-ATTR-028 instead of a `param:` example in each of the 20 rule specs.
- Only the pages of RH5530 and RH5531 change, because their sentences would be wrong; a `param:` list on a declaration is a corner case and stays off the other pages.

## Follow-up candidates

- SHARED-ATTR-006 names a property or indexer, but `event Action E { [return: A] add; remove; }` on one line is not reported by RH5527 either. An event's accessors without a body do not compile (CS0073). No damage, no corpus hit; the run changes nothing about it.

The register entries `accessor-attribute-on-one-line-owner-with-accessor-body.md` and `param-typevar-list-sharing-a-declaration-line-unreported.md` describe behavior this run changes.
