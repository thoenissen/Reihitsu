Role: test implementer
Commit: 4fb39ab (production code equals `main` at dedcf313); the tests are in the commit that holds this file
Verdict: #1158: tests written; #1843: tests written

Two files changed: `tests/Reihitsu.Analyzer.Test/Formatting/RH5108ParameterListMustFollowDeclarationAnalyzerTests.cs` (`A` below) and `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5108ParameterListMustFollowDeclarationFormatterTests.cs` (`F`). A test in `A` runs under LF and CRLF as two cases, unless stated. "Fails" is on the unchanged code, and always because too few diagnostics are reported (for example `expected "10" actual "0"`), never because of a compile error.

The prompt carried no intended fix or suspected cause. The lead's decision 3 (`00-lead.md`) is about the analyzer's internals and was not used.

## thoenissen/Reihitsu#1158

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `SpecExampleListsOfPrimaryConstructorsExtensionBlocksAndAnonymousFunctionsAreReported` (also #1843) | RH5108-001, RH5108-002 | `Verify` | fails |
| A `SpecExampleListsWithTheFirstParameterOnTheOpeningLineAndASimpleLambdaAreNotReported` (also #1843) | RH5108-001 | `Verify` | passes |
| A `SpecExampleCommentOrDirectiveInFrontOfTheFirstParameterIsNotReportedForEveryKindOfList` (also #1843) | RH5108-001, SHARED-JOIN-001 | `Verify` | passes |
| A `BlockCommentDirectiveOrDisabledTextInFrontOfTheFirstParameterIsNotReported` (also #1843) | RH5108-001, SHARED-JOIN-001; FC-005, FC-019, FC-020 | `Verify` | passes |
| A `ListsWithoutAParameterInParenthesesAreNotReported` (also #1843): empty lists, `delegate { }`, an indexer | RH5108-001; FC-003 | `Verify` | passes |
| A `SpecExampleListOfAnInterfaceIsReportedAndFixed` | RH5108-001, RH5108-003 | `Verify`, `ApplyCodeFixAsync` | fails |
| A `SpecExampleFixLaysOutTheListsOfPrimaryConstructorsExtensionBlocksAndAnonymousFunctions` (also #1843) | RH5108-001, RH5108-003 | `VerifyEachCodeFixWithEndOfLine` | fails |
| A `FixLaysOutTheListOfAnExtensionBlock` | RH5108-002, RH5108-003 | same | fails |
| A `FixLaysOutTheListOfALambdaOrAnonymousMethodBehindAModifierAReturnTypeOrAnAttribute` (also `_, _, _` and a default value) | RH5108-003; FC-026, FC-027 | same | fails |
| A `FixLaysOutTheListOfALambdaInAMember` | RH5108-003; FC-027 | same | fails |
| A `FixLaysOutTheListOfALambdaInsideAnExpression` | RH5108-003; FC-027 | same | fails |
| A `FixLaysOutTheListOfALambdaInAnInterpolationHole` | RH5108-003; FC-022 | same | fails |
| A `FixKeepsTheOpeningParenthesisOfALambdaThatStartsALineAndTheCommentsOutsideTheList` | RH5108-003, RH5108-004; FC-021 | same | fails |
| A `CommentOrDirectiveInFrontOfTheOpeningParenthesisOfALambdaThatStartsALineWithholdsTheFix` | RH5108-004; FC-021 | `VerifyNoCodeFixIsOffered` | fails |
| A `CommentOrDirectiveInTheListOfAPrimaryConstructorAnExtensionBlockOrAnAnonymousFunctionWithholdsTheFix` (also #1843) | RH5108-004; FC-004, FC-005 | same | fails |
| A `NoFixIsOfferedForAPrimaryConstructorAnExtensionBlockOrAnAnonymousFunctionInADocumentWithASyntaxError` (LF only; also #1843) | RH5108-005 | same | fails |
| A `FixAllLaysOutTheListsOfNestedLambdasAndAnonymousMethods` | SHARED-FIX-002, RH5108-003; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| A `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves` | SHARED-FIX-002, RH5108-003; FC-008 | same | fails |
| F `VerifyFormatterFixesTheListOfALambdaAnAnonymousMethodAndAnExtensionBlock` | FC-013, no tag | `VerifyFormatter` | fails |

The comment in `GetFixAllScenario` said that no list RH5108 reports can stand on a line that the fix of another list moves. That stops being true, so the comment now names the test above; the scenario is unchanged.

### Not covered, and why

- No existing test asserted an output the change doc changes: `rg RH5108 tests` finds the two files and `ParameterListLayoutCodeFixCostTests`, and none holds a wrapped list of a new kind that is expected to stay unreported.
- Trivia matrix of the fix in every further gap and documentation mode: pinned by `CommentOrDirectiveInAFurtherGapOrInsideAParameterWithholdsTheFix` and `DocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode`. The provider passes only the `ParameterListSyntax` to `MayLayOutParameterList`, never its owner's kind.
- The union, method, and other earlier owners: pinned by the existing tests; all still pass.
- A finalizer's parameter: the parser skips it, so its list is empty (`02-skeptic.md`).
- RH5201 and RH5203 on code behind the list: the output is pinned by `+ b` in the RH5108-003 spec example; those rules do not change.
- A catch filter and a `for` header as a lambda's position: same kind of parent (an argument) as the `if` header that is covered.
- FC-046: no walk or recursion is added; `ParameterListLayoutCodeFixCostTests` guards the fix. FC-006, FC-018, FC-036, FC-045, the unsupported-shape classes, and the formatter-stability classes: the change edits no fix, rename, type lookup, or formatter code.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1843

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `FixLaysOutThePrimaryConstructorListOfAClassAndAStruct` | RH5108-003; FC-024, FC-027 | `VerifyEachCodeFixWithEndOfLine` | fails |
| F `VerifyFormatterFixesThePrimaryConstructorListOfAClassAndAStruct` | FC-013, no tag | `VerifyFormatter` | fails |
| The tests marked "also #1843" above, for `class P` and `struct S` | see above | see above | see above |

### Not covered, and why

As for thoenissen/Reihitsu#1158.

### Follow-up candidates

_None._

## Whole run

- RH5108 classes on the unchanged code: 104 cases, 31 fail (17 new tests), 73 pass (8 cases of 4 new tests, and the 65 existing cases).
- The expected texts were written from the spec examples and RH5108-003 before anything was run. They were then checked without a patched analyzer:
  - `scripts/compile-fixture.sh`: every input and expected text compiles, apart from the interface (CS9122) and the syntax-error fixture (CS1002), both meant.
  - The RH5106 fix, on the same inputs with each closing parenthesis on a line of its own: the LF result equals the expected text for all 11 fixtures in `A` with a fix; CRLF was fixed too, without a line-ending drift; both withholding fixtures got `no-fix-offered`.
  - `scripts/format.sh` on input and expected text gave the same document, except where the comment in front of a lambda's `=>` makes the formatter refuse the file, and where it splits a collection expression whose element was wrapped; the parameter lists agree there too.
- `scripts/test.sh --project architecture`: 367 passed, before this handover was written.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5108"
scripts/test.sh --project architecture
```
