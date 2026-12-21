Role: spec author
Commit: d911288
Verdict: spec written

Repair round 1, thoenissen/Reihitsu#2106, finding 1 of `10-spec-checker.md`. The finding is confirmed. Wording only; no behavior changes. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements
- FMT-UNSUP-017 — Comments and directives in a gap the line-break phase joins are unsupported — clarified. *These gaps only* now excepts a comment behind the `?` of a nullable type or the `*` of a pointer type only where the gap in front of the next token is no gap of the table. No row changed.

The change doc `orderby-and-type-part-joins.md` did not make this claim for the `?` or the `*`. It made the same kind of claim for the `<`: it said without a condition that a comment behind it stays supported. Both places (*A comment, a directive, or disabled text in front of the `?`, the `*`, or the `<`*, and *Checked and kept*) now name the limit. FMT-BREAK-074, `sdd/formatter-architecture.md`, and the other spec texts of the branch do not make the claim.

## Examples for the tests
None. The conditions describe rows whose refusals exist already.

## Examples checked
Each input is its own fixture outside the repository, run with `scripts/format.sh` and `scripts/compile-fixture.sh`; formatted files did not change in a second run.
- FMT-UNSUP-017, `typeof(int? /* c */)` — not refused; compiles.
- FMT-UNSUP-017, `int? /* c */ P { get; set; }` — refused, "between a declaration's type and its name"; compiles.
- FMT-UNSUP-017, `new int? /* c */ [3]` — refused, "in front of the [ of an array rank specifier"; compiles.
- Change doc, `new List</* c */ int>()` — not refused; compiles.
- Change doc, `List</* c */ int> P { get; set; }` — refused, "inside a declaration's type"; compiles.
- Change doc, `typeof(Dictionary</* c */ ,>)` — refused, "inside a list of omitted type arguments"; compiles.
- Not shown in the text, to check the cause. Refused by other rows of the table: `sizeof(int* /* c */ *)` (pointer type), `int? /* c */ (int x) => x` and `implicit operator int? /* c */ (C c)` (parameter list), `using unsafe P = int* /* c */;` (directive's `;`), `orderby o as int? /* c */ descending` (query keyword). Not refused: `typeof(int* /* c */)`, `(int? /* c */)o`, `List<int? /* c */>`, `o as int? /* c */ ?? 1`.

`scripts/test.sh --project architecture`: 331 passed, 0 failed.

## Output questions
_None._

## Internal choices
- The exception is stated by its cause, the gap in front of the next token, instead of as a list of the rows that can refuse there.

## Follow-up candidates
_None._
