Role: spec author
Commit: 758ccb2
Verdict: spec written

Follow-up round for the lead's decision 9 in `00-lead.md` (adjacent fix): the spec now states the analyzer's behavior as it stands.

## Changed requirements

- RH5404-004 — No fix where a comment, a directive, or disabled text stands in front of the declaration's own semicolon — clarified. The closing sentence now names the extension block among the kinds that are not reported when their closing brace is followed by a semicolon, and calls that the exception to RH5404-001 for those kinds. It adds two examples: `extension(int value) { ... };` is not reported, and the same block without the `;` is reported (the other side of the condition).

## Examples for the tests

- RH5404-004 (new extension-block pair). The not-reported side is the one test that decision 9 assigns to the test implementer. The reported side is already pinned by the RH5404-001 example and `VerifyTheRequirementExampleIsReported`.

## Examples checked

- RH5404-004 not-reported block (`static class X { extension(int value) { ... }; }`): `scripts/apply-fix.sh RH5404 <dir>` reported `no-diagnostic` under LF and CRLF, and `scripts/compile-fixture.sh <dir>` reported that it compiles. It matches the example.
- RH5404-004 reported block (`static class Y`, no semicolon): `apply-fix.sh` reported `no-fix-offered` under LF and CRLF, so the diagnostic is reported. The fix is not built yet; RH5404-003 changes that, and the example shows only the report. `compile-fixture.sh` reported that it compiles.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ The analyzer's output does not change. The spec now states today's behavior: the `OnDeclaration` guard returns for every `TypeDeclarationSyntax` that has a `SemicolonToken`, and an extension block is one.

## Internal choices

- I left RH5404-001's text unchanged and stated the exception only in RH5404-004, as for the other kinds. RH5404-004 now calls it the exception to RH5404-001. Alternative: also add a "except as RH5404-004 states" clause to RH5404-001. I did not, so the edit stays inside the requirement that the decision names.
- I left the rule page `documentation/rules/RH5404.md` unchanged. This is a narrowed report in a corner case, and the role file keeps such cases off the page.

## Follow-up candidates

_None._
