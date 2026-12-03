Role: test implementer
Commit: 4df4c1f (tests written against spec commit 1651700)
Verdict: tests written

Repair round 1. This round covers the audit's finding #1 and decision 9/12 in `00-lead.md`: the changed RH3002-004, especially its second paragraph. Expected values come from the RH3002-004 text and its two new examples only. My prompt carried no intended fix or hoped-for verdict.

All tests are in one new class, `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests.cs` (2058 lines, below the 3000-line test limit). Each member stays below the 120-line RH2008 limit. `RH3002…AmbiguousShapeTests.cs` is already 3332 lines (3222 on main), so I added nothing to it. The class derives from `BatchCodeFixTestsBase`.

Every `Verify(source, fixedSource, …)` test also runs Fix All (document, project, solution). So each reported test below is also a Fix All test across its diagnostics in one document. Fix All for the not-reported side has its own test, `FixAllKeepsPairsThatALessThanAndALaterGreaterThanCouldJoin`. That fixture holds eight refused members (P1, P2, P4, P6, P11, receiver, P7, P8) next to three reportable pairs. It asserts that Fix All removes exactly those three pairs, and the verifier compiles the fixed text.

Result on head 4df4c1f: 38 tests, 29 fail, 9 pass. Every failure is an extra RH3002 diagnostic on a pair the new paragraph refuses. I checked each failure message: there are no compile errors and no harness errors.

## Tests

Requirement tags: R4 = `RH3002-004`; R2+R4 = `RH3002-002` and `RH3002-004`. "Fails now" means the head reports the refused pairs.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| OperandsOfLessThanAndGreaterThanInOneArgumentListAreNotReported (P1) | R4; FC-044 | `Verify(source)` | fails now |
| LeftOperandOfLessThanBeforeGreaterThanInOneArgumentListIsNotReported (P2) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInOneTupleAreNotReported (P4) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInOneBracketedArgumentListAreNotReported (P6) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInOneObjectCreationAreNotReported (P11) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanInAChainWithALaterGreaterThanAreNotReported (P5) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanFollowedByHatAreNotReported (`^`) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanFollowedByOpenBracketAreNotReported (`[`, collection expression into a user-defined `>`) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanFollowedByAmpersandAreNotReported (`&`, pointers, unsafe) | R4 | `Verify(source, ApplyAllowUnsafeToTestProject)` | fails now |
| ReceiversStartingOperandsOfLessThanAndGreaterThanAreNotReported (`(s).Length`) | R4 | `Verify(source)` | fails now |
| ConditionalAccessReceiverStartingOperandOfLessThanIsNotReported (`(s)?.Length`) | R4 | `Verify(source)` | fails now |
| OperandStartingABinaryOperandOfLessThanIsNotReported (`a < (b) + 1`: its `(` is the operand's first token) | R4 | `Verify(source)` | fails now |
| ParenthesizedOpeningArgumentNextToOperandOfGreaterThanIsNotReported (P7) | R4 | `Verify(source)` | fails now |
| ParenthesizedClosingArgumentNextToOperandOfLessThanIsNotReported (P8) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInOneAttributeArgumentListAreNotReported (P9) | R4 | `Verify(source)` | fails now |
| OperandOfLessThanNextToParenthesizedClosingAttributeArgumentIsNotReported (P10) | R4 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanWithACommentInFrontOfTheOpeningParenthesisAreNotReported | R4; FC-019 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanWithADirectiveInFrontOfTheOpeningParenthesisAreNotReported (`#pragma` between `>` and `(`) | R4; FC-019/FC-020 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanOnSeveralLinesAreNotReported | R4; FC-027 | `Verify(source)` | fails now |
| PairsThatALessThanAndALaterGreaterThanCouldJoinAreNotReported (the spec's not-reported example, verbatim) | R4 | `Verify(source)` | fails now |
| FirstOfTwoParenthesizedAttributeArgumentsJoiningIntoAGenericNameIsReportedAndFixed (P3) | R4 | `Verify` + Fix All | fails now: head also reports `(B > (Y + 1))` |
| OperandsOfLessThanAndGreaterThanFollowedByMinusAreReportedAndFixed (`-` is the other side of the token set) | R2+R4 | `Verify` + Fix All | passes |
| LeftOperandOfLessThanBeforeGreaterThanFollowedByIdentifierIsReportedAndFixed (`d` is the other side of the token set) | R2+R4 | `Verify` | passes |
| OperandsOfGreaterThanBeforeLessThanAreReportedAndFixed (`>` in front of `<`) | R2+R4 | `Verify` + Fix All | passes |
| OperandsOfLessThanInsideANestedArgumentListAndOfGreaterThanBehindItAreReportedAndFixed (`K(a < (b))`) | R2+R4 | `Verify` + Fix All | passes |
| OperandsOfLessThanAndOfGreaterThanInsideANestedArgumentListAreReportedAndFixed (`K((c) > …)`, the mirror) | R2+R4 | `Verify` + Fix All | passes |
| OperandsOfLessThanAndGreaterThanInTwoStatementsAreReportedAndFixed | R2+R4 | `Verify` + Fix All | passes |
| OperandsOfLessThanOrEqualAndGreaterThanOrEqualAreReportedAndFixed (`<=` and `>=` are not the operators the paragraph names) | R2+R4 | `Verify` + Fix All | passes |
| OperandOfLessThanBeforeTheClosingBracketOfATypeArgumentListIsReportedAndFixed (`N<int>(c)` is not a binary `>`) | R2+R4 | `Verify` | passes |
| OperandNotStartingABinaryOperandOfLessThanIsReportedAndFixed (`a < 1 + (b)`) | R2+R4 | `Verify` | fails now: head also reports `(c)` |
| ReceiverNotStartingABinaryOperandOfLessThanIsReportedAndFixed (`a < b + (s).Length`) | R2+R4 | `Verify` | fails now: head also reports `(c)` |
| PairInsideAKeptOperandOfLessThanIsReportedAndFixed (`a < ((b))`: only the inner pair) | R4 | `Verify` | fails now: head reports both pairs and `(c)` |
| KeptOperandsAreReportedOnceTheRightOperandOfGreaterThanIsFixed (`F(a < (b), (c) > (d))`; 3 incremental, 2 Fix All iterations) | R2+R4 | `Verify` with iteration counts | fails now: head reports all three in pass 1 |
| KeptOperandsOfAChainAreReportedOnceTheRightOperandOfGreaterThanIsFixed (`(u) < (v) > (w)`; 3 incremental, 2 Fix All iterations) | R2+R4 | `Verify` with iteration counts | fails now |
| PairsOutsideTheJoinedRangeAreReportedAndFixed (the spec's reported example and fixed text, verbatim; 9 diagnostics, 10 incremental, 2 Fix All iterations) | R2+R4 | `Verify` with iteration counts | fails now: head also reports `(B > (Y + 1))` |
| FixAllKeepsPairsThatALessThanAndALaterGreaterThanCouldJoin | R4; FC-008, FC-044 | `Verify` + Fix All | fails now: 17 diagnostics instead of 3 |
| FixAllCorrectsEveryDiagnostic (base `GetFixAllScenario`: `>`-before-`<` pair fixed, P1 line kept) | – (base) | batch base | fails now |
| ProviderMatchesBase (inherited) | – | batch base | passes |

## Not covered, and why

- **CRLF.** The new paragraph is a reporting condition. The code fix is unchanged, and RH3002 is not a layout rule. The existing VerifyEachCodeFixWithEndOfLine tests cover the fix's line endings.
- **Existing tests whose output changes:**
  - I searched every RH3002 test class for `<` and `>` operands in one list, chain, or tuple, using `grep "[<>].*[<>]"` over `tests/Reihitsu.Analyzer.Test/Clarity/RH3002*.cs`.
  - No existing test marks an operand pair as reported that the new paragraph refuses. The paragraph refuses the left or right operand of `<`, or the left operand of `>`, when `(`, `[`, `&`, or `^` follows the `>`. The near cases already in the suite stay reported, because each is a right operand of `>` or an argument-level pair:
    - GR `ParenthesesAroundOperandsJoiningArgumentsIntoGenericInvocationAreReportedOneAfterTheOther`: `(d)`.
    - GR `ParenthesesAroundOperandsOfAChainJoining…`: `(c)`.
    - AMB `(7)` cells and `ArgumentsThatWouldJoinIntoAGenericNameKeepTheSecondPair`.
    - AMB `({|#1:(_t)|}.G < A)`: the `>` is followed by `c`.
  - No existing test was changed.
- **Middle receiver arguments.** `F(a < b, (x).Length, (z).Length, c > (d + 1))` is outside this paragraph. It is the main safety-rail follow-up already in `00-lead.md`.
- **Failure classes that cannot reach the change:**
  - FC-010 to FC-014, FC-028, FC-029: no formatter.
  - FC-038 to FC-043: no unsupported shape.
  - FC-018, FC-036: no rename.
  - FC-024, FC-025: no member rewrite.
  - FC-022, FC-023: literal and identifier text pass through unchanged.
  - FC-004, FC-005, FC-021: the fix is unchanged. The guard's gap (between `>` and the token behind it) is covered by the comment, directive, and multi-line tests.
  - FC-026: no identical-token re-resolution in a refusal.
  - FC-037: no text-only claim.
- **Matrices.** *Trivia in a gap* applies to the guard's gap; the cells are the comment, `#pragma`, and line-break tests. I did not add an `#if` with disabled text between `>` and `(`, because the guard reads the next token, and disabled text is trivia like the `#pragma`. *Parents of the handled node*: the tests cover the invocation, object creation, element access, attribute, tuple, `var` initializer, and a chain. *Picking the last element* does not apply.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
```

`scripts/test.sh --project architecture`: 282 passed with the new class.

## Follow-up candidates

_None._ The middle-receiver main defect is already listed in `00-lead.md`.
