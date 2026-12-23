Role: spec author
Commit: 533ee737 (production code as audited at dc91cfe5)
Verdict: spec written

Repair round 3, finding 5 of `16-auditor.md`, on decision 11 of `00-lead.md`. No intended fix beyond that decision was in the prompt. The change doc stays `Accepted`: the maintainer's decisions are unchanged, and it gains no visible output change, because the kept character is `main`'s output.

## Changed requirements

- FMT-CLEAN-011 — No whitespace at the end of a directive line — changed: a third condition, *Not a character of an identifier*; the definition of whitespace, the sentence on a token's own text, and the `Why:` follow it; one example with a case on each side.
- Change doc: *What* names the class, and *Taken by the author* records the decision with its reason.

Checked, no contradiction, not edited: FMT-CLEAN-004, FMT-CLEAN-009, FMT-TAB-002, FMT-TAB-003, FMT-PIPE-002, FMT-PIPE-037, SHARED-FIX-003, SHARED-DIAG-003, RH5602-001. They speak of tabs, comments, or literals, or of whitespace as FMT-CLEAN-011 defines it, or, for RH5602, of whitespace that does not hold `U+FEFF`.

## Examples for the tests

FMT-CLEAN-011, the `U+FEFF` example. On a `#pragma warning disable` line:

| End of the line | Output |
|---|---|
| `CS0169`, `U+FEFF` | as written |
| `CS0169`, `U+FEFF`, three spaces | `CS0169`, `U+FEFF` |
| `CS0169`, space, `U+FEFF` | `CS0169` |
| `0169`, `U+FEFF` | `0169` |

`#pragma foo "a` followed by `U+FEFF` ends with `"a`; behind a message or a `//` comment, the `U+FEFF` is removed as well.

## Examples checked

- FMT-CLEAN-011, the five cases of the example, and one each for a message and a comment: `scripts/compile-fixture.sh`: 7 of 7 compile. `scripts/format.sh` on today's code gives the stated output for the five with no identifier in front of the `U+FEFF`; the two with one throw, as finding 5 says (not built yet). On `origin/main`, all seven format, and the first case stays as written.
- `scripts/apply-fix.sh --diagnostics-only RH5602`, LF and CRLF: only the three spaces behind the `U+FEFF` are reported, never the `U+FEFF`.
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions

_None._

## Internal choices

- **The condition names an identifier's text, not `U+FEFF` alone**; the character is the example. Alternative: name the character; rejected, the cause is what the code decides by.

## Follow-up candidates

_None._
