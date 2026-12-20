Role: auditor
Commit: 0950c33a22a57205184bfb0618e2b187663d70fb
Verdict: findings

The prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Scope

Full audit of thoenissen/Reihitsu#2227, head `0950c33a22a57205184bfb0618e2b187663d70fb` against `origin/main` `681eb32c2a25c6f0650c016882e94a6d05779b12`.

State check:
- The checkout is the head SHA.
- `git ls-remote origin refs/heads/main` gives `681eb32c…`, and `git merge-base --is-ancestor` confirms that it is merged.
- The diff matches handovers 01–10: specs, change doc, the RH0001 `formatting` section, the formatter context and entry points, the CLI option, lookup, and stop rule, 16 code-fix call sites, and tests.
- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

What I did:
- Read the production diff in full.
- Opened every counterpart named below: `ConfigurationManager` with RH0001's analyzer, `FormatCommandHandler.CollectFiles`, `DefaultFileSystem.ReadFileAsync`, `PathComparison`, every `new FormattingContext(` in `src`, `FormatSplitFieldInContext`/`FormatContext`, the RH7101 fix, `PipelineTraceCommand`, `OrganizeUsingDirectivesInDocumentAsync`, the benchmark, the tooling, and the CI workflows.
- Checked the requirements of the run against the code, and every example and input class listed in 02, 04, and 06.
- Re-ran no test. The roles' focused results and the cleaner's Release build stand, and no finding depends on a test run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterMaximumLineLengthTests.cs`: `EntryPointPassesTheCallersMaximumLineLengthToEveryPhase`, `EntryPointWithoutMaximumLineLengthPassesTheDefaultToEveryPhase`; production paths `ReihitsuFormatter.FormatNodeInDocumentWithContextAsync` → `FormatSplitFieldInContext` (two `FormatContext` runs, `ReihitsuFormatter.SplitField.cs` l. 181 and l. 208), and its `targetNode == contextNode` delegation (`ReihitsuFormatter.cs` l. 267–270) | FC-016, FC-017 | – | same requirement | FMT-PIPE-040 requires every context the run makes, and every copy of it, to carry the caller's value. `FormatNodeInDocumentWithContextAsync` builds its contexts on three paths. The test reaches only one of them: method `M` with its class as context, which is the general `FormatContext` path. The split-field path is untested, and so is the `target == context` delegation. No test observes the split-field path, although it is what a shipped fix runs: RH7101 calls `FormatNodeInDocumentWithContextAsync(document, fieldDeclaration, fieldDeclaration.Parent, …, CodeFixLineLength.NoLimit)` on a field with several declarators, so `SplitsFieldDeclaration` holds. `rg ObserveContexts tests` finds only the formatter test above, `DefaultSourceFormatterTests`, and the RH3202 test. The code passes the value today: both paths forward the parameter, and `FormatContext` builds the context with it. But a change that passed `FormattingContext.DefaultMaximumLineLength` there would leave every test green. Members that hold, and are tested: `FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNode`, both public `FormatNodeInDocumentAsync` overloads, the internal kept-lines overload, `WithKeptParts`, and the general path of `FormatNodeInDocumentWithContextAsync`. | Add two rows to both observer tests. The first is a field declaration with two declarators as the target and its type as the context (the split-field path), and it should assert that the contexts of both `FormatContext` runs carry the value. The second passes the method as both the target and the context. This is test-only. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which file is the nearest configuration file (`ConfigurationFileLookup.FindNearest`) | `fileSystem.FileExists(Path.Combine(dir, "reihitsu.json"))` for the file's directory and each directory above it, as the path is written; `File.Exists` is false for a directory | `ConfigurationManager.GetConfiguration`: the first additional file whose name equals `reihitsu.json` case-insensitively (RH0001-001) | They differ only for a name in another case on a case-sensitive file system. CLI-026 and the change doc (decision row 4) decide this, and `FileNameDifferingInCaseIsNotTheConfigurationFile` pins it | holds |
| The cache of `FindNearest` | Every directory searched before a hit or the root gets the result. A cache hit sets `nearest` via `TryGetValue`, and a miss resets it to `null` | The same walk without the cache | I traced both a hit and a miss at the root: the results are equal. Directories are compared with `PathComparison.Comparer`, the comparer `CollectFiles` deduplicates with | holds |
| Whether the run stops (`errorLines.Count > 0`) | Every entry of `ConfigurationLoadResult.Errors` from `ConfigurationManager.LoadConfiguration`, plus a read failure | RH0001 reports every entry of `configuration.Errors` (`RH0001…Analyzer` l. 89–91). RH0001-009 problems that are ignored never enter `Errors` | They agree. The CLI's own read failure replaces RH0001's "could not be read" text, as CLI-027 states | holds |
| Order of the error lines | Configuration paths are distinct by `PathComparison.Comparer`, then ordered with `StringComparer.Ordinal`. Within a file, problems keep a stable `OrderBy(Span.Start)` | CLI-027: "full paths, compared ordinally … positions of its problems" | They agree. Errors without a span (empty file) have start 0, and a file has only one of them | holds (see *Hints* 1) |
| `--max-line-length` skips reading | `_maxLineLength != null` before `ConfigurationFileLookup.CheckAsync` | CLI-025, CLI-027 "MUST NOT read any configuration file" | They agree. `MaxLineLengthReadsNoConfigurationFile` asserts that nothing is read | holds |
| The known setting of `formatting` (`ParseSetting`) | `propertyName` after JSON unescaping (`reader.GetString()`), compared ordinally with `maximumLineLength` | `readSettingNames` (ordinal) for RH0001-008. `ParseSettingsSection` reports unknown settings once for all three sections | They agree on case and escapes. The design and naming paths keep their texts, spans, and order (the RH0001 suite passes, per 07) | holds |
| The no-limit value a fix passes | `CodeFixMaximumLineLengthTests.IsLargestLength`: a constant `int` equal to `int.MaxValue`, behind conversions | `CodeFixLineLength.NoLimit = int.MaxValue` | They agree. `rg` finds 16 call sites, all passing `NoLimit` | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Default maximum line length 150 | `FormattingContext.DefaultMaximumLineLength` (`rg -n "\b150\b" src --glob '*.cs'`). The other hits are XML docs and the usage text that CLI-025 prescribes. `TriviaFreeMeasurement.LineLimit = 150` (Tooling) is the measurement's own accepted-gap rule in `sdd/policy.md`, not this setting | one owner |
| What a `reihitsu.json` means: rules and texts | `ConfigurationManager` only. The CLI calls `LoadConfiguration` and holds no parser. `ConfigurationFileName` is shared, and `LaneClassifier` lists the name for tooling only | one owner |
| Range 1–2147483647 | `ConfigurationManager.ParseLimit` (JSON) and `Program.TryParseWholeNumber` (argv, shared with `--max-parallelism`) | Two grammars over different inputs. CLI-025 and the change doc decide that the option is parsed like `--max-parallelism`, and the range agrees by statement. They are not one decision. No finding |
| The no-limit value of code fixes | `CodeFixLineLength.NoLimit` (`rg "int\.MaxValue|2147483647" src/Reihitsu.Analyzer.CodeFixes`) | one owner |
| Problem texts the CLI writes | `ConfigurationValidationError.Message` from `ConfigurationManager`. RH0001 adds its prefix through its own resource, and the CLI writes the message without it | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ReihitsuFormatterMaximumLineLengthTests.EntryPoint…ToEveryPhase` (5 rows, 2 tests) | Every context a phase receives carries the caller's value, or 150 | Any context with another value; no context at all | `FormattingPipeline.ObserveContexts` (`AsyncLocal`), `Assert.IsNotEmpty` + `TrueForAll` | Adequate per path it reaches; two paths of one entry point are unreached (finding 1) |
| `…LayoutOnlyMode…` (2 tests) | The `WithKeptParts` copy and the internal kept-lines overload carry the value, also `int.MaxValue` | A context with `KeptParts != null` and another value | same | adequate |
| `…WholeDocumentOutputIsTheSame…`, `…NodeLevelOutputIsTheSame…` | Output is the same for every value, under LF and CRLF, and stable on a second pass | Any difference in text | Exact string equality | adequate (FC-010, FC-017) |
| `RH3202…VerifyFixFormatsWithoutAMaximumLineLength…` (120, none, 0) | The fix passes `int.MaxValue` whatever the file holds, and the result is unchanged | A phase that sees another value; a changed result | `Verify` (also Fix All) inside `ObserveContexts` | adequate |
| `CodeFixMaximumLineLengthTests` (3 tests) | Every call of the three entry points in `src/Reihitsu.Analyzer.CodeFixes` passes the constant `int.MaxValue` | A call without the value, with another constant, with a variable, or used as a method group | Semantic scan, with the checker tested on 19 fixture rows | adequate (see *Hints* 2) |
| `FormatCommandHandlerConfigurationCheckTests` (10 tests) | A stop writes exactly the error lines in order, nothing on standard output, no C# read, no write, and no format call | Any extra line, read, write, or format; wrong order | `AssertStopped` with `Assert.AreSequenceEqual`, `RecordingFileSystem` | adequate |
| `CliConfigurationCheckEndToEndTests` (5 tests) | Through `Program.Main` on the real file system: each CLI-027 row, the option bypass, BOM, and undecodable bytes | Wrong text, exit code, or output | Exact console capture | adequate (FC-033) |
| `FormatCommandHandlerMaximumLineLengthTests` (11 tests) | The length per file from the nearest file; no fall-through; directory passed over; case; BOM/UTF-16; parallelism | Another value per file | Real file system, `ISourceFormatter` substitute recording the `int?` per path | adequate |
| `ProgramTests` / `CliMaxLineLengthEndToEndTests` | Parsing, messages, precedence, last value wins, usage lines | Another message, value, or exit code | Exact equality | adequate (FC-003 at 0/1 and 2147483647/2147483648) |
| `DefaultSourceFormatterTests` (2) | `null` gives 150 and a value is forwarded | Another value in any phase | `ObserveContexts` | adequate |
| RH0001 tests (16 new, 4 changed) | Texts, spans, and RH0001-008/009 for `formatting` | Another message or location | Verifier with additional file | adequate |

## Failure classes dismissed
- FC-001, FC-002, FC-003: no formatter or fix guard changed. The new predicates are the ones under *Guard scope*. Each boundary is tested on both sides: 0/1 and 2147483647/2147483648; the option present or absent; the nearest file against one further up; a problem RH0001 reports against one RH0001-009 ignores; ordinal order.
- FC-004, FC-005, FC-019, FC-020, FC-021: no token, trivia, or gap is edited. The output is the same for every value.
- FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045: no rewrite, rename, or type reading.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no fix's result, offer, or formatted node changes. Only the value passed changes.
- FC-010, FC-011, FC-012, FC-013, FC-014: no phase reads the value (`MaximumLineLength` has no reader in `src/Reihitsu.Formatter`).
- FC-015: see *Policy ownership*.
- FC-016: enumerated. The 16 code-fix sites are covered statically. The formatter's internal paths are finding 1. `PipelineTraceCommand` and `OrganizeUsingDirectivesInDocumentAsync` build their contexts without a length; they are follow-up candidates already in `00-lead.md`.
- FC-017: see *Assertion adequacy*.
- FC-028: `NodeLevelOutputIsTheSameForEveryMaximumLineLength` covers `FormatNode` against the document-scoped entry points.
- FC-031: I read every changed summary and param, including `ParseDesignSetting`, `ParseSettingsSection`, `ParseLimit`, `TryParseWholeNumber`, `ApplyOptionValue`, `ISourceFormatter`, `FormattingContext`, and `WithKeptParts`. All describe the new code.
- FC-032: no result was reused across a compiled change. The cleaner's Release build is on `3dc08d5c`, and the later commits are tests, handovers, and a tooling-only `main` merge.
- FC-033: covered by real file-system and end-to-end tests.
- FC-034, FC-035: no bug reproduction. The expected values come from the spec and the maintainer's rows.
- FC-037: not a text-only change.
- FC-038 to FC-042: no shape is declared unsupported.
- FC-044: no guard models a computed result.
- FC-046: the CLI lookup is linear in files × path depth, with a per-directory cache. The scan is test code.
- Matrices for every change: none applies. No token is removed, no gap is handled, no node type is handled, nothing is picked by position, no type is read, no anchor is used, and no ordering move is made.

Check 11: no special case serves a rare input class. The production code is plumbing plus the configuration check. Check 9: no edit lies outside the run's scope. The 73 cref edits in formatter tests follow the signature change.

## Architecture findings
_None._

## Hints
1. **Error-line order when directory names differ in case (check 10).** `ProblemsOfSeveralConfigurationFilesAreWrittenInOrdinalPathOrder` rows `a`/`B` assert `B` before `a`. This holds only under the ordinal reading. The maintainer's answer (batch 3, 1A) says "path order". The ordinal reading comes from decision row 14, which records it as "Shown in batch 3". If the batch-3 rows named the ordinal comparison, or showed a case-differing pair, the value is decided. If they showed only `/work/a` and `/work/b`, the `a`/`B` order is an undecided output, and the lead asks it. I cannot check the chat message.
2. `CodeFixMaximumLineLengthTests.EveryCodeFixCall…` asserts `callCount > 0`, not the 16 sites, and does not assert that the scanned compilation is free of errors. A call whose receiver `ReihitsuFormatter` failed to bind would be skipped silently. This is theoretical today: the type binds through the host references, and a failed overload is reported as "could not be bound".
3. The production pipeline now carries a test seam: an `AsyncLocal` read before every phase (`FormattingPipeline.ObserveContexts`). It costs one null check per phase. The lead decided it (decision row 6); this is noted for the record.

## Follow-up candidates
_None._ The candidates in `00-lead.md` stand: `PipelineTraceCommand`, `OrganizeUsingDirectivesInDocumentAsync` / `FormatDocumentationElementInDocumentAsync`, the README sentence, the root `reihitsu.json`, and package documentation.
