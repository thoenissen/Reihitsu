Role: auditor
Commit: 232e6443562aa711adc799b985405a4bc7a10318
Verdict: findings

## Scope

Full audit of thoenissen/Reihitsu#2544. Head `232e6443562aa711adc799b985405a4bc7a10318`; `origin/main` `d50842aa534fa62dc8d9a293bc516f8dda7394ed`, confirmed with `git ls-remote` and merged into the branch. The diff is what handovers 01 to 09 describe. The issue's goals are each addressed or changed by a recorded maintainer answer.

The analyzer, its spec, its rule page, and its own tests have no finding. The one finding is in the tests the run moved out of the temporary directory.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Cli.Test/Helpers/TemporaryDirectoryFixture.cs`, constructor (the `reihitsu.json` with `{}`) | FC-033, FC-017, FC-031 | – | PR-introduced | Every CLI test directory now has a `reihitsu.json` above it, so no CLI test reaches "no configuration file lies above the file" any more. That clause of CLI-026 (150 in that case) is unpinned, and the tests that name the case state something that is no longer true. Evidence and members below | Pin the case again with a test in which no `reihitsu.json` is found, for example through a file system double that does not see the fixture's file, and make the names and summaries of the listed tests true again |

### Finding 1: evidence and members

Mutation, in a separate worktree: in `ConfigurationFileLookup.CheckAsync`, `configurationPath == null ? null : ...` became `configurationPath == null ? 77 : ...`, so a file without a configuration file gets the length 77 instead of the default. `scripts/test.sh --project cli`:

| Tests | Result with the mutation |
|---|---|
| This head | 934 passed, 0 failed, 4 skipped |
| The same tree with `tests/Reihitsu.Cli.Test` of `origin/main` | 11 cases fail |

The 11 cases that caught it before, all blind now:

- `FormatCommandHandlerMaximumLineLengthTests`: `FileBelowNoConfigurationFileIsPassedNoLength`; `EachFileTakesTheLengthOfItsOwnNearestConfigurationFile` (file `D.cs`, "no configuration file above it"); `EveryDegreeOfParallelismPassesTheSameLengths` (2 rows)
- `FormatCommandHandlerConfigurationCheckTests`: `ConfigurationFileOfNoSelectedFileIsNotChecked` (3 rows)
- `CliMaxLineLengthEndToEndTests`: `CheckReportsAFileWithALineOverTheLength` and `WriteModeWrapsTheLongLineExampleOverTheLength` (the row without the option each); `EachFileIsWrappedAtTheLengthOfItsNearestConfigurationFile` (the row without the option, "below none")
- `PipelineTraceCommandMaximumLineLengthTests`: `ExecuteAsyncWrapsAtTheLengthReihitsuFormatTakes` (`null, null`, "150 without either")

One more member by reading, not by the mutation: `CliConfigurationCheckEndToEndTests.AbsentOrValidConfigurationFileLetsTheCheckRunGoOn("absent")` (CLI-027) runs with the fixture's file as its nearest one. `FileBelowNoConfigurationFileIsPassedNoLength` is now the same case as the row `{ }` of `ConfigurationFileWithoutTheSettingGivesNoLength`.

Members that hold:

- No `.editorconfig` above a file (CLI-028): the corresponding mutation in `EditorConfigLookup.CheckAsync` fails 96 cases on this head, among them tests with a file system double.
- The tooling, architecture, and self-hosting directories: see *Assertion adequacy*.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is the compilation a test project (`OnCompilationStart`) | the two global options, through `LineCountAnalyzerBase.IsTestCode` | RH2008 and RH2111, same method | same call | ok |
| Is a name a use (`IsUse`) | the symbol, or the candidates with `OverloadResolutionFailure` | RH2011-004: `nameof` gives `MemberGroup` | 28 further compiling shapes reported exactly once, on the method: `object` in a tuple, array, collection expression, `??`, `??=`, `?:`, switch arm, `yield return`, `params`, lambda body, expression tree; generic inference; delegate comparison; variance; overloads `Func<string>` and `object`; a `nameof(object)` of the code itself; dynamic calls, also with a named argument | ok |
| Is the name inside a documentation comment (`IsPartOfStructuredTrivia`) | the name's ancestors | directives and `cref` are the other structured trivia | neither holds a use | ok |
| What is marked | the member access whose `Name` is the name, otherwise the name | RH2011-005 | also behind `global::`, `S::`, `using static` | ok |

Three more shapes (`dynamic M() => Path.GetTempPath;`, a method group in front of `is` and of `as`) do not compile, so they are no input.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which code is test code | `LineCountAnalyzerBase.IsTestCode`; the two `CompilerVisibleProperty` items of the package make the options visible | one owner |
| Which methods reach the temporary directory | `_reportedMethods` of the new analyzer | one owner |
| The option name `build_property.IsTestProject` in tests | `TestProjectAnalyzerConfigOptions`, and the `.globalconfig` texts of the rule tests | test input, not a policy |

Left uses of the four methods: `src/Reihitsu.Tooling/TriviaFreeCommand.cs` and `scripts/benchmark/benchmark.cs`, no test code.

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH2011...AnalyzerTests`, RH2011-001 | judged exactly in a test project | a missing or an extra diagnostic | exact diagnostics with spans | ok |
| same, RH2011-002 and -005 | one diagnostic per use, on the method as written | another count or span | same | ok |
| same, RH2011-003 and -004 | no diagnostic | any diagnostic | same | ok |
| `RH2011...AnalysisCostTests` | the cost grows with the input | a ratio over the bound | count and ratio, LF and CRLF | ok; see *Hints* |
| `AnalysisCostVerifier` refactoring | the older cost tests measure as before | another analysis path for them | same delegates as before, options `null` | ok |
| `PipelineTraceCommandTests.ExecuteAsyncReportsChangedPhasesAndLeavesInputUntouched` | the header has the full path outside the current directory | a relative header | unchanged assertions; the current directory is restored; not parallel | ok |
| CLI tests with no `reihitsu.json` above the file | 150 without a configuration file | another length | fixture with a `reihitsu.json` above | **weaker than before, finding 1** |
| `BuildConfigurationTests`, `BuildOutputDirectoriesTests`, `RepositoryRootTests`, architecture fixtures, `TriviaFreeCommandMeasurementTests` | `bin` and `obj` count only below the root | a file above or below judged the other way | the scans compare paths relative to the root, and each has rows that must find a file | ok |

Visible output: every expected diagnostic follows maintainer answers 1, 2, 3, and 5 or decisions 1, 3, and 4 that apply them. The message in the resource equals answer 3.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — traced, see *Guard scope*; both sides of each condition are tested.
- FC-015 — one owner for each policy.
- FC-004, FC-005, FC-019, FC-020, FC-021 and the matrices of trivia, tokens, documentation ownership, and ordering — nothing is rewritten.
- FC-006 to FC-009, FC-018, FC-030, FC-036, FC-043 — no code fix.
- FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-042, and the matrices of columns and tabs — no formatter phase, and the rule judges no layout.
- FC-016 — one node kind is handled; its parents were enumerated by the tests and the 28 further shapes.
- FC-022, FC-024, FC-025, FC-026 — the rule reads names and symbols, not literals, members, or token positions.
- FC-023 — the value text is compared, and `@GetTempPath` is tested.
- FC-027 — nested, multi-line, and enclosing forms are tested.
- FC-032 — the merge of `main` shares no file with the run, and the Release build is newer.
- FC-034, FC-035 — no reproduction; the expected values come from the spec.
- FC-037 — no text-only claim.
- FC-044 — the analyzer reads the compiler's result and models nothing.
- FC-045 — the symbol is read, never a type; method groups of several converted types are tested.
- FC-046 — measured, see *Hints*.

## Architecture findings

_None._

## Hints

- Cost of listed calls nested in each other (handover 05, *Not covered*; handover 06). Sizes 60 and 480, analyzed through the cost verifier: as shipped, one analysis of the deep input takes 0.6 s (calls next to the nested call) and 2.3 s (calls inside each other), far over the linear bound. The same analyzer with its symbol lookups but without `ReportDiagnostic` stays within the bound, and an analyzer on the operation tree that reports the same diagnostics exceeds it just as much. So the growth comes from the compiler's handling of each reported diagnostic, not from the lookups, as the handovers say; another way to find the uses does not change it. Uses in one long array, one long `+` chain, one fluent chain, and many `cref`s stay within the bound.
- The trace tests in `Reihitsu.Tooling.Test` (`TraceScriptBuildOutputTests`, `TraceScriptDeepNestingTests`) run `trace.sh` on files below the test directory, whose fixture does not stop the lookup as the CLI fixture does. They now read this repository's `.editorconfig` and `reihitsu.json`. Nothing in those files changes their result today.
- Not run on Windows, by this audit or by an earlier role.

## Follow-up candidates

_None._
