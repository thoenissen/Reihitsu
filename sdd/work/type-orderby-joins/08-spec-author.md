Role: spec author
Commit: 99979a1
Verdict: change doc written

Correction for decisions 9 and 10 of `00-lead.md`, shared by thoenissen/Reihitsu#2105 and thoenissen/Reihitsu#2106. No requirement changed.

## Changed requirements

_None._ In `sdd/changes/2026-12/orderby-and-type-part-joins.md`, section *Code fixes*:

- The opening paragraph claimed that every fix writes the layouts for each clause and type inside its node. It now separates fixes that format a whole node from fixes that keep the parts of a construct (SHARED-FIX-013, FMT-PIPE-035).
- RH5403: the header is a part. A line break that the formatter joins is joined; `-y` behind `// c` keeps its line and its written column (RH5403-003).
- RH3202: the fix formats only the block body, and the *After* of `N` keeps `int⏎? N()` (SHARED-BODY-003).
- RH5404 and RH5102: worded as laying out a construct around its parts; their outputs did not change.

## Examples for the tests

- RH3202: the *After* of the change doc, with `int⏎? N()` as written.
- RH5403: `orderby y, // c⏎-y` in a `foreach` header keeps its second line as written.

## Examples checked

Code with the change: 99979a1. *Before*: `main`, 6890905. A final line break is ignored; the formatter writes none.

| Example | Command | Result |
|---|---|---|
| Change doc, the 7 formatter examples outside *Code fixes* | `format.sh` twice, on both commits | *before* and *after* match, stable |
| Change doc and FMT-UNSUP-017, refused example | `format.sh` | refused at (8,22) with the stated reason, unchanged, exit code 2 |
| Each of its six gaps alone; `int /* c */ ? Get()`; `int /* c */ ? n = null;` | `format.sh` | refused with the stated reasons |
| FMT-UNSUP-017, other side; `new List</* c */ int>()` | `format.sh` | not refused; the FMT-UNSUP-017 example is unchanged |
| FMT-BREAK-073 (6), FMT-BREAK-074 (2), FMT-INDENT-041 (1) | `format.sh` twice | match, stable |
| RH5403, RH3202, RH5404 | `apply-fix.sh`, both commits, LF and CRLF | *before* and *after* match the corrected doc |
| RH5401; RH5419 (three inline inputs) | `apply-fix.sh`, both commits | no fix on `main`; one line after |
| RH5102 (inline input) | `apply-fix.sh`, both commits | as stated |
| RH5403 with `/* c */` in front of `<int>` | `apply-fix.sh`, both commits | offered on `main`, not offered after |
| RH3103 `typeof(Nullable<int /* b */>)` | `apply-fix.sh`, both commits, then `format.sh` | same fix on both; the formatter refuses the result |
| Wrapped clauses inside parts of RH5403, RH5404, RH5102 | `apply-fix.sh` | no new line break, moved only with the part; a part that cannot keep its lines is formatted as in the document |

`compile-fixture.sh`: every example compiles, except those with an `unsafe` method, whose only error is CS9401 (compiled without `/unsafe`). They are FMT-BREAK-074 (both), the refused example with its single gaps, and the change doc's example of the three gaps.

`scripts/test.sh --project architecture` with the corrected doc: 331 passed.

Differences between a requirement's example and the output: _None._ The only wrong *After* was RH3202's.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
