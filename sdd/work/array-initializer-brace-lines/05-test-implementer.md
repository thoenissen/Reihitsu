Role: test implementer
Commit: 64332b7 (tests committed as d41548c)
Verdict: tests written

The prefix `Rule` stands for `RH5310ArrayInitializerBracesShouldBeOnTheirOwnLines`. The tests name `RuleAnalyzer` (with `DiagnosticId`) and `RuleCodeFixProvider`, which do not exist yet, so `Reihitsu.Analyzer.Test` and `Reihitsu.ArchitectureTests`, which references it, do not compile on this head (CS0246 on these two names only). No handover carried an intended fix I had to ignore.

How the tests were checked: a throwaway analyzer, fix, and formatter change in a clone outside the repository, now deleted. Expected values come from the specs; two of them were wrong in my first draft and were corrected from FMT-BLANK-011 and FMT-BREAK-100, not from the output (below).

- With it: 112 RH5310 tests, 16 cost tests, 45 `ArrayInitializerBraceLineTests`, and all 375 architecture tests passed.
- With an analyzer that reports nothing: every test that marks a brace failed with "expected N, actual 0".
- On this head, `ArrayInitializerBrace` in the formatter project: 5 failed, 74 passed. The five are the new rows of decision 3; each leaves the array on one line.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatting/RuleAnalyzerTests`, `OpeningBraceThatSharesItsLineIsReported`, `ClosingBraceThatSharesItsLineIsReported` (spec examples), `BraceForWhichBothConditionsHoldIsReportedOnce` | RH5310-001/-004, RH5310-002/-004, RH5310-004 | `Verify`, LF and CRLF | does not compile |
| same class, the other 13 tests: spec examples, each side of each condition, three-level rows, four rows, comments in front of a brace or element (FC-019), seven syntaxes, silent neighbours, line terminators | RH5310-001, RH5310-002, RH5310-003 as tagged | `Verify` | does not compile |
| `InitializerWithoutAClosingBraceIsAnalyzed` | none (no exception on unfinished code) | `Verify` without compiler diagnostics | does not compile |
| `Formatting/RuleCodeFixTests`, 22 tests: the 8 spec examples, declarations, rows, jagged arrays, code around the array (FC-030), elements on several lines (FC-022, FC-027), parents, two arrays on one line (FC-008, FC-026), one-line results, tuple and `for` header | RH5310-005; the line-terminator test also RH5310-003 | `VerifyFixAllInOneIterationWithEndOfLine` with one application per array, LF and CRLF (FC-007, FC-010) | does not compile |
| `Formatting/RuleCommentAndDirectiveTests`, 14 tests: all spec examples, comment kinds and gaps, conditional directives, region, Fix All next to a withheld fix (FC-004, FC-005, FC-019, FC-020, FC-021, FC-043) | RH5310-006 | as above; `VerifyNoCodeFixIsOffered`; `Verify` with markup in the fixed state | does not compile |
| `Formatter/Formatting/RuleFormatterTests`, `FormatterPutsTheBraces…`, `FormatterWritesAnArray…` (FC-013) | FMT-BREAK-046, RH5310-001, RH5310-002 | `VerifyFormatter` | does not compile |
| same class, `FormatterKeepsArrays…`, `FormatterLaysOutAnArrayWithALineTerminatorInsideAString` | FMT-BREAK-046, RH5310-003 | `VerifyFormatter` | does not compile |
| `Formatting/RuleCodeFixCostTests` | none (FC-046, many rows, one fix) | `LinearCostVerifier` | does not compile |
| `WrappedListAnalysisCostTests`: `AnArrayInitializerWithManyElements…`, `NestedArrayInitializers…` | none (FC-046) | `AnalysisCostVerifier` | does not compile |
| `ArrayInitializerBraceLineTests`: `EveryLineTerminatorInsideTheBraces…` (4 rows), `LineSeparatorInsideAString…` | FMT-BREAK-046 (decision 3, FC-015) | `AssertRuleResult`, LF and CRLF, second pass | fails |
| same class, `EscapedLineTerminatorsInAString…` | FMT-BREAK-046 | `AssertRuleResult` | passes |
| `CostTestCategoryTests` (architecture): the new cost class added to its list | none | - | does not compile |

Requirements also covered through the base classes' own tests: SHARED-FIX-001, SHARED-FIX-002.

Two expected values that RH5310 does not state by itself:

- A comment on a line of its own between `new[]` and `{` gets a blank line above it: FMT-BLANK-011, because `]` opens nothing. RH5310-006 names only the gaps behind an element, a row, an opening brace, and a directive.
- In a tuple, an array that a directive keeps on several lines still gets its other line breaks joined (`1, 2`): FMT-BREAK-100. RH5310-005 states the tuple case only for an initializer that can stand on one line.

The data row "Every row on several lines" of the analyzer cost test is a real constraint: a first throwaway analyzer that asked each row's closing brace for its next token took a ratio of 57.7 for eight times the rows (bound 20); one that compared neighbours from the surrounding initializer passed.

## Not covered, and why

- Formatter layout of arrays under LF and CRLF with `\n` and `\r` in a token, comments, directives, and list elements: pinned by `ArrayInitializerBraceLineTests` and `ArrayInitializerBraceInListElementTests`.
- No existing test asserts an output this run changes: the searches for RH5303, RH5305, RH5111, and FMT-BREAK-046 found only array outputs without U+0085, U+2028, or U+2029, and the formatter classes above stayed green.
- U+2028 inside a comment in a one-line array: the formatter refuses the input (code behind the closing line of a comment that spans lines), so the changed condition is not reached.
- Parents the skeptic lists beyond those in `ArrayIsLaidOutFromItsOwnColumnInEveryStatement` and `ArrayInAMemberIsLaidOut` (`while`, `lock`, `catch … when`, and others): it names representative cells as enough, and RH5310 has no condition on the parent apart from declaration, row, and creation.
- The line of a missing closing brace: the spec does not decide whether it is reported, so only the absence of an exception is tested, on one line.
- RH5301's fix leaving two RH5310 reports: accepted in answer 1A; the resulting shape is array `e` of RH5310-003.
- Rows nested deeper than three in the fix cost test: C# allows 32 dimensions, so depth does not grow.
- FC-006, FC-014, FC-018, FC-023 to FC-025, FC-028, FC-029, FC-036, FC-038 to FC-042, FC-045: no rename, type, member kind, token rewrite, new phase, pair layout, or declared shape is involved. Title, message, README row, and rule page: pinned by `AnalyzerPackageMetadataTests` and the resource tests.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5310"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5310|FullyQualifiedName~WrappedListAnalysisCost"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ArrayInitializerBrace"
scripts/test.sh --project architecture
```

The runs in the clone are not in the timing log.

## Follow-up candidates

_None._
