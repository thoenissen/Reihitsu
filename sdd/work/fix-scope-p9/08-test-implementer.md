Role: test implementer
Commit: 3a470e4
Verdict: tests written

My prompt named the change it wanted: carry out decisions 16, 18, and 19, and cover FMT-PIPE-038. It carried no suspected cause and no hoped-for verdict. Expected values come from RH5110-003, RH5403-003, RH5404-003, RH5417-003, FMT-PIPE-035, and FMT-PIPE-038 as amended in 73a57c7, from decisions 16–20, and, for decision 16, from the values the implementer measured in `06-implementer.md`. Production code is untouched.

**Contract for the implementer — read first.** The FMT-PIPE-038 formatter tests call the internal entry point with a new named argument:

```csharp
ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, parts, keepsLinesAboveParts: false, keepsLineBreaksInParts: true, cancellationToken)
```

The parameter does not exist yet, so **`Reihitsu.Formatter.Test` does not compile on 3a470e4** (CS1739, two call sites). `scripts/test.sh` builds the whole solution, so every project's test run fails to build until the parameter `bool keepsLineBreaksInParts` exists, in this position and with this name, on the `FormatNodeInDocumentAsync(Document, SyntaxNode, IReadOnlyList<TextSpan>, bool keepsLinesAboveParts, …, CancellationToken)` overload. I chose a compile-time call instead of a reflection call so the final tests stay plain. To watch the tests fail before the parameter existed, I removed the two named arguments in a temporary copy only, ran the tests, and restored the file. The results are below.

## Tests

"Fails now" means the test fails on f09e99b's `src` for the difference named, read in the failure message. "Passes now" means the value is already built.

### Decision 18 — RH5110 withholds the fix for a refused shape in the kept code (back to `main`'s values)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5110…AnalyzerTests.VerifyNoFixIsOfferedForACommentBetweenTheReturnTypeAndTheName` (renamed back from `VerifyFixIsOffered…`; LF, CRLF) | RH5110-003, SHARED-FIX-010, FMT-UNSUP-017 | `VerifyNoCodeFixIsOffered` | passes now |
| `RH5110…AnalyzerTests.NoFixIsOfferedWhenTheConstrainedDeclarationHoldsACommentTheFormatterRefuses` (renamed back) | RH5110-003, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | passes now |
| `RH5110…AnalyzerTests.NoFixIsOfferedWhenTheConstrainedTypeHoldsACombinedFieldWithADirectiveInside` (renamed back) | RH5110-003, SHARED-FIX-010, FMT-UNSUP-010 | `VerifyNoCodeFixIsOffered` | passes now |
| `RH5110…CodeAroundTheClausesTests.VerifySpecificationExampleOfShapesTheFormatterRefusesInTheKeptCodeIsReportedWithoutCodeFix` (was `…IsFixed`; the RH5110-003 negative example; LF, CRLF) | RH5110-003, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | passes now |

The inputs are unchanged. The summaries now give the reason RH5110-003 states: the formatter refuses the whole declaration. The tags are `main`'s, plus RH5110-003.

### Decision 19 — a comment line above `else` / `set` stays with its part

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403…LinesAboveStatementsTests.FixKeepsACommentAboveTheElseWithTheElseAndMovesACommentAboveAStatementOfTheElseBlockWithTheStatement` (was `FixLaysOutACommentAboveTheElse…`; `// c` now in column 12, the blank line above it stays; LF, CRLF) | RH5403-003, SHARED-FIX-013, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLine` | passes now |
| `RH5417…AnalyzerTests.FixKeepsACommentAboveTheSetAccessorWithTheAccessorAndMovesACommentAboveItsStatementWithTheStatement` (was `FixLaysOutACommentAboveTheSetAccessor…`; same change) | RH5417-003, SHARED-FIX-013, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLine` | passes now |

### Decision 16 — values the implementer measured, now pinned

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5110…CodeAroundTheClausesTests.VerifyFixKeepsAnExpressionBodyOnALaterLineAndPlacesItsArrow`: the measured `=> 1+2;` in column 8, plus `=> 3+4;` written in column 16, which goes to column 8; the expression body is not converted (LF, CRLF) | RH5110-003 | `VerifyEachCodeFixWithEndOfLine` | passes now |
| `RH5110…CodeAroundTheClausesTests.VerifyFixKeepsADocumentationCommentInFrontOfTheFirstModifier` (parsed and not parsed, LF and CRLF) | RH5110-003 / FC-040 | `Verify` + `ApplyDocumentationModeNoneToTestProject` | passes now |
| `RH5417…SignatureTests.VerifyADocumentationCommentInTheSignatureStaysInFrontOfItsModifier` (parsed and not parsed, LF and CRLF) | RH5417-003 / FC-040 | `Verify` + `ApplyDocumentationModeNoneToTestProject` | passes now |
| `RH5404…HeaderTests.VerifyARecordParameterListThatSpansLinesIsKept` (LF, CRLF) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes now |
| `RH5404…HeaderTests.VerifyACommentInFrontOfTheOpeningBraceOfAnEmptyTypeStaysBehindTheHeader`: `class B /* c */⏎{⏎}`, no `;` conversion (LF, CRLF) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes now |

The RH5403 comment-above-`else` value from decision 16 is the decision 19 test above.

### FMT-PIPE-038 — RH5110 rows

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5110…CodeAroundTheClausesTests.VerifySpecificationExampleOfTheCodeInFrontOfTheClauseAndTheBodyKeepTheirLines`: the new RH5110-003 example, with `void P<T>([A]⏎ int a, T b)` and `M(⏎ 1, 2);` kept (LF, CRLF) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails now: both line breaks are joined |
| The three 05 tests (`VerifyFixKeepsTheLineBreakBehindAnAttributeListInTheParameterList`, `VerifyFixKeepsTheWrappedParameterListOfAnIndexerOfTheType`, `VerifyFixesOfTwoTypesKeepTheWrappedParameterListsOfTheirIndexers`), unchanged | RH5110-003 | — | fail now: the line breaks are joined (5 rows) |

### FMT-PIPE-038 — formatter tests

New class `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterLayoutOnlyModeKeptLineBreaksTests.cs`. Most tests use the RH5110 shape: the declaration that owns the constraint clauses is the target. The parts are the code from the declaration's first token through the token in front of the first `where`, and the code from the token behind the last clause through the declaration's last token. `keepsLinesAboveParts` is false. Each test runs under LF and CRLF and asserts that a second pass changes nothing. The "fails now" column comes from the temporary run with the named argument removed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleClassDeclarationKeepsTheLineBreaksInsideItsParts` (the FMT-PIPE-038 example) | FMT-PIPE-038 | `AssertFormatsConstrainedDeclarationAroundItsClauses` | fails now (`class C<T> : IDisposable`, `int this[int a, int b]`) |
| `WithoutTheRequestTheLineBreaksInsideThePartsAreJoined` (the same input with the flag false: the example's last sentence; the other side of the condition, FC-003) | FMT-PIPE-038, FMT-PIPE-035 | same, `keepsLineBreaksInParts: false` | passes now |
| `LineBreaksThatFormattingJoinsInsideAPartStayWithTheBlankLinesOfTheirGap` (`out⏎var v`, `P(⏎1, 2)`, `P(⏎⏎3, 4)`) | FMT-PIPE-038 | same | fails now (all three are joined, and the blank line is dropped) |
| `LineBreaksThatTheChainLayoutMovesInsideAPartStay` (a three-link chain with `?.⏎ToString()`, case 3; the same chain with `.⏎ToString()`, a one-token move; `return  a + b;` shows the part keeps its code) | FMT-PIPE-038 | same | fails now (the body goes to the other mode, so the chain is laid out and the return is respaced) |
| `LaterLinesOfAPartMoveByItsShiftWithTheirLineBreaksKept` (a body written 4 columns right, holding `P(⏎1, 2)`) | FMT-PIPE-038 | same | fails now (`P(1, 2)` is joined) |
| `APartWhoseLaterLineWouldStartLeftOfTheTargetsLineIsLaidOutAsInTheOtherMode` (a nested class body whose member line would land in column −2 falls back, and its `M(⏎1)` is joined) | FMT-PIPE-038 | same | passes now (an unchanged path; the flag must not disable it) |
| `ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak` (a parameter list as target, the parameters as parts: `int a = K⏎.V` still spans lines, so each parameter gets its own line and `.V` keeps column 8; the flag-false side is the existing `ReihitsuFormatterLayoutOnlyModeTests.ParameterListWrappedOnlyInsideAParameterGoesOntoOneLine`) | FMT-PIPE-038 | own loop over `_lineEndings` | fails now (`void M(int a = K.V, int b = 0, int c = 0)`) |

## Scenarios (bug fix)

_N/A — behavior change._

## Not covered, and why

- **FMT-PIPE-038 combined with FMT-PIPE-037** (both flags true). FMT-PIPE-038 states that the two requests are independent. Its only caller, RH5110, passes `keepsLinesAboveParts: false`, and the `keepsLinesAboveParts: true` paths are covered under FMT-PIPE-037. No caller reaches the combination.
- **FMT-PIPE-038 through other entry points.** The variant exists only on the internal `FormatNodeInDocumentAsync` overload, and SHARED-FIX-013 callers do not ask for it. Their tests (RH5403/5404/5417, RH5101, RH530x, …) pin the flag-false side.
- **Values I derived, not measured.** The expected values of `ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak` (`.V` in column 8, one parameter per line) and `LaterLinesOfAPartMoveByItsShiftWithTheirLineBreaksKept` come from FMT-PIPE-035's shape and shift bullets, which FMT-PIPE-038 keeps. No built code produces them yet. If the built variant gives another value, that difference is a spec question for the lead, not a test to adjust.
- **Failure classes.** Not reachable: FC-018 and FC-036 (no rename); FC-013 and FC-014 (no new analyzer); FC-038–FC-043 (no shape newly declared unsupported; decision 18 returns to `main`'s refusal, which the four reverted tests pin); FC-045 and FC-046 (as in 05). FC-019, FC-020, and FC-021 (comments and directives in gaps) for RH5110 are covered by the 05 tests, which still pass.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraints|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5417FunctionAndAccessorBodyBraces"
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ReihitsuFormatterLayoutOnlyMode"
scripts/test.sh --configuration Debug --project architecture
```

Results from the temporary copy with the two named arguments removed, everything else as committed:
- analyzer filter: 7 failed, 921 passed, 928 total. The failures are the FMT-PIPE-038 RH5110 rows above.
- formatter filter: 5 failed, 6 passed. The failures are the five "fails now" formatter rows.
- architecture: 302 passed. FMT-PIPE-038 is now covered.

On the committed tree, all three fail to build until `keepsLineBreaksInParts` exists. `scripts/format.sh` was run over every changed file.

## Follow-up candidates

_None._
