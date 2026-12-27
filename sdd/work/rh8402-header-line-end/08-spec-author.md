Role: spec author
Commit: 30506df
Verdict: spec written

Repair round 1: the finding and the note of `07-spec-checker.md`. Everything in `03-spec-author.md` not named here still holds. The prompt says that this is a clarification without an output change; checked below, not assumed.

## Changed requirements

- RH8402-006 — The fix replaces an old header and keeps the lines behind it — clarified: the line break is demanded in front of any text on the line of the run's last comment, a documentation comment included, also for a header that ends with a line break; one example added; the reference to SHARED-FIX-003 is a sentence of its own

Change doc: `What` names the clarification; change 3 shows the documentation comment that is kept.

## Examples for the tests

- RH8402-006: the new example (an old delimited header with a documentation comment on its line, replaced by the `//` header). `CommentBehindADelimitedHeaderOnItsLineIsReportedAndReplaced` already covers change 3, with a `///` and a `/** */` comment.

## Examples checked

`scripts/apply-fix.sh RH8402 <dir> --config <file>`, LF and CRLF, all `fixed` in one iteration; inputs and outputs compile (`scripts/compile-fixture.sh`, 4 of 4).

- RH8402-006, new example: matches; the same result with a configured header that ends with a line break.
- Change 3, documentation comment: matches.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- The condition is "text follows on the line" rather than a list of code and documentation comments; the alternative, a separate sentence for documentation comments, states one behavior twice.
- The documentation comment is shown in change 3, because these files are newly reported and the maintainer saw only code and `// note` there (answer 2A). The output is the built one and follows from RH8402-003 and RH8402-006, so I raise no output question; the lead decides whether to mention it to the maintainer.

## Follow-up candidates

_None._
