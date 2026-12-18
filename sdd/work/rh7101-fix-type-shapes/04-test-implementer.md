Role: test implementer
Commit: 80dbedc0
Verdict: tests written

My prompt named the issue, the slug, the lane, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

Expected values come from the spec examples and the change doc. Where a layout was not spelled out in the spec, I took it from RH7101-008's rule: the output is what `main` writes for the same input without the refused shape. I checked those layouts with `scripts/apply-fix.sh RH7101 /tmp/ti1835/ns` on 13 shape-free fixtures (gap cells, chain, directives, adjacency, two declarations on one line, extension block). All 26 runs gave `fixed`, and the field lines match the expected values below.

## Tests

The files:
- A = `tests/Reihitsu.Analyzer.Test/Formatting/RH7101DoNotCombineFieldsTypeShapeTests.cs` (new, `BatchCodeFixTestsBase`)
- B = `tests/Reihitsu.Analyzer.Test/Formatting/RH7101DoNotCombineFieldsCommentAndDirectiveTests.cs` (existing tests rewritten)
- C = `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterFieldSplitTests.cs`
- D = `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedSyntaxEntryPointTests.cs`

In the `Expected now` column, "fails" means the test was run on 80dbedc0 and failed for the reason given. For the code-fix tests that reason is that no fix is offered, so the output equals the input (`content of '/0/Test0.cs' did not match`, or `Exactly one fix must be offered`).

### New tests, analyzer (file A)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleCommentBehindABinaryOperatorInAMethodDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `SpecExampleCommentBehindABinaryOperatorInANestedTypeDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `SpecExampleConditionalGroupThatEndsInFrontOfAMethodWithARefusedCommentDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `SpecExampleMemberOnTheDeclarationsLineWithARefusedCommentWithholdsTheFix` (LF, CRLF) | RH7101-008, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | passes (boundary, unchanged) |
| `SpecExampleMemberOnALineOfItsOwnWithARefusedCommentDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `SpecExampleRefusedCommentAmongTheTypesOwnTokensWithholdsTheFix` (LF, CRLF) | RH7101-008 | `VerifyNoCodeFixIsOffered` | passes (boundary) |
| `RefusedShapeAmongTheTypesOwnTokensWithholdsTheFix` (rows: type attribute argument, primary-constructor parameter default, base-list argument) | RH7101-008 | `VerifyNoCodeFixIsOffered` | passes (boundary) |
| `RefusedShapeInAMemberOfEveryKindOnLinesOfItsOwnDoesNotWithholdTheFix` (rows: indexer, event with accessors, constructor, finalizer, operator, conversion operator, delegate, `#region` in a method, nested struct; each under LF and CRLF) | RH7101-008; FC-027 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `RefusedCommentInAMethodDoesNotWithholdTheFixInEveryTypeKind` (struct, record, record struct, interface) | RH7101-008; FC-027 | `Verify` | fails: no fix |
| `RefusedCommentInAnExtensionBlockDoesNotWithholdTheFixOfAStaticField` | RH7101-008; FC-027 | `Verify` | fails: no fix |
| `MethodWithARefusedCommentInATypeOnOneLineWithholdsTheFix` | RH7101-008; FC-003 | `VerifyNoCodeFixIsOffered` | passes (boundary) |
| `MemberWithARefusedCommentThatSharesTheDeclarationsLineWithholdsTheFix` (rows: `/* d */` in front, spanning comment in front, nothing behind, `/** d */` behind, spanning comment behind; each under LF and CRLF) | RH7101-008; FC-003, FC-019, FC-021 | `VerifyNoCodeFixIsOffered` | passes (boundary) |
| `DocumentationStyleCommentInFrontBehindAMemberWithARefusedCommentWithholdsTheFixInDocumentationModeNone` | RH7101-008; FC-040 | `VerifyNoCodeFixIsOffered` (mode `None`) | passes (boundary) |
| `LineCommentBehindAMemberWithARefusedCommentInFrontDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008; FC-003, FC-021 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `SingleLineDocumentationStyleCommentBehindTheDeclarationEndsItsLine` (`Parse`, `None`; LF and CRLF) | RH7101-008; FC-040 | `GetCodeFixActionsAsync` | fails: no action |
| `MemberWithARefusedCommentInAConditionalGroupBehindTheDeclarationDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008; FC-020 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `MethodWithARefusedCommentOnTheLineOfTheMemberInFrontDoesNotWithholdTheFix` (chain cell; LF, CRLF) | RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `DocumentationCommentOfAMemberWithARefusedCommentBehindTheDeclarationStaysWithItsMember` (`Parse`, `None`; LF and CRLF) | RH7101-008; documentation-comment ownership matrix, FC-040 | `GetCodeFixActionsAsync` | fails: no action |
| `DirectiveWhosePartnerStandsInFrontOfAMemberWithARefusedCommentDoesNotWithholdTheFix` (rows: `#else`/`#endif` in front of the member behind, `#endregion` in front of the member behind, `#region` in front of the member in front, `#pragma warning disable` in front of the member in front; each under LF and CRLF) | RH7101-008; FC-004, FC-020 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `CommentNextToAMethodWithARefusedCommentDoesNotWithholdTheFix` (rows: `// c` above the target, `// end` in front of `}`; LF and CRLF) | RH7101-008; FC-041 (new adjacency) | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `FixAllSplitsTwoDeclarationsOnOneLineInATypeWhoseMethodHoldsARefusedComment` (LF, CRLF) | RH7101-008, SHARED-FIX-002; FC-007, FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fails: no fix |
| `FixAllCorrectsEveryDiagnostic` and the other base-class checks (`GetFixAllScenario`: two declarations and a method with a refused comment) | FC-008 | `BatchCodeFixTestsBase` | `FixAllCorrectsEveryDiagnostic` fails: no fix |

### Existing tests rewritten (file B)

Each test below asserted a refusal that the change doc reverses. Each is renamed and now asserts the split. Rows whose shape stands in the declaration itself are split into a separate test that still withholds the fix.

| Test (old name → new name) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedInATypeThatHoldsACommentBetweenAMethodsReturnTypeAndItsName` → `CommentBetweenAMethodsReturnTypeAndItsNameDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `NoFixIsOfferedInATypeThatHoldsACommentInsideAPropertysType` → `CommentInsideAPropertysTypeDoesNotWithholdTheFix` | RH7101-008, SHARED-FIX-010 | `Verify` | fails: no fix |
| `NoFixIsOfferedInATypeThatHoldsACommentBehindAConditionalOperator` → `CommentBehindAConditionalOperatorInAMethodDoesNotWithholdTheFix` | RH7101-008, SHARED-FIX-010 | `Verify` | fails: no fix |
| `SpecExampleCommentBehindABinaryOperatorWithholdsTheFix` → `SpecExampleCommentBehindABinaryOperatorWithholdsOnlyTheFixOfItsDeclaration` (LF, CRLF; `_a, _b` stays marked) | RH7101-007, RH7101-008 | `Verify` with `MarkupMode.Allow`, plus a raw single fix of `_y` | fails: no fix |
| `CommentBehindABinaryOperatorElsewhereInTheTypeWithholdsTheFix` → `…DoesNotWithholdTheFix` (3 rows) | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| `SpecExampleCommentBehindTheArrowOfAnExpressionBodyWithholdsTheFix` → `…DoesNotWithholdTheFix` (LF, CRLF) | RH7101-007, RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `CommentBehindTheArrowOfAnExpressionBodyElsewhereInTheTypeWithholdsTheFix` → `…DoesNotWithholdTheFix` (3 rows) | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| its "local function in an initializer value" row → `CommentBehindTheArrowOfAnExpressionBodyInAnInitializerValueWithholdsTheFix` | RH7101-007 | `VerifyNoCodeFixIsOffered` | passes (unchanged) |
| `CommentOfAnotherRefusedShapeElsewhereInTheTypeWithholdsTheFix` → `…DoesNotWithholdTheFix` (2 rows) | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| `CommentInsideALinkOperatorElsewhereInTheTypeWithholdsTheFix` → `…DoesNotWithholdTheFix` (3 rows) | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| `CommentBetweenTheDotAndTheMemberNameElsewhereInTheTypeWithholdsTheFix` → `…DoesNotWithholdTheFix` (2 rows) | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| `SpecExampleCommentElsewhereInTheTypeWithholdsTheFix` → `SpecExampleCommentElsewhereInTheTypeDoesNotWithholdTheFix` (LF, CRLF) | RH7101-007, RH7101-008, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `CommentInANestedTypeWithholdsTheFixOfADeclarationOfTheOuterType` → `CommentInANestedTypeDoesNotWithholdTheFixOfADeclarationOfTheOuterType` | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| `FixAllSplitsOnlyTheDeclarationsOfTypesTheFormatterDoesNotRefuse` → `FixAllSplitsTheDeclarationOfATypeWhoseMethodHoldsARefusedShape` | RH7101-008, SHARED-FIX-002 | `Verify` | fails: no fix |
| `DocumentationStyleCommentsBehindTheTypesWithholdTheFixForEveryDeclarationOfTheType` → `DocumentationStyleCommentsBehindTheTypesWithholdOnlyTheFixesOfTheirDeclarations` (`_e, _f` split; the other two stay marked) | RH7101-007, RH7101-008, SHARED-FIX-010 | `Verify` with `MarkupMode.Allow` | fails: no fix |
| `CommentInOneDeclarationWithholdsTheFixForEveryDeclarationOfTheType` → `CommentInOneDeclarationWithholdsOnlyTheFixOfThatDeclaration` | RH7101-007, RH7101-008, SHARED-FIX-010 | `Verify` with `MarkupMode.Allow` | fails: no fix |
| `SpecExampleDirectiveInsideAnotherDeclarationOfTheTypeWithholdsTheFix` → `…DoesNotWithholdTheFix` (the RH7101-005 example; LF, CRLF) | RH7101-005, RH7101-008 | `Verify` with `MarkupMode.Allow`, plus a raw single fix of `_q` | fails: no fix |
| `DirectiveInANestedTypeWithholdsTheFixOfADeclarationOfTheOuterType` → `…DoesNotWithholdTheFix…` | RH7101-005, RH7101-008 | `Verify` with `MarkupMode.Allow` | fails: no fix |
| `FixAllSplitsTheDeclarationsBehindDirectivesAndLeavesTheTypeWithADirectiveInsideADeclaration` → `FixAllSplitsEveryDeclarationButTheOneWithADirectiveInside` | RH7101-005, RH7101-008, SHARED-FIX-002 | `Verify` with `MarkupMode.Allow` | fails: no fix |
| `CommentInFrontOfTheArrowOfAnExpressionBodyWithholdsTheFix` → `…DoesNotWithholdTheFix` (LF, CRLF) | RH7101-007, RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `CommentInFrontOfTheArrowOfAnExpressionBodyElsewhereInTheTypeWithholdsTheFix` → `…DoesNotWithholdTheFix` (3 rows) | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| its "local function in an initializer value" row → `CommentInFrontOfTheArrowOfAnExpressionBodyInAnInitializerValueWithholdsTheFix` | RH7101-007 | `VerifyNoCodeFixIsOffered` | passes (unchanged) |
| `CommentInFrontOfAnAttachedPartWithholdsTheFix` → `CommentInFrontOfAnAttachedPartElsewhereInTheTypeDoesNotWithholdTheFix` (method row, nested-type row) | RH7101-007, RH7101-008 | `Verify` | fails: no fix |
| its initializer row → `CommentInFrontOfAnAttachedPartInAnInitializerValueWithholdsTheFix` | RH7101-007 | `VerifyNoCodeFixIsOffered` | passes (unchanged) |
| `VerifyNoFixIsOfferedForAShapeTheFormatterRefusesInTheType` → `FixIsOfferedForAShapeTheFormatterRefusesInAMemberOnLinesOfItsOwn` (all 13 rows) | RH7101-007, RH7101-008, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | fails: no fix |
| `NoFixIsOfferedInATypeThatHoldsACommentInFrontOfTheOpeningBraceOfAnAccessorList` → `CommentInFrontOfTheOpeningBraceOfAnAccessorListDoesNotWithholdTheFix` (LF, CRLF) | RH7101-008, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | fails: no fix |

The rewritten tests no longer carry the tags FMT-UNSUP-017, FMT-UNSUP-024, and FMT-UNSUP-025, because they no longer verify those shapes. `scripts/test.sh --project architecture` still passes, so other tests cover them.

### New tests, formatter (files C and D)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| C `SpecExampleMethodWithARefusedCommentOnLinesOfItsOwnDoesNotRefuseTheInput` | FMT-PIPE-039 | `AssertNotRefused` + `AssertSplitsTarget` (LF, CRLF, second pass) | fails: `Unsupported` not null |
| C `SpecExampleConditionalGroupThatEndsInFrontOfAMemberLeftOutKeepsBothDirectives` | FMT-PIPE-039 | same | fails: `Unsupported` not null |
| C `SpecExampleMemberOnTheTargetsLineWithARefusedCommentRefusesTheInput` | FMT-PIPE-039 | `AssertRefused` (output unchanged, location of `/* c */` in the caller's tree) | passes (boundary) |
| C `SpecExampleMemberOnALineOfItsOwnWithARefusedCommentIsLeftOut` | FMT-PIPE-039 | `AssertNotRefused` + `AssertSplitsTarget` | fails: `Unsupported` not null |
| C `SpecExampleRefusedCommentAmongTheTypesOwnTokensRefusesTheInput` | FMT-PIPE-039 | `AssertRefused` | passes (boundary) |
| C `RefusedCommentInTheTargetBehindAMemberLeftOutIsReportedWhereItStands` | FMT-PIPE-039, FMT-UNSUP-001 | `AssertRefused` | passes (guards the location mapping once members are left out) |
| C `RefusedCommentInAMemberOnTheTargetsLineBehindAMemberLeftOutIsReportedWhereItStands` | FMT-PIPE-039, FMT-UNSUP-001 | `AssertRefused` | passes (as above) |
| C `TargetTheSplitDoesNotSplitIsFormattedWithTheWholeContext` (a field with one declarator) | FMT-PIPE-039; FC-003 | `AssertRefused` | passes (other side of the target condition) |
| C `FieldsWrittenBackDoNotDependOnWhatAMemberLeftOutHolds` (multi-line initializer in `#region`, method in another region, with and without the comment) | FMT-PIPE-039 | direct comparison of the two outputs | fails: with the comment, the document is returned unchanged |
| D `SpecExampleContextEntryPointSplitsACombinedFieldBesideTheRefusedMethod` (LF, CRLF) | FMT-UNSUP-002, FMT-PIPE-039 | `FormatNodeInDocumentWithContextAsync` | fails: `Unsupported` not null |
| D `SpecExampleFindUnsupportedSyntaxAnswersForATargetInItsContext` (LF, CRLF) | FMT-UNSUP-007 | `FindUnsupportedSyntax(target, context)` | does not compile: CS1501 |
| D `FindUnsupportedSyntaxForATargetInItsContextGivesTheAnswerOfTheContextEntryPoint` (rows: method on its own lines → null; nested type → null; member in front on the line; member behind on the line behind a member left out; target behind a member left out; the type's own tokens; a field the split does not split; a method target; each under LF and CRLF; checks the reason and span match the entry point's, and the location is in the caller's tree) | FMT-UNSUP-007, FMT-UNSUP-001; FC-043, FC-041 | `FindUnsupportedSyntax(target, context)` vs `FormatNodeInDocumentWithContextAsync` | does not compile: CS1501 |

**The new query form.** The two D tests call `ReihitsuFormatter.FindUnsupportedSyntax(target, context)`: two `SyntaxNode` arguments, the target first, then the context. This is the order FMT-UNSUP-007 names ("Given a target and a context") and the order of `FormatNodeInDocumentWithContextAsync`.
- Until that overload exists, `Reihitsu.Formatter.Test` fails to compile with exactly two errors: CS1501 at `UnsupportedSyntaxEntryPointTests.cs` lines 570 and 613.
- To check that nothing else is wrong, I temporarily replaced the two calls with a local stub that returns a single-node answer. With the stub, the formatter test project compiled, and `scripts/test.sh --project architecture` passed 302 of 302, including `EveryRequirementOfAnEnforcedSpecIsCovered`, now that RH7101-008 and FMT-PIPE-039 have tags.
- The stub is removed, and the committed file holds the real calls.

## Not covered, and why

- **FC-046 (cost).** No time-bounded test. The change makes the registration query and the pipeline input smaller than the whole type `main` walks. The skeptic left the cell for the auditor to confirm that the walk does not grow. A timed test sized to show a quadratic path would need an implementation to aim at.
- **FMT-PIPE-023 (wording only).** It states that the detached root is the reduced copy. No observable output other than the precheck answer tells the two roots apart, and the FMT-PIPE-039 and FMT-UNSUP-007 tests above pin that answer.
- **FMT-PIPE-029 (changed paragraph).** A combined field among the members that reach the phases is split in the root and not written back. This is already pinned by `ReihitsuFormatterFieldSplitTests.SecondOfTwoCombinedDeclarationsOnOneLineStartsTheNextLine` and `FirstOfTwoCombinedDeclarationsOnOneLineStartsTheOtherOnTheNextLine`, and by `RH7101DoNotCombineFieldsAnalyzerTests.FixAllSplitsTwoDeclarationsOnOneLine`. No new test.
- **Skeptic item 8 (no refused shape anywhere).** The existing RH7101 fix tests and `ReihitsuFormatterFieldSplitTests` pin today's output and are unchanged. On 80dbedc0 they pass: 196 of 288 RH7101 analyzer tests passed, and every failure is a new or rewritten offered-fix test.
- **Union.** No union cell. RH7101-001 does not list unions among the types it reports, and a union needs a preview language version.
- **`#pragma` directly in the gap behind the target.** Not a separate cell. The `#if !X` row covers "a directive ends its line", and the `#pragma` pair is covered as a partner across a member left out.
- **`/** d */` on one line in front of the target in `Parse` mode.** No new test. The target is then documented, and RH7101-006 withholds the fix whatever the neighbour holds. `RH7101DoNotCombineFieldsCommentAndDirectiveTests.DocumentationCommentInTheGapInFrontWithholdsTheFix` and the RH7101-006 spec example (`_p; /** X. */ private int _x, _y;`) pin this.
- **FC-018, FC-036 (naming), FC-022 and FC-023 (literals, identifiers), FC-025 (expression-bodied member kinds as the handled node), FC-029, FC-045, and the matrices "Both sides of a removed token", "Tokens that touch", "Picking the last element", "Converted type", "What stands in front of an anchor token", "A directive in the span an ordering fix moves", and "Tab width".** None applies. The change renames nothing, builds no node, picks no element by position, reads no type, computes no column, and moves no declaration. Expression-bodied members appear above only as holders of a refused shape.
- **FC-038, FC-039, FC-042 (declaring a shape unsupported).** None applies. The run declares no shape (maintainer answer batch 1, Q2: B).
- **FC-028 (`FormatNode` vs. document scope).** Not covered. `FormatNode` and `FormatNodeInDocumentAsync` are unchanged, and only the context entry point gets the reduced input.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7101DoNotCombineFieldsTypeShapeTests|FullyQualifiedName~RH7101DoNotCombineFieldsCommentAndDirectiveTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7101"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterFieldSplitTests|FullyQualifiedName~UnsupportedSyntaxEntryPointTests"
scripts/test.sh --project architecture
```

Observed on 80dbedc0:
- Analyzer, `RH7101` filter: 92 failed, 196 passed of 288. Every failure is an offered-fix expectation that is withheld today.
- Formatter, the two classes, with the pair-form calls stubbed: 5 failed, 67 passed of 72. The 5 are the FMT-PIPE-039 and FMT-UNSUP-002 tests that expect the input not to be refused.
- Formatter, as committed: does not compile (2 × CS1501), as stated above.

## Follow-up candidates

_None._

Memory: I used none and wrote none.
