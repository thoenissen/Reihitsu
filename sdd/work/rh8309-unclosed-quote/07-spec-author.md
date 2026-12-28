Role: spec author
Commit: 4b043c13ed35ffc8de5702d8f85fa44f55a70207
Verdict: spec written

Repair round 1, finding 1 of 06-spec-checker.md. The prompt carried no intended fix or suspected cause.

## Changed requirements

- RH8309-010 — The fix is withheld when it would move an attribute value that runs to the end of the comment — clarified: the first two examples mark every reported span as `{|RH8309:…|}` and end with "is reported, and no code fix is offered". One sentence says that the span of an element whose value runs to the end of a `///` comment includes the line break. The normative text is unchanged.

No requirement ID, `Uses` row, or code owner changes, so the architecture tests were not run.

## Examples for the tests

_None new._ The marked spans of both examples are those of the existing tests `VerifySpecificationExampleWithholdsFixThatWouldMoveAnUnclosedValue` and `VerifySpecificationExampleWithholdsFixThatWouldMoveAnUnclosedValueOfADelimitedComment`.

## Examples checked

Fixtures outside the repository, with the markup removed; `scripts/compile-fixture.sh`, and `scripts/apply-fix.sh RH8309` with and without `--diagnostics-only`, LF and CRLF:

- RH8309-010, example 1 (`///`): compiles; three diagnostics at (4,9)-(5,1), (11,9)-(11,29), and (19,9)-(20,1), the marked spans; `no-fix-offered`.
- RH8309-010, example 2 (`/** */`): compiles; two diagnostics at (3,30)-(3,53) and (11,8)-(12,1), the marked spans; `no-fix-offered`.

## Output questions

_None._

## Internal choices

- The spans that cross a line break are marked with the `|}` at the start of the next line, as the tests do. Alternative: prose, as SHARED-DOC-029 has it for one example; `sdd/README.md` asks for the markup.

## Follow-up candidates

_None._
