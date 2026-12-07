Role: test implementer
Commit: 025fb83
Verdict: #2060: tests written; #2061: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue bodies' `Cause` sections are suspected causes, and I ignored them. The expected values come from FMT-BREAK-061, FMT-BREAK-014, FMT-BREAK-022, FMT-BREAK-046, and the change doc. Where a line is not changed by the run (an indexer's getter, alignment columns of a list that stays wrapped), it comes from today's unchanged formatter (`scripts/format.sh` on head 025fb83).

## thoenissen/Reihitsu#2060

### Tests

All formatter tests use `AssertRuleResult`, which checks LF and CRLF, a second pass, and per-phase stability. All code-fix tests use `VerifyCodeFixWithEndOfLine` with `[DataRow("\n")]` and `[DataRow("\r\n")]`. That helper checks the diagnostic, applies the fix once and re-analyzes, and compares the exact text with line endings.

File `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/MemberAccessInsideListElementTests.cs` (new; abbreviated `MAILE` below):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MAILE.SpecExampleMemberAccessJoinedInsideOneArgumentLeavesListOnOneLine` | FMT-BREAK-061 | `AssertRuleResult` | Fail (`M(e.B,⏎y)`) |
| `MAILE.SpecExampleParameterListAndAttributeArgumentListAreJudgedAlike` | FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.SpecExampleRemainingLineBreakKeepsListOneArgumentPerLine` | FMT-BREAK-061 | `AssertRuleResult` | Pass (other side) |
| `MAILE.ChangeExampleIndexListsAreJoinedInOnePass` | FMT-BREAK-014, FMT-BREAK-061 | `AssertRuleResult` | Fail (first pass `e[e.B,⏎y]`) |
| `MAILE.ElementAccessSplitInsideLinkOperatorIsJoinedInOnePass` | FMT-BREAK-014, FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.ConditionalElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass` | FMT-BREAK-014, FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.ImplicitElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass` | FMT-BREAK-014, FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.ImplicitElementAccessSplitInsideLinkOperatorIsJoinedInOnePass` | FMT-BREAK-014, FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.IndexListSplitOnlyInsideMemberAccessIsJoined` | FMT-BREAK-014 | `AssertRuleResult` | Pass |
| `MAILE.BlockCommentEndingTheLineBetweenIndexElementsKeepsTheListApart` | FMT-BREAK-014; FC-019, FC-021 | `AssertRuleResult` | Pass (other side) |
| `MAILE.EndOfLineCommentBetweenIndexElementsKeepsTheListApart` | FMT-BREAK-014; FC-021 | `AssertRuleResult` | Pass (other side) |
| `MAILE.PragmaDirectiveBetweenIndexElementsKeepsTheListApart` | FMT-BREAK-014; FC-019, FC-020 | `AssertRuleResult` | Pass (other side) |
| `MAILE.BlockCommentOnTheCommaLineOfAnIndexListLeavesItOnOneLine` | FMT-BREAK-014; FC-019 | `AssertRuleResult` | Pass |
| `MAILE.AssignmentWithValueWrappedInFrontOfFirstLinkLeavesListOnOneLine` | FMT-BREAK-061 (issue input `M(x =⏎e⏎.B, y)`) | `AssertRuleResult` | Fail |
| `MAILE.MemberBindingSplitBehindDotLeavesListOnOneLine` | FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.NullForgivingLinkWrappedAtItsOperatorLeavesListOnOneLine` | FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.BlankLineInTheJoinedGapLeavesListOnOneLine` | FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.ChainOfMemberAccessesWrappedInFrontOfFirstLinkLeavesListOnOneLine` | FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.ChainWithOneCallWrappedInFrontOfFirstLinkLeavesListOnOneLine` | FMT-BREAK-061; FC-001 | `AssertRuleResult` | Fail |
| `MAILE.ChainSplitBehindFirstDotLeavesListOnOneLine` | FMT-BREAK-061; FC-001 | `AssertRuleResult` | Fail |
| `MAILE.ChainWhoseLaterCallTheLayoutWrapsKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-001, FC-003 | `AssertRuleResult` | Pass (other side) |
| `MAILE.LaterLinkTheAuthorWrappedKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-003 | `AssertRuleResult` | Pass (other side) |
| `MAILE.LaterLinkSplitInsideItsOperatorKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-003 | `AssertRuleResult` | Pass (other side) |
| `MAILE.MemberAccessSplitInBothArgumentsLeavesListOnOneLine` | FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.MemberAccessSplitInNamedArgumentLeavesListOnOneLine` | FMT-BREAK-061 | `AssertRuleResult` | Fail |
| `MAILE.MemberAccessSplitInInterpolationHoleLeavesListOnOneLine` | FMT-BREAK-061; FC-027 | `AssertRuleResult` | Fail |
| `MAILE.MemberAccessSplitInsideElementAccessIndexLeavesListOnOneLine` | FMT-BREAK-061; FC-027 | `AssertRuleResult` | Fail |
| `MAILE.MemberAccessSplitInsideParenthesesLeavesListOnOneLine` | FMT-BREAK-061; FC-027 | `AssertRuleResult` | Fail |
| `MAILE.MemberAccessSplitInsideOneLineArrayInitializerLeavesListOnOneLine` | FMT-BREAK-061; FC-027 | `AssertRuleResult` | Fail |
| `MAILE.ArrayInitializerSpanningLinesKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-003 | `AssertRuleResult` | Pass (other side) |
| `MAILE.MemberAccessSplitInQueryClauseLeavesListOnOneLine` | FMT-BREAK-061; FC-027 | `AssertRuleResult` | Fail |
| `MAILE.MemberAccessAndClosingParenthesisJoinedInNestedCallLeaveListOnOneLine` | FMT-BREAK-061, FMT-BREAK-059 | `AssertRuleResult` | Fail |
| `MAILE.MemberAccessSplitInsideNestedListOfTwoArgumentsLeavesBothListsOnOneLine` | FMT-BREAK-061; FC-027 | `AssertRuleResult` | Fail (both levels wrapped) |
| `MAILE.SwitchExpressionAroundMemberAccessKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-003 | `AssertRuleResult` | Pass (other side) |
| `MAILE.CommaStartingALineKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-003 | `AssertRuleResult` | Pass (other side) |
| `MAILE.BlockCommentInFrontOfSecondArgumentLeavesListOnOneLine` | FMT-BREAK-061; FC-019 | `AssertRuleResult` | Fail (`/* c */⏎y`) |
| `MAILE.EndOfLineCommentBehindStatementLeavesListOnOneLine` | FMT-BREAK-061; FC-021 | `AssertRuleResult` | Fail |
| `MAILE.EndOfLineCommentBehindCommaKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-021 | `AssertRuleResult` | Pass (other side) |
| `MAILE.BlockCommentOnTheFirstLinkLineKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-019 | `AssertRuleResult` | Pass (other side) |
| `MAILE.BlockCommentEndingTheRootLineKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-019, FC-021 | `AssertRuleResult` | Pass (other side) |
| `MAILE.DocumentationBlockCommentEndingTheRootLineKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-019 | `AssertRuleResult` | Pass (other side) |
| `MAILE.PragmaDirectiveInFrontOfFirstLinkKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-005, FC-020 | `AssertRuleResult` | Pass (other side) |
| `MAILE.DisabledTextInFrontOfFirstLinkKeepsListOneArgumentPerLine` | FMT-BREAK-061; FC-005, FC-020 | `AssertRuleResult` | Pass (other side) |
| `MAILE.BaseConstructorInitializerWithSplitMemberAccessIsOneLine` | FMT-BREAK-061; FC-016 | `AssertRuleResult` | Fail |
| `MAILE.ThisConstructorInitializerWithWrappedFirstLinkIsOneLine` | FMT-BREAK-061; FC-016 | `AssertRuleResult` | Fail |
| `MAILE.PrimaryConstructorBaseTypeWithSplitMemberAccessIsOneLine` | FMT-BREAK-061; FC-016 | `AssertRuleResult` | Fail |
| `MAILE.ImplicitObjectCreationWithSplitMemberAccessIsOneLine` | FMT-BREAK-061; FC-016 | `AssertRuleResult` | Fail |
| `MAILE.ConstructorLocalFunctionAndLambdaParameterListsWithWrappedDefaultValueAreOneLine` | FMT-BREAK-061; FC-016 | `AssertRuleResult` | Fail |
| `MAILE.PrimaryConstructorAndDelegateParameterListsWithWrappedDefaultValueAreOneLine` | FMT-BREAK-061; FC-016 | `AssertRuleResult` | Fail |
| `MAILE.AttributeArgumentListWithSplitMemberAccessNextToNamedArgumentIsOneLine` | FMT-BREAK-061; FC-016 | `AssertRuleResult` | Fail |
| `MAILE.LineBreakBetweenParametersOrAttributeArgumentsKeepsOneElementPerLine` | FMT-BREAK-061; FC-003 | `AssertRuleResult` | Pass (other side) |
| `RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.VerifyFixLeavesTheListOnOneLineWhenTheFirstArgumentSplitAMemberAccess` (LF, CRLF) | FMT-BREAK-061; FC-028 | `VerifyCodeFixWithEndOfLine` | Fail (`M(e.B,⏎y)`) |
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyFixLeavesTheArgumentListOfTheValueOnOneLineWhenAnArgumentSplitAMemberAccess` (LF, CRLF) | FMT-BREAK-061; FC-028 | `VerifyCodeFixWithEndOfLine` | Fail |
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixLeavesTheArgumentListInABranchOnOneLineWhenAnArgumentSplitAMemberAccess` (LF, CRLF) | FMT-BREAK-061; FC-028 | `VerifyCodeFixWithEndOfLine` | Fail |
| `RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixLeavesTheArgumentListOfAnElementOnOneLineWhenAnArgumentSplitAMemberAccess` (LF, CRLF) | FMT-BREAK-061; FC-028 | `VerifyCodeFixWithEndOfLine` | Fail |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixLeavesTheArgumentListOfTheReturnedExpressionOnOneLineWhenAnArgumentSplitAMemberAccess` (LF, CRLF) | FMT-BREAK-061; FC-028 | `VerifyCodeFixWithEndOfLine` | Fail |

I watched every failing test fail for the right reason:
- **Formatter tests.** For each of the 32 failing tests, I parsed the failure's expected and actual texts. Once every `,⏎<indent>` is replaced by `, `, the two are identical: the only difference is the list wrap the change removes. The one exception is `BlockCommentInFrontOfSecondArgumentLeavesListOnOneLine`, whose wrap stands behind `/* c */` instead of behind the comma.
- **Index-list tests.** They fail on the first-pass output (`e[e.B,⏎y]`), which is the change doc's *Before*.
- **Code-fix tests.** In all ten rows, the diagnostic markup matched and the test failed in the code-fix comparison. The diff is only `M(e.B,⏎<indent>y)` against `M(e.B, y)`.

`InMethod` declares the indexer's getter as `get => a;`, the form today's formatter writes. I also wrote the change-doc test's *expected* getter that way, because the formatter converts the block-bodied getter of the change doc's input. That conversion is decided by an unchanged requirement and is not in the change doc's *Before*/*After*, which show only the statement lines. The change-doc test's input is verbatim.

### Existing tests whose asserted output the change alters

None found. I searched with `rg -U --pcre2` over `tests/` for these shapes:
- a list element split behind a dot and followed by a comma (`[(\[,]\s*[\w.!?]+[?!]?\.\s*\r?\n\s*\w+(\(\))?,\s`);
- a list element split in front of a link (`[(\[]\s*\w+[!?]?\s*\r?\n\s*[?!]?\.[^\n]*,`, `\(\s*\w+[!?]?\s*(//[^\n]*)?\r?\n\s*[?!]?\.\w`);
- a split ending a line behind `(`, `[`, or `,`.

The hits:
- `LineBreakRequirementTests.SpecExampleCollectionWrappedOnlyAtAJoinedGapKeepsOneElementPerLine` (`[e.⏎B, y]`): unchanged, by FMT-BREAK-022.
- `ConstraintClauseLineBreakTests` (`System.⏎IDisposable`): a constraint list, not an FMT-BREAK-012 list.
- `NameSeparatorJoinTests`, `ChainSplitMemberNameRejoinTests` (`typeof(System.⏎`, `nameof(C.⏎`): single-argument lists.
- `ChainGapJoinTests.ChainInsideArgumentOfOuterChainIsJoinedOnItsOwn`, `MethodChainAlignmentTests.WrappedFirstChainDotInsideArgumentCollapsesOntoChainRoot`: single-argument lists.
- `IndexerParameterListJoinTests` (`nameof(System⏎.String)`): FMT-BREAK-058, already one line.

A one-element list has no line between elements, so these lists stay as asserted. The same goes for the existing code-fix tests: neither the skeptic nor I found one that pins `M(e.B,⏎y)`. The implementer's full analyzer and formatter runs remain the backstop.

### Not covered, and why

- **Pinned already, so no new test.**
  - `M(e⏎.B, y)`, `M(e⏎?.B ?? 0, y)`, `M(x = e.⏎B, y)`, `M(e.⏎B, y)`, the lambda, nested-call, conditional-branch, and object-creation owners: the FMT-BREAK-061 example 1 test.
  - `M(e.⏎B,⏎y)` and `M(e // c⏎.B, y)`: the example 3 test.
  - The indexer parameter list `int this[int a = K⏎.V, int b = 0]`: FMT-BREAK-058, pinned by `IndexerParameterListJoinTests` (which already counts the chain joins).
  - A comment, directive, or disabled text *behind a dot* or *inside a link operator*: refused by the precheck, FMT-UNSUP-015 and FMT-UNSUP-016. Those requirements' own tests pin it, and no gap the join removes can hold trivia.
- **`/** */` on its own line in front of the first link** (`M(e⏎/** c */ .B, y)`). The `/** */` cell of *Trivia in a gap* is covered with the comment ending the root's line (`DocumentationBlockCommentEndingTheRootLineKeepsListOneArgumentPerLine`). The own-line form inserts a blank line today, which decision 10 dropped as a rare class (RH5038). Pinning it would assert a disputed output.
- **The FMT-BREAK-027 parameter-attribute join** (`void P([A]⏎int a, int b)`). The change doc says this change does not decide it. It is the lead's follow-up candidate 1, so I wrote no test.
- **Detached `FormatNode` (FC-028).** The five fixes whose results change all reach the formatter through `FormatNodeInDocumentAsync` or `FormatNodeInDocumentWithContextAsync`, checked with `rg -n "ReihitsuFormatter\.Format\w+" src/Reihitsu.Analyzer.CodeFixes`. The callers of detached `FormatNode` are RH5401 and RH5419. A probe `int P => M(e.⏎B, y);` gives `no-diagnostic` for RH5401 under `scripts/apply-fix.sh`, so no caller reaches a detached format of this shape (`sdd/policy.md`, *Supported inputs*).
- **RH5112.** Its fix already writes `M(e.B, y)`, as the change doc and the skeptic state, and `scripts/apply-fix.sh RH5112` confirms it under LF and CRLF. Its output does not change, so it gets no new test.
- **Fix All (FC-008) and one-pass convergence of a changed fix (FC-007).** No code fix changes; the results change only through the formatter. Each code-fix test still re-analyzes after one fix through `Verify`, and each class's existing `GetFixAllScenario` stays in force.
- **Failure classes that cannot reach the change.**
  - FC-006 and FC-022 to FC-026: no token is added, removed, or renamed; only line breaks inside lists go.
  - FC-018, FC-036: no rename.
  - FC-029: no key/value layout.
  - FC-038 to FC-043: no shape is declared unsupported.
  - FC-011, FC-012: covered by the second pass and the per-phase stability check of `AssertRuleResult`.
  - FC-013, FC-014: RH5101, RH5102, RH5109, and RH5201 report neither layout (skeptic).
  - FC-031, FC-037: concern the implementation and comment-only changes, not tests.
  - *Both sides of a removed token*: no token is removed.
  - *Picking the last element*: no rule picks an element by position. The matrix's spirit is still covered with a split in the first argument, in the second (`M(e.⏎B, e⏎.B)`), and in a nested two-element list.
- **One test per arm rather than every combination.** The three join gaps (behind the dot, in front of the first link, inside the link operator) are each covered for argument lists, and for every index-list parent. Parameter and attribute lists get the in-front and behind-dot gaps through the spec examples. I give no static single-call-site proof that the remaining owner × gap combinations share one path. The implementer's design decides it, and the auditor should check it.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2061

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LineBreakRequirementTests.CollectionWrappedOnlyBehindTheDotOfAnInvokedMemberKeepsOneElementPerLine` (`int[] d = [x.⏎GetHashCode(), y]`) | FMT-BREAK-022 | `AssertRuleResult` | Pass (answer B, today's output) |
| `LineBreakRequirementTests.ArrayInitializerWrappedOnlyInFrontOfAnAssignmentOperatorStaysOnOneLine` (`var b = new[] { x⏎+= 1, y }`) | FMT-BREAK-046 | `AssertRuleResult` | Pass |

Both run under LF and CRLF, with a second pass.

### Not covered, and why

The issue's other four inputs are pinned already, all under LF and CRLF through `AssertRuleResult`. The skeptic's table, which I re-read in the files, shows where:
- `[x⏎+= 1, y]` and `[Id(out⏎var z), y]`: `LineBreakRequirementTests.SpecExampleCollectionWrappedOnlyAtAJoinedGapKeepsOneElementPerLine` (`[Ov(out⏎var z), y]`).
- `[new⏎E(), y]`: `LineBreakRequirementTests.CollectionWrappedOnlyAtFurtherJoinedGapsKeepsOneElementPerLine` (`[new⏎D(), null]`).
- `M([x⏎+= 1, y], y)`: `AssignmentInsideArgumentListTests.SpecExampleRemainingLineBreakKeepsListOneArgumentPerLine`.

The member-access sibling `M([e.⏎B, y], y)` is in the new FMT-BREAK-061 example 3 test.

### Follow-up candidates

_None._

## Whole run

- No production code was touched.
- `scripts/test.sh --project architecture`: 282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now passes, because FMT-BREAK-061 has tagged tests.
- The new formatter tests: 53 total, 32 failing and 21 passing on 025fb83, as tabled.
- The new code-fix tests: 10 cases, all failing, as tabled.
- I did not run the full analyzer and formatter suites, since only tests were added.
- `scripts/format.sh` leaves every changed test file unchanged.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~MemberAccessInsideListElementTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~CollectionWrappedOnlyBehindTheDotOfAnInvokedMember|FullyQualifiedName~ArrayInitializerWrappedOnlyInFrontOfAnAssignmentOperator"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~WhenTheFirstArgumentSplitAMemberAccess|FullyQualifiedName~WhenAnArgumentSplitAMemberAccess"
scripts/test.sh --project architecture
```
