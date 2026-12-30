Role: spec author
Commit: 64d1072
Verdict: needs a test

Repair round 1, findings 1 to 3 of 09-spec-checker.md. No intended fix, cause, or hoped-for verdict was in the prompt.

## Changed requirements

- RH5305-004 — The fix lays out the collection expression — changed: states the layout in a `for` header and in a tuple; one example added. `Uses` gained FMT-BREAK-099, FMT-BREAK-100, FMT-PIPE-024.
- RH5306-004 — The fix lays out the list pattern — changed likewise; one example added; the same `Uses` entries.
- SHARED-FIX-019 — A misplaced comment in front of a construct withholds its fix — clarified: withheld whether the other rule is on or off; one example and the maintainer's decision added.

| Finding | Resolution |
|---|---|
| 1 | Change doc, *Decisions*: answer 4.2 recorded (change 9) |
| 2 | RH5305-004, RH5306-004; change doc, change 1 and a decision section |
| 3 | SHARED-FIX-019; change doc, change 8 lists the output with the rule turned off, *Decisions* records answer 4.1 |

Finding 2 goes beyond the tuple: a `for` header joins the same way (FMT-BREAK-099), and RH5306 behaves like RH5305 in both places. The spec states both.

## Examples for the tests

RH5305-004 and RH5306-004, *in a tuple and in a `for` header*. **Missing tests:**

- RH5306-004 with FMT-BREAK-100 and FMT-BREAK-099: a list pattern in a tuple and in a `for` header is written on one line; one with a comment inside gets one element per line.
- RH5305-004 with FMT-BREAK-099: a collection expression in a `for` header. With FMT-BREAK-100: one in a tuple with a comment inside, and one with a lambda block written on one line. `FixIsOfferedBehindACommentInATuple` covers only the plain tuple case.
- Both rules: a list in a lambda's block inside a tuple gets one element per line.

SHARED-FIX-019 with the rule turned off: covered for both rules by `NoFixIsOfferedWhereTheRuleOfTheCommentIsTurnedOff`.

## Examples checked

All on this branch, LF and CRLF; `scripts/compile-fixture.sh`: 12 fixtures, 0 with errors.

- RH5305-004, RH5306-004, new example: `apply-fix.sh` gives the output shown; the diagnostics match the marks; the output is not reported.
- SHARED-FIX-019, new example: `apply-fix.sh`: reported, no fix offered.
- Change doc, change 1 (tuple and `for` header): not reported on `main` (d5716cb); the fix gives the output shown.
- Change doc, change 8 (rule turned off): `main` fixes both lists as shown under *Before*; the branch reports both and offers no fix.
- On `main`, the fixes already write one line in a tuple and in a `for` header for the lists reported there.
- A collection expression in an attribute argument, a constructor initializer, a `foreach` header, and an index: one element per line, so the exception is only the `for` header and the tuple.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ The one-line output for lists newly reported in a tuple or a `for` header is demanded by FMT-BREAK-099 and FMT-BREAK-100, both unchanged.

## Internal choices

- The exception is stated in both -004 requirements by the joined-construct fact of FMT-PIPE-024, as RH5308 does, instead of in a new shared requirement.
- The rule pages do not mention it: it is a corner case, and keeping everything on one line is a layout they already allow.

## Follow-up candidates

_None._
