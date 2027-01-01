Role: spec author
Commit: acbfca6c938e8990fda94f3d9f5b05654f9af326
Verdict: spec written

Repair round 2: finding 2 of `21-auditor.md`, and the code owners after `22-implementer.md`. No input carried a hoped-for verdict; the auditor's suggested wording was checked against FMT-BREAK-100 and the real output before use.

## Changed requirements

- RH5310-005 — The fix lays out the braces of the whole array — clarified. The line breaks between the other elements stay, except where a `for` header or a tuple joins them. In a tuple outside a `for` header, an initializer that cannot stand on one line keeps, of those, only the ones in a gap that holds a comment, a directive, or disabled text (FMT-BREAK-100). In a `for` header it gets one element per line, also when it stands in a tuple there (FMT-BREAK-099). One example added. "An array creation that is then on one line" became "an array creation whose initializer the fix writes on one line", because "then" lost its reference.

- FMT-BREAK-046 — An array initializer stands on one line or puts its braces on lines of their own — clarified. The exceptions to "every other line break between the elements stays as written" now name an initializer in a tuple outside a `for` header, which keeps only the line breaks in a gap that holds a comment, a directive, or disabled text (FMT-BREAK-100), the same condition as in RH5310-005.

The behavior exists and no output changes, so no change doc is needed.

## Examples for the tests

- RH5310-005, the new example. `ArrayInATupleOrAForHeaderWithALineBreakThatStaysIsLaidOut` already covers both arrays (its `d` and `b`); no new test is needed.

## Examples checked

- RH5310-005, the new example: `scripts/apply-fix.sh RH5310` with and without `--diagnostics-only` gives the four marked reports and the shown output, LF and CRLF; `scripts/compile-fixture.sh`: input and output compile.
- Not in the spec, run to check the sentence, same commands: in a tuple, an array with a comment on its own line, a two-dimensional array with a comment in one row, and a jagged array all keep only the line breaks at the comment and around the multi-line row; an array with a directive in a tuple in a `for` header gets one element per line.
- FMT-BREAK-046, the new clause: `scripts/format.sh` on the tuple arrays of the line above gave the same line breaks between the elements as the fix.
- `scripts/test.sh --project architecture`, on the final text, in a worktree of its own outside the repository: 375 passed.

## Output questions

_None._

## Internal choices

- **Code owner of `ArrayInitializerUtilities`: RH5310 alone, as today; no file changed.** A type is a code owner of at most one spec, and the behavior it implements decides, not who calls it (`sdd/README.md`, *Spec format*). `SpansSeveralLines` implements RH5310-003 and no other spec's requirement. `IsRow` implements the notion of a row that RH5310-001, RH5310-002, and FMT-INDENT-023 all use. `sdd/specs/README.md` is therefore already in sync. Alternative: `formatter/indentation.md` as the owner, which would leave RH5310-003 without the type that decides it. The reason given in row 10 of *Decisions taken*, that only RH5310 uses the type, no longer holds; the decision does.
- **`Uses` of `formatter/indentation.md`: unchanged.** FMT-INDENT-023 defines a row itself and relies on no RH5310 requirement.
- **Change doc: unchanged.** It does not say that the line breaks between the elements stay, so it does not have the gap; its case 4 shows a tuple array that stays on several lines, and that output is right.
- **FMT-BREAK-046 had the same gap**; the lead accepted the clause above. Owners and `Uses` are unchanged: the specs of one phase share the prefix FMT-BREAK and do not list each other's IDs (FMT-BREAK-099, in the same sentence, is not listed either), and the architecture tests pass.

## Follow-up candidates

_None._
