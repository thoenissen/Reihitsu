Role: auditor
Commit: 04e617ea75591aed787605209032a1124670856a
Verdict: #2011: findings; #2013: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore.

## thoenissen/Reihitsu#2011

### Scope
Full audit of head 04e617e against base `origin/main` 774610030c5e7c4e859db357dd72508b359e6b96. The checkout is 04e617e with a clean tree, `git fetch origin main` gives 7746100, and that commit is an ancestor of HEAD. The diff (`git diff --stat origin/main...HEAD`) matches what the handovers describe: the new `CompileFixtureCommand`, `ExitCodes.CompileErrors`, `FixtureRunner.GetLibraryCompileErrorsAsync` and the shared `GetErrorDiagnosticsAsync`, the `--lang-version` parser moved to `internal` in `CodeFixRunCommand` (decision 4), the wrapper, the shim and its props file, `scripts/README.md`, `squad/roles/spec-author.md`, `squad/roles/skeptic.md` (decision 5), and three test files.

The issue's "Done when" is met. A documented command (`scripts/compile-fixture.sh`, `scripts/README.md` *The fixture compiler*) prints the compiler errors and exits 1 on a fixture that does not compile. Both outcomes are tested at the command level and through the wrapper, and `squad/roles/spec-author.md` step 8 names the command and keeps "parsed only" only for a fragment that does not compile as written.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Tooling.Test/Unit/CompileFixtureCommandTests.cs`: `ExecuteAsyncCompilesEveryFixtureBelowADirectory`, `ExecuteAsyncPrintsEveryErrorOfAFixtureInSourceOrder` | FC-017 | – | PR-introduced | Two ordering guarantees that `scripts/README.md` and the test summaries state are tested with fixtures that already arrive in the asserted order, so deleting the sort leaves each test green. The class is "an order the command imposes", with two members, and both fail. **(a) Ordinal order across fixtures:** `A.cs` sorts ahead of `nested/B.cs` under ordinal, culture, and case-insensitive comparison alike, so an `OrderBy` with another comparer passes too. **(b) Source order within a fixture:** the two-CS0246 fixture's errors come from the same compilation stage in declaration order. I checked the raw order with a scratch app that compiles `internal class Sample { private Missing _field; private int _x }` (CS0246 at 3,13 and CS1002 at 5,19) directly: `Compilation.GetDiagnostics()` returns CS1002 *first*, because parse errors come before declaration errors. `compile-fixture.sh` on the same file prints 3,13 and then 5,19, so the code is right but the test cannot show it. The other asserted values hold: the header count, the error line right after its header, CRLF positions, one project per fixture, the warning filter, the summary, the exit codes, and the argument errors. The `ThenBy(Id)` tie-break is not a documented guarantee, so it needs no test. | (a) Add fixtures whose ordinal and culture orders differ, such as `B.cs` and `a.cs` (ordinal puts `B.cs` first), and assert that order. (b) Use a fixture with a semantic error ahead of a parse error, such as the one above, and assert that the earlier position is printed first. |
| 2 | medium | `src/Reihitsu.Tooling/CompileFixtureCommand.cs` `ExecuteCoreAsync` (lines 96–98); `src/Reihitsu.Tooling/CodeFixRunCommand.cs` `ExecuteCoreAsync` (173–175) and `RunFixturesAsync` (227) | FC-015 | – | PR-introduced | The rule for which files of a directory are fixtures, in what order, and under which display path now has two owners. Both copies are `Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories).OrderBy(..., StringComparer.Ordinal)` with `Path.GetRelativePath(dir, fixture).Replace('\\', '/')`, and the new copy's comment points at the old one ("as in the code-fix fixture runner"). The two copies agree today, but the diff gives no reason for having two, and nothing keeps them equal. This is the same structure the lead removed for the `--lang-version` parser in decision 4, where a second copy was judged to be a second statement of the rule. | One internal helper that both commands call, returning the ordered `(FullPath, DisplayPath)` list, next to the shared `--lang-version` parser and with no new type. Or, if the lead keeps two copies, record why. |
| 3 | low | `scripts/README.md` *The fixture compiler*, second paragraph; `scripts/compile-fixture.sh` header comment | – (documentation) | – | PR-introduced | "The compilation is a library against the framework references of the running host" and "as a library against the framework references" are wrong. `FixtureRunner.CreateDocument` references every `TRUSTED_PLATFORM_ASSEMBLIES` entry of the host. For the shim, that includes Roslyn, the Reihitsu assemblies, and their dependencies, all on .NET 11. Run through `scripts/compile-fixture.sh`, the fixtures `using Microsoft.CodeAnalysis; internal class Sample { private SyntaxNode _node; }` and `internal class T { private int _x = Reihitsu.Tooling.ExitCodes.CompileErrors; }` both report `compiles`. The analyzer test harness compiles against `ReferenceAssemblies.Net.Net90` only, so an example that uses a Roslyn or Reihitsu type, or an API newer than .NET 9, reads as compiling here and then fails in the test implementer's test. The same paragraph's "in the same ad-hoc project the code-fix fixture runner analyzes in" leaves out that the output kind differs (library here, the workspace default there). | Text only: name the actual reference set (every assembly the running host was started with: the .NET 11 framework, Roslyn, and the Reihitsu assemblies) and the output-kind difference. Narrowing the references would also change `apply-fix` through the shared `CreateDocument`, so it is a follow-up if wanted, not part of this repair. |
| 4 | low | `src/Reihitsu.Tooling/FixtureRunner.cs` class summary; `src/Reihitsu.Tooling/CodeFixRunCommand.cs` class summary | FC-031 | – | PR-introduced | Each class gained a member its class summary does not cover. `FixtureRunner` is "Runs the code-fix surface over a single fixture under a single line ending", but it now also has the public `GetLibraryCompileErrorsAsync`, which runs no code fix and takes no line ending. `CodeFixRunCommand` is "Runs the code-fix surface of one diagnostic ID…", but it now also holds the assembly's one `--lang-version` parser, which `CompileFixtureCommand` calls. | Text only: extend both class summaries, for example "…and compiles a fixture on its own" and "…and owns the `--lang-version` parser every command of this assembly uses". |

`verify-text-only.sh` can prove findings 3 and 4 alone, since they touch only Markdown, a Bash comment, and XML summaries. Findings 1 and 2 change tests and production code, so the run gets a repair round.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Output kind of the compilation (`outputKind is { } kind`) | The project `CreateDocument` builds; only the compilation options change | `GetCompileErrorsAsync` passes `null` and keeps the workspace default, which is the project the analyzer reports in | `apply-fix` behaves as before (`IsSubsetOf` over the same ID set, now built from an ordered array); the new command alone compiles a library | holds |
| Error filter `Severity == DiagnosticSeverity.Error` | Every diagnostic of `Compilation.GetDiagnostics`, syntax included | Same expression, now in one place for both callers | One owner | holds |
| File or directory (`File.Exists` then `Directory.Exists` on the full path) | The argument as given, resolved against the working directory | `apply-fix` accepts a directory only; neither command looks at a file's extension | A file argument of any extension is compiled, which the README states ("A file argument is compiled under its file name") | holds |
| An empty directory is an error (`fixtures.Count == 0`) | `*.cs` below the directory, recursive | `CodeFixRunCommand` gives the same check and message form | Agrees | holds (owner duplication: finding 2) |
| Option versus positional (`state.PositionalOnly == false && …`, `StartsWith('-')`) | Each argument | `CodeFixRunCommand.TryParseArgument` | Same order: help, `--`, `--lang-version`, unknown option, positional. `--lang-version --help` makes `--help` the value and gives the same invalid-value error as `apply-fix` | holds |
| Missing path (`string.IsNullOrWhiteSpace(path)`) | The parsed path, after the loop, unless `--help` was given | `apply-fix`'s positional count check | Agrees; `""` after `--` gives "expected one fixture file or directory." | holds |
| Wrapper exit mapping (`0` gives 0, `11` gives 1, anything else gives 2) | The `dotnet run` exit code | Shim: `CompileErrors` (1) becomes 11, everything else passes through | `apply-fix.sh`'s mapping minus its redundant `2) exit 2` branch; a build or launch failure (1) becomes 2 | holds; `CompileFixtureWrapperExitCodeTests` pins 0, 1, 2 |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| `--lang-version` parsing in `Reihitsu.Tooling` | `rg -n "LanguageVersionFacts.TryParse\|TryParseLanguageVersion" src`: `CodeFixRunCommand.TryParseLanguageVersion` (the only one in `Reihitsu.Tooling`, called by both commands); outside the assembly, `Reihitsu.Cli/Program.cs` and `Reihitsu.Cli/Diagnostics/PipelineTraceCommand.TryParseLanguageVersion` | One owner within the assembly, and its summary says so. The two `Reihitsu.Cli` owners predate the run (follow-up candidate) |
| Language-version resolution | `LanguageVersionResolver.Resolve` / `ExceedsMaximum` (`Reihitsu.Formatter.Utilities`), called by the shared parser and by `Reihitsu.Cli` | One owner |
| Ad-hoc fixture project (references, parse options, generated-code override) | `rg -n "AdhocWorkspace\|TRUSTED_PLATFORM_ASSEMBLIES" src/Reihitsu.Tooling`: only `FixtureRunner.CreateDocument` | One owner; the reference set is misdescribed (finding 3) |
| Fixture selection and display path | `rg -n "EnumerateFiles\|GetRelativePath" src/Reihitsu.Tooling`: `CompileFixtureCommand.ExecuteCoreAsync`, `CodeFixRunCommand.ExecuteCoreAsync` / `RunFixturesAsync` | Two owners: finding 2 |
| Wrapper option loop (`--no-install`, `--`) | `rg -n positional_only scripts`: `apply-fix.sh`, `compile-fixture.sh` | Each wrapper parses its own arguments, the repository's pattern for every script (`benchmark.sh` has its own loop as well). The two loops are byte-identical apart from names (checked with a `diff` after renaming), so they agree; accepted |
| Error ordering | `FixtureRunner.GetErrorDiagnosticsAsync` | One owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ExecuteAsyncReportsACompilingFixtureFileAtSuccessExitCode` | A compiling type-only fixture: header `compiles`, no error, summary, exit 0, empty stderr; with no entry point, it also pins the library output kind | An exe compilation (CS5001), a stray error line, a wrong summary | `TemporaryDirectoryFixture` (byte-exact UTF-8 without BOM) | adequate |
| `ExecuteAsyncPrintsTheCompileErrorOfANonCompilingFixtureFile` | Header with count, followed directly by `D.cs(3,13): error CS0246: …`; exit 1 | Wrong position, ID, path, separate header, exit code | same | adequate |
| `ExecuteAsyncPrintsTheParseErrorOfAFixtureThatDoesNotParse` | A parse error counts as a compile error | A parse failure treated as a run failure (exit 2), or no line | same | adequate |
| `ExecuteAsyncPrintsEveryErrorOfAFixtureInSourceOrder` | Every error, in source order | Errors emitted out of source order and left unsorted | same | **weak: finding 1 (b)** |
| `ExecuteAsyncDoesNotPrintOrFailOnAWarning` | Warnings are neither printed nor counted | A CS0168 line, or exit 1 | same | adequate; both sides of the severity condition are covered together with the error tests |
| `ExecuteAsyncCompilesAgainstTheFrameworkReferences` | Framework types resolve | CS0246 / CS1061 for `List<T>` / `Sum` | same | adequate for what it states; it does not pin that the references are *only* the framework's, and they are not (finding 3) |
| `ExecuteAsyncReportsTheSamePositionForACarriageReturnLineFeedFixture` | CRLF gives the same line and column | A column or line shifted by the CR | same | adequate |
| `ExecuteAsyncCompilesEveryFixtureBelowADirectory` | Recursive selection, forward-slash relative paths, non-C# files ignored, ordinal order, summary, exit 1 | A missing nested file, `notes.txt` reported, wrong summary; ordering is not falsified | same | **weak on ordering: finding 1 (a)**; the rest is adequate (the `\` replacement cannot be observed on Linux, where the scripts run) |
| `ExecuteAsyncReportsADirectoryOfCompilingFixturesAtSuccessExitCode` | All compile: exit 0 and summary | Exit 1, or a wrong count | same | adequate |
| `ExecuteAsyncCompilesEachFixtureInItsOwnProject` | Two identical declarations do not collide | CS0101, or a count of 1 | same | adequate |
| `ExecuteAsyncRejectsAMissingFixturePath`, `…ADirectoryWithoutAFixture` | Exit 2 with the stderr message and no summary | A summary printed, or exit 0 or 1 | same | adequate |
| `CompileFixtureCommandArgumentTests` (14 tests and rows) | The language version reaches the compilation (CS8967 below 11, none from 11 on, `latest`, default, `preview` lowered with the exact warning); argument errors give exact message, usage, and exit 2; `--help` usage is exact; `--` | A version ignored (the CS8967 rows flip), a message changed, a missing usage, an option read after `--` | same | adequate. The `preview` warning fixes `15.0`, as `CodeFixRunCommandLanguageVersionTests` does, so both tests change together when the maximum moves |
| `CompileFixtureWrapperExitCodeTests` (3) | Process exit codes 0, 1, 2 through `bash` and the 11 transport code | A tool failure read as 1, or a compile error read as 2 | `FixtureDirectory`, `bash` process | adequate; the wrapper's `--` / `--no-install` loop has no test of its own (hint) |

### Failure classes dismissed
- FC-001, FC-002, FC-003: no formatter or analyzer guard changed. The tooling predicates are traced under *Guard scope*, and both sides of the severity boundary are tested (an error test against the warning test).
- FC-004, FC-005, FC-019, FC-020, FC-021 and the trivia matrices: the command only reads and compiles a fixture and rewrites nothing. A `#error` directive is reported as CS1029 (observed through `scripts/compile-fixture.sh`).
- FC-006, FC-022 to FC-027, FC-029, FC-036: no rewrite, no rename, no node handling.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code fix changed. `apply-fix`'s compile check keeps its default output kind and the same error-ID set (traced: `GetCompileErrorsAsync` passes `null`).
- FC-010 to FC-014, FC-028, FC-038 to FC-043: no formatter phase, entry point, rule, or unsupported shape is involved.
- FC-015: one failing member, finding 2; the other owners are under *Policy ownership*.
- FC-016: the copy that decision 4 removed has no sibling left in `Reihitsu.Tooling` (`rg` above). The `Reihitsu.Cli` copies are outside the assembly and predate the run (follow-up candidate).
- FC-017: finding 1; everything else under *Assertion adequacy*.
- FC-031: the changed methods' summaries match the new code (`GetCompileErrorsAsync` now names the output kind, `TryParseLanguageVersion` names its callers and the prefix, `ExitCodes.Success` names the compile); the class-level gaps are finding 4.
- FC-032: the implementer's tooling run (287 passed) and the cleaner's Release build and filtered runs came after eb2a4ee, the last C# commit. Every later commit is a handover.
- FC-033: `TemporaryDirectoryFixture.CreateFile` writes the bytes as given, so the CRLF fixture reaches the compiler as CRLF.
- FC-034: the reported use, compiling a spec example directory, is what the directory test and the wrapper tests do.
- FC-035: the expected compiler facts come from a direct `CSharpCompilation` outside the repository (`01-test-implementer.md`), not from the command.
- FC-037: no text-only claim is made.
- FC-044: the command reads the compiler's own diagnostics and models nothing.

### Architecture findings
`CompileFixtureCommand` and `CodeFixRunCommand` both own the rule for which files under a directory are fixtures, in what order, and under which display path: one rule stated in two places (finding 2). It does not fail today. It is the same structure decision 4 removed for the `--lang-version` parser, and the new copy was introduced by this run.

### Hints
- `CompileFixtureCommand` takes its option parser from `CodeFixRunCommand`, so one command depends on another. Decision 4 accepted this to avoid a new type (escalation 9). The class summary gap that follows from it is finding 4.
- No test covers `compile-fixture.sh`'s own `--` / `--no-install` loop. It is a byte-identical copy of the loop that `ApplyFixWrapperPositionalArgumentTests` pins for `apply-fix.sh`.
- `Diagnostic.ToString()` formats the message in the current UI culture. Where localized Roslyn resources are installed, messages are not in English. The tests assert only the culture-invariant prefix and the quoted name.

### Follow-up candidates
- `--lang-version` parsing has three owners in two assemblies: `Reihitsu.Cli/Program.cs`, `Reihitsu.Cli/Diagnostics/PipelineTraceCommand.TryParseLanguageVersion`, and `Reihitsu.Tooling/CodeFixRunCommand.TryParseLanguageVersion`. `PipelineTraceCommand` and `Reihitsu.Tooling` give the same error texts, and `Program`'s differ (for example "Invalid value…" with a capital I). The structural cause is one rule stated in more than one place. This predates the run, which only consolidated the copies inside `Reihitsu.Tooling`.
- If the lead wants compile results that match the test harness: `FixtureRunner.CreateDocument` references the whole `TRUSTED_PLATFORM_ASSEMBLIES` set of the host, and `apply-fix` and `compile-fixture` share it (see finding 3).

## thoenissen/Reihitsu#2013

### Scope
Full audit, same SHAs as above. The diff for this issue is Markdown only: `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `squad/lead.md`, `squad/lanes.md`, `squad/roles/{cleaner,issue-manager,skeptic,spec-author,test-implementer}.md`.

Check 1, item by item against the "Done when" (each item stated once, in its named file):
1. `sdd/policy.md` *Issue intake* is the one statement; `squad/lead.md` section 1 step 2 points to it without restating it. `squad/README.md` *Issues are hypotheses* does not contradict it. Holds.
2. `sdd/asking-the-maintainer.md` *Output questions*: complete lists, both sides of a boundary in the same batch, and a new rule confirmed with concrete inputs and outputs. Holds.
3. `squad/lead.md` section 3 has the `Lane:` line as a proposal, tooling-only paths claimed as tooling, and "Done when" with a characterization test claimed as tests. `squad/roles/issue-manager.md` step 3 has the `Lane:` line written from the lane-check categories. I checked that `squad/**` is tooling in the `scripts/README.md` table. Holds.
4. `squad/roles/test-implementer.md`: `FixedState.MarkupHandling = MarkupMode.Allow`. Repository practice agrees: `RH5104CommentsMustBeOnTheirOwnLineAnalyzerTests`, a `BatchCodeFixTestsBase` class with Fix All iterations, sets only `FixedState` and passes. Holds (see the hint).
5. `squad/lanes.md`: the tooling cleaner cell and the sentence naming the build files. `squad/roles/cleaner.md` points there (decision 3). No other file states when the cleaner runs in the tooling lane (`rg -i cleaner` over `squad/lead.md`, `squad/README.md`, `squad/several-issues.md`, `.claude/agents/README.md`). Holds.
6. `squad/roles/spec-author.md` step 2 has both bullets. Holds.
7. `squad/roles/skeptic.md` question 7 has the `rg` of `src/Reihitsu.Core` before a new guard. Holds.

`MarkdownLinkTests` and `SquadNoteReferenceTests` passed in the implementer's architecture run, and no heading changed. Checks 8 and 9: no tracker number, no note path, no edit outside the items apart from decisions 3 and 5, which are recorded.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

### Guard scope
_N/A — process Markdown only; no predicate changed._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Agent-footer comments are not clarifications | `sdd/policy.md` *Issue intake* (statement); `squad/lead.md` section 1 (pointer) | One owner |
| Tooling-lane cleaner skip | `squad/lanes.md` (table cell and sentence); `squad/roles/cleaner.md` (pointer) | One owner |

### Assertion adequacy
_N/A — no test was added or changed for this issue._

### Failure classes dismissed
Every class in the catalog concerns analyzers, code fixes, formatter phases, or tests. A change to process Markdown reaches none of them. FC-037 does not apply because no `.cs` file is involved.

### Architecture findings
_None._

### Hints
- Item 4's second clause, "without it, the markup in the fixed state is not read as an expected diagnostic", is broader than the verifier's default. The default (`IgnoreFixable`) ignores markup only for the fix's fixable IDs and reads markup of any other ID. That is the case the sentence is about, so it costs nothing as written.

### Follow-up candidates
_None._

## Whole run

- State: checkout 04e617e, clean; `origin/main` 7746100 merged; the diff matches the handovers.
- Check 9 (scope): every path is inside the two issues, decisions 3 to 5, or `sdd/work/fixture-compile-playbook/`. I did not re-run the lane check; the spec checker's `LANE CHECK: confirmed — claimed tooling, diff needs tooling` stands, since no path was added after it.
- Check 10 (visible output): _N/A_. The diff changes no formatter output, diagnostic, code-fix result, rule page, or `reihitsu-format` behavior. Repository tooling is internal (`squad/maintainer.md`).
- Check 11 (cost of special cases): _N/A_. No production code for a rare input class, and no unsupported shape.
- Comments: no `TODO`, no tracker reference in any added line (`rg` over the added lines of `src`, `scripts`, `tests`, `squad`, and the two `sdd` files).
- Executed: `scripts/compile-fixture.sh` on a scratch directory with a Roslyn-typed fixture, a Reihitsu-typed fixture, top-level statements (CS8805), and `#error` (CS1029) in a directory whose name has a space; also on a file with a semantic error ahead of a parse error (printed in source order). A scratch file-based app outside the repository showed Roslyn's raw diagnostic order. No repository file was changed.
