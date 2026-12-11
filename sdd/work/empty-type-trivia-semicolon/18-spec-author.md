Role: spec author
Commit: 37cbf31
Verdict: spec written

Repair round 2: finding 1 of `17-spec-checker.md`. Text only. My prompt carried no intended fix, suspected cause, or hoped-for verdict, and I would have ignored one.

## Changed requirements

None. No requirement text changed. In the six rule specs `sdd/specs/analyzer/RH5412.md`, `RH5413.md`, `RH5414.md`, `RH5415.md`, `RH5416.md`, and `RH5418.md`:
- the `Uses` row now ends `..., SHARED-EMPTY-009, SHARED-EMPTY-010, SHARED-EMPTY-011`;
- the intro sentence now reads "... unless SHARED-EMPTY-004, SHARED-EMPTY-007, SHARED-EMPTY-008, SHARED-EMPTY-009, SHARED-EMPTY-010, or SHARED-EMPTY-011 withholds it."

Rule pages: unchanged.

## Examples for the tests

None new. The tests that carry -010 and -011 already exist in RH5412 (`17-spec-checker.md`, check 8).

## Examples checked

No example changed. `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.

## Output questions

_None._

## Internal choices

- I left `sdd/specs/formatter/structural-transforms.md` unchanged. In the `Why:` at line 920, the list of code-fix exceptions stops at SHARED-EMPTY-009 ("... or where removing the semicolon would put the containing declaration's closing brace at the start of a line (SHARED-EMPTY-009)"). The finding did not name it, and its `Uses` row covers what that spec itself relies on. The `Why:` is explanatory, but it is now incomplete. Alternative: add "a region directive in the gap (SHARED-EMPTY-010), or a line that does not begin with a member (SHARED-EMPTY-011)" there. The lead decides whether to widen to that.

## Follow-up candidates

_None._
