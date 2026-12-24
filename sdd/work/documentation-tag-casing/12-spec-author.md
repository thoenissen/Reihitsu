Role: spec author
Commit: 2580254
Verdict: spec written

Text cleanup after the passing audit: finding 1 of 11-auditor.md is resolved. Only Markdown changed, and no requirement changed its meaning. No prompt carried an intended fix, a suspected cause, or a hoped-for verdict.

- Spec: RH8205-004 has an example on each side of "Names are compared as written, a prefix included".
- Change doc: decision 9 is recorded under the decision of answer 2, naming the decision of answer 6, and its before/after is under *An element inside an element of the same name*.

## Changed requirements
- RH8205-004 — Tags that do not belong together are not reported — clarified (two examples added; statement unchanged)

## Examples for the tests
RH8205-004, both already covered, as 11-auditor.md names: `AnUnclosedElementOfAnotherNameDoesNotMatter` and `AnEndTagOfAnotherNameIsNoEndTagOfTheElement`.

## Examples checked
- RH8205-004, unclosed `<x:para>` around `<Para>`, and the same pair in the change doc: `scripts/apply-fix.sh RH8205` reports `Para` and gives the shown output, LF and CRLF; the output has no diagnostic; `scripts/compile-fixture.sh`: input and output compile.
- RH8205-004, `<Para>Text</x:Para>`: `scripts/apply-fix.sh RH8205`: no diagnostic, LF and CRLF; compiles.
- `scripts/test.sh --project architecture`: Failed 0, Passed 368, Total 368.

## Output questions
_None._

## Internal choices
- The rule page is unchanged: both are corner cases.

## Follow-up candidates
_None._
