Role: spec author
Commit: 48dffc5
Verdict: spec written

Repair round 2, findings 1 (maintainer answer 10) and 3 of `13-auditor.md`. The behavior is that of the head; no code change follows from this handover.

## thoenissen/Reihitsu#2105

### Changed requirements
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — clarified. A construct inside a part is joined or kept by its elements as the part keeps them; a line break the phase would only write does not count.
- FMT-BREAK-073 — An `orderby` clause is on one line or one ordering per line — clarified: in a kept part the phase writes no line break, so such an ordering does not wrap the clause.
- RH5403-003 — The fix lays out the statement — clarified, with a new example that shows both sides.
- RH3005-009, RH5101-003, RH5102-003, RH5107-003, RH5108-003, RH5109-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5308-004, RH5404-003, RH5417-003 — wording only: "the line breaks formatting would join inside it" is now "the line breaks a join removes inside it", the words of SHARED-FIX-013.

Change doc `orderby-and-type-part-joins.md`: the second bullet of *Code fixes* corrected, the new output change added with input, before, and after, the maintainer's decision, and the rejected alternative.

### Examples for the tests
- RH5403-003, the new `orderby` example. FMT-PIPE-035 and FMT-BREAK-073 name the same case in a sentence.

### Examples checked
All in fixtures outside the repository, built from a detached worktree; every file compiles with `scripts/compile-fixture.sh`.
- RH5403-003 and the change doc's example: `scripts/apply-fix.sh RH5403` at 48dffc5 gives the *after*, on `main` (c4d9a26) the *before*, under LF and CRLF.
- Change doc, the other orderings only the formatter would split (nested conditional with a blank line behind the comma, switch expression, initializer with the comma on the next line, `with`, anonymous method): `apply-fix.sh RH5403` joins each clause.
- FMT-PIPE-035, `this[xs.Count(z => { return true; }),⏎2]`: joined by the RH5403 fix at the head and on `main`; `scripts/format.sh` keeps the list wrapped.
- Change doc, formatting the fixed document: `scripts/format.sh` writes one ordering per line; a second run on the formatted input changes nothing.
- The same clause inside an argument, `apply-fix.sh RH5102`: joined at the head.

`scripts/test.sh --project architecture` with these edits: 331 passed, 0 failed.

### Output questions
_None._

### Internal choices
- The rule is stated once, in FMT-PIPE-035, for every construct judged by its elements; FMT-BREAK-073 points to it. FMT-BREAK-014 is named there and not edited, since index lists do not change.
- The wording of RH5403-003 stood in the other rules' specs as well, so it is corrected in all of them instead of in one.
- No rule page changes: what is reported and the normal fix stay the same.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2106

### Changed requirements
_None._ Finding 3: the `?` and the `*` in the row `PrecheckPhase` of `sdd/formatter-architecture.md` are in backticks.
