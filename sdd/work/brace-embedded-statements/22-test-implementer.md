Role: test implementer
Commit: 9c0f57f (tests and handover committed on top)
Verdict: tests written

The tests follow FMT-STRUCT-003 and FMT-PIPE-024 as rewritten for batches 6 and 7 and decisions 14 to 16. 22 cases are red on the branch, all because of braces the rule now refuses. The rule's fact about the statement in front reaches no code fix (*No code fix reaches one fact*), and one visible output is not decided by a spec (*Undecided output*). The prompt carried no intended fix or hoped-for verdict.

## Tests

`D` = `Regression/Structural/EmbeddedStatementConditionalDirectiveTests` (29 tests; replaces `EmbeddedStatementUncompiledCodeTests`), `N` = `Unit/ReihitsuFormatterNodeBraceTests`, `S` = `Unit/StructuralTransforms/StructuralTransformSeparatorTests`, all in `Reihitsu.Formatter.Test`; `R` = `Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineConditionalDirectiveTests` (renamed from `…DisabledTextTests`). *AR* = `AssertRuleResult` (exact text, LF and CRLF, second pass, phase stability). Every `D` test is tagged FMT-STRUCT-003. Red = fails now; green = a guard that has to stay green.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| D.`BodyBehindADirectiveStaysUnbracedAndBodyInFrontOfOneIsBraced` (spec example, directive in front) | FMT-STRUCT-003 (FC-003) | AR | green |
| D.`BodyBehindAHeaderWithAConditionalDirectiveStaysUnbraced` (spec example, both sides: `if`, `else`, `do`, `#pragma`) | FMT-STRUCT-003, FMT-BREAK-073 (FC-003) | AR | red |
| D.`EmptyBodyWhoseHeaderIsPartOfACallInAnotherBuildStaysUnbraced` (spec example) | FMT-STRUCT-003 (FC-044) | AR | red |
| D.`BodyOfEveryOtherOwnerBehindAHeaderWithAConditionalDirectiveStaysUnbraced`, `ConditionalDirectiveBehindTheFirstTokenOfTheHeaderCountsWithoutTheIfOfItsGroup` (the `lock` / cast shape), `BodiesNextToABodyBehindSuchAHeaderAreDecidedOnTheirOwn` (`else if`, nested) | FMT-STRUCT-003 (FC-016, FC-001) | AR | red |
| D.`BodyWithAConditionalDirectiveInsideStaysUnbraced` (spec example, `#pragma` as the other side) | FMT-STRUCT-003 (FC-003) | AR | red |
| D.`BodyOfAnElseAndOfADoWithAConditionalDirectiveInsideStaysUnbraced`, `ConditionalDirectiveInsideTheBracesOfAnExpressionInTheBodyKeepsItUnbraced` | FMT-STRUCT-003 (FC-016) | AR | red |
| D.`BodyWhoseEndMovesWithAConditionalHeaderOrElseStaysUnbraced` (finding 3: a, b, the `if` owner), `BodyWhoseBracesCloseInAnotherBuildStaysUnbraced` (d), `CompiledGroupBehindABodyWithAnElseBehindItKeepsTheBodyUnbraced` (c) | FMT-STRUCT-003 (FC-044) | AR | red |
| D.`BodyThatEndsInAnIfOrATryStaysUnbracedInFrontOfAnIfDirective` (spec example; finding 1) | FMT-STRUCT-003 (FC-003) | AR | red |
| D.`BodyThatEndsInNeitherStatementIsBracedInFrontOfAnIfDirective` (spec example, other side), `BodyThatHoldsAnIfInFrontOfItsLastTokenIsBraced` | FMT-STRUCT-003 (FC-003) | AR | green |
| D.`BodyOfEveryOtherOwnerThatEndsInAnIfOrATryStaysUnbracedInFrontOfAnIfDirective` (`else` included), `BodyCountsAsEndingInAnIfBelowOtherStatements`, `IfOnTheLineOfAnIfInFrontOfAnUncompiledElseKeepsItsLine` (finding 1, change doc item 9) | FMT-STRUCT-003 (FC-016) | AR | green |
| D.`OnlyAnIfDirectiveDirectlyBehindTheBodyKeepsItUnbraced` (behind a `#pragma`, empty group; other side: `#pragma` alone, a statement between) | FMT-STRUCT-003 (FC-003) | AR | red |
| D.`BodyInAGroupThatStartsInFrontOfItsOwnerCountsOnlyAFurtherGroup` (spec example), `LaterBranchesOfTheGroupThatHoldsTheBodyDoNotCount` (loop and `else`, nested `#if`), `BodyOfATopLevelStatementStaysUnbracedInFrontOfAnIfDirectiveAtTheEndOfTheFile` | FMT-STRUCT-003 (FC-001, FC-003) | AR | green |
| D.`SemicolonOfAWhileThatCanBeTheFooterOfADoStaysUnbraced`, `SemicolonOfEveryWhileInARowOfFootersStaysUnbraced` (spec examples; finding 3: e) | FMT-STRUCT-003 (FC-003, FC-044) | AR | red |
| D.`ConditionalDirectiveAnywhereInTheStatementInFrontOfTheWhileCounts`, `SemicolonOfATopLevelWhileThatCanBeTheFooterOfADoStaysUnbraced` | FMT-STRUCT-003 (FC-001) | AR | red |
| D.`SemicolonOfAWhileIsBracedWhereTheStatementInFrontHasNoConditionalDirective`, `SemicolonOfAWhileIsBracedWhereNoStatementEndsDirectlyInFront`, `SemicolonOfTheFirstTopLevelStatementIsBracedBehindAUsingDirective` | FMT-STRUCT-003 (FC-003) | AR | green |
| R.`FixKeepsTheBodiesInFrontOfACompiledGroupBehindTheStatementUnbraced` (LF, CRLF; no disabled text behind the target) | FMT-STRUCT-003, FMT-PIPE-024 (FC-028) | `VerifyCodeFixWithEndOfLine` | red |
| R.`FixKeepsTheBodiesInFrontOfDisabledTextBehindTheStatementUnbraced` (moved from `RH5403…AnalyzerTests`), `FixBracesTheBodiesOfAStatementInOneBranchOfAGroupThatStartsInFrontOfIt` | FMT-STRUCT-003, FMT-PIPE-024 (FC-003, FC-028) | `VerifyCodeFixWithEndOfLine` | green |
| R.`FixAllCorrectsEveryDiagnostic` (inherited), scenario follows the changed first test | SHARED-FIX-001, SHARED-FIX-002 | `GetFixAllScenario` | green |
| N.`WhileTargetKeepsItsSemicolonUnbracedBehindAStatementWithAConditionalDirective` (statement in front; row of `while`); the same node through `FormatNode` is braced | FMT-PIPE-024, FMT-STRUCT-003 (FC-028) | `AssertFormatsTarget` | red |
| N.`WhileTargetGetsItsSemicolonBracedBehindAStatementWithoutAConditionalDirective`, `LoopTargetGetsItsBodyBracedInFrontOfAnIfDirectiveNestedInALaterBranch` | FMT-PIPE-024, FMT-STRUCT-003 (FC-003) | `AssertFormatsTarget` | green |
| S.`InnerInsertedCloseBraceInFrontOfAnIfDirectiveIsFollowedByALineBreakWhereTheOuterBodyStaysUnbraced` (disabled and compiled) | FMT-STRUCT-003, FMT-STRUCT-026 | phase output | red for *compiled* |
| S.`NestedInsertedCloseBracesInFrontOfADirectiveBreakOnlyBehindTheOuterBrace` (now a `#pragma`) | FMT-STRUCT-026 | phase output | green |

The one finding of `19-spec-checker.md` is closed: every test method of `R` carries FMT-PIPE-024.

### Existing tests changed or removed

- Searched: a scratch copy with the rule ran every formatter, analyzer, and CLI test class with an `#if` in it (10,708, 15,370, and 145 tests). Eleven formatter tests failed, no analyzer and no CLI test. They are seven of the old `Uncompiled` class, `S.NestedInsertedCloseBraces…`, and the ones in the next line.
- Removed because a spec example in `D` replaces them: `DirectivePreservationTests.ControlFlowBraceInsertionBracesABodyThatHoldsAConditionalGroupWhollyInsideIt`, `EmbeddedStatementBraceTests.LoopBodiesNextToDirectivesAreBracedOnlyWhereTheGroupAllowsIt` and `LoopBodyInWhichAGroupOfTheHeaderEndsIsNotBraced`.
- Removed as duplicates of the header tests in `D`: `EmbeddedStatementBraceTests.IfBodyInWhichAGroupOfTheConditionEndsIsNotBraced`, `EmbeddedStatementLineBreakTests.BodyInWhichAGroupOfTheHeaderEndsStartsItsOwnLine`.
- Removed with their condition, from the old `Uncompiled` class: every test of a `;` or `}` in disabled text, of a comment or literal in it, of inner braces that hide it, and of a compiled group that did not count.
- Renamed and reworded only: two tests in `EmbeddedStatementLineBreakTests`.

### Where the expected values come from

Spec examples are copied from the file; the others were written by hand from the requirements. As a check on the layout, a scratch copy of the branch with the rule, outside the repository, passes every test here. Differences made me correct fixtures of my own on blank lines and on a `for` header over several lines; no difference concerned a brace. The inputs and outputs of `D` compile with and without `X`, except that the tool cannot compile top-level programs and `unsafe` code.

## No code fix reaches one fact

*Statement in front with a conditional directive* is read only when the root's first token is the `while` of a `while (…) ;`. RH5403 is the only fix that passes a statement of that kind, and it needs a block of the statement's own on one line, which `while (…) ;` does not have; a block in the condition's lambda is not reported (run with `scripts/apply-fix.sh`). I read the target of every other `FormatNodeInDocument` call: members, local functions, fields, labels, and expressions. So the `N` tests use the public entry point `FormatNodeInDocumentAsync`. The fact *Followed by an `#if`* is tested through RH5403.

## Undecided output

A blank line the author wrote between an unbraced body and a directive behind it is lost when the body gets braces; the blank line is written behind the directive instead. With braces already written, it stays.

```csharp
        while (a) F();

#if X
        F();
#endif
        F();
```

```csharp
        while (a)
        {
            F();
        }
#if X
        F();
#endif

        F();
```

`main` does this for `if` today; for the seven statements this run introduces it. FMT-BLANK-005 asks for the blank line behind the directive, but I found no requirement for the removal of the one above it. No test pins it; the fixtures avoid the shape. It needs the lead's decision.

## Not covered, and why

- `fixed` and `lock` for the condition behind the body, and `await foreach` and `await using`: each visitor override calls `BraceBody`, which calls `CanWrap` (`rg "BraceBody\(|CanWrap\("`).
- An `#elif` alone in a header or a body: an `#if` or an `#endif` of its group always stands there too.
- The two facts for a context: a context a fix passes neither ends in an unbraced body nor starts with a `while`.
- A `do` in the label of a switch section: that build cannot compile (`21a-spec-author.md`).
- A directive in front of an `else` body, and a group that ends behind the body of an `if` or `else`: pinned by `DirectivePreservationTests`. An inner body behind a directive and a group that ends between header and body: pinned by `EmbeddedStatementBraceTests`.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-038 to FC-043, FC-045: as in `16-test-implementer.md`.

## Commands

Prefix as in `squad/README.md` (timing log).

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~EmbeddedStatement|FullyQualifiedName~StructuralTransformSeparator|FullyQualifiedName~DirectivePreservation|FullyQualifiedName~ReihitsuFormatterNodeBraceTests"`: 20 of 163 fail.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403"`: 2 of 282 fail, the two rows of the red `R` test.
- `scripts/test.sh --project architecture`: 368 passed.

## Follow-up candidates

- Only if the lead does not decide *Undecided output* in this run: the lost blank line. It damages no code, comment, or directive; corpus not searched.
