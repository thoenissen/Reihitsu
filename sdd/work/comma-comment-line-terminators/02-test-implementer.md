Role: test implementer
Commit: ea98f933aa3bbd818c742a61436538dfc9f69647
Verdict: reproduced

The issue text names a cause and a fix, and `01-skeptic.md` names both as well; neither was used for the tests. Every expected value comes from FMT-UNSUP-009, FMT-UNSUP-004, and SHARED-FIX-010.

## Tests

`F` is `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedListSeparatorCommentTests.cs`, `A` is `tests/Reihitsu.Analyzer.Test/Formatting/RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `F` `EveryLineTerminatorInFrontOfTheCommaCounts` (5 rows; the reproduction) | FMT-UNSUP-009 | `AssertUnsupportedFor` | U+0085, U+2028, U+2029 fail; `\n` (also run as CRLF) and `\r` pass |
| `F` `RareLineTerminatorAnywhereInTheGapIsUnsupported` (16 gaps x 3 terminators) | FMT-UNSUP-009 | `AssertUnsupportedFor` | 45 fail; the 3 rows `Comment between two declarators` pass (FMT-UNSUP-004's reason stays) |
| `F` `RareLineTerminatorOutsideTheShapeIsSupported` (4 inputs x 3 terminators) | FMT-UNSUP-009 | `AssertSupported` (LF and CRLF, second pass) | 12 pass and must stay |
| `A` `NoFixIsOfferedForADirectiveInFrontOfACommaBehindAnyLineTerminator` (4 rows) | SHARED-FIX-010, FMT-UNSUP-009 | `VerifyNoCodeFixIsOffered` | U+0085, U+2028, U+2029 fail; `\n` passes |

Totals: 48 failing and 106 passing in the class of `F`; 3 failing in `A`.

`FormatterTestsBase.AssertLocationIsShape` now trims U+0085, U+2028, and U+2029 from the end of the reported text, as it trimmed `\r` and `\n`: the span of a `///` comment holds the line break that ends it. No other precheck test changed its result (`Unit.Precheck`: 4578 pass, only the 48 above fail).

Control of the fixtures: with `\n` in place of U+0085, all 16 gap inputs and all 4 inputs outside the shape pass on the unchanged code, so the expected reason and location are those a line feed gives today. The control was not committed.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| The issue's input, `M(a // c<T>, b);` | rest of the file LF and CRLF; `<T>` each of U+0085, U+2028, U+2029 | Formatter | reproduced | Text changed, comma behind `// c`; expected unchanged and refused |
| Same | `<T>` = `\n`, `\r\n`, `\r` | Formatter | refused | As expected |
| `<T>` around or inside comments, and around `#pragma`, `#if true`, `#if NEVER` with disabled text; array initializer, parameter list, enum | U+0085, U+2028, U+2029 | Formatter | reproduced | Text changed; expected refused |
| `<T>` inside `/* */` and `/** */`, around `#region`, omitted type argument, tuple type of a declaration | U+0085, U+2028, U+2029 | Formatter | reproduced | Refused with another shape's reason; expected FMT-UNSUP-009's |
| `=> N(a<T>#pragma warning disable CS0168<T>, b)` | U+0085, U+2028, U+2029 | RH3202 code fix | reproduced | One action offered; expected none |

## Not covered, and why

- **The other list kinds** (type parameters, patterns, switch arms, base lists, and so on) under the rare terminators: the kind does not enter the decision. `rg -n "FindTriviaInFrontOfComma|FindTriviaInGap|VisitGapTrivia" src/Reihitsu.Formatter` leads every comma to the one `VisitGapTrivia`. The issue's own lists have rows, and the class pins every kind under LF and CRLF.
- **Entry points, documentation modes, builds, node-level targets** (FC-041, FC-028): pinned in the same class by `FormatDocumentAsyncRefusesTheShape`, `NodeLevelEntryPointsRefuseATargetThatHoldsTheShape`, `ElementTargetWithoutTheCommaIsNotRefused`, `FindUnsupportedSyntaxAnswersForTheListAndNotForPartOfIt`, and `DocumentationCommentInFrontOfACommaIsUnsupportedInEveryDocumentationMode`; the terminator does not enter them.
- **Closure** (FC-038): pinned by `OutputOfFormattedCommasIsNotUnsupported`; `AssertSupported` adds a second pass for the rare terminators.
- **`M(a /* c */, b);` without a line break**: pinned by `CommentsOutsideTheShapeAreSupported`.
- **Fix All, analyzers, renames, tab width, cost:** the change does not reach them.
- **CLI:** it shows the formatter's result and has no code of its own for this shape.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedListSeparatorCommentTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~NoFixIsOfferedForADirectiveInFrontOfACommaBehindAnyLineTerminator"
scripts/test.sh --project architecture
```

The architecture tests pass (375).

## Follow-up candidates

_None._
