Role: test implementer
Commit: 6e0dca9
Verdict: not reproduced

## Tests

New class `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexListElementJudgedAsThePhaseLeavesItTests.cs`, plus one test added to `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5307IndexerBracketedArgumentsShouldBeSingleLinedFormatterTests.cs`. Every formatter test uses `AssertRuleResult`, which checks the first pass, a second pass, and the phase-stability check, under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `IndexListWhoseLastElementSpansLinesOnlyByAChainLinkIsJoinedInOnePass` (reproduction, the issue's exact input and indentation) | FMT-BREAK-014, FMT-PIPE-004; FC-034, FC-010, FC-017 | `AssertRuleResult` | pass (fails at 1bdd5c1, see *Scenarios*) |
| `SpecExampleElementIsJudgedAsThePhaseLeavesIt` (the new example block: `x`, `z`, `w`, `u`, `t`, `v`) | FMT-BREAK-014 | `AssertRuleResult` | pass |
| `EveryIndexListParentIsJoinedInOnePassWhenALaterElementSpansLinesOnlyByAChainLink` (`c?[…]`, `d![…]`, `e[int⏎.MinValue,⏎int⏎.MaxValue]`, `new E { [1,⏎int⏎.MaxValue] = 1 }`) | FMT-BREAK-014; FC-016, FC-027 (parents) | `AssertRuleResult` | pass |
| `NestedIndexListWhoseLastElementSpansLinesOnlyByAChainLinkIsJoinedInOnePass` (index list in a later element of an index list; index list in an argument) | FMT-BREAK-014; FC-027 (nesting), FC-033 (sibling shape) | `AssertRuleResult` | pass |
| `BlankLineInFrontOfAJoinedChainLinkLeavesTheIndexListOnOneLine` | FMT-BREAK-014; FC-033 (trivia the example omitted) | `AssertRuleResult` | pass |
| `BlockCommentInFrontOfAChainLinkKeepsTheIndexListWrapped` (`int /* c */⏎.MaxValue`) | FMT-BREAK-014; FC-019, FC-021 | `AssertRuleResult` | pass |
| `EndOfLineCommentInFrontOfAChainLinkKeepsTheIndexListWrapped` (`int // c⏎.MaxValue`) | FMT-BREAK-014; FC-019, FC-021 | `AssertRuleResult` | pass |
| `PragmaDirectiveInFrontOfAChainLinkKeepsTheIndexListWrapped` | FMT-BREAK-014; FC-005, FC-019, FC-020 | `AssertRuleResult` | pass |
| `BlockCommentInsideAOneLineElementKeepsTheIndexListWrapped` (`m[1,⏎int /* c */ .MaxValue]`, comment on one line with the tokens) | FMT-BREAK-014; FC-003, FC-019 | `AssertRuleResult` | pass |
| `InitializerWrittenOntoSeveralLinesKeepsTheIndexListWrapped` (object and collection initializer in a one-line element) | FMT-BREAK-014; FC-003 | `AssertRuleResult` | pass |
| `WrittenLineBreakBehindALambdaAttributeListKeepsTheIndexListWrapped` (`this[[A]⏎(int x) => x,⏎1]`) | FMT-BREAK-014; FC-003 (written vs. kept side of the exception) | `AssertRuleResult` | pass |
| `LineBreakWrittenBehindALambdaAttributeListOfAJoinedElementLeavesTheIndexListJoined` (`this[[A] (int x) =>⏎x,⏎1]`) | FMT-BREAK-014; FC-003 (exception in a multi-line element) | `AssertRuleResult` | pass |
| `RH5307…FormatterTests.VerifyFormatterJoinsIndexerArgumentsWhoseLastArgumentSpansLinesOnlyByAChainLink` (issue shape in a `return`; RH5307 does not report it, formatter joins it, output analyzer-clean) | FMT-BREAK-014, RH5307-002; FC-013, FC-033 (counterpart surface) | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source, fixedSource)` | pass |

The expected values come from the FMT-BREAK-014 text and example, FMT-BREAK-001 for the comment and directive cases, and the spec example's "a comment between the brackets keeps the list as written". The columns of the lines the list keeps were read from the unchanged code and checked against the indentation of the neighbouring index-list tests (`MemberAccessInsideListElementTests`). No production code was changed in this run, so FC-035 does not apply. `BlockCommentInsideAOneLineElementKeepsTheIndexListWrapped` also pins `int /* c */.MaxValue`: the horizontal-spacing phase drops the space between the comment and the `.`.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Issue input, `IndexListWhoseLastElementSpansLinesOnlyByAChainLinkIsJoinedInOnePass` at 6e0dca9 | LF, CRLF | formatter, whole document | not reproduced | observed = expected: `var x = m[1, int.MaxValue];` in pass 1, second pass unchanged |
| Same test copied into a worktree at 1bdd5c1 (parent of 0bbb05c) | LF (first failing assertion) | formatter | reproduced there | observed `m[1,⏎                  int.MaxValue]` in pass 1, expected `m[1, int.MaxValue]`: the issue's own difference. At 1bdd5c1 four more of the new tests fail on the same difference: the spec example (`x`), parents, blank line, and nesting. The other seven pass |
| Issue shape, RH5307 analyzer + formatter | LF, CRLF | analyzer counterpart | not reproduced | no RH5307 diagnostic before or after; formatter joins in one pass |
| Sibling shapes: other parents, nesting one level deeper, blank line in the gap, comments and directive in the gap | LF, CRLF | formatter | not reproduced | all as specified |
| Code-fix path | — | — | not applicable | the issue names no fix, and RH5307 does not report the input (RH5307-002), so no RH5307 fix is offered for it |

## Not covered, and why

- Existing tests that assert an output the spec diff changes: none. The amendment in 90fb8fc is a clarification, and every case it names keeps today's output. Values the spec text names that existing tests already pin, so this run adds no test for them:
  - FMT-BREAK-047, `this[x⏎+= 1,⏎y]`: `AssignmentInsideArgumentListTests` (around line 256).
  - FMT-BREAK-059, `this[Bar(1⏎),⏎2]`: `ArgumentListClosingParenthesisJoinTests` (around line 444).
  - Lambda attribute in a one-line element: `ListElementAttributeLayoutSinglePassTests.IndexerLambdaAttributeOpeningLineKeepsCollapsedList` and `IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass`. Both are left unchanged.
  - Chain wrap in the first element, for all three parents: `MemberAccessInsideListElementTests.ChangeExampleIndexListsAreJoinedInOnePass`, `ConditionalElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass`, and `ImplicitElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass`.
  - Comments and a directive between index elements: `BlockCommentEndingTheLineBetweenIndexElementsKeepsTheListApart`, `EndOfLineCommentBetweenIndexElementsKeepsTheListApart`, and `PragmaDirectiveBetweenIndexElementsKeepsTheListApart`.
  - Angle-bracket lists: `WrappedAngleBracketListTests`. They hold only types and have no chain links.
- *Matrices for every change*: none applies. The run changes no code fix and no phase, removes no token, and picks no element by position.
- FC-028 (detached-node vs. document entry point): not covered. No production change. The judgment sits inside `LineBreakListRewriter`, which every entry point reaches through the same pipeline. `ReihitsuFormatterDetachedRootTests.ConditionalElementAccessArgumentListTargetGetsItsArgumentsCollapsed` pins the index-list join through a node-level target.
- FC-007, FC-008, FC-009, FC-018, FC-030 (code fixes) and FC-036: no code fix or rename is involved.
- FC-038 to FC-043: no shape is declared unsupported.
- FC-006, FC-022 to FC-026, FC-029: no rewrite that changes tokens or literals is involved.
- FC-031, FC-032, FC-037: these concern implementation and evidence of a code change, and this run has none.
- FC-011, FC-012: no loop or neighboring-phase change. The second-pass and phase-stability checks of `AssertRuleResult` would expose either.
- `/** */` in the chain gap: not added. The `/* */` and `//` cases cover the comment side. The documentation-mode axis matters only for declaration ownership, which this gap does not have.
- FC-014: no new rule.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.IndexListElementJudgedAsThePhaseLeavesItTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatter.Formatting.RH5307IndexerBracketedArgumentsShouldBeSingleLinedFormatterTests"
```

Results at 6e0dca9 plus these tests: 12 of 12 formatter tests passed, and 6 of 6 RH5307 formatter tests passed.

## Follow-up candidates

_None._

