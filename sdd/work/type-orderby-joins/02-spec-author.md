Role: spec author
Commit: 9075356
Verdict: change doc written

One change doc covers both issues, since they share the join mechanism: `sdd/changes/2026-12/orderby-and-type-part-joins.md` (`Status: Draft`). Every visible output change it lists is answered (answers 2 to 9 of `00-lead.md`).

## thoenissen/Reihitsu#2105

### Changed requirements

- FMT-BREAK-073 — An `orderby` clause is on one line or one ordering per line — added
- FMT-INDENT-041 — The later orderings of a wrapped `orderby` clause align under the first — added
- FMT-BREAK-048, FMT-BREAK-063, FMT-BREAK-031, FMT-INDENT-013, FMT-INDENT-034, FMT-INDENT-035 — clarified (they name the new owners)

### Examples for the tests

FMT-BREAK-073 (five examples: joined; ordering over several lines; comment or directive; long line; inside an argument), FMT-INDENT-041.

### Examples checked

- FMT-BREAK-073, FMT-INDENT-041, every input and output: `scripts/compile-fixture.sh` compiles each. `scripts/format.sh` on each output: the joined outputs are unchanged by today's formatter; in the wrapped outputs, today's formatter changes only the column of the later orderings (four columns further left), which is FMT-INDENT-041's change.
- The wrapped outputs' columns and breaks are derived from the requirement and from what an argument list with the same elements gives today; no built code produced them yet.

### Output questions

_None._ These cases are not in the answers by name and follow an answered pattern, each with one possible output:

| Case | Output | Follows |
|---|---|---|
| `orderby y⏎, /* c */ -y` | `orderby y, /* c */ -y` | answers 4 and 6: the comma is joined, and a comment on one line with the ordering behind it changes nothing |
| An ordering with a multi-line literal, a multi-line comment, or a nested conditional expression | one ordering per line | answer 5: the ordering spans several lines, and an argument list with the same element is one per line today |
| `orderby y, /* d */ z` in a clause that is wrapped for another reason | the line break goes behind the comment | answers 5 and 6, "as an argument list" |

### Internal choices

- FMT-BREAK-073 stands with the lists, not with the joins: it decides between two layouts. Alternative: widening FMT-BREAK-048.
- FMT-BREAK-048 keeps the gap in front of a comma behind `ascending` or `descending`, and FMT-UNSUP-017 its refusal there. Alternative: moving it to FMT-BREAK-073.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2106

### Changed requirements

- FMT-BREAK-074 — A nullable type's `?`, a pointer type's `*`, and a type argument list's `<` join the token in front of them — added
- FMT-UNSUP-017 — three rows with the answered reasons — changed
- FMT-UNSUP-024 — in these three gaps its reason goes before FMT-UNSUP-017's — changed
- FMT-UNSUP-018, FMT-BREAK-015, FMT-BREAK-031, FMT-BREAK-037, FMT-BREAK-041, FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-063, FMT-INDENT-034, RH5419-004 — clarified
- RH6011-001, RH6015-001 — only the `Why:`

### Examples for the tests

FMT-BREAK-074 (two), FMT-UNSUP-017 (the refused example and the other side, both new), RH5419-004 (the last example). The two reasons that stay are stated in FMT-UNSUP-017 and FMT-UNSUP-024: `int /* c */ ? Get()` and `void M(List /* c */ <int> a)` give FMT-UNSUP-024's, `int /* c */ ? _a;` gives FMT-UNSUP-004's, and a directive in front of the `?` of `int ? _p, _q;` gives FMT-UNSUP-010's.

### Examples checked

- FMT-BREAK-074, both examples, and FMT-UNSUP-017's refused example: `scripts/compile-fixture.sh` prints only CS9401 (`unsafe` without `/unsafe`). `scripts/format.sh` leaves the outputs of FMT-BREAK-074 unchanged. The refused example is formatted today; its location was counted by hand.
- FMT-UNSUP-017's other side: compiles; `scripts/format.sh` leaves it unchanged.
- RH5419-004: input and output compile; `scripts/apply-fix.sh --diagnostics-only RH5419` reports the three marked spans; `scripts/apply-fix.sh RH5419` offers no fix today; `scripts/format.sh` leaves the output unchanged.
- The four reasons kept: `scripts/format.sh` prints each of them today.

### Output questions

_None._

### Internal choices

- The three gaps are owned by FMT-BREAK-074 alone, also inside a list element (FMT-BREAK-015) and a constraint (FMT-BREAK-037), which joined them before with the same result.
- Where FMT-UNSUP-024 and a new row refuse the same comment, FMT-UNSUP-024's reason stays, because question 6 showed those cases with their present reasons. For every other gap of the table, FMT-UNSUP-017 goes first, as before. Alternative: the new reasons there as well, which would change a message the maintainer was shown as unchanged.
- No rule page changes: no diagnostic changes, and withheld fixes are covered by `documentation/rules/general-notes.md`.

### Follow-up candidates

The two of `01-spec-author.md`, unchanged; no new one.

## Whole run

- Code fixes with changed results, each in the change doc: RH5403, RH3202, RH5404, RH5102; RH5401 and RH5419 newly offer their fix where only one of the three type gaps kept the member on several lines; every fix that formats a node with a comment in one of them is withheld.
- RH3103 formats nothing, so it still writes `typeof(int /* b */?)` from `typeof(Nullable<int /* b */>)`. The formatter then refuses that file. This follows from answer 9 and is stated in the change doc.
- `sdd/formatter-architecture.md` names the new gaps and layouts.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, which names FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-041 until their tests exist.
- Architecture findings: none.
