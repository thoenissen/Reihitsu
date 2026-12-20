Role: test implementer
Commit: 324b0c3
Verdict: #1559: tests written; #1550: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the examples and condition sentences of FMT-SPACE-042, FMT-SPACE-024, and RH6003-005, and from the code-fix examples in the two change docs. Where a fixture also holds layout that no requirement of this run decides (blank lines between switch sections, the lambda's block columns, the local function's lines behind `L: [Obsolete]`, the blank line another phase writes between `G:` and a comment on its own line), I took that layout from `scripts/format.sh` output on the unchanged code at the commit above. Every red test below differs from that output only in the gaps this run specifies (checked line by line in the failure diffs).

## thoenissen/Reihitsu#1559

### Tests

New file `tests/Reihitsu.Formatter.Test/Regression/Spacing/LabelColonSpacingTests.cs` (class `LabelColonSpacingTests`, helper `AssertRuleResult`: two passes, LF and CRLF, phase-stability check):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleLabelColonGetsOneSpaceInFrontOfTheStatementOnItsLine` | FMT-SPACE-042 | `AssertRuleResult` | red: `case 1:;`, `n > 9:;`, `case 3:/* c */;`, `/* d */;`, `L:;`, `J:M(x)`, `I:if`, `G:/* c */M(x)`, `D:C:;` |
| `EmptyStatementBehindEverySwitchLabelKindGetsOneSpace` (`case`, two spaces, tab, `default`, pattern label, pattern with `when`) | FMT-SPACE-042, FMT-SPACE-004 | `AssertRuleResult` | red: every `X:;` stays tight |
| `SpacedEmptyStatementBehindASwitchLabelIsKept` | FMT-SPACE-042 | `AssertRuleResult` (no expected) | red: the space is removed today |
| `EmptyStatementBehindALabeledStatementGetsOneSpace` (none, two spaces, tab, one space) | FMT-SPACE-042, FMT-SPACE-004 | `AssertRuleResult` | red |
| `StatementOfEveryKindBehindALabeledStatementGetsOneSpace` (`++x`, deconstruction, `@o`, numeric, string, interpolated literal, `lock`, invocation tight / two spaces / tab, `return`, declaration, `[Obsolete]` local function) | FMT-SPACE-042 | `AssertRuleResult` | red: tight forms kept |
| `StackedLabeledStatementsGetOneSpaceBehindEachColon` (`D:C:;`, `B:A:M(x);`) | FMT-SPACE-042 | `AssertRuleResult` | red |
| `LabeledStatementInASwitchSectionGetsOneSpace` (`case 3: L: ; break;`) | FMT-SPACE-042 | `AssertRuleResult` | red: `L:;` |
| `LabeledStatementInALambdaBodyGetsOneSpace` | FMT-SPACE-042 | `AssertRuleResult` | red: `P:M(x);` |
| `LabeledTopLevelStatementGetsOneSpace` (`L:i++;`, `K:  ;`) | FMT-SPACE-042 | `AssertRuleResult` | red |
| `StatementOnTheNextLineBehindALabelsColonKeepsItsLine` (`case 1:⏎;`, `H:⏎M(x)`, `K:⏎;`, `/* c */` on its own line, `#pragma` pair, `#if` with disabled text, `D:// c`, `B: // c`) | FMT-SPACE-042 | `AssertRuleResult` | green (other side of "written on one line"; FC-019, FC-020, FC-021) |
| `DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` (`J:/** e */;` → `J:⏎⏎/** e */;`) | FMT-SPACE-042 | `AssertRuleResult` | green (the bullet's "a gap in which another phase puts the comment on a line of its own") |
| `BlockBehindALabeledStatementsColonGetsItsOwnLine` (`F:{ M(x); }`) | FMT-SPACE-042 | `AssertRuleResult` | green (block side of the line condition) |
| `CommentTheColonCarriesGetsOneSpaceOnEachSide` (`case 1:/* c */;`, `case 2:  /* c */  ;`, `G:/* c */M(x)`, `F:  /* c */  M(x)`, `E: /* c */M(x)`, `D:/* c */ M(x)`) | FMT-SPACE-042, FMT-SPACE-013 | `AssertRuleResult` | red |
| `CommentWithOneSpaceOnEachSideIsKept` (`case 1: /* c */ ;`, `D: /* c */ M(x);`) | FMT-SPACE-042 | `AssertRuleResult` (no expected) | red: today `case 1: /* c */;` |
| `DocumentationCommentTheEmptyStatementCarriesGetsOneSpaceOnEachSide` (`case 2:/** d */;`, `case 3:  /** d */  ;`) | FMT-SPACE-042, FMT-SPACE-014 | `AssertRuleResult` | red |
| `TwoCommentsInTheGapGetOneSpaceAroundEach` (`default:  /* c */  /* d */;`, `G:/* a *//* b */M(x);`) | FMT-SPACE-042 | `AssertRuleResult` | red |
| `MultiLineCommentInTheGapGetsOneSpaceOnEachSide` (`G:/* a⏎  b */M(x);`) | FMT-SPACE-042 | `AssertRuleResult` | red |
| `SemicolonThatDoesNotFollowALabelsColonGetsNoSpace` (`K: M(x) ;`, `M(x); ;`, `while (x > 0) ;`) | FMT-SPACE-004 | `AssertRuleResult` | green (other side of the exception) |

Changed existing test:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SwitchSectionLineStartTests.EmptyFirstStatementBehindStackedLabelsStaysOnTheLabelsLine` (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionLineStartTests.cs`): expected `case 3:; break;` → `case 3: ; break;`; tags unchanged (FMT-BREAK-034, FMT-BREAK-035) | FMT-BREAK-034, FMT-BREAK-035 | `AssertRuleResult` | red |

Analyzer, `tests/Reihitsu.Analyzer.Test/Formatting/RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests.cs` (`Verify`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpaceBetweenALabelsColonAndAnEmptyStatementIsNotReported` (the first RH6003-005 example) | RH6003-005 | `Verify` | red: 5 diagnostics |
| `VerifySpaceBehindACaseLabelInFrontOfAnEmptyStatementIsNotReported` | RH6003-005 | `Verify` | red: 1 |
| `VerifySpaceBehindAPatternLabelInFrontOfAnEmptyStatementIsNotReported` | RH6003-005 | `Verify` | red: 1 |
| `VerifyTabBehindADefaultLabelInFrontOfAnEmptyStatementIsNotReported` | RH6003-005 | `Verify` | red: 1 |
| `VerifySpacesBehindALabeledStatementsColonInFrontOfAnEmptyStatementAreNotReportedCarriageReturnLineFeed` | RH6003-005 | `Verify` (CRLF) | red: 1 |
| `VerifyWhitespaceAroundACommentBehindALabelsColonInFrontOfAnEmptyStatementIsNotReported` (`case 2: /** d */ ;`, `L: /* c */  ;`) | RH6003-005 | `Verify` | red: 2 |
| `VerifySemicolonThatDoesNotEndAnEmptyStatementBehindALabelsColonIsReported` (the second RH6003-005 example) | RH6003-001, RH6003-005 | `Verify` | green |
| `VerifySemicolonOfAStatementBehindALabelIsReportedAndFixed` (`L: M(x) ;` → `L: M(x);`) | RH6003-001, RH6003-005 | `Verify(source, fixed, …)` | green |

Analyzer ↔ formatter parity (FC-013), `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH6003SemicolonsMustBeSpacedCorrectlyFormatterTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpaceBehindALabelsColonInFrontOfAnEmptyStatementStaysAnalyzerClean` (`case 1:;`, `default:/* c */;`, `L:;`) | FMT-SPACE-042, RH6003-005 | `VerifyFormatter(source, fixedSource)` | red: formatter output differs |
| `VerifyFormatterFixesTheSemicolonOfAStatementBehindALabel` (`L:Method(x) ;` → `L: Method(x);`) | FMT-SPACE-042 | `VerifyFormatter(source, fixedSource, diagnostics)` | red: `L:Method(x);` |

Code-fix path (FC-028, FC-007), `tests/Reihitsu.Analyzer.Test/Formatting/RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixWritesTheSpaceBehindALabelsColonInTheBody` (DataRow LF, CRLF; the change doc's RH5417 example) | FMT-SPACE-042 | `Verify(source, fixed, …)` | red: `L:M(x);` |

### Not covered, and why

- **Colons that end no label** (named argument, conditional expression): pinned by `NameColonSpacingTests` (`M(b:b, …)`, `N(name:1)`) and `ConditionalOperatorSpacingTests` (`b ? 1:2`). No new test.
- **Next switch label behind a label's colon** (`case 1: case 2:;`): the line break is pinned by the FMT-BREAK-034 tests, and the gap behind the last label is pinned by the updated `EmptyFirstStatementBehindStackedLabelsStaysOnTheLabelsLine`.
- **Switch braced once a section is multi-line** (FMT-SWITCH-001 boundary): existing FMT-SWITCH-001 tests pin the bracing. Every fixture here keeps all sections on one line, so it reaches the gap.
- **Parents of the labeled statement**: a block, a switch section, a lambda body, and a global statement are all covered. An embedded statement cannot be labeled (CS1023), so no other parent compiles.
- **Trivia in a gap**: `/* */` and `/** */` on one line and on their own line, `#if` with disabled text, a `#pragma` pair, and `//` are covered. A directive cannot stand on the label's line.
- **Both sides of a removed token**: nothing is removed.
- **RH6003 code fix / Fix All**: the fix is never offered for the excepted gap once it is not reported. The existing `GetFixAllScenario` is unchanged and still covers Fix All.
- **RH5403**: the change doc names RH5417 as its example. RH5403 formats through the same formatter, so I did not add a second fix test. This is not a call-site proof, so the auditor may want one.
- **FC-022/023/024/025/026/036/045/046, FC-038–043, matrices for ordering, anchor columns, tab width, converted types**: they cannot be reached. The change decides one same-line gap by two tokens and adds no rewrite, rename, type read, walk, unsupported shape, or column computation.
- **Second-pass idempotency and CRLF**: every formatter test checks them through `AssertRuleResult`. The analyzer parity tests check both endings through `VerifyFormatter`.

### Follow-up candidates

_None new._ `DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` pins `J:⏎⏎/** e */;`, the output of the register candidate in `00-lead.md` (`/** */` behind a goto label's colon). If that candidate is ever implemented, this test's expected value changes with it.

## thoenissen/Reihitsu#1550

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HorizontalSpacingRequirementTests.RefTypeOfADeclarationGetsOneSpaceInFrontOfATupleType` (new; the third FMT-SPACE-024 example) | FMT-SPACE-024 | `AssertRuleResult` | red |
| `HorizontalSpacingRequirementTests.ModifiersInFrontOfTypesAndRefExpressionsGetOneSpaceBehind` (changed: expected local `ref (int, int) r`, summary updated) | FMT-SPACE-024 | `AssertRuleResult` | red |
| `PrefixKeywordSpacingTests.RefTypesOfDeclarationsGetOneSpaceInFrontOfATupleType` (renamed from `RefTypesOfDeclarationsKeepTheirGap`. It used to assert that the input was kept and now has a spaced expected value. The already-spaced `_h` and `u` are kept) | FMT-SPACE-024 | `AssertRuleResult` | red |
| `PrefixKeywordSpacingTests.RefTypesOfInterfaceMembersAndExplicitImplementationsGetOneSpaceInFrontOfATupleType` (new; skeptic row 6) | FMT-SPACE-024 | `AssertRuleResult` | red |
| `PrefixKeywordSpacingTests.RefTypesBuiltOnATupleTypeAndInEveryStatementGetOneSpaceInFrontOfTheTupleType` (new; `ref readonly(int, int)[]`, a `for` initializer, a switch-section local, `ref(int, int)?`, plus the boundaries `ref int k` and `ref List<(int, int)> l`, which stay; rows 7, 8, 10) | FMT-SPACE-024 | `AssertRuleResult` | red |
| `PrefixKeywordSpacingTests.RefTypesOfTopLevelLocalsGetOneSpaceInFrontOfATupleType` (new; row 7) | FMT-SPACE-024 | `AssertRuleResult` | red |
| `PrefixKeywordSpacingTests.JoinedRefTypeOfAFieldAndAForEachVariableGetsOneSpaceInFrontOfATupleType` (new; `ref readonly⏎(int, int) _g;`, `foreach (ref⏎(int, int) e …)`; row 9) | FMT-SPACE-024, FMT-BREAK-066 | `AssertRuleResult` | red: joined tight |
| `ModifierTupleTypeSpacingTests.TupleTypeThatDoesNotStandBehindAModifierKeepsItsGap` (changed: it asserted that the input was kept and now expects `public ref (int, int) M()` and `public ref readonly (int, int) N()`. The test summary and the class summary are rewritten because they described the old gap (FC-031). FMT-SPACE-024 tag added) | FMT-SPACE-038, FMT-SPACE-024 | `AssertRuleResult` | red |
| `DeclarationKeywordJoinTests.KeywordGapsJoinBehindModifiersInLoopVariablesAndInFrontOfATupleType` (changed: expected `ref readonly (int, int) M()`) | FMT-BREAK-066 | `AssertRuleResult` | red |
| `DeclarationKeywordJoinTests.RefKeywordJoinsATupleTypeWithOneSpace` (renamed from `RefKeywordJoinsATupleTypeWithoutASpace`. Expected `ref (int, int) r`, the summary is rewritten (FC-031), and the FMT-SPACE-024 tag is added) | FMT-BREAK-066, FMT-SPACE-024 | `AssertRuleResult` | red |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixWritesTheSpaceBehindTheRefOfARefReturnTypeInFrontOfATupleType` (new; DataRow LF, CRLF; the change doc's RH3202 example; row 12) | FMT-SPACE-024 | `Verify(source, fixed, …)` | red: `ref(int, int) M()` |

### Not covered, and why

- **Lambda return type and function-pointer parameter** (row 11): pinned by `PrefixKeywordSpacingTests` lines 865–884 and 999–1017, unchanged and green.
- **`ref int r` / `ref readonly int M()`** (row 10): the new statement test holds `ref int k`. FMT-SPACE-038 and FMT-BREAK-066 tests also pin a word behind `ref`.
- **Trivia in the gap**: a comment, directive, or disabled text inside a `ref` type is refused by FMT-UNSUP-024, which this run does not change. Its existing tests stand.
- **Pointer type built on the tuple type** (`ref (int, int)* p`): the spec states that "what the tuple type is built into does not matter". The array and nullable forms are tested, and a pointer is the same `(` as the type's first token. I gave it no separate test.
- **`scoped`**: covered by the third example (`scoped ref (int, int) q`).
- **FC-004/019/020/021, FC-038–043, and the other matrices**: they cannot be reached. The change widens one spacing decision on a gap that FMT-UNSUP-024 keeps free of trivia.

### Follow-up candidates

_None._

## Whole run

- Compile checks of new fixtures (`scripts/compile-fixture.sh`): the statement kinds behind labels, the next-line and directive fixture, and the ref-type interface, statement, and joined fixtures all compile. The top-level fixtures fail only with CS8805 (the fixture compiler builds a library). Formatter tests only parse them.
- `scripts/test.sh --project formatter` (filter below): before the last fix of my own expected value, 26 failed and 133 passed. After it, `LabelColonSpacingTests` alone gives 14 failed and 4 passed. Every red test fails only in the specified gaps, and the 4 green ones are the other sides of the conditions.
- `scripts/test.sh --project analyzer` (filter below): 12 failed, 297 passed. Every failure is a diagnostic RH6003-005 removes or a fix or formatter output that lacks the specified space.
- `scripts/test.sh --project architecture`: 331 passed. FMT-SPACE-042 and RH6003-005 are now covered by tagged tests.
- `scripts/format.sh` was run over every changed test file.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~LabelColonSpacingTests|FullyQualifiedName~PrefixKeywordSpacingTests|FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~ModifierTupleTypeSpacingTests|FullyQualifiedName~DeclarationKeywordJoinTests|FullyQualifiedName~SwitchSectionLineStartTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6003SemicolonsMustBeSpacedCorrectly|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests|FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log scripts/test.sh --project architecture
```
