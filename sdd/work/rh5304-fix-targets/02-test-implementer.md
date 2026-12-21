Role: test implementer
Commit: 467111b513d151a63aa839834eff849f32206858
Verdict: tests written

Existing behavior: both tests pass on the unchanged production code, which has no change in this run.

## Tests

Class `RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzerTests` in `tests/Reihitsu.Analyzer.Test/Formatting/`. Each test runs once with LF and once with CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixLeavesTheAssignmentStatementAroundTheObjectCreationAsWritten` (input 1 of `01-skeptic.md`) | RH5304-004, SHARED-FIX-006, SHARED-INIT-002; FC-017, FC-030 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifyFixLeavesTheExpressionBodyAroundTheObjectCreationAsWritten` (input 2) | RH5304-004, SHARED-FIX-006, SHARED-INIT-002; FC-017, FC-030 | `VerifyCodeFixWithEndOfLine` | pass |

- Expected values follow from RH5304-004 (the first token keeps its column, the brace is on the `=` line, elements stand one level inside it, the container stays as written) and SHARED-INIT-002 (the complex element is measured from its brace behind the comment). They equal the text the skeptic observed.
- The tests were not seen failing, because the behavior exists and production code was not mutated. What was checked instead is that the expected texts can tell a wider format target from the assignment: `scripts/format.sh` on both `fixedData` texts changes them (`a=new C` to `a = new C`, `C P=>new C` to `C P => new C`, `X=1` to `X = 1`, and the columns that follow). A fix that formatted the whole statement, expression body, or object initializer would therefore fail.

Runs after the Release build (0 warnings, 0 errors): the RH5304 class above and the whole architecture project, no failures. `scripts/format.sh` leaves the test file unchanged.

## Scenarios (bug fix)

_N/A._ No bug is reported.

## Not covered, and why

- Formatter comparison and further containers: decisions 2 and 3 of `00-lead.md`.
- Fix All: pinned by `GetFixAllScenario` and `VerifyFixAllLaysOutAssignmentsOfTwoCreationsBehindTheLastLineOfAMultiLineComment`.
- Complex element behind a one-line or multi-line comment in a local declaration: pinned by `VerifyComplexElementAlignedToTheLeadingCommentIsDetectedAndFixed` and `VerifyComplexElementBehindTheLastLineOfAMultiLineCommentIsDetectedAndFixedAsTheFormatterLaysItOut`.
- The remaining failure classes and matrices: the run changes no production code, so no condition is added, removed, or moved.

## Commands

```shell
scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzerTests"
scripts/test.sh --no-build --project architecture
```

## Follow-up candidates

_None._
