Role: auditor
Commit: d5e08a8437cdf27125aae87266848c6289c568c5
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Scope

Full audit of `09564af018befdc1513344b16982061559ff9290...d5e08a8437cdf27125aae87266848c6289c568c5`. The checkout is the head, `git ls-remote` gives the same main and branch SHAs, main is the merge base, and `scripts/lane-check.sh behavior-change` confirms the lane. No test project was run: no finding turns on a test result.

"Probe" below is a throwaway program outside the repository that compiles the unchanged `EditorConfigLookup.cs` with an in-memory file system and a replaceable `PathComparison.Comparer`. "CLI" is the Release build of this head.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Cli/EditorConfigLookup.cs`, `CheckAsync`: `configurationsByDirectory` is keyed by `PathComparison.Comparer`; the cached `AnalyzerConfig` keeps the first spelling of the directory | FC-001, FC-003 | – | same requirement (CLI-028, CLI-007) | On Windows, one run that selects files through two spellings of a directory loses the setting for the second spelling. See *Finding 1* | Key the directory cache ordinally, so each spelling gets configurations with its own path; then name an unreadable file once by `PathComparison.Comparer`, as `ConfigurationFileLookup` does with `Distinct`. A Windows-only test has precedents (`OSCondition`, `CliDryRunDiffHeaderEndToEndTests`), but CI runs only on Linux |
| 2 | medium | `src/Reihitsu.Cli/EditorConfigLookup.cs`, `IsGlobal` (the first `AnalyzerConfigSet.Create` for a file) | none in the catalog (error handling, check 7) | – | undecided output | A section header the compiler turns into an invalid regular expression throws out of the lookup. The run ends with exit code 2 and a message that names no file; on `main` the file was never opened. No spec, answer, or test states the case. See *Finding 2* | Ask it as an output question: stop with a line that names the `.editorconfig`, together with the other problems (recommended), or pass over the section. The compiler offers no third result to follow; it crashes |

### Finding 1

`AnalyzerConfigSet` compares the directory of a configuration with the source path ordinally. Two files reached as `C:\w\src\A.cs` and `C:\w\SRC\B.cs` share one cache entry on Windows, so the second gets configurations whose directory is not a prefix of its path, and its `generated_code` is dropped without a message.

Counterexample, Windows, `C:\w\src\.editorconfig` with `[*.cs]` and `generated_code = true`, both files holding `class C{ int x; }`:

```shell
reihitsu-format src\A.cs SRC\B.cs
```

`A.cs` is skipped as generated; `B.cs`, which the user declared generated, is rewritten. With `generated_code = false`, a marked or `*.g.cs` file in the place of `B.cs` stays skipped.

Shown with the probe under `StringComparer.OrdinalIgnoreCase`, the comparer of Windows; not run on Windows. "Second" is the file selected later:

| Member | Windows comparer | Ordinal comparer (Linux, macOS) |
|---|---|---|
| `src/A.cs`, then `SRC/B.cs` | second: no value | both `true` |
| `SRC/B.cs`, then `src/A.cs` | second: no value | both `true` |
| the spelling differs in a parent only (`/w/src/x/A.cs`, `/W/src/y/B.cs`), which is also the case of `c:\` beside `C:\` | second: no value | both `true` |
| one spelling in the run, although it differs from the disk | holds | holds |

By reading, a directory argument beside a file argument (`src\A.cs SRC`) fails the same way for every file of `SRC` that is not already selected. The other lookups with this comparer hold: `ConfigurationFileLookup` stores only the path of the nearest file, `generatedCode` and `settings` are keyed by files that `FileSelection` deduplicated with the same comparer, `setByConfigurations` is keyed by reference, and `IsRoot` builds both paths from one spelling.

### Finding 2

`.editorconfig` with `root = true` and a section `[[z-a].txt]`, which no C# file matches; `reihitsu-format --check src` with the CLI, and the same in write mode:

```text
Error: Invalid pattern '^.*/[z-a]\.txt$' at offset 8. [x-y] range in reverse order.
```

Exit code 2, no C# file read or written. `csc` 5.13.0 with the same file as `/analyzerconfig:` dies of the same `RegexParseException`, so "as the compiler reads them" (CLI-028) gives no output for it. CLI-017 covers the exit code and the shape of the line as an unexpected error; it does not name the file, and the `reihitsu.json` problems of the run are not reported, against the reason of answer 2-4A.

Members, by the probe: `[[z-a].cs]`, `[[!]]`, `[[a-\d].cs]`, and `[[\p].cs]` throw. These hold, with the result `AnalyzerConfigSet` gives: an unclosed `{` or `[`, an empty header, `[{1..99999999999}.cs]`, `[{5..1}.cs]`, `[{}.cs]`, nested braces, `[[[:alpha:]].cs]`, `[(]`, a NUL character, CR and CRLF line breaks, and a malformed `dotnet_diagnostic` key. The class is rare, and such a project does not build; it is medium because the tool also runs on code that is not built with these files.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Generated by name, `GeneratedFileUtilities.IsGeneratedFileName` | file name without directory | the compiler's list; the deleted copy in `PartialMemberUtilities` | same logic as the deleted copy; every selected file ends with `.cs` | holds |
| Generated by header, `HasGeneratedMarker` | leading trivia of the first token, zero-width included; `//` and `/* */` only | deleted copies in the analyzer and the formatter; `IsAutoGeneratedFileAsync` on a header read up to the first complete token | same span; `GetLeadingTrivia` reads the same first token as the former formatter code | holds |
| Setting before name and header | `generatedCode ??` name in `FileSelection`; `== false` in `FormatCommandHandler` for the skip, the format call, and the count | `PartialMemberUtilities.IsGeneratedCode` on the compiler's answer | `true` never reaches the header check, `false` switches it off in all three places | holds |
| `isNotGenerated` in `GetDocumentSkipReason` | the marker test only | `FormatSyntaxTree`, `GetDocumentSkipReason`, the trace | syntax errors, hidden code, and unsupported syntax still refuse | holds |
| Which `.editorconfig` files apply | each directory up to the root or a `root = true` | `AnalyzerConfigSet`, asked by `IsGlobal` and `IsRoot` | agrees, except for the directory spelling | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Names and marker | `GeneratedFileUtilities` alone in `src/`. In tests, `SelfReferentialTrackerReferenceTests._generatedFileSuffixes` and `RepositoryRoot.IsGeneratedSourceFile` choose files of this repository | one owner; the test copies are in the deferred register |
| Reading `generated_code` | `EditorConfigLookup`, used by the CLI and the trace; the compiler for the analyzers; `FixtureRunner` only writes it | one owner |
| Reading `root` and `is_global` | `EditorConfigLookup` asks `AnalyzerConfigSet` instead of copying the parser | no copy (FC-044) |
| Text and order of configuration problems | `ConfigurationFileProblem`, `FileSettingsLookup` | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CliGeneratedCodeSettingEndToEndTests` | the setting decides alone, both ways | any other line, summary, stream, or exit code | `SingleFileCheck`, whole text of both streams | adequate |
| `CliEditorConfigLookupEndToEndTests` | which files apply, which value counts, encodings, global files | same | `SingleFileCheck` | adequate, except that every run selects one spelling (finding 1) and no header is malformed (finding 2) |
| `CliGeneratedNameAndMarkerEndToEndTests` | exactly the listed names and marker forms | same | `SingleFileCheck` | adequate |
| `FormatCommandHandlerEditorConfigCheckTests` | an unreadable file that applies stops the run before any read; order of the lines | a C# read, a write, another line or order | `RecordingFileSystem`, exact lines | adequate |
| `FormatCommandHandlerGeneratedCodeTests` | generated files are not read; the count of CLI-018 on both sides of 25 | a read, another number, a question | `RecordingFileSystem` | adequate |
| `PipelineTraceCommandGeneratedCodeTests` | the trace decides as the CLI does | a phase header, or none | `PipelineTraceCommand.ExecuteAsync` | adequate |
| `ReihitsuFormatterGeneratedMarkerTests` | which marker counts; the statement of the caller; LF, CRLF, second pass | changed or unchanged text | exact text, both document entry points | adequate |
| `ReihitsuFormatterEntryPointTests`, `ReihitsuFormatterHelpersTests` (changed) | marker spelling and casing | another result | exact | adequate |
| `GeneratedInputTests`, `ComplexityJudgedCodeTests` | the Playground's message and notes | a message, other text | rendered page | adequate |
| `RH2002AsyncVoidShouldNotBeUsedAnalyzerTests` (2 added) | the diagnostic moves with the shared name and marker decision | the diagnostic on the other part | `Verify` | adequate |
| `TriviaFreeCommandMeasurementTests` | the measurement uses the names and no setting | another file count | `RunAsync` | adequate |

Every changed expected output is decided by an answer of batches 1 to 3 or by decisions 3 and 5 of `00-lead.md`; no rule page changed.

## Failure classes dismissed

- FC-002, FC-015, FC-016 — traced; see *Guard scope* and *Policy ownership*.
- FC-044 — `root` and `is_global` are read from the compiler's result, not modelled.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-045 — no rewrite, code fix, phase, or rule changes; only whether a document is formatted. The matrices for every change do not apply for the same reason.
- FC-038 to FC-043 — no unsupported shape is declared or changed.
- FC-046 — the analyzer path runs the same two checks as before; the CLI looks up each directory once.
- FC-017, FC-033, FC-034, FC-035 — tests run the CLI and the analyzers without `scripts/apply-fix.sh`; the expected values come from the answers and from `AnalyzerConfigSet`.
- FC-031 — the changed summaries and comments match the code; no `TODO` and no tracker number was added.
- FC-032 — no compiled file changed after the cleaner's build.
- FC-037 — the diff is not claimed to be text only.

Issue goals: `generated_code`, the marker casing, the names, and one owner that includes the analyzer copy are built. `FormatDocumentAsync` takes no statement, because no caller has one; the change doc says so. Check 11 finds nothing: no phase, code fix, or unsupported shape gains a special case. Check 9 finds no edit outside the scope.

## Architecture findings

_None._

## Hints

- A section with a directory, such as `[Migrations/*.cs]` of the README example, is matched against the path as it was typed. On a case-insensitive file system, `reihitsu-format migrations` then misses the section, while a build that takes the spelling from the disk matches it. CLI-028 decides it ("the file's full path as the CLI selects it"), so it is no finding. By reading; not run on such a file system.

## Follow-up candidates

_None._
