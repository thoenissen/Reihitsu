Role: test implementer
Commit: bcf782f (production code as on `main`, `09564af0`)
Verdict: tests written

My prompt carried no intended fix, cause, or hoped-for verdict. No production code changed.

Counted in executed cases (one per `DataRow`): 33 red; 389 green in the same runs, among them 11 new cases (the other side of a condition, or what must stay) and 14 cases of the changed existing tests. Every existing test in the classes below that I did not change is green.

Red cases per project: Formatter 17, Analyzer 14, Core 2. Each fails on the difference between the old and the specified output or diagnostics, shown in the assertion message; none fails on a compile error or another part of the fixture.

## Tests

`D` = `tests/Reihitsu.Formatter.Test/Unit/DocumentationComments/`; `A` = `tests/Reihitsu.Analyzer.Test/Documentation/`; `F` = `tests/Reihitsu.Analyzer.Test/Formatter/Documentation/`. `AssertRuleResult` runs LF and CRLF and a second pass; the `…WithEndOfLine` helpers run once per line ending through a `DataRow`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `D/DocumentationSummaryElementNameTests` (new class) | | | |
| `OneLineElementsThatAreNoSummaryStayAsWritten` | FMT-DOC-008, SHARED-DOC-023 | `AssertRuleResult` | red |
| `SummaryInNoNamespaceIsLaidOut` | FMT-DOC-008, SHARED-DOC-023 | `AssertRuleResult` | green (other side) |
| `ElementsOnSeveralLinesThatAreNoSummaryAreLaidOutLikeEveryOther` | FMT-DOC-008, FMT-DOC-009, SHARED-DOC-023 | `AssertRuleResult` | red |
| `TwoLineElementsInAnotherCasingAreLaidOutLikeEveryOther` | FMT-DOC-008, FMT-DOC-010, FMT-DOC-016 | `AssertRuleResult` | red |
| `UndeclaredPrefixAndNamespaceDeclaredOnAPrefixedElementCount` | FMT-DOC-008, SHARED-DOC-023 | `AssertRuleResult` | red |
| `InnermostDefaultNamespaceDecidesWhetherAnElementIsASummary` | FMT-DOC-008, SHARED-DOC-023 | `AssertRuleResult` | red |
| `NamespaceOnALaterLineOfTheStartTagCounts` | FMT-DOC-008, FMT-DOC-009, SHARED-DOC-023 | `AssertRuleResult` | red |
| `ElementInAnotherCasingInsideASummaryIsCollapsed` | FMT-DOC-008, FMT-DOC-009 | `AssertRuleResult` | red |
| `D/DocumentationInlineElementTests` | | | |
| `InlineElementsAtTheTopLevelKeepTheirLineBreaks` (changed: `<EM>` is now `<em>`, as in the spec) | FMT-DOC-017 | `AssertRuleResult` | green |
| `EveryInlineElementNameKeepsItsLineBreaks` (changed: rows `SEE`, `TypeParamRef` removed) | FMT-DOC-017 | `AssertRuleResult` | green |
| `InlineElementNameInAnotherCasingIsLaidOut` (3 rows, the 2 removed ones included) | FMT-DOC-017 | `AssertRuleResult` | red |
| `TagsInAnotherCasingAreLaidOut` | FMT-DOC-017, FMT-DOC-020 | `AssertRuleResult` | red |
| `ElementInADefaultNamespaceIsNoInlineElement` | FMT-DOC-017, SHARED-DOC-023 | `AssertRuleResult` | red |
| `NamespaceDeclaredOnTheElementItselfCounts` (element with an end tag, and of one tag) | FMT-DOC-017, FMT-DOC-020, SHARED-DOC-023 | `AssertRuleResult` | red |
| `EmptyDefaultNamespaceInsideANamespaceRestoresInlineAndCodeElements` | FMT-DOC-017, FMT-DOC-018, SHARED-DOC-023 | `AssertRuleResult` | green (other side) |
| `TagsInAnotherCasingCountLikeEveryOtherElement` | FMT-DOC-017, FMT-DOC-020 | `AssertRuleResult` | red |
| `D/DocumentationCodeElementTests` | | | |
| `SampleInsideACodeElementInAnotherCasingStaysAsWritten` | FMT-DOC-009, FMT-DOC-018 | `AssertRuleResult` | green (must stay) |
| `ElementInsideACodeElementInANamespaceIsLaidOut` | FMT-DOC-018, SHARED-DOC-023 | `AssertRuleResult` | red |
| `NamespaceCountsForACodeElementInAnyCasingAndFromAnElementAroundIt` | FMT-DOC-018, SHARED-DOC-023 | `AssertRuleResult` | red |
| `NamespaceInsideACodeElementKeepsTheSampleAsWritten` | FMT-DOC-018 | `AssertRuleResult` | green (must stay) |
| `D/DocumentationAdjacentElementTests.ElementBehindATagInAnotherCasingIsSeparatedLikeEveryOther` | FMT-DOC-008, FMT-DOC-017, FMT-DOC-020 | `AssertRuleResult` | red |
| `D/DocumentationElementNestingCostTests.DeeplyNestedElementsAreReadAtLinearCost` (new class, 4 rows) | FC-046 | time ratio | green (must stay) |
| `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/DocumentationCommentWithoutOwnEndTagTests.SummaryClosedByEndTagDifferingOnlyInCaseIsLeftAsWritten` (changed fixture, see below) | FMT-DOC-013 | `AssertRuleResult` | green |
| `tests/Reihitsu.Core.Test/DocumentationCommentUtilitiesTests.IsInlineElementDecidesByTheName`, rows `B` and `ParamRef` (changed to `false`) | FMT-DOC-017 | direct call | red (2) |
| `A/RH8305…AnalyzerTests` | | | |
| `VerifySpecificationExampleElementsThatAreNoSummaryAreNotReported` | RH8305-002, SHARED-DOC-023 | `Verify` | red |
| `VerifyTwoLineElementsThatAreNoSummaryAreNotReported` | RH8305-002, SHARED-DOC-023 | `Verify` | red |
| `VerifySpecificationExampleSummariesInNoNamespaceAreReportedAndFixed` (LF, CRLF) | RH8305-001, RH8305-002, RH8305-004, SHARED-DOC-023 | `VerifyEachCodeFixWithEndOfLine` | green (other side) |
| `VerifySpecificationExampleFixLaysOutANestedTagInAnotherCasing` (LF, CRLF) | RH8305-004 | `VerifyCodeFixWithEndOfLine` | red |
| `F/RH8305…FormatterTests.VerifyFormatterLeavesElementsThatAreNoSummaryUnchanged` | SHARED-DIAG-010, RH8305-002, SHARED-DOC-023 | `VerifyFormatter` | red |
| `A/RH8307…AnalyzerTests` | | | |
| `VerifyNoTopLevelInlineElementIsReported` (changed: `<B>` removed) | RH8307-002 | `Verify` | green |
| `VerifySpecificationExampleElementsThatAreNoInlineElementsAreReportedAndFixed` (LF, CRLF; two diagnostics) | RH8307-001, RH8307-002, RH8307-004, SHARED-DOC-023 | `VerifyEachCodeFixWithEndOfLine` | red |
| `VerifyTopLevelInlineElementInNoNamespaceIsNotReported` | RH8307-002, SHARED-DOC-023 | `Verify` | green (other side) |
| `VerifySpecificationExampleFixCollapsesElementsThatAreNoSummary` (LF, CRLF; three diagnostics) | RH8307-004, SHARED-DOC-023 | `VerifyEachCodeFixWithEndOfLine` | red |
| `VerifySpecificationExampleFixLaysOutNestedTagsInAnotherCasing` (LF, CRLF) | RH8307-004 | `VerifyCodeFixWithEndOfLine` | red |
| `VerifyFixLaysOutElementsInTheNamespaceOfTheReportedElement` (LF, CRLF) | RH8307-004, SHARED-DOC-023 | `VerifyCodeFixWithEndOfLine` | red |
| `F/RH8307…FormatterTests.VerifyFormatterLaysOutElementsThatAreNoDocumentationElements` | SHARED-DIAG-010, RH8307-001, SHARED-DOC-023 | `VerifyFormatter` | red |
| `A/RH8205…AnalyzerTests`: `ElementsWithAPrefixOrInANamespaceAreNotReported`, `ElementsInNoNamespaceAreReported`, `ElementsInTheNamespaceOfTheInnermostDeclarationAreNotReported`, `ElementsOutsideOfADefaultNamespaceAreReported` (tag added only) | SHARED-DOC-023, next to their existing tags | `Verify` | green (must stay) |

`scripts/test.sh --project architecture`: 368 passed. `EveryRequirementOfAnEnforcedSpecIsCovered`, red until now, passes with the SHARED-DOC-023 tags.

Notes:

- `SummaryClosedByEndTagDifferingOnlyInCaseIsLeftAsWritten` used `<Summary>S</summary>`. From this change on, a one-line `<Summary>` stays as written whatever its end tag is, so the test could no longer fail for the reason it names (FC-017). It now uses `<summary>S</Summary>`.
- Expected values come from the spec, the change doc, and the skeptic's fixture. For the combinations none of them shows, I derived the output from the requirements and confirmed it with `scripts/format.sh` on the same input with the names replaced by unknown ones.
- The cost test nests 4000 `<a>` or `<code>` elements, inside `<remarks xmlns="urn:x">` and inside `<remarks>`, and compares with 100 comments of 40. Ratio on today's code: 0.5 to 1.4; bound 4. To check that it can fail, I ran it in a throwaway worktree with a namespace check that reads the ancestors per `<a>`: ratio 24.9 in the namespace and 9.8 outside it. It therefore requires that the cost for these elements stays linear, as today. It runs in the default run (parallel, not in the `Cost` category).

## Not covered, and why

- `IsInlineElement` with a namespace, called directly: not pinned, because the signature may change with the owner of the namespace test (decision 7 of `00-lead.md`). The behavior is pinned through the formatter and RH8307.
- Every inline name in another casing: all names go through one comparison, `DocumentationCommentUtilities.IsInlineElement`; `EveryInlineElementNameKeepsItsLineBreaks` pins the list, three rows pin the casing.
- Prefix on an inline and on a `code` element in the formatter, `<CODE>` around `<code>`: pinned by `OtherElementsAreLaidOutWhereverTheyStand`, `ElementInsideAPrefixedCodeElementIsLaidOut`, `CodeElementInsideACodeElementStaysAsWritten`.
- SHARED-DOC-023, spec example: its five members are pinned by the four RH8205 tests tagged above.
- Skeptic's fixture member `D` for RH8307: content behind a start tag that spans lines is pinned as not reported by `VerifySpecificationExampleContentBesideTheEndOfAStartTagThatSpansLinesIsNotReported`; the names play no part in that check.
- Delimited comments and comments that document nothing: the change does not reach them; pinned by the existing FMT-DOC-003 and FMT-DOC-012 tests.
- Cost of RH8305 and RH8307: both judge top-level elements only, so no nesting is read per element. Their fixes and the phase share `DocumentationCommentFormattingPhase.BuildChanges`, which the cost test runs. RH8205 has its own cost tests (`RH8205…AnalysisCostTests`), which must stay green and are in the `Cost` category, outside the default run.
- Trivia in a gap, directives, Renamer, picked element, converted type, tabs, unsupported shapes: the change decides which elements are laid out, not how, and touches no such construct.
- Further existing tests with a changed output: a search of `tests/` for these names in another casing, a prefix, and `xmlns` found none beyond the ones changed above. `PartialMemberOpenDocumentationTests` and `PartialMemberInheritdocTests` hold such tags but run no formatter.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationSummaryElementNameTests|FullyQualifiedName~DocumentationInlineElementTests|FullyQualifiedName~DocumentationCodeElementTests|FullyQualifiedName~DocumentationAdjacentElementTests|FullyQualifiedName~DocumentationElementNestingCostTests|FullyQualifiedName~DocumentationCommentWithoutOwnEndTagTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8205|FullyQualifiedName~RH8305|FullyQualifiedName~RH8307"
scripts/test.sh --project core --filter "FullyQualifiedName~DocumentationCommentUtilitiesTests"
scripts/test.sh --project architecture
```

## Output questions

_None._

## Follow-up candidates

- Elements that are neither inline nor inside `<code>`, such as `<para>`, already cost the documentation-comment phase quadratic time in their nesting depth: 4000 nested `<para>` take 143 ms against 8 ms for 100 comments of 40. It damages no user code; no corpus hit. The method that reads the ancestors, `DocCommentElementNormalizer.IsInsideCodeElement`, is one this run changes.
