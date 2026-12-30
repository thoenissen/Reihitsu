Role: spec author
Commit: 1af753b
Verdict: spec written

Repairs of the findings of `25-spec-checker.md`; text of the change doc and one `Uses` row only.

- Finding 1: `FMT-SWITCH-001` is back in the `Uses` row of `line-breaks-statements.md`.
- Finding 2: item 8 says that a body stays unbraced where a fix has the formatter lay it out, and that the fixes of RH5405 to RH5407 brace `if` and `else` bodies themselves under SHARED-BRACE-003.
- Finding 3: items 4 and 10 name the other cases that keep a body unbraced; the RH3102 sentence of item 2 names items 4, 7, and 10.
- Found in the same pass, corrected alike: a sentence in front of item 1 limits items 1, 2, 3, 5, and 6 to bodies no case keeps unbraced; "gets braces" in item 4 (header with another directive), in item 9 (two sentences), and in the decision on directives now says that the named directive does not keep the body unbraced.

`scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.

## Changed requirements
_None._

## Examples for the tests
_None; no example changed._

## Examples checked
_None changed._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None new; the RH5405 to RH5407 candidate is in `00-lead.md`._
