Role: test implementer (slice E)
Commit: 9c203d55 (`0ca00b09` splits, `9c203d55` exemption removal)
Verdict: tests written

Part 1 refactors existing tests, so there is no reproduction and no test matrix. Part 2 removes the exemption.

## Counts

| | Before | After |
|---|---|---|
| Methods above 10 data rows in the slice (parser count) | 32 in 21 files | 0 |
| Cases of all test methods in the slice (parser), at `0ca00b09` | 3604 | 3604, identical |
| Architecture, changed classes | 61 passed | 61 passed |
| Cli, changed classes | 335 passed, 3 skipped | 335 passed, 3 skipped |
| Core, changed classes | 733 passed | 733 passed |
| Playground, changed classes | 91 passed | 91 passed |
| Tooling, changed classes | 188 passed | 188 passed |
| SelfHosting, changed classes | 396 passed | 394 passed, 2 red as expected (below) |

The whole architecture project is green (368), and the Release build has 0 warnings and 0 errors.

**Proof of the case set.** A throwaway Roslyn script writes one line per case: file, class, the `[DataRow]` with its display name, every other attribute (`[Requirement]` included), the parameter list, and the body the case reaches. A body that only passes its own parameters on to a method of the same class counts as that method's body. The sorted lists of the base and of `0ca00b09` are byte-identical.

In `9c203d55` that list changes in four entries: the two exemption tests are gone, the compiler-discovery comparison has its earlier body, and RH2010 is a new severity row.

## Tests

Every method is split by behavior; none uses `[DynamicData]`. Parts with a body of several statements share a private `Assert…` helper that holds the original body, because Sonar S4144 rejects identical bodies.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeFixFormatterAccessTests`: syntax rewriters and pipeline; other rewriters | FMT-PIPE-009 | – | green |
| `UnusedCoreMembersTests`: reported and used members, each by member kind | – | – | green |
| `CliEditorConfigLookupEndToEndTests`: nearer file by setting, `root`, `is_global`; odd headers by braces, other characters | CLI-028; the headers also CLI-029 | `SingleFileCheck` | green |
| `CliGeneratedNameAndMarkerEndToEndTests`: generated names; other names | CLI-007, SHARED-GEN-001 | `SingleFileCheck` | green |
| `CliHiddenCodeEndToEndTests`: comment; directive in front of the arrow | FMT-UNSUP-013 | – | green |
| `CliTokenAloneGapEndToEndTests`: directive or declaration; statement or expression | FMT-UNSUP-017 | – | green |
| `FormatCommandHandlerEditorConfigCheckTests`: what makes a header invalid; what stands next to it | CLI-029 | – | green |
| `ProgramTests`, both options: out of range; other than decimal digits | CLI-002 with CLI-023 or CLI-025 | – | green |
| `BlankLineSpacingPolicyTests`: statement kinds, closing brace; deconstruction declarations and what is none; runs, assignments, separation | FMT-BREAK-006, SHARED-BLANK-009 | – | green |
| `CasingUtilitiesTests`: names and text without letters; accepted, rejected; kept, converted | SHARED-CASING-006 on the Pascal and camel case parts | – | green |
| `DocumentationCommentUtilitiesTests`: formatting, reference, other names | FMT-DOC-017 | – | green |
| `DocumentingCommentUtilitiesTests`: documentation comments; other comments | SHARED-COMMENT-001 | – | green |
| `FluentChainTests`: the anchor without an invoked link, by what stands in front of the first wrapped link | SHARED-CHAIN-007 | – | green |
| `RawStringLiteralUtilitiesTests`: up to another character; whole text | RH5202-001 | – | green |
| `SyntaxNodeUtilitiesTests`: arguments on one line; each on its own | RH5102-001 | – | green |
| `SyntaxTriviaUtilitiesTests`: conditional; other directives | – | – | green |
| `ComplexityCompilationTests`: parameter type written in two ways; any other case | PLAY-022 | `ComplexityPage` | green |
| `ComplexityJudgedCodeTests`: property, indexer or event, local function, partial member, type | PLAY-021 | `ComplexityPage` | green |
| `LaneClassifierTests`: paths by kind; required lane by production and wording; coverage by claimed lane | – | – | green |
| `ScriptConcurrentBuildTests`: options with a value; options without a required value | – | – | green |
| `RuleSeverityTests`: severity rows by design, layout or spacing, organization; `EditorConfigSwitchesOffRH2010` removed; row `RH2010` added to `EditorConfigReportsDesignRuleAsWarning` | – | – | row `RH2010` red until `.editorconfig` changes |
| `AnalyzerSelfHostingTests`: exemption list, filter, property, and staleness test removed | – | – | row `RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer` red until the slices are merged |
| `AnalyzerViolationReportTests`: comparison with the rows alone restored; both analyzer files equal their state before `d518e0a3` | – | – | green |

The red scan row reports 255 violations: 124 in `tests/Reihitsu.Analyzer.Test/` and 131 in `tests/Reihitsu.Formatter.Test/`, none in this slice.

## Not covered, and why

The severity row for RH2010 is the only added case. It pins the issue's "`.editorconfig` sets RH2010 to `warning`", next to the rows of the other limit rules.

## For the implementer

`scripts/README.md` lies outside this slice, and two of its statements are now out of date:

- Line 200, "one test row per analyzer that the scan does not exempt": the scan exempts none.
- Line 220 names `EditorConfigReportsRuleAsWarning`: the RH2008 and RH2111 rows it means are now in `EditorConfigReportsDesignRuleAsWarning`.

The `--filter` example in `AGENTS.md` with `CasingUtilitiesTests.ToCamelCaseTest` still matches: both parts start with that name.

## Commands

```shell
scripts/test.sh --project architecture
scripts/test.sh --project cli --filter "FullyQualifiedName~.CliEditorConfigLookupEndToEndTests.|FullyQualifiedName~.CliGeneratedNameAndMarkerEndToEndTests.|FullyQualifiedName~.CliHiddenCodeEndToEndTests.|FullyQualifiedName~.CliTokenAloneGapEndToEndTests.|FullyQualifiedName~.FormatCommandHandlerEditorConfigCheckTests.|FullyQualifiedName~.ProgramTests."
scripts/test.sh --project core --filter "FullyQualifiedName~.BlankLineSpacingPolicyTests.|FullyQualifiedName~.CasingUtilitiesTests.|FullyQualifiedName~.DocumentationCommentUtilitiesTests.|FullyQualifiedName~.DocumentingCommentUtilitiesTests.|FullyQualifiedName~.FluentChainTests.|FullyQualifiedName~.RawStringLiteralUtilitiesTests.|FullyQualifiedName~.SyntaxNodeUtilitiesTests.|FullyQualifiedName~.SyntaxTriviaUtilitiesTests."
scripts/test.sh --project playground --filter "FullyQualifiedName~.ComplexityCompilationTests.|FullyQualifiedName~.ComplexityJudgedCodeTests."
scripts/test.sh --project tooling --filter "FullyQualifiedName~.LaneClassifierTests.|FullyQualifiedName~.ScriptConcurrentBuildTests."
scripts/test.sh --project selfhosting --filter "FullyQualifiedName~.AnalyzerSelfHostingTests.|FullyQualifiedName~.AnalyzerViolationReportTests.|FullyQualifiedName~.RuleSeverityTests."
```

## Follow-up candidates

_None._
