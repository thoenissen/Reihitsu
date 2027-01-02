# Repository scripts

Bash entry points for building, testing, formatting, and proving changes, on Linux and macOS, so the repository instructions, the squad roles, and a developer shell all drive the same commands. The repository ships no PowerShell variants.

Each script resolves the .NET SDK itself through `lib/dotnet-env.sh`: it probes `dotnet --list-sdks` first and installs the required SDK into `$HOME/.dotnet` **only** when it is missing. On an image that already ships the SDK, that step is a no-op and nothing about the environment changes. Pass `--no-install` to turn a missing SDK into a failure instead of an installation — use it in any environment that must not change, such as a sandbox with a preinstalled SDK.

Scripts can run at the same time in one checkout; their builds take turns ([Scripts that run at the same time](#scripts-that-run-at-the-same-time)). No script writes a NuGet package: `build.sh` compiles `src/Reihitsu.Cli` and `src/Reihitsu.Analyzer.Package` without packing them. A direct `dotnet build` of either project or of the solution writes the packages, which is how the release workflow produces them; for a local package, run `dotnet build src/Reihitsu.Cli -c Release` or `dotnet build src/Reihitsu.Analyzer.Package -c Release`.

A script that starts an app — `format.sh`, `trace.sh`, `benchmark.sh`, `apply-fix.sh`, `compile-fixture.sh`, `trivia-free.sh`, `verify-text-only.sh`, and `lane-check.sh` — prints on standard output only what the app reports there; for `lane-check.sh`, that includes the line about the text-only proof. It builds the app first, on every run, through `reihitsu_build_app` in `lib/dotnet-env.sh`, which sends everything the build prints, warnings and errors alike, to standard error, and then starts it with `dotnet run --no-build`; a new script does the same. When the build fails, the script exits with `2` and prints no report. When a script has to install the SDK, the message announcing it and the installer's output go to standard error too. The text-only proof that `lane-check.sh` runs is the one exception: the script keeps only the verdict line of that proof, so nothing the build of the proof app prints is shown, warnings and errors alike. When that build fails, `lane-check.sh` does not stop: it prints `TEXT-ONLY PROOF: not available (exit code 2)`, classifies every C# file by its path, and exits with the result of the classification. Run `verify-text-only.sh` on its own to see the errors.

Paths are resolved against **your** working directory, not the repository root: the scripts address the solution, the test projects, and the CLI by absolute path instead of changing directory, so `scripts/format.sh Foo.cs` from a subdirectory means the `Foo.cs` next to you.

An unused `using` directive fails every build, in Debug as in Release: the root `Directory.Build.props` enforces code style in every project of `Reihitsu.sln`, the file-based apps under `scripts/` import the same setting from `CodeStyle.props`, and the root `.editorconfig` makes IDE0005 an error. Because the rule holds in both configurations, a directive left in `Reihitsu.Cli`, in a project a script builds or references, or in a script app's own file stops that script with `error IDE0005` until it is removed — `build.sh` and `test.sh`, which build in Release by default, as well as `format.sh` and the script apps, which are built in Debug.

| Script | Purpose |
|---|---|
| `prepare.sh` | Verify the toolchain, installing the SDK only if needed |
| `build.sh` | `dotnet build Reihitsu.sln`, in Release unless `--configuration Debug`, optionally recorded in the [timing log](#the-timing-log) |
| `test.sh` | Run one test project or the default set ([The default test run](#the-default-test-run)), with an optional focused filter and configuration, under a [hang timeout](#hang-timeout), reporting every [failing project](#failing-projects) at the end, optionally recorded in the [timing log](#the-timing-log) |
| `format.sh` | Format the given paths through `Reihitsu.Cli`, with the options `reihitsu-format` takes; exits with the CLI's exit code, or `2` when the script itself could not run, for example because the build failed |
| `trace.sh` | Trace source changes at each top-level formatter phase without modifying the input |
| `benchmark.sh` | Time released `reihitsu-format` versions from NuGet on a fixed corpus, in total and per file |
| `apply-fix.sh` | Run one diagnostic's code-fix surface over a fixture directory, under LF and CRLF, or list its diagnostics without a fix |
| `compile-fixture.sh` | Compile a fixture file or every fixture below a directory and print its compiler errors |
| `trivia-free.sh` | Measure how completely the formatter decides the gaps between tokens of C# written without trivia |
| `verify-text-only.sh` | Prove that a change carries no compiled behavior |
| `lane-check.sh` | Confirm the squad lane a run claimed against the paths its diff changes |
| `usage.sh` | Report the token usage of a Claude Code session and of every subagent it spawned |

## Examples

```bash
scripts/prepare.sh
scripts/build.sh
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3204"
scripts/test.sh --project selfhosting
scripts/test.sh --no-build --project selfhosting --filter "Name~RH2010"
scripts/test.sh --project cost
scripts/format.sh src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakDetection.cs
scripts/trace.sh samples/Example.cs --passes 3 --no-install
scripts/benchmark.sh --version 1.2.0 --version 1.3.0 --repetitions 5
scripts/apply-fix.sh RH7101 /tmp/sweep
scripts/apply-fix.sh --diagnostics-only RH8011 /tmp/sweep
scripts/apply-fix.sh RH8402 /tmp/sweep --config /tmp/header.json
scripts/compile-fixture.sh /tmp/examples --lang-version 12
scripts/trivia-free.sh src/Reihitsu.Formatter https://github.com/thoenissen/Scruffy
scripts/verify-text-only.sh --base a1b2c3d --head worktree
scripts/lane-check.sh bug-fix --head worktree
scripts/usage.sh --json
```

## Scripts that run at the same time

The scripts of one checkout write the same `bin/` and `obj/` directories, so their builds take turns: a script that has to build waits, without a message, until the build of another script has ended. Only the build waits and only the build is waited for: once it is built, an app or a test run goes on next to other scripts, and `test.sh` therefore builds each test project first and then runs `dotnet test --no-build`; the default run builds all its projects before the first test ([The two lanes](#the-two-lanes)). `test.sh --no-build` does not build, so it does not wait either.

The turn is an advisory lock that `flock` holds on the repository root directory while the build runs. It leaves no file behind, a killed build releases it, and each worktree has its own. Its limits:

- Where `flock` does not exist, as on macOS, the scripts work but their builds do not take turns, so scripts started at once can fail there: after a source change while each rebuilds the shared compiled files, and with unchanged sources on the file in which `dotnet build` records the build of a file-based app, most likely two `verify-text-only.sh` runs, whose build is short. Run such scripts one after the other, or run the one that failed again. When the proof inside `lane-check.sh` fails this way, that script continues without the proof, as described at the top of this page, and does not show the reason.
- A `dotnet` command you start yourself, or an IDE, takes no turn and can still collide with a script's build.
- The turn covers the build, not the time an app or a test run reads its output. A script that rebuilds because a source file or a build argument changed in the meantime can replace files that another script's app or tests are using.

A new script builds its app with `reihitsu_build_app`, or runs another build through `reihitsu_run_build`, both in `lib/dotnet-env.sh`; it passes `"${REIHITSU_BUILD_PROPERTIES[@]}"` from the same file to its `dotnet` commands when it builds a project under `src/`, which turns the NuGet packages off.

`test.sh` passes its extra arguments to both the build and the test run, except the options that only `dotnet test` knows, such as `--logger`, `--collect`, and `--settings`, and everything after a literal `--`, which reach the test run alone.

## Formatter pipeline trace

`trace.sh <file> [--passes N] [--lang-version <version>] [--max-line-length <length>] [--no-install]` runs one C# file through the twelve formatter phase boundaries: the preparation phase's two sub-phases, `PreparationPhase/TabReplacement` and `PreparationPhase/LineEndings`, and the ten phases after it. Paths are resolved relative to the caller, including when the wrapper is invoked outside the repository root. The input file is only read: each pass operates in memory, and the complete result is reparsed before the next pass to match repeated CLI invocations.

The trace defaults to at most three passes and requires a positive pass count. `--lang-version` takes the values `reihitsu-format` accepts for its option of that name and resolves them the same way: without it, and with `latest`, the trace parses every pass as the newest C# version the formatter supports, and a newer value such as `preview` is lowered to that version with a warning on standard error. A value that is not a C# language version, a missing value, and a repeated option are argument errors. The trace takes the maximum line length the way `reihitsu-format` does (CLI-025, CLI-026): from `--max-line-length`, which accepts the values `reihitsu-format` accepts, or else from the `reihitsu.json` nearest to the file, and 150 without one; a `reihitsu.json` with a problem that RH0001 reports is an argument error, and so is an `.editorconfig` that applies to the file and cannot be read (CLI-029). When the wrap by width breaks a line, the phases run again within the same pass (FMT-PIPE-042), and the trace shows what each of them changes. It prints a pass/phase header only when that phase changes serialized source. Line-content changes get a unified diff, whose `---` and `+++` lines name the file as the diff of `reihitsu-format --dry-run` does (CLI-024): relative to the current directory behind `a/` and `b/` when the file lies inside it, and by its full path without the prefixes otherwise; when a change only normalizes line-ending separators, the shared diff generator has no line hunk, so the trace prints before/after CRLF, LF, and CR counts instead. It preserves the input's detected LF or CRLF convention and stops early after the first complete pass that makes no change. The trace works on threads with a fixed stack of 64 MB, whatever stack limit (`ulimit -s`) the process starts with, so a deeply nested file gets the same report in every environment. Syntax-invalid inputs, generated inputs, and inputs that hold code hidden in another build configuration (a multi-line string or delimited comment, started inside a conditional group, that holds a line another build reads as `#elif`, `#else`, or `#endif`; FMT-PIPE-033) are reported as legitimate skips — an input is generated by its `generated_code` setting, its name, or its header, as `reihitsu-format` decides it (CLI-007) — by the same checks and in the same order as whole-document formatting and `reihitsu-format`; the trace runs no phase for them.

Exit codes are `0` when formatting stabilizes or the input is legitimately skipped, `1` when the source is still changing after the requested pass count, and `2` for invalid arguments, missing files, unavailable tooling, or execution failures. Execution errors identify the active pass and, when available, the active phase.

When the build of the trace app fails, the wrapper exits with `2` and no trace is printed.

The implementation lives in `trace/trace.cs` as a [.NET 11 file-based app](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps) with a repository-only project reference to `Reihitsu.Cli`. Like the text-only proof app, it is outside `Reihitsu.sln`; its local `Directory.Build.props` isolates it from solution packaging and analyzer settings and fixes the thread stack size.

## The CLI benchmark

`benchmark.sh [--version <v>]... [--commit <rev>] [--path <repo-path>]... [--repetitions N] [--warmups N] [--top N] [--work <dir>] [--no-perturb] [--roll-forward] [--no-install]` times released `reihitsu-format` versions, installed from NuGet with `dotnet tool install --tool-path`, on one fixed corpus, so a per-file regression between releases can be told apart from a larger file count or slower I/O.

The corpus is the given paths at the given commit, extracted with `git archive`, C# files only; a shallow clone fetches the commit. The defaults are `src/Reihitsu.Formatter` and `src/Reihitsu.Analyzer` at the commit tagged `v1.2.0`, versions `1.2.0` and `1.3.0`, one warm-up and three timed repetitions. Unless `--no-perturb` is given, every `private ` in the corpus becomes `private  `, so most files need rewriting.

Every run formats a fresh copy of the corpus in write mode with `--force --verbose`, one file at a time: a version that offers `--max-parallelism` gets `--max-parallelism 1`, and released versions without it already work sequentially. The versions run interleaved, one repetition of each in turn, so drift of the machine does not land on one version. A file's time is the gap between the tool's verbose line for it and the line before; the first file's gap starts at process start and carries start-up and JIT, so per-file statistics leave it out and report it on its own.

The report gives each version's total (median, minimum, maximum), its start-up plus first file, the sum and median of its per-file medians, the per-file ratio of each version against the first, and the slowest files. The raw per-file timings of every repetition are written to `per-file.csv` in the work directory. Unless `--work` names one, the work directory is a new temporary directory with a random name, readable only by the current user, and it is kept after the run. The working tree is only read; a commit missing from the clone is fetched into it.

Each version runs on the runtime it targets, installed next to the SDK through `lib/dotnet-env.sh` when it is missing and `--no-install` is not given. `--roll-forward` runs every version on the newest installed runtime instead, which separates a change in the code from a change of runtime. Exit codes are `0` when the benchmark ran and `2` for invalid arguments or a tool, network, or setup failure.

The implementation lives in `benchmark/benchmark.cs`, a standalone file-based app outside `Reihitsu.sln` with no project reference, isolated by its local `Directory.Build.props` like the trace app.

## The code-fix fixture runner

`apply-fix.sh <diagnostic-id> <fixture-directory> [--max-iterations N] [--lang-version <version>] [--config <file>]` exercises **the code-fix surface** — analyzer, then code fix provider, then re-analysis — over every `*.cs` file below a directory. It exists so a defect-class sweep by the skeptic or the test implementer is "write N fixture files and run one command" rather than "build a disposable harness, then write N fixture files"; `format.sh` already reaches the full pipeline, and this closes the surface that had no entry point.

The target is named by **diagnostic ID**, because `FixableDiagnosticIds` and `SupportedDiagnostics` are the only public, stable handles on these types: analyzer and code-fix type names carry no compatibility contract, and the formatter's structural transforms are `internal` and stay that way. An ID no analyzer reports, an ID no provider fixes, or an ID claimed by more than one provider fails before any fixture runs, naming every candidate — the runner never silently picks one.

Fixtures are only read, and paths resolve against the caller's working directory, so a read-only workflow keeps its fixture directory outside the repository and deletes it afterwards. The whole directory is one invocation: process startup is paid once, not once per candidate, and all fixtures share one set of loaded reference assemblies, so memory grows little with their number: a sweep of 200 fixtures of about 20 lines peaked below 0.5 GiB in either mode. The runner works on threads with a fixed stack of 64 MB, whatever stack limit (`ulimit -s`) the process starts with, so a deeply nested fixture is classified the same way in every environment. Every fixture is run twice, normalized to LF and to CRLF, because the two differ in the trivia the code reads rather than only in the bytes.

`--lang-version` sets the C# language version of every parse and compilation the runner makes — the fixture's own parse check, the ad-hoc project in which the analyzer reports and the code fix runs, and the compile check of each fix result. It takes the values `reihitsu-format` accepts for its option of that name and resolves them the same way: without it, and with `latest`, the runner uses the newest C# version the formatter supports, and a newer value such as `preview` is lowered to that version with a warning on standard error. A value that is not a C# language version, a missing value, and a repeated option are argument errors.

`--config <file>` names the Reihitsu configuration file of the run, in both modes. Its path is resolved against the caller's working directory, its own name does not matter, and every fixture's project carries it as the additional file `reihitsu.json`. Without the option no project has a configuration file, even when a `reihitsu.json` lies among the fixtures. RH8402 needs the option, because it reads the header from the file and without one reports nothing; so do RH0001 and RH4009, which ship no code fix ([Diagnostics only](#diagnostics-only)). RH2008, RH2009, RH2010, and RH2111 use the limits the file sets instead of their defaults. The content is not checked: a rule reads an invalid file as it does in a project, and `apply-fix.sh --diagnostics-only RH0001 <fixture-directory> --config <file>` lists its problems. A file that does not exist, a missing value, and a repeated option are errors with exit code `2`.

Everything after a literal `--` is forwarded to the runner as-is by the wrapper, so a fixture directory that is itself named like an option (`--no-install`, for example) still reaches the runner instead of being consumed as the wrapper's own flag.

Each fixture is analyzed under its own on-disk relative path rather than a constant placeholder, so a rule that reads the document's file name (RH4001, for example) observes the fixture's real identity, and Roslyn's own generated-code heuristic — file name pattern and leading comment alike — is disabled so a fixture that happens to look generated is still analyzed like every other fixture. The requested ID is turned on as a warning, so a rule that is off by default (RH7305A) is reported as if the project had enabled it; a fixture's own `#pragma warning disable` or `[SuppressMessage]` still suppresses it. Each fixture is also the only document in its ad-hoc project, so a code fix that inspects sibling documents (RH4001's own rename-collision guard, for example) never observes another fixture in the sweep. A code fix that replaces the document's identity instead of only its text — RH4001's rename is the shipped example — is followed into the next iteration under its new name; the rename counts as progress on its own, so a rename-only fix still converges rather than being reported as `no-progress`. The arm header always names the fixture's on-disk path, never the renamed document, and an arm whose analyzed document was renamed prints one additional `Document renamed: <before> -> <after>` line.

Each arm prints a header, an optional line-ending note, an optional document-rename note, and the unified diff from the fixture's input to the final text, followed by one quotable `CODE-FIX RUN: …` summary line. The status token is the sweep's observation:

| Status | Meaning |
|---|---|
| `fixed (N action(s), M iteration(s))` | The fix was applied until the diagnostic stopped being reported. `N` is the number of actions the provider offered for the first diagnostic it fixed; above one, the first was taken |
| `no-diagnostic` | The analyzer never reported — the fixture does not reproduce |
| `no-fix-offered` | Reported, but the provider registered no action for any diagnostic left. The diff shows the fixes applied before, when a fix of another diagnostic was offered. A **supported end state**, per the code-fix coverage policy in `sdd/policy.md`, not a failure |
| `not-converged (M iteration(s))` | Still reported when the iteration cap was reached |
| `no-progress (M iteration(s))` | An action was applied but changed nothing, so the diagnostic can never clear. Reported apart from the cap because an ineffective fix is a defect in the rule and a cap is not |
| `analyzer-failure` | An analyzer threw. Roslyn reports this as `AD0001` rather than as a failure, so the runner surfaces it explicitly — filtering it away would make a crashed analyzer read as "does not reproduce" |
| `parse-error` | The fixture itself does not parse |
| `invalid-result (M iteration(s))` | The applied fix produced source that no longer parses or compiles: under the chosen language version, it carries a compile error ID the fixture did not have. Only IDs are compared, so an error ID the fixture already had does not count however often the result repeats it or whatever name its message shows after a rename |
| `[line-ending-drift]` | Suffix on any status whose result stopped using the arm's line ending exclusively — what a fix inserting `Environment.NewLine` instead of the document's own separator looks like |

Each iteration asks the provider for actions on the arm's diagnostics in source order and applies the first action of the first diagnostic it offers any for, so a diagnostic whose fix is withheld does not hide the fix of a later one.

Convergence is decided by **the diagnostic disappearing**, not by two consecutive passes producing the same text. A fixture carrying the same diagnostic in several places legitimately changes on every iteration while still converging, and a text-equality definition would misreport exactly that case.

Exit codes are `0` when every fixture reached a supported end state, `1` when a fixture never stopped reporting the diagnostic (`not-converged` or `no-progress`), and `2` when the command could not run — bad arguments, an unresolvable ID, a missing or fixture-less directory, an unparseable fixture, a fix producing source that no longer parses or compiles, or an analyzer that threw. `no-diagnostic` and `no-fix-offered` deliberately stay at `0`: every negative sweep row depends on "ran, found nothing" being distinguishable from "could not run".

### Diagnostics only

`apply-fix.sh --diagnostics-only <diagnostic-id> <fixture-directory> [--lang-version <version>] [--config <file>]` lists the diagnostics of one rule that each fixture produces, without applying a fix. It resolves only the analyzers that report the ID, so it also runs a rule that ships no code fix — the case the code-fix mode refuses — and for a rule with a code fix it shows what the analyzer reports before any fix runs. A role that needs a rule's diagnostics as the "before" of an output question or for a premise check runs this mode instead of writing its own harness. The option may stand anywhere among the arguments, once; an ID no analyzer reports fails before any fixture runs, and `--max-iterations` is refused because no fix iterates.

Fixture selection, the LF and CRLF arms, the fixture's own path as its document identity, the disabled generated-code heuristic, the requested rule turned on even when it is off by default, the parse check, `--lang-version`, and `--config` are the code-fix mode's. Each arm prints one header, and under a reporting header one line per diagnostic in source order, followed by one quotable `DIAGNOSTICS RUN: …` summary line that counts the diagnostics and the arms of each other status:

```text
RH8011 -> RH8011NonPrivateEnumsMustBeDocumentedAnalyzer

== Direction.cs [LF] == 1 diagnostic(s)
Direction.cs(1,13)-(1,22): RH8011: Non-private enums must be documented
== Direction.cs [CRLF] == 1 diagnostic(s)
Direction.cs(1,13)-(1,22): RH8011: Non-private enums must be documented

DIAGNOSTICS RUN: 1 fixture(s) x 2 endings — 2 diagnostic(s), 0 no-diagnostic, 0 analyzer-failure, 0 parse-error
```

A diagnostic line is `<path>(<start line>,<start column>)-(<end line>,<end column>): <id>: <message>`, 1-based, with the end column one past the last character of the span. A diagnostic located in the configuration file, as RH0001 reports it, names `reihitsu.json` as its path, whatever the file given to `--config` is called. The listing carries only the requested rule's diagnostics: no compiler diagnostic, no fix status, and no diff.

| Status | Meaning |
|---|---|
| `N diagnostic(s)` | The analyzer reported the rule `N` times; the lines below the header list them |
| `no-diagnostic` | The analyzer never reported — the fixture does not reproduce |
| `analyzer-failure` | An analyzer threw (`AD0001`), so nothing was observed about the rule |
| `parse-error` | The fixture itself does not parse |

Both modes see only what the C# fixture and the file of `--config` carry: the ad-hoc project has no other additional file and does not set its documentation mode to `None`. RH0001 (the configuration file), RH4009 (allowed namespaces from the configuration file), and RH8402 (copyright text from the configuration file) therefore read `no-diagnostic` without `--config`, and RH2109 (Razor additional files) and RH0002 (the project's documentation mode) read `no-diagnostic` whatever the fixture holds.

Exit codes are `0` when every arm reported or did not, and `2` when the command could not run — bad arguments, an ID no analyzer reports, a missing or fixture-less directory, an unparseable fixture, or an analyzer that threw — so a crash never reads as "no diagnostic".

### Implementation

The implementation lives in `Reihitsu.Tooling`, a non-packable project inside `Reihitsu.sln`, with `scripts/apply-fix/apply-fix.cs` as a thin file-based shim over it. Unlike the trace and proof apps it is a real project, because the runner adds classification behavior — fixture selection, target resolution, convergence, exit-code mapping — that needs test coverage; `Reihitsu.Tooling.Test` provides it through `scripts/test.sh --project tooling`. It needs no formatter internals and widens no public API.

## The fixture compiler

`compile-fixture.sh <fixture-file-or-directory> [--lang-version <version>] [--no-install]` compiles C# fixtures and prints their compiler errors. `apply-fix.sh` checks that a fixture parses and that a fix result compiles, but not that the fixture itself compiles; this command does, without any analyzer or code fix, so an example of a change that is not built yet can be checked to compile before a test exists for it.

A file argument is compiled under its file name; a directory argument compiles every `*.cs` file below it, nested directories included, in ordinal path order, each under its forward-slash path relative to the directory. Every fixture is compiled on its own, in the ad-hoc project the code-fix fixture runner analyzes in, so two fixtures that declare the same type do not collide. That project references every assembly the running host was started with — the .NET 11 framework, Roslyn, and the Reihitsu assemblies. The analyzer tests compile against the .NET 11 reference assemblies too, so a framework API compiles in both; what differs is that the tests do not reference Roslyn or the Reihitsu assemblies, so a fixture that uses a Roslyn or Reihitsu type compiles here and still fails in a test. A spec example is user code and uses neither, so for it the difference does not matter. Unlike `apply-fix.sh`, which keeps the workspace's default output kind, a console application, this command compiles each fixture as a library: a fixture of type declarations needs no entry point, and a fixture of top-level statements reports CS8805. `--lang-version` takes the values `reihitsu-format` accepts for its option of that name and resolves them the same way: without it, and with `latest`, the newest C# version the formatter supports is used, and a newer value such as `preview` is lowered to that version with a warning on standard error. A value that is not a C# language version, a missing value, and a repeated option are argument errors, and everything after a literal `--` is taken as the fixture path.

Each fixture prints `== <path> == compiles`, or `== <path> == <N> error(s)` followed by one line per error in source order, in the compiler's own form `<path>(<line>,<column>): error <ID>: <message>`. Parse errors count as compile errors; warnings are neither printed nor counted. One quotable `COMPILE-FIXTURE: <F> fixture(s) — <C> compiled, <E> with errors` line ends the run. The command works on threads with a fixed stack of 64 MB, whatever stack limit (`ulimit -s`) the process starts with, so a deeply nested fixture gets the same report in every environment.

Exit codes are `0` when every fixture compiles, `1` when a fixture has a compile error, and `2` when the command could not run — bad arguments, a path that names neither a file nor a directory, a directory without a C# file, or a tool failure. The implementation is `CompileFixtureCommand` in `Reihitsu.Tooling`, with `scripts/compile-fixture/compile-fixture.cs` as a thin file-based shim over it, covered by `scripts/test.sh --project tooling`.

## The trivia-free measurement

`trivia-free.sh [<corpus-directory-or-clone-url> ...] [--no-install]`, or `trivia-free.sh --help` (`-h`) for its usage, measures the formatter against its completeness goal ([`sdd/policy.md`](../sdd/policy.md#formatter-completeness)): C# written entirely without trivia is formatted completely, every gap between two tokens decided by the formatter. Without a corpus it measures `src/` of the Reihitsu checkout the current directory lies in — the nearest directory upward that holds `Reihitsu.sln` — and `https://github.com/thoenissen/Scruffy`. An argument that contains `://` is a clone URL: it is cloned shallowly into a new temporary directory, which is deleted after the run, and the report names the commit it measured. Every other argument is a directory, resolved against the caller's working directory; everything after a literal `--` is taken as a corpus. Every corpus is checked, and every clone made, before anything is measured.

The files of a corpus are the ones `reihitsu-format` formats from a directory argument: every `*.cs` file below it, outside `bin/` and `obj/`, without a generated-file name; a `generated_code` setting in an `.editorconfig` is not read. Each file F is parsed for the newest C# version the formatter supports, as `reihitsu-format` parses it by default, and:

- a file the formatter skips — generated by its header, with a syntax error, or with code hidden in another build configuration — is counted by its reason and not measured;
- every comment is removed; a comment on a line of its own goes with its line, one between code on a line leaves one space. In a file whose only directives are `#region` and `#endregion`, they are removed the same way; a file with any other directive is listed under `excluded for directives` with its directives and not measured;
- A is the formatted file without comments; M is its tokens written again with nothing between two of them unless the lexer needs a space; B is the formatted M. Both are formatted through `ReihitsuFormatter.FormatSyntaxTree` after its skip check, as `reihitsu-format` formats a file;
- the file passes when A and B are the same text apart from line endings, the end of the file, and its accepted gaps (below). A file the formatter refuses as unsupported, a formatter exception or a skip of one of the two inputs, an M that could not be written, and an output that does not parse to F's tokens count as measured and not passed, each listed with its file.

Where A and B differ, every gap between two tokens is compared, since both have F's tokens. A differing gap has a kind — `break-missing` and `break-extra` (a line break in A only or in B only), `blank-missing` and `blank-extra` (more line breaks in A or in B), `indent` (the same line breaks, another column), `space` (no line break, another number of spaces) — and a class: the kind and the syntax kind of the smallest node that holds both tokens, such as `blank-missing in Block`. The report lists the classes, the most frequent first, each with its occurrences, the number of its files and the first five of them, and one example: the fragment around the gap in M, in B, and in A.

Two kinds of differing gap are accepted: authored layout the formatter rightly keeps and cannot derive from M, so it does not fail the file:

- a `break-missing` gap where the line of A that holds the gap's left token, the line of A that holds its right token, and the line of B that holds the joined gap each have at most 150 characters — the indentation counted, the line ending not: an authored wrap the formatter does not have to make. The measurement formats every file with the default maximum line length of 150, whatever a `reihitsu.json` says, so the limit is fixed. When A holds a blank line in that gap, it is accepted only where a blank line in a `blank-missing` gap is (next item);
- a `blank-missing` gap between two statements of a block, behind the comma between two arms of a switch expression, or behind the comma between two elements of a collection expression, a collection initializer, or an array initializer: a blank line the formatter keeps and no rule inserts. A blank line anywhere else — between two enum members, between two members of an object initializer, behind an opening bracket, between two arguments — is not accepted, whether B keeps a line break in that gap or joins it. Between two other members of a type no such gap arises: the formatter inserts the blank line there, or removes it between two fields of one group, in A and B alike.

A file whose only differing gaps are accepted passes; a file with any other differing gap fails, and its accepted gaps are still counted. Under `differing gap classes: <n>`, the report lists only the classes of the gaps that are not accepted; under `accepted gap classes: <n>`, it lists the accepted gaps per class, in the same form.

The report has one block per corpus, with the counts `files`, `skipped as generated`, `skipped for syntax errors`, `skipped for hidden code`, `excluded for directives`, `not measured, comment removal failed` (removing the comments changed the file's tokens or broke its parse), `not measured, measurement error` (the tool itself failed on the file), `measured`, and `passed: <P> / <N> (<rate> %)`, and ends with one quotable `TRIVIA-FREE: <P> / <N> passed (<rate> %), <G> accepted gaps` line over all corpora, where `<G>` counts the accepted gaps of every corpus, each occurrence once. Rates have one decimal and a period in every culture; where no file was measured, `(no file measured)` stands in place of `(<rate> %)`.

Exit codes are `0` when the measurement ran, whatever its pass rate — it is a measurement, not a check — and `2` when the command could not run: an unknown option, a missing corpus directory, a corpus without a C# file, a clone URL that cannot be cloned, or a tool failure. The implementation is `TriviaFreeCommand` in `Reihitsu.Tooling`, with `scripts/trivia-free/trivia-free.cs` as a thin file-based shim over it, covered by `scripts/test.sh --project tooling`. It was built from the harness of the first measurement, of 2026-12-08, and gives its numbers on that commit: 10 of 1,851 files passed.

## The default test run

`scripts/test.sh` without `--project`, or with `--project all`, is the default run: it runs every test project of the solution except `Reihitsu.SelfHosting.Test`, the self-hosting scans, and in those projects every test except the tests of the `Cost` test category, the [cost tests](#the-cost-tests). The `all)` branch of `test.sh` defines the set of projects, and `TestScriptProjectSelectionTests` in `Reihitsu.ArchitectureTests` keeps it equal to the solution's test projects minus the scans. This section is the one statement of what the default run covers; every other document that names the run links here instead of listing its projects.

`Reihitsu.SelfHosting.Test` runs the repository's own analyzers and formatter over the repository's own source: one test row per analyzer, and one row per source file for formatter idempotency, for formatter stability, and for the stability of the formatted output under each formatter phase run alone. Every row formats with the default maximum line length of 150. It is a second safety net rather than a requirement check, and it takes long enough that the default run leaves it out. CI runs it on every pull request in its own workflow (`.github/workflows/SelfHosting.yml`), apart from the SonarCloud run, and `scripts/test.sh --project selfhosting` runs it locally, narrowed with `--filter` to one analyzer or one file when needed. A violation fails the row of the analyzer or the file that found it and names the file, the line, and the rule.

### The two lanes

The default run, and only it, runs its tests in two lanes at the same time: `Reihitsu.Analyzer.Test`, the longest project, in the first, and every other project, one after another and `Reihitsu.Tooling.Test` first, in the second. It builds all its projects one after another before the first test starts, so both lanes test one build. With `--no-build` it tests the build it finds. Every other selection, `cost` included, builds and tests one project after another.

- **Output.** The output of a project never mixes with that of another: `test.sh` collects it in a file in the temporary directory and prints it behind the project's `==> <project>` line when the project ends, what the project wrote to standard error on standard error, so the projects appear in the order they finish. Until the first project ends, the run prints only one line that says so.
- **A project that does not compile** is reported as failed, its tests do not run, and the other projects still run.
- **Stopping the run.** `SIGINT` (Ctrl+C), `SIGTERM`, or `SIGHUP` while the lanes run ends both lanes with the processes they started, kills what has not ended after about 5 seconds, removes the temporary files, and ends the script with 130, 143, or 129. A process that a test moved into a session of its own is not reached, and a script started with `SIGINT` ignored, as a background job of another script is, cannot react to that signal. Nothing can react to `SIGKILL`: the lanes then go on, so end the run with `SIGTERM`.
- **A closed output.** When the reader of standard output closes it early, as `scripts/test.sh | head -1` does, the run ends the next time it prints the output of a project, in the same way as a stopped run, and exits with 141, even when every test passed; until then it goes on unnoticed. A closed standard error does not end the run while the lanes run.

On a machine with 4 cores and 15 GB, `scripts/test.sh --no-build` took 14:03 minutes and every test passed, the time-sensitive ones of the tooling and CLI tests included; the first lane took 688 seconds, the second 842. [Test-host memory](#test-host-memory) states what it needed.

### The cost tests

The **cost tests** are the tests of the `Cost` test category (`[TestCategory("Cost")]`): the cost and scaling tests of `Reihitsu.Analyzer.Test` and `Reihitsu.Formatter.Test` that run serially (`[DoNotParallelize]`), because each compares the time or memory an input of a base size takes with an input several times as long and needs an otherwise idle machine for that ratio. They check how a cost grows, not a requirement's output, and MSTest runs every serial test alone after all the parallel ones, so they took about a quarter of a whole `Reihitsu.Analyzer.Test` run and about half of a `Reihitsu.Formatter.Test` run. `CostTestCategoryTests` in `Reihitsu.ArchitectureTests` keeps the category equal to the serial tests of the two projects. The precheck cost tests of the formatter run in parallel and stay in the default run.

`test.sh` passes `--filter "TestCategory!=Cost"` to every project of the default run and to `--project analyzer` and `--project formatter`, and `--project cost` runs `Reihitsu.Analyzer.Test` and then `Reihitsu.Formatter.Test` with `--filter "TestCategory=Cost"`. A caller's `--filter <expression>` narrows either selection: `test.sh` passes `(<expression>)&TestCategory!=Cost`, or `(<expression>)&TestCategory=Cost` under `cost`. The other named selections pass a caller's filter unchanged. A focused run of a cost test therefore goes through `--project cost --filter <expression>`; under `--project analyzer` or `--project formatter` the same filter selects none. CI runs the cost tests on every pull request in their own workflow (`.github/workflows/CostTests.yml`), and the SonarCloud workflow's test loop leaves them out with the same filter.

### The tooling tests in CI

`Reihitsu.Tooling.Test` belongs to the default run, but the test loop with which the SonarCloud workflow collects coverage leaves it out: many of its tests build and run the repository scripts one after another, which takes several minutes, and the coverage of `Reihitsu.Tooling`, which does not ship, is not measured. CI runs the project on every pull request in its own workflow (`.github/workflows/ToolingTests.yml`) through `scripts/test.sh --project tooling`, and the SonarCloud workflow excludes `src/Reihitsu.Tooling` from its coverage. A pull request from a fork has no access to the SonarCloud token, so there that workflow collects no coverage and runs the default run instead, the tooling tests included.

### The analyzer rows

The solution build passes the root `reihitsu.json` to the analyzers it loads from `binaries/` (`Directory.Build.props`), so a Release build — `scripts/build.sh`, and the default run, which builds in Release — fails on a violation of the repository's own rules, the line limits RH2008 and RH2111 included, with test code judged as test code. The build runs the analyzers of the last version bump, the self-hosting scan those built from source, so a new or changed rule reaches the build only with the next rebuild of `binaries/`. The **analyzer rows** are the part of the self-hosting tests that closes this gap: the row of every analyzer over the repository's own source, and the tests of the repository's build configuration (`BuildConfigurationTests`) and of the rule severities in the root `.editorconfig` (`RuleSeverityTests`):

```bash
scripts/test.sh --no-build --project selfhosting --filter "Name~AnalyzerReportsNoViolationsOnOwnSourceCode|FullyQualifiedName~BuildConfigurationTests|FullyQualifiedName~RuleSeverityTests"
```

`--no-build` assumes a Release build of the same tree, as `scripts/build.sh` leaves it. The command took 107 seconds after the build on a machine with 4 cores and 15 GB. Narrowing it to single analyzers saves almost nothing, because all analyzer rows share one analysis pass per project that runs every analyzer: the rows of RH2008 and RH2111 alone took 100 seconds. The formatter rows stay with CI. The squad's validator runs the analyzer rows for every diff that changes C# or a build file ([`squad/roles/validator.md`](../squad/roles/validator.md#run)); this section is the one statement of which rows they are.

## Failing projects

`test.sh` runs every selected project, even after one fails, so one run shows every failing project; only a run that is stopped, or whose output is closed, ends before that ([The two lanes](#the-two-lanes) states how the default run does). At the end it names each failing project on standard error, by its file name without `.csproj` (for example `Reihitsu.Formatter.Test`), and exits with the exit code of the first failing one, both in the order in which the selection lists its projects in `test.sh`, whichever project of the default run ends first; a run in which every project passes names no project there and exits with `0`. A single-project run reports the same way. An argument error still exits with `2` before any project runs.

## Hang timeout

`test.sh` runs every test host under a hang timeout of **10 minutes**: when no test in a host starts or finishes for that long, the host is ended and its project fails with `The active Test Run was aborted`, naming the test that was running. A test that blocks forever therefore fails the run about 10 minutes after the last test in its host started or finished — its own start when the host runs tests one at a time, or a later test's when it runs them in parallel — whatever the blocked code checks; a test's own `[Timeout]` with cooperative cancellation stops only code that observes its token. No dump is written. The limit is the VSTest blame collector's (`--blame-hang-timeout 10min --blame-hang-dump-type none`), so it bounds a hang, not the length of a run, and it sits far above the longest single test, the self-hosting rows included.

CI applies the same limit: the build, self-hosting, cost, and tooling workflows run `test.sh`, and the SonarCloud workflow, which calls `dotnet test` itself where it collects coverage, passes the same two arguments to it there. Each job also carries a `timeout-minutes` backstop well above its normal duration, for a hang outside a test host.

## Test-host memory

On Linux, `test.sh` passes every test host the glibc malloc setting `GLIBC_TUNABLES=glibc.malloc.mmap_threshold=131072:glibc.malloc.arena_max=2`, as a run setting (`RunConfiguration.EnvironmentVariables`), so it reaches the test hosts and the processes they start, but not the build or `dotnet test` itself. A caller that sets `GLIBC_TUNABLES` itself keeps its own value, and other platforms are not affected.

Without it, the analyzer test host grows to about 9 GiB over a whole-project run, and a machine with little more memory than that, such as a cloud sandbox, kills it. The growth is native memory the test host has already freed and glibc keeps in its arenas: calling `malloc_trim(0)` in the running host at 7.0 GiB brought it down to 0.7 GiB, while the managed heap stayed near 250 MiB. It does not depend on the worker count, since one worker grew as fast per test as four. With the setting, the same run peaks at about 4.5 GiB and takes as long as before.

In the default run, which leaves the cost tests out, two lanes run a test host each ([The two lanes](#the-two-lanes)). On a machine with 4 cores and 15 GB, all test hosts together peaked at 3.2 GiB of resident memory, the analyzer test host alone at 1.9 GiB. The whole machine peaked at 6.1 GiB in use, of which 3.9 GiB were in use before the run, mostly by the build servers of the build in front of it, and always had at least 9.5 GiB available.

## Test artifacts directory

On Linux, `dotnet test` creates a private directory for each run under `/run/user/<uid>` and passes it to vstest.console in `VSTEST_ARTIFACTS_DIRECTORY`. Where `/run/user/<uid>` does not exist — a container, or a CI agent without a login session — it passes none, and vstest.console prints, after every test project, that `VSTEST_ARTIFACTS_DIRECTORY` was not found and that an outdated `Microsoft.NET.Test.Sdk` reference is the likely cause. The package version is not the cause: the check and the message are in the SDK's own vstest.console, and a newer package prints the same line. In that case `test.sh` creates a private base directory for the run with `mktemp -d`, passes it in `VSTEST_ARTIFACTS_BASE_DIRECTORY`, which `dotnet test` then uses in place of `/run/user/<uid>`, and removes it when the run ends. A caller that sets `VSTEST_ARTIFACTS_BASE_DIRECTORY` itself keeps its own value, and other platforms are not affected.

## The timing log

`build.sh` and `test.sh` record their wall-clock time when `REIHITSU_TIMING_LOG` names a file. The log is opt-in: unset or empty, the scripts write nothing anywhere. A relative path is resolved against your working directory, like every other path. Each line is appended, the file is never truncated, and a failed write is reported on standard error without changing the script's exit code.

| Variable | Meaning |
|---|---|
| `REIHITSU_TIMING_LOG` | The log file; unset or empty writes no log |
| `SQUAD_ROLE` | The calling squad role, written to every line; empty outside a squad run |

`test.sh` writes one line per test project it runs — the default run writes one per project, in the order the projects finish, failing projects included, since a failing project does not stop the run ([Failing projects](#failing-projects)). `build.sh` writes one line per invocation. A line is tab-separated `key=value` fields in this order:

| Key | Value |
|---|---|
| `start` | Start time of what `seconds` covers, UTC, `yyyy-MM-ddTHH:mm:ssZ` |
| `seconds` | Duration in whole seconds, including the build and the time it [waits for another script's build](#scripts-that-run-at-the-same-time); in the default run, the duration of the project's tests alone, because [every build ends before the first test](#the-two-lanes), and for a project that does not compile, that of its build |
| `script` | `test.sh` or `build.sh` |
| `project` | The test project's file name without `.csproj`, such as `Reihitsu.Tooling.Test`; `Reihitsu.sln` for a build |
| `configuration` | `Release` or `Debug` |
| `scope` | `full` for a whole test project, `focused` with `--filter`; `-` for a build |
| `result` | `success` when `dotnet` exited with 0, otherwise `failure` |
| `passed`, `failed`, `skipped` | The counts of the `dotnet test` summary line, whatever its indicator (`Passed!`, `Failed!`, or `Skipped!`); `-` when the run printed none, such as a test project that does not compile or a run with `--logger "console;verbosity=normal"`, and always `-` for a build |
| `role` | The value of `SQUAD_ROLE` |

With the log on, `test.sh` reads the test output line by line to find the summary, so `dotnet test` writes to a pipe rather than a terminal (in the default run it never writes to a terminal); standard error and the exit code are unchanged. At `normal` and `detailed` verbosity, whether of the console logger or of `dotnet test`, the run prints a `Total tests:` block instead of the summary line; `test.sh` then logs `-` and never the numbers of a summary-shaped line in a test's own output. One limit remains: when the test host crashes and the run ends with neither, such a line that starts in the first column is still taken for the summary; `result` is `failure` then. The squad points the log into the run's working folder ([`squad/README.md`](../squad/README.md#rules-for-every-role)).

## The text-only proof

`verify-text-only` answers one question mechanically: **can this change affect compiled behavior?** The squad uses it in three places: through `lane-check`, which runs it before classifying a diff ([The lane check](#the-lane-check) says which C# files it can make text); in the shape check of a reduced audit ([`squad/roles/auditor.md`](../squad/roles/auditor.md#reduced-audit)), which decides whether a diff may be audited as text only; and to prove that a comment cleanup after a passing audit did not invalidate the audit. The validator's choice of run does not use it: the changed paths alone decide that ([`squad/roles/validator.md`](../squad/roles/validator.md#run)).

It is syntax-aware rather than line-based, because a `grep` over the diff does not recognize every block-comment form and cannot tell a comment apart from a directive or from comment-looking text inside a string literal. For every changed C# file it parses both versions with Roslyn and proves that

- the non-trivia token stream is unchanged — which also covers string and character literal contents, since those are token text;
- no directive, disabled-text, or skipped-token structure changed;
- every changed syntax element belongs to an allowed comment, documentation, or layout trivia category;
- both versions parse without errors, so a malformed comment cannot slip through.

Generated XML-documentation impact is **reported separately** instead of folded into the verdict, because a documentation edit is exactly what a comment-only change is allowed to be. No assembly of this repository is a public API (`sdd/policy.md`, *Supported inputs*), and the analyzer package ships no XML documentation, so a documentation change never fails the proof, whatever the member's accessibility.

A file that is neither C# nor a known non-compiled text path (Markdown outside `.claude/**`, `documentation/**`, issue and PR templates) is reported as carrying behavior. Markdown is text outside `.claude/**`, `scripts/**` included, because nothing in it executes, even where it documents what a script does. Every other file under `scripts/**` and `.github/workflows/**` is behavioral regardless of extension: nothing there compiles, but everything there executes. Every file under `.claude/**` is behavioral, Markdown included, because it configures what the agent sessions run: the permissions in `.claude/settings.json`, and the tools and model an agent or command definition names in its Markdown frontmatter. This decides only the proof's verdict; [the lane check](#the-lane-check) still classifies every path under `scripts/**` and `.claude/**`, Markdown included, as tooling. A renamed file, and an added or deleted C# file, is never text-only.

Two things about `--head worktree`. Both sides are compared with normalized line endings, because git rewrites line endings on checkout under `core.autocrlf` and a raw comparison would otherwise report every multi-line literal and disabled-text region as changed on Windows; a byte order mark is stripped from both sides for the same reason. And untracked files are ignored with a note rather than counted as additions — they are not part of the tree that will merge, so a stray scratch file must not decide the verdict.

`--exclude <path>`, repeatable, leaves one repository-relative path, written with forward slashes and matched exactly and case-insensitively, out of the proof, as if it had not changed; a path that names no changed file excludes nothing. The proof finds renames, so a renamed file is one changed file with an old and a new path, and it is left out only when both paths are excluded: a rename between a wording path and any other file stays in the proof. It exists for [the lane check](#the-lane-check), which gets the wording paths of the diff from the classifier and passes one `--exclude` per path, so a resource-text change does not turn a comment edit next to it into production. When it excluded at least one changed path, the `TEXT-ONLY PROOF: …` line ends with `; excluded: <n> path(s)`, so a quoted `PASS` never reads as covering them.

Exit codes: `0` proven text-only, `1` not proven, `2` tool or setup error. The single `TEXT-ONLY PROOF: …` line is the quotable evidence the workflows record.

The proof itself lives in `proof/verify-text-only.cs` as a standalone [file-based app](https://learn.microsoft.com/dotnet/core/sdk/file-based-programs). It is deliberately outside `Reihitsu.sln`: it ships with no package, is not built by CI, and its local `Directory.Build.props` keeps the solution's versioning, rule severities, and self-hosting analyzer references out of it. Its `#:package` directive pins Roslyn at the repository's one Roslyn version, the `RoslynVersion` property in the root `Directory.Build.props`, so the proof parses C# as the formatter and the analyzers do. It cannot read that property, so the version is written out; the Roslyn-version guard in `Reihitsu.ArchitectureTests` fails when a Roslyn `#:package` directive of a file-based program states any other version, so a change of `RoslynVersion` updates the pin with it.

One consequence is worth knowing: its leading `#:package` directive is not C# the Roslyn parser accepts, so `Reihitsu.Cli` reports the file as syntax-invalid and leaves it untouched, and neither self-hosting test sees it. Keep it to the repository's style by hand.

## The lane check

`lane-check.sh <lane> [--base <rev>] [--head <rev|worktree>] [--no-install]` confirms the lane a squad run claimed — `docs`, `wording`, `tests`, `bug-fix`, `behavior-change`, or `tooling` — against the paths its diff changes. The diff decides, not the claim. The defaults are the merge base with `origin/main` and `HEAD`; `--head worktree` includes uncommitted changes to tracked files and ignores untracked ones, so stage a new file before checking it.

It first runs the text-only proof over the same range, with one `--exclude` for each changed wording path (table below), and prints its line. The script gets those paths from `scripts/lane-check/lane-check.cs --wording-paths`, which reads the diff's `git diff --name-status --no-renames` lines, as below, and writes each path the classifier in `Reihitsu.Tooling` counts as wording, one per line; it takes no other argument. The script holds no path list of its own, so the table below stays the one statement of which paths are wording. The proof runs first because a C# file counts as text only when the proof covers the whole diff apart from the wording paths. Then every changed path (`git diff --name-status --no-renames`, so a rename counts as a deletion and an addition) is classified:

| Category | Paths |
|---|---|
| Change doc | `sdd/changes/**` the diff adds or deletes (status `A` or `D`; a rename is both) |
| Text | a change doc the diff modifies (status `M` or `T`, present at the base and at the head), the rest of `sdd/**` apart from the three agent-instruction files below, `squad/notes/**`, `squad/deferred/**`, `documentation/**`, `.github/ISSUE_TEMPLATE/**`, `.github/PULL_REQUEST_TEMPLATE.md`, every Markdown file at the repository root except `AGENTS.md` and `CLAUDE.md`, `LICENSE`, and, outside `src/Reihitsu.Tooling/`, Markdown under `src/` and `tests/` and C# under `src/` and `tests/` when the proof passed |
| Tooling | `.claude/**`, `squad/**`, `scripts/**`, `.github/**`, `binaries/**`, `src/Reihitsu.Tooling/**`, `AGENTS.md`, `CLAUDE.md`, the agent instructions under `sdd/` (`sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/formatter-architecture.md`), the solution files, `.gitignore`, `.gitattributes`, the root `reihitsu.json`, and every `*.csproj`, `*.props`, `*.targets`, `*.ruleset`, `.editorconfig` |
| Wording | `src/Reihitsu.Analyzer/AnalyzerResources.resx` and `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx`, the resources that hold the diagnostic titles and messages and the code-fix titles; every other `*.resx` is production |
| Test | files of test projects (`tests/**`) |
| Production | every other file under `src/` |
| Unknown | anything else |

The narrowest lane that admits every category is the lane the diff needs. It is decided by the first of these rules that applies; text is admitted by every lane:

1. An unknown path: no lane.
2. Production: `behavior-change` with a change doc and `bug-fix` without one. Tooling, wording, and test paths next to production change nothing. The check reads paths and cannot tell whether an output changes; whether the diff needs a change doc is decided by [`sdd/README.md`](../sdd/README.md#when-a-change-doc-is-required).
3. Tooling, without production: with wording, `behavior-change` when the diff has a change doc and no lane when it has none; without wording, `tooling`, with or without a change doc.
4. Wording, without production and tooling: with test paths, `behavior-change` when the diff has a change doc and `tests` when it has none; without test paths, `wording`, with or without a change doc.
5. Otherwise: a change doc needs `behavior-change`, test paths `tests`, and text alone `docs`.

The `wording` lane therefore admits the two resource files, text, and a change doc, and nothing else: a diff that also changes a test needs a wider lane, and these rules decide which. A change doc without a wording or tooling path still needs `behavior-change`.

The claim passes when it is that lane or a wider one along docs → wording → tests → bug fix → behavior change, or docs → tests → tooling → bug fix → behavior change. So `bug-fix` covers `tooling`, also when the tooling diff carries a change doc; `tooling` covers neither `bug-fix` nor `wording`, and `wording` covers only `docs`. A `behavior-change` claim additionally needs a change doc the diff adds or deletes, since a modified one is text; a `wording` claim needs nothing beyond its paths.

Exit codes are `0` when the claim covers the diff, `1` when it does not (the verdict names the lane the diff needs), `2` for a tool or setup error, and `3` when no lane admits the diff — an unknown path, or wording next to tooling without production and without a change doc. The single `LANE CHECK: …` line is the quotable evidence the run report records.

This table is the one statement of the classification, and other documents link here instead of listing paths. A path belongs to the first row that names it, whatever its extension: an edit of an existing change doc is a record correction, so it is text and fits the `docs` lane, while a change doc a run writes is new against `main` and needs `behavior-change`; every file under `squad/notes/` and `squad/deferred/` is text while the rest of `squad/**` is tooling, the issue and PR templates are text while the rest of `.github/**` is tooling, a test project's `*.csproj` is tooling rather than a test, and the two resource files are wording rather than production. The classification lives in `Reihitsu.Tooling` (`LaneClassifier`, `LaneCheckCommand`) with tests in `Reihitsu.Tooling.Test`; `scripts/lane-check/lane-check.cs` is a thin file-based shim over it, like the code-fix runner's.

## The usage report

`usage.sh [--session <id|path>] [--projects-dir <dir>] [--json]` reads the transcripts Claude Code writes for a session and prints its token usage: one row for the main session (the squad's lead) and one row per spawned subagent, split by model. It needs `jq` and no .NET SDK. Without `--session` it takes the most recently modified transcript of the current directory's project.

- **Spawns stay apart.** Every subagent has its own transcript, so a role spawned three times is three rows, numbered per agent type in start order. A subagent resumed through `SendMessage` writes to the same transcript and stays one row.
- **Prompts.** A prompt is the set of a transcript's user lines that carry one `promptId`, and it starts at the earliest of them; each response belongs to the latest prompt that started at or before it, and to `-` when none did. This is the one definition the `Prompts` column, the per-prompt rows of `--json`, and the *Duration* below count by. A spawn's first instruction is its first prompt. Instructions that reach the agent later count as separate prompts only where the transcript gives them separate prompt ids; which id a `SendMessage` continuation or a message to a running agent carries is inferred, not yet observed in a transcript.
- **Responses are counted once.** The transcript holds one line per content block of an API response, all with the same usage, so the report counts per message id.
- **No prices.** The transcript carries tokens, not costs. Every row names its model so a cost can be computed from the counts.
- **Context growth.** A response's context is its whole prompt: input, cache read, and cache write added together. Every spawn carries the context of its first and of its latest response, over all its prompts and tiers, and the growth between them; the Markdown table shows the first context in its *First context* column and the growth in its *Context growth* column, both repeated on each tier row of a spawn. The lead reads the growth as the agent's size when it chooses between continuing an agent and spawning a fresh one (`squad/lead.md`, section 4).
- **Duration.** Every spawn carries its wall-clock duration: the sum, over its prompts, of the span from each prompt's first to its last response, over all tiers. The waits between the prompts of a continued spawn — for the maintainer's answer or for other roles — are not counted. The duration approximates the time the agent spent, within limits that follow from the definition of a prompt above: where two instructions share a prompt id, they form one span and the wait between them is counted; where a new prompt starts while the agent is still working, the time from its last response before that start to its first response after, such as a long tool call, is counted nowhere; and the lead's spans include the runs of the subagents it waits for in the foreground, while a background subagent adds to the lead's duration only the time the lead itself keeps responding meanwhile. The spans are summed in exact milliseconds, and the sum is floored to whole seconds once. The Markdown table shows it as `H:MM:SS`, with hours that do not wrap at 24, in its *Duration* column, repeated on each tier row of a spawn; `--json` holds it as `duration_seconds`, `null` for a spawn without a response.
- **Cache writes by lifetime.** Next to the whole *Cache write*, the Markdown table shows its two parts, *Cache write 5m* and *Cache write 1h*, the tokens written with a 5-minute and with a 1-hour cache lifetime, on every spawn row, every tier row, and the total.
- **`--json` holds everything the transcripts record:** cache writes by lifetime (per model of a spawn, per tier, and in the total), thinking tokens, web search and fetch requests, effort levels, and the first and last message of each model; and per spawn `first_context_tokens`, `last_context_tokens`, `context_growth_tokens`, `last_response_at`, the time of the spawn's latest response, and `duration_seconds`.

Exit codes are `0` when the report is printed and `2` for bad arguments, a missing transcript, or a missing `jq`. The report covers the session up to the moment it runs; a pull request's CI repairs after that are not in it.
