Role: spec author
Commit: 3397119
Verdict: #2117: spec written; #2118: spec written

This pass amends the draft of `02-spec-author.md` (082880a). It carries out the maintainer's answer "a" to output question 1 of that handover, as recorded under *Maintainer answers* in `00-lead.md`, and *Decisions taken* rows 10, 11, and 12 (from `03-skeptic.md`, 8be6039). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md` is now `Status: Accepted`. Its *Decisions* section records:
- the rare-shape rows 6 (`ref⏎(int, int)`, with the #1550 note), 7 (the namespace reason), 10 (finalizer `~`), and 12 (`case … when`), each marked `(lead, rare shape)`;
- row 8 (`union`, `await using`), marked `(lead, answered pattern)`;
- the maintainer's answer on the using directive.

No rule page changes.

## thoenissen/Reihitsu#2117

### Changed requirements

- FMT-BREAK-066 — changed (in this run's draft):
  - The comment paragraph now says that a directive or disabled text behind a using declaration's `using` refuses the input (FMT-UNSUP-017). A comment there keeps FMT-UNSUP-004's reason.
  - The third example ("the other side") no longer has the conditional group behind the using declaration's `using`.
  - *Why* drops the claim that these were the last unowned head gaps (row 10). A new condition sentence states that `~⏎C()` keeps its line break.
- FMT-UNSUP-017 — changed:
  - The intro names the gap behind a using declaration's keyword.
  - New table row *A using declaration's `using`*, with the reason `a comment or directive between using and its declaration's type`.
  - The FMT-UNSUP-004 overlap paragraph names `using /* c */ var w = M();`.
  - *These gaps only* names the using statement's `using` as the other side.
  - In *Why*, the "not declared" sentence is replaced by the declaration.
  - New example: a conditional group behind `using`, location 6,1.
  - The other-side example gains `using /* c6 */ (…)` and a conditional group behind a using statement's `using`.
- FMT-INDENT-034 — clarified: the added clause "and one behind the `using` of a using declaration, which no requirement refuses" is removed.
- `sdd/formatter-architecture.md`, precheck row: the FMT-UNSUP-017 list names the using declaration's keyword.

### Examples for the tests

- FMT-BREAK-066: its third example is now shorter.
- FMT-UNSUP-017:
  - the new using-directive example (`#if X` at 6,1);
  - the extended other-side example. The using statement with a comment, and a conditional group behind `using`, stay formatted and unchanged.
  - The table row also names `await using⏎#pragma …`.
- Change doc:
  - *Visible output changes* 6: the using-directive refusal, exit code 2.
  - *Code-fix results*: RH5401 and RH5419 go from withheld to offered on `ref⏎int P =>⏎ref s_f;` and `ref readonly⏎int this[int i] =>⏎ref s_f;`. Derived results: `ref int P => ref s_f;` and `ref readonly int this[int i] => ref s_f;`.
- The `~⏎C()` boundary (kept as written) is stated in FMT-BREAK-066's conditions. The skeptic's cell needs a test.

### Examples checked

The fixtures are under `/tmp/sa4/`.

- **FMT-UNSUP-017, the new using-directive example.** `scripts/compile-fixture.sh` compiles it. On `main`, `scripts/format.sh` leaves it unchanged (only the final newline is removed). The refusal and the reason are derived.
- **FMT-UNSUP-017, the extended other-side example.** It compiles, and `scripts/format.sh` leaves it unchanged (final newline only). This confirms that a comment or a conditional group behind a using statement's `using` is formatted today.
- **FMT-BREAK-066, the third example.** It is a subset of the example `02-spec-author.md` measured. I made no new measurement.
- **RH5401 and RH5419.** The *Before* is the skeptic's measurement (`03-skeptic.md`, B4). The *After* is derived and was not measured.

### Output questions

_None._

### Internal choices

- The table row's examples show directives only. The comment case is covered by the FMT-UNSUP-004 overlap paragraph. The alternative, a comment example in the row, was rejected because it would give FMT-UNSUP-004's reason, not the row's.

### Follow-up candidates

_None new._ `~⏎C()` and the #1550 note are already in `00-lead.md`'s follow-up list.

## thoenissen/Reihitsu#2118

### Changed requirements

- FMT-BREAK-067 — changed (in this run's draft):
  - New sentence under *The pattern keeps its layout*: a `case` label's `when` stays on the label's line behind a joined designation (FMT-BREAK-028), while a pattern that FMT-BREAK-022 lays out over several lines puts the `when` on its own line.
  - New third example.
- FMT-BREAK-028 — clarified:
  - The pattern is judged on the lines it has once the joins are made. A designation joined by FMT-BREAK-056 or FMT-BREAK-067 does not count as a line of its own. A pattern laid out over several lines by FMT-BREAK-022 does count (FMT-BREAK-063).
  - New sentence in *Why*.
  - New example `case int⏎i when i > 0:`, which describes behavior that already exists.
- FMT-BREAK-063 — clarified: the "does not count" list adds the pattern of a `case` label, whose `when` FMT-BREAK-028 places.

### Examples for the tests

- FMT-BREAK-067, the third example: `case { }⏎c when c.P != null:`, plus a nested `case { P: { }⏎x } when x != null:`.
- FMT-BREAK-028, the new example: no existing test pins it, as the skeptic found.
- Change doc *Visible output changes* 7.
- The skeptic's P4 still applies. `DeclarationTypeNameJoinTests.SpecExampleOnlyTheFirstDeclaratorJoinsAndADesignationBehindAPatternStays` asserts the removed FMT-BREAK-056 example and must change.

### Examples checked

- **FMT-BREAK-067, the third example.**
  - Input and output both compile.
  - On `main`, `scripts/format.sh` gives `case { }⏎c⏎when …` and an exploded nested pattern with `x` and `when` on lines of their own. That is the change doc's *Before*.
  - The output is a fixed point of `scripts/format.sh` (final newline only). The nested case's output, with `when` on its own line, matches today's layout apart from the designation join.
- **FMT-BREAK-028, the new example.** It compiles. On `main`, `scripts/format.sh` gives `case int i when i > 0:` already, so it matches today.

### Output questions

_None._

### Internal choices

- Row 12 is written into FMT-BREAK-028 as the owner of the `when` placement, with a pointer from FMT-BREAK-067, and the case is added to FMT-BREAK-063's list. Without the FMT-BREAK-063 entry, that requirement's list of constructs judged on the joined line would be incomplete. The alternative, writing it into FMT-BREAK-067 alone, was rejected: it would leave the FMT-BREAK-056 case, which behaves the same today, unstated.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 301 passed and 1 failed. The one failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, which reports FMT-BREAK-066 and FMT-BREAK-067 as uncovered. This is expected until the test implementer tags their tests. Spec structure, `Uses`, and ledger checks pass.
- No requirement IDs were added, so `requirement-ids.txt` is unchanged.
