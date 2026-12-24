Role: spec author
Commit: caa615c
Verdict: spec written

Repair round 1: both findings of 08-spec-checker.md are resolved. No requirement changed its meaning. No prompt carried an intended fix, a suspected cause, or a hoped-for verdict.

- Finding 1: the change doc now limits the unreported case to an inner element written with a start tag. *An element inside an element of the same name* shows the inner empty element before and after the fix, and decision 4 is recorded under the decision of answer 2, whose heading is now "An unclosed element of the same name leaves an inner start tag unreported".
- Finding 2: RH8205-005 has an example for an outer element that RH8205-003 leaves out, by a prefix and by a default namespace. The change doc shows `<x:code>` under *Inside `<code>` and `<c>`*, and decision 6 is recorded under the decision of answer 6.

## Changed requirements
- RH8205-005 — The content of `<code>` and `<c>` is not reported — clarified (example added; statement unchanged)

## Examples for the tests
RH8205-005, new example. Every new example is already covered, in `RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzerTests`:
- `<x:code>` and `<code xmlns="...">` with `<Para xmlns="">`: `ElementsOutsideOfCodeElementsAreReported`, with the fix.
- `<See cref="C"/>` in an unclosed `<see>`: `ElementsInAClosedElementOfTheSameNameAndEmptyElementsAreReported`, the report; the test does not verify the fix for this input.

## Examples checked
- RH8205-004 (unchanged) and RH8205-005 (new example), and both new before/after pairs of the change doc: `scripts/apply-fix.sh RH8205` gives the marked elements and the shown output, LF and CRLF; `scripts/compile-fixture.sh`: each compiles.
- `scripts/test.sh --project architecture`: Failed 0, Passed 368, Total 368.

## Output questions
_None._

## Internal choices
- Both cases are recorded as following the decision, not as answers of the maintainer. Alternative: a decision heading of their own.
- The rule page is unchanged: both are corner cases.

## Follow-up candidates
_None._
