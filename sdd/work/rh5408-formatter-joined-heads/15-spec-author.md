Role: spec author
Commit: <the commit that adds this file; on top of 7c2691ab>
Verdict: change doc written

Repair of decision 25: user documentation only. No spec, rule page, resource text, code, or test changed.

- `src/Reihitsu.Cli/README.MD`, line 70: "A tuple such as `(name, owner)` stands on one line, …" now reads "A tuple such as `(name, owner)` or a tuple type such as `(string Name, string Owner)` stands on one line, …". The rest of the sentence (also when the line becomes too long; one element per line only when it cannot stand on one line) holds for both, as FMT-BREAK-100 states.
- The same paragraph's "attributes, tuple types, … are not wrapped" stays: it is about the line's length, and FMT-BREAK-097 still states it.
- `sdd/changes/2026-12/tuple-types-and-wrapped-heads.md`, section 7, now also names the CLI README.

Other user documentation, checked and unchanged:

- `src/Reihitsu.Analyzer.Package/README.MD`: the rule titles of RH5401, RH5408, and RH5419 did not change, and its text on the maximum line length says nothing about tuples or joins.
- `README.MD`, `CONTRIBUTING.md`, `documentation/cognitive-complexity.md`, and the Playground page: a search for `tuple` and `wrap` finds nothing that describes the formatter's layout.

## Changed requirements

_None._

## Examples for the tests

_None._

## Examples checked

- README sentence (FMT-BREAK-100): `scripts/format.sh` on a file outside the repository with `(string Name,⏎string Owner)` as a return type and as a local's type joins both onto one line.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The README does not name the joins of function-pointer types and array brackets (FMT-BREAK-102). The paragraph describes wrapping by length and the constructs that stand on one line whatever their length; it names no other unconditional join, such as those of a declaration's head, and nothing in it became wrong. The alternative is a sentence on both, which would single out two rare joins.

## Follow-up candidates

_None._
