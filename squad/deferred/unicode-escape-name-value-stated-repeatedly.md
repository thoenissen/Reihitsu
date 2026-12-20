# Decoding Unicode escapes in a name's value is stated in four specs, not in SHARED-DIAG-002

| | |
|---|---|
| Kind | cleanup |
| Component | spec text: SHARED-DIAG-002 (`sdd/specs/shared/diagnostics.md`), RH4001, RH4009, SHARED-DOC-012, SHARED-USING-004 |

## Input

SHARED-DIAG-002 names the verbatim `@`, whitespace and comments inside a qualified name, and `using` aliases as spelling that does not change a name's value, but not Unicode escape sequences. The escape rule is stated separately in:

- `sdd/specs/analyzer/RH4001.md` (RH4001-002 and the generic-type requirement)
- `sdd/specs/analyzer/RH4009.md` (RH4009-002 and the nested-namespace requirement)
- `sdd/specs/shared/element-documentation.md` (SHARED-DOC-012)
- `sdd/specs/shared/using-directive-ordering.md` (SHARED-USING-004)

Stating it once in SHARED-DIAG-002 would let the four reference it. #1694 also asks for an audit of every other rule that compares a name; no identifier with a Unicode escape is known in the corpus, so that part is not kept here.

## Output today

The four statements agree (every Unicode escape in an identifier is decoded before comparing), and SHARED-DIAG-002 still does not state it; checked by reading the specs on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-13 | issue #1694 | #1692 |
| 2026-11-15 | using directives ordered by name value | #1735 |
