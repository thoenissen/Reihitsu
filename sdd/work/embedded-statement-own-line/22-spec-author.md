Role: spec author
Commit: 58cc6d64
Verdict: text written

Finding 5 of `21-auditor.md`. No output, code, test, rule page, or change doc changes. The suggested change was re-derived from FMT-PIPE-017 and the output, and holds.

## Changed requirements
RH5120-004 — The fix moves the statement one level deeper than its owner — clarified: when only comments stand in front of the owner on its line, the owner's column is the column of the first of them. In the `Why:`, "An owner that does not start its line" became "An owner behind other code on its line", since the sentence does not hold behind a comment.

Derivation: FMT-PIPE-017 shifts the lines placed by the depth by the difference between the first token's column in the document and the column the phase gives it. The phase places the line by the comment that starts it, so its column for the token already holds the width of the comments, and the lines under the owner are placed from the comment.

RH5120-009 does not use the term "owner's column"; it names the owner's first token and the first token or comment on its line itself, so its meaning is unchanged.

## Examples for the tests
_None new._ The clarified sentence has no example in the spec; the output was checked below.

## Examples checked
RH5120-004 — a lambda in a hole of an `$"""` string, with `scripts/compile-fixture.sh` and `scripts/apply-fix.sh RH5120`, LF and CRLF: compiles, and is fixed as the sentence states. Behind `/* x */` in front of `while` and `do`, and behind `/* x */ /* y */` in front of `lock`, the statement stands four columns right of the first comment, and the `while` of the `do` under it; behind `c++; /* x */`, the statement stands four columns right of the `while`.

## Output questions
_None._

## Internal choices
- No example was added to the spec, because the case is reached only inside an interpolated string that spans lines. Alternative: add the fixture above as an example, with a test.

## Follow-up candidates
_None._
