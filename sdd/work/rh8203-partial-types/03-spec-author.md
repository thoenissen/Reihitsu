Role: spec author
Commit: 065c501 (production code identical to base fdd8624)
Verdict: change doc written

Written on the maintainer's answer to question 1: option A, part by part, no row departing from it.

## Changed requirements

Change doc: `sdd/changes/2027-01/rh8203-partial-types.md`, `Status: Draft`.

- RH8203-001 — `<inheritdoc>` on a declaration that inherits nothing is reported — changed: a partial type is judged part by part; a base list on any part counts for every part; nothing is reported in a part in generated code or in a declaration inside it.
- RH8203-004 — A part of a partial type or member gets the verdict of a declaration in one part — changed: new paragraph for the parts of a partial type; title widened.
- RH8203-002 — The diagnostic is on the element or on the declaration's name — clarified: each part of a partial type or member counts as a declaration of its own for "one diagnostic per declaration".
- SHARED-DIAG-004 — A partial declaration is one declaration — clarified: its second paragraph names RH8203 for a part of a partial type too, and "whether a type or a member inherits documentation" as a fact decided by the symbol.
- RH8203 `Uses` gains SHARED-DOC-026. No new requirement ID, no ledger or index change. `documentation/rules/RH8203.md` and the resource texts are unchanged.

## Examples for the tests

- RH8203-001: the example of the partial type (`C`, `S`, `D`) and the one of declarations inside a part that carries `[GeneratedCode]`.
- RH8203-004: the example of parts of partial types (`C`, `D`, `E`) and the one with parts in generated code (`C` to `F`, `Outer`).
- RH8203-004, change doc entries 1 to 7: the remaining rows. Entry 2's `<include>` form and entry 5 (generated file, compiled first) need an additional file or a second source file.
- SHARED-DOC-019: its existing partial-union example is the exception RH8203-004 names.

## Examples checked

Fixtures: every `csharp` block of the change doc and every block of `RH8203.md` that holds `partial`, without markup, one file per block.

- `scripts/compile-fixture.sh`: 21 fixtures, 20 compile. The one that does not is the generated file of entry 5, which uses `Base` of the hand-written file (CS0246); the two files together were built in the scratch project below.
- `scripts/apply-fix.sh --diagnostics-only RH8203`, LF and CRLF, 0 analyzer failures, 0 parse errors:
  - every *Before* block of entries 1 to 4, 6, and 7, and every "keep their reports" block: today's reports are exactly the marked ones;
  - the older partial examples of RH8203-001 and RH8203-004, which the run leaves unchanged: exactly the marked ones;
  - the *After* blocks and the four new spec examples differ from today's reports, as intended: the change is not built, so here they are checked for compiling only.
- The *After* blocks of entries 1 and 2, their "keep" blocks, and the first new example of RH8203-004, split so that each part is a type in one part (28 files): today's reports are exactly the marks the *After* blocks give that part.
- Scratch `net11.0` project with `GenerateDocumentationFile` and the built analyzer, `dotnet build`: entry 5 *Before* is reported as marked; the `<include>` form of entry 2 is reported as its *Before* (name 1 and name 2 of `A`, nothing for `B` and `C`).
- `scripts/test.sh --project architecture`: 375 passed.

Not run: the nested, interface, record, record struct, and union forms of the new examples. `01-spec-author.md` ran row 1 for every type kind.

## Output questions

_None._

## Internal choices

- RH8203-004 states the partial type in a paragraph of its own instead of a new requirement; the alternative, a new RH8203 or shared requirement, would restate the verdict of RH8203-001 and the principle of SHARED-DIAG-004.
- The rule for declarations inside a marked part stands in RH8203-001 as a reference to SHARED-DIAG-001, with an example; the alternative is no mention, since SHARED-DIAG-001 applies to every rule, but then no example seeds the tests.
- `SHARED-DOC-026` keeps its text: it already sends the rules that check a written element to SHARED-DIAG-004; the alternative is to name RH8203 there.

## Follow-up candidates

None new. The candidate about RH8201 and RH8202 in `01-spec-author.md` stands.
