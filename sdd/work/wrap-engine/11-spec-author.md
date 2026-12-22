Role: spec author
Commit: the commit that adds this file (parent 83eaf75)
Verdict: text written

Repair round 1, findings 1 and 4 of 10-spec-checker.md. No spec requirement changed.

## Changed requirements
_None._ Changed text:
- `src/Reihitsu.Cli/README.MD`, *Configuration*, last paragraph (finding 1): "a collection, an initializer" is now "an array initializer, a collection expression such as `[a, b]`, a braced element of a collection initializer such as `{ key, value }`", as FMT-BREAK-086 lists them.
- `sdd/changes/2026-12/wrap-by-width.md`, `Decisions` (finding 4): new entry for the answer to question 12, and the rejected alternative under `Alternatives considered`.
- The same file, `What`, *What is not wrapped* (found in the check for siblings): "a collection, an array or element initializer" now names the constructs as FMT-BREAK-086 does.

## Checked for the same errors
- Loose "initializer" or "collection": every line this branch adds to the specs, the change doc, `sdd/formatter-architecture.md`, `scripts/README.md`, and the two package READMEs. The remaining uses are correct or name the scope of the later issues or a decision's subject; FMT-BREAK-086 itself lists the constructs exactly.
- Answers recorded only in `00-lead.md`: answers 1 to 11 each have an entry in `Decisions`; only question 12 was missing. The clarification on code fixes is in SHARED-FIX-014.

## Examples for the tests
_None._

## Examples checked
- The README statement, in a fixture outside the repository, with the existing Release build of the CLI (not rebuilt) and `--max-line-length 60`: a too long call in an array initializer, a collection expression, and a `{ key, value }` element stays on its line; one in an object initializer, a plain collection initializer element, and a `["a"] =` element is wrapped.
- The architecture tests were not run, as the lead asked; no requirement ID, `Uses` row, or code owner changed in a spec.

## Output questions
_None._

## Internal choices
- `Why` of the change doc keeps "collections, initializers" as the scope of thoenissen/Reihitsu#2230. Alternative: list the constructs there too.

## Follow-up candidates
_None._
