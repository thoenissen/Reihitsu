Role: test implementer
Commit: ea2dccd
Verdict: tests written

Expected values come from the spec examples and requirements. Where a value goes beyond an example, today's formatter was run on the expected text and leaves its layout as it is. Every test marked *fails* was seen failing because today's code keeps the line break, does not report, or offers no fix; no failure is a compile error of a test source.

Both issues need the same tests for RH5408's head and share the row source `WrappedHeadRows`. The tests are listed under the issue whose goal they state; class names below are shortened to the rule ID and the suffix.

## thoenissen/Reihitsu#2120

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Formatter `TupleTypeLayoutTests` (new) | FMT-BREAK-100, -087, -024, -063, FMT-BLANK-019: every gap, every position, comments and directives | `AssertRuleResult` | fails |
| Formatter `FunctionPointerAndArrayBracketJoinTests` (new) | FMT-BREAK-102: every gap, every position, comments in one gap and in a list | `AssertRuleResult` | fails; `InATupleAndAForHeaderOnly…`, `ALineBreakBetweenBracketsThatHoldASizeStays`, `TypesInsideADocumentationComment…` are guards and pass |
| `ReihitsuFormatterLayoutOnlyModeTests.TypesInsideAPartAreJoined` (new) | FMT-PIPE-035, FMT-BREAK-100, -102 | `AssertFormatsArgumentListOfOuter…` | fails |
| `ReihitsuFormatterNodeJoinedConstructTests.TargetInAForHeaderOrATupleIsJoined`, 3 rows (new) | node-level target | as before | the rows whose output changes fail |
| RH5401, RH5408, RH5419 `WrappedHeadTests.VerifyWrappedHeadIsReportedAndJoined` (new), 30 heads each, LF and CRLF | SHARED-JOIN-003, RH5401-001/-003, RH5408-001/-005, RH5419-001/-003 | `Verify` and one fix per diagnostic on the raw text | fails |
| RH5401, RH5419 `WrappedHeadTests`: specification examples, `ref` keywords, function-pointer and array types | RH5401-001/-003/-004, RH5419-001/-003/-004 | same | fails |
| RH5419 `WrappedHeadTests.VerifyCommentOrDirectiveBetweenThis…` and its other side `…OnOneLineIsNotReported` | RH5419-001/-004 | `VerifyNoCodeFixIsOffered`, `Verify` | fails; other side passes |
| `VerifyHeadOnOneLineWithACommentIsNotReported`, `VerifyLineBreaksInFrontOfTheHeadAreNotReported`, three classes | SHARED-JOIN-003, over-reporting | `Verify` | pass (guards) |
| `FixAllCorrectsEveryDiagnostic`, three classes | Fix All over adjacent wrapped heads | `BatchCodeFixTestsBase` | fails |
| RH5401, RH5408, RH5419 `FormatterTests.VerifyFormatterJoinsAWrappedHead` (new) | SHARED-DIAG-010, analyzer/formatter parity | `VerifyFormatter` | fails |
| RH5108, RH5109 `AnalyzerTests.VerifyFixJoinsATupleTypeInAParameter` (new) | RH5108-003, RH5109-003, FMT-BREAK-100, -063 | `VerifyCodeFixWithEndOfLine` | fails |
| RH3202 `AnalyzerTests.VerifyFixKeepsAWrappedTupleTypeAndArrayBracketsOfTheSignature` (new) | change doc, section 6: this fix does not join | `Verify` | passes (guard) |

### Existing tests changed or deleted

- Formatter, new expected value: `TupleLayoutTests.SpecExampleTheConstructsAroundAWrappedTuple` and one added row; `WrapByWidthListTests.SpecExampleATupleTypeStays`, renamed `…IsNotBroken`; `IndexerParameterListJoinTests.SpecificationExampleLineBreakInsideAParameterThatThePhaseJoins…`.
- Formatter, member or row removed because its gap is now joined: the function-pointer local and the row `Parameter list of a function-pointer type` in `TypePartJoinTests`; the row `Calling convention` in `OpeningBracketSpacingTests`.
- `NestedListInParameterAlignmentTests`: seven tests of a wrapped tuple type without a comment deleted, since no such output exists any more and `TupleTypeLayoutTests` states the joined one. `WrappedTupleTypeInTypeArgument…` and `NestedWrappedTupleTypes…` now use a comment that keeps the wrap.
- `ZeroWidthTokenLineStartTests`: `ClosingBracketBehindOmittedArraySize…` (its comment variant exists) and `SeparatorBehindOmittedArraySize…` (a comment there is refused) deleted; the array-creation and second-rank tests now use a comment and are renamed.
- RH5401 `VerifyFixIsWithheldWhenPropertyStaysOnSeveralLines`: spec members `Typed` and `Wrapped` added.
- RH5419: `VerifyLineBreakBetweenThisAndTheOpeningBracketIsNotReported` deleted, as the opposite now holds (`WrappedHeadTests`); the last member of `VerifySpecificationExampleOfReportedAndUnreportedIndexers` and the tuple member of `…OfParametersThatSpanLinesWithholdTheFix` dropped; the tuple and `int[⏎]` parameters added to `…ThatTheFormatterJoinsDoesNotWithholdTheFix`; Fix All now also corrects the tuple indexer in `VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines`.

Left as they are: `UnsupportedDeclarationTypeCommentTests`, which already pins the refusal of a comment in a declaration's tuple type, rank specifier, and function-pointer type.

### Not covered, and why

- The brackets of `new[⏎]` and `stackalloc[⏎]`: no requirement covers them; the lead has the follow-up candidate.
- Cost of the head check: no token of a head spans lines, so comparing the lines of its first and last token decides it without a walk. A walk per token would also be linear.
- A node-level target inside a tuple type that holds a commented function-pointer type: no caller in the repository formats such a target.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~TupleLayoutTests|FullyQualifiedName~TupleTypeLayoutTests|FullyQualifiedName~FunctionPointerAndArrayBracketJoinTests|FullyQualifiedName~TypePartJoinTests|FullyQualifiedName~WrapByWidthListTests|FullyQualifiedName~IndexerParameterListJoinTests|FullyQualifiedName~OpeningBracketSpacingTests|FullyQualifiedName~NestedListInParameterAlignmentTests|FullyQualifiedName~ZeroWidthTokenLineStartTests|FullyQualifiedName~ReihitsuFormatterNodeJoinedConstructTests|FullyQualifiedName~ReihitsuFormatterLayoutOnlyModeTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5401|FullyQualifiedName~RH5408|FullyQualifiedName~RH5419|FullyQualifiedName~VerifyFixJoinsATupleTypeInAParameter|FullyQualifiedName~VerifyFixKeepsAWrappedTupleType"
scripts/test.sh --project architecture
```

Results now: formatter 116 failed, 387 passed; analyzer (both issues) 212 failed, 446 passed; architecture 367 passed, requirement coverage included.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2124

### Tests

All in RH5408 `WrappedHeadTests` (new) unless another class is named.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyWrappedHeadWithTriviaIsReportedWithoutAFix`, 16 heads, LF and CRLF, also for RH5401 and RH5419 | RH5408-003/-005, RH5401-001/-004, RH5419-001/-004, SHARED-JOIN-003 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyModifierWrittenInAConditionalGroupIsReportedWithoutAFix`, three classes | same | same | fails |
| Specification examples: head; line break next to a wrapped value; fix of the head; fix around the value; refused initializer; comment or directive in the head | RH5408-001 to -005, SHARED-FIX-010 | `Verify`, one fix per diagnostic, `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixJoinsTheGapsAroundAWrappedValue` | RH5408-001/-005: around `=` and in front of `;` | same | fails |
| `VerifyAccessorListInFrontOfAWrappedValueIsJoinedAsTheFormatterJoinsIt`, 12 kinds of value | RH5408-002/-005 | `VerifyCodeFixMatchesFormatter` | fails |
| `VerifyFixKeepsDisabledTextInsideTheValue` | RH5408-003/-005 | one fix per diagnostic | fails |
| `VerifyFixAllLeavesThePropertyWithACommentInItsHead` | RH5408-005, Fix All next to a withheld fix | `Verify`, one iteration | fails |
| `VerifyPropertyOnTheLineOfAWrappedValueIsNotReported`, `VerifyPropertyWhoseOnlyLineBreaksAreInsideTheValue…`, `VerifyCommentOutsideTheHeadAndTheValue…` | RH5408-002/-003, over-reporting | `Verify` | pass (guards) |
| RH5408 `FormatterTests.VerifyFormatterPutsADeclarationOnOneLineAroundAWrappedValue` | RH5408-002/-003, SHARED-DIAG-010 | `VerifyFormatter` | fails |

### Existing tests changed or deleted

- RH5408 `AnalyzerTests`, expectation turned from silent to reported: `VerifyWrappedSignatureAutoPropertyIsNotFlagged` is now `VerifyAutoPropertyWithAWrappedTypeArgumentListIsDetectedAndFixed`; `VerifyAutoPropertyWithMultiLineInitializerIsNotFlagged` is now `…IsDetectedAndFixed`; `VerifyMultiLineInitializerValueWithTrailingCommentIsNotReported` is now `…IsReportedWithoutAFix`. `VerifyCommentThatBlocksTheJoin…` and `VerifyCommentBehindDeclaration…` take the current spec examples; the second is renamed. `VerifyPropertyThatIsNotSimpleOrCannotBeJoinedIsNotReported` loses its wrapped-head member and is renamed.
- Core `SyntaxNodeUtilitiesTests`: the four `CanJoinSignatureOntoAccessorListReturnsFalseFor…` tests that pin the one-line condition for the signature (`SignatureWrappedBehindModifier`, `…WithCrLf`, `SignatureWrappedBehindTypeWithoutModifiers`, `IndexerWithWrappedParameterList`) are deleted. The other 13 stay. They pin a helper that only RH5408 calls; if the implementation removes the helper, they go with it.

### Not covered, and why

- The comment refusals of the formatter itself: unchanged and already pinned, see the section above.

### Commands

The analyzer command above, and `scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests"` (119 passed).

### Follow-up candidates

_None._
