Role: spec author
Commit: 6215074b
Verdict: spec written

Amendment for decisions 2 to 4 in `00-lead.md`; `03-spec-author.md` holds for everything else. The number FMT-SPACE-047 is confirmed. The prompt carried no fix, cause, or hoped-for verdict.

## Changed requirements

- FMT-SPACE-047 — No space in front of a label's colon — clarified: *Written on one line* now says that in a gap with a line break, only a comment that touches the label gets its missing space (FMT-SPACE-046). No output changes, and no `Uses` row does.

Change doc `sdd/changes/2027-01/label-colon-space-before.md`: `Status: Accepted`, and one sentence under *Code that moves with the colon* on the hand-aligned comment behind the colon.

## Examples for the tests

- FMT-SPACE-047: the four examples, as in `03-spec-author.md`, and the new inline one, `case 3// c` ⏎ `:` becomes `case 3 // c` ⏎ `:`.
- Change doc: `case 3 :    // c` becomes `case 3:    // c`.

## Examples checked

- FMT-SPACE-047, inline example: `scripts/format.sh` writes `case 3 // c` ⏎ `:` today, with the colon indented on its own line; the result compiles (`scripts/compile-fixture.sh`).
- Change doc, hand-aligned comment: today `case 4 :    // c` and `case 5:    // c` both stay as written, and both compile. The second form is the output after the change; the step from the first to it is not built, so it is not run.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails because no test covers FMT-SPACE-047 yet.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
