Role: test implementer
Commit: the commit that adds this file (parent 5acef00)
Verdict: tests written

Every example of FMT-BREAK-077 to -088, FMT-PIPE-040 and -042, SHARED-CHAIN-002, and SHARED-FIX-014 has a test. No production code is changed. The prompt carried no intended fix or hoped-for verdict; the memory was not used.

"Fails" below means that the test fails now because the line stays unwrapped, or the base list stays behind the `)`. "Mixed" means that the rows whose output changes fail and the rows that must not change pass.

## Tests

`F` is `tests/Reihitsu.Formatter.Test`, `C` is `tests/Reihitsu.Cli.Test`, `A` is `tests/Reihitsu.Analyzer.Test/Formatting`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `F/Regression/LineBreaks/WrapByWidthTests` (15 tests): spec examples, limit and limit + 1, UTF-16 length, multi-line tokens, comments in and behind the line, lists side by side, smallest maximum, annotations | FMT-BREAK-077, -078, -079, -080, -082, FMT-PIPE-022, -042 | `AssertRuleResult`, LF and CRLF, second pass | mixed |
| `F/.../WrapByWidthConstructTests` (16 tests): chains, argument and parameter lists by parent, attributes, interpolated strings | FMT-BREAK-082 to -085, SHARED-CHAIN-002 | same | mixed |
| `F/.../WrapByWidthHeldBackTests` (8 tests): break points inside and in front of operators, conditionals, and patterns, and what holds nothing back | FMT-BREAK-080, -086, -087 | same | mixed |
| `F/.../WrapByWidthOrderByTests` (5 tests) | FMT-BREAK-075, -088, FMT-PIPE-027, -042 | same | mixed |
| `F/.../PrimaryConstructorBaseListTests` (9 tests): base list on its own line, order of the breaks in a type header, unions, comment in front of the colon | FMT-BREAK-041, -081, -086, -087, FMT-UNSUP-017 | same | mixed |
| `F/.../OrderByClauseLayoutTests.SpecExampleOrderingsWithSeveralCallsAreJoined` replaces the example of a joined line of any length | FMT-BREAK-075 | same | passes |
| `F/Regression/Indentation/ListAndHeaderAlignmentTests.ConstructorInitializersAndConstraintClausesAreIndentedOneLevel`: changed example | FMT-INDENT-017 | same | fails |
| `F/Unit/ReihitsuFormatterMaximumLineLengthTests`: `WholeDocumentWrapsALineLongerThanTheMaximumLineLength`, `WholeDocumentWrapsALineLongerThanTheDefault` | FMT-PIPE-040; the second also SHARED-LIMIT-003 | direct calls | mixed |
| same class: `InputReturnedUnchangedIsNotWrapped` | FMT-PIPE-040 | direct calls | passes |
| same class: `NodeLevelEntryPointWithTheLargestMaximumLineLengthWrapsNoLine` | FMT-PIPE-040, SHARED-FIX-014 | direct calls | passes |
| same class: `EntryPointsWithoutAMaximumLineLengthWrapNoLine` | SHARED-FIX-014 | direct calls | passes |
| `F/Regression/FullPipeline/LongExpressionCostTests`: `ArgumentListWrappedByWidthGrowsLinearly`, `ChainWrappedByWidthGrowsLinearly`, `OrderByClauseWrappedByWidthGrowsLinearly` | FMT-BREAK-083, -082, -088 (one each) | cost controls | fails (no line added) |
| `C/EndToEnd/CliMaxLineLengthEndToEndTests`: `CheckReportsAFileWithALineOverTheLength`, `WriteModeWrapsTheLongLineExampleOverTheLength` | CLI-025, FMT-PIPE-040 | `Program.Main` | mixed |
| same class: `EachFileIsWrappedAtTheLengthOfItsNearestConfigurationFile` | CLI-026, FMT-PIPE-040 | `Program.Main` | fails |
| `C/Unit/PipelineTraceCommandMaximumLineLengthTests` (option, nearest `reihitsu.json`, default, errors) | tool, no tag | `ExecuteAsync` | mixed |
| `C/Unit/PipelineTraceCommandLanguageVersionTests`: usage line gains ` [--max-line-length <length>]` | tool, no tag | `ExecuteAsync` | 10 rows fail |
| `tests/Reihitsu.Playground.Test/PlaygroundFormatterTests.FormatWrapsALineOverTheDefaultMaximumLineLength` | PLAY-005, FMT-PIPE-040 | direct call | mixed |
| `A/RH5412`, `RH5413`, `RH5415`, `RH5416`: `VerifyFixPutsTheBaseListBehindAWrappedParameterListOnItsOwnLine` | SHARED-EMPTY-003, FMT-BREAK-087 | `Verify`, two diagnostics | fails |
| `A/RH5404...HeaderTests.VerifyBaseListOnItsOwnLineBehindAWrappedParameterListIsKept` | RH5404-003, FMT-BREAK-087 | `VerifyCodeFixWithEndOfLine` | fails |
| same class: `VerifyBaseListBehindTheParenthesisOfAWrappedParameterListIsKept` | RH5404-003 | same | passes |
| `A/RH3202...AnalyzerTests.VerifyFixLeavesALineOverTheConfiguredMaximumLineLengthOnOneLine` | SHARED-FIX-014 | `Verify` with a `reihitsu.json` of 80 | passes |
| same class: `VerifyFixJoinsTheOrderingsOfAClauseWhateverItsLength` (answer A of question 12) | SHARED-FIX-014, FMT-BREAK-075 | same | passes |

Existing tests that are not about the wrap now pass `int.MaxValue`: `CallingConventionGetsOneSpaceBehindTheAsterisk`, `NestedAsyncLambdaInObjectInitializerIndentsCorrectly`, the cost comparisons against a control, `ArgumentListGrowsLinearly`, and `FormatterProducesNoChangesOnSourceFile` (decision 5). `EveryPathOfTheContextEntryPointPassesTheCallersMaximumLineLength` uses 100 instead of 40, so its example is not wrapped.

### What the implementer needs to know about the helpers

- `FormatterPass.Format` runs the phases one by one. When the laid-out text has a line over the maximum, it returns the output of `ReihitsuFormatter.FormatSyntaxTree`, because no phase wraps. `AssertRuleResult` takes `maximumLineLength`, 150 by default.
- `PhaseStabilityCheck` accepts one phase change on an output: `LineBreakPhase` joining an `orderby` clause that is wrapped only because of its length (FMT-PIPE-027). `LengthWrappedOrderByClauses` decides that.
- The trace tests expect the phases that run again after a wrap under the same pass number (`== Pass 1: SwitchCaseBracePhase ==`), and an argument error that starts with `trace: ` and names the value, the option, or `reihitsu.json`.

### How the expected outputs were checked

They come from the specs. A temporary branch in `AssertRuleResult`, removed again, formatted every expected output of the new formatter classes without a limit. Today's formatter leaves each unchanged, apart from the two intended differences: the base list on its own line, and length-wrapped `orderby` clauses.

## Not covered, and why

- A directive in a gap of a list or chain: the gap already has a line break, so today's phases lay the construct out over several lines and no wrap decision is left.
- A node-level entry point with a maximum below 2147483647: the specs do not say what it does, and no caller passes one.
- That the length is measured without trailing trivia other than comments: trailing whitespace is removed before the wrap, so no output shows it.
- The cost of nested constructs on lines over the maximum: decision 6 leaves it out.
- RH5414: an interface has no primary constructor.
- Fix All for the changed code fixes: the providers do not change; the `Verify` calls of the four empty-type rules hold two diagnostics and run Fix All.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~WrapByWidth|FullyQualifiedName~PrimaryConstructorBaseList|FullyQualifiedName~OrderByClauseLayout|FullyQualifiedName~MaximumLineLength|FullyQualifiedName~ListAndHeaderAlignment|FullyQualifiedName~FunctionPointerCalling|FullyQualifiedName~IndentationTests|FullyQualifiedName~PhaseStability|FullyQualifiedName~PhaseTreeRoundTrip|FullyQualifiedName~ObservedPipeline|FullyQualifiedName~FormatterTestsBaseRefusal|FullyQualifiedName~RawStringMovedLineStart"
scripts/test.sh --project cost --filter "FullyQualifiedName~LongExpressionCost"
scripts/test.sh --project cli --filter "FullyQualifiedName~MaxLineLength|FullyQualifiedName~PipelineTrace|FullyQualifiedName~MaximumLineLength"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202Expression|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineHeader|FullyQualifiedName~RH5412Empty|FullyQualifiedName~RH5413Empty|FullyQualifiedName~RH5415Empty|FullyQualifiedName~RH5416Empty"
scripts/test.sh --project playground --filter "FullyQualifiedName~PlaygroundFormatterTests"
scripts/test.sh --project architecture
```

Results now: formatter 94 of 538 fail, cost 3 of 33, CLI 24 of 154, playground 1 of 11, analyzer 10 of 591, architecture none. In the self-hosting project only `WorkingDocumentsDirectoryContainsNoFiles` fails, as it does while a run has working documents.

## Follow-up candidates

_None._
