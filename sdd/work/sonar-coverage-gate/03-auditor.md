Role: auditor
Commit: c392dbcfdc9311ee624cddeb062e7b4954ecad8c
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit. Head `c392dbc` (checked out, clean tree). Base `origin/main` = `a3b5b2559ed525d6fe18617bdc1a9003458cb3c0`, which is an ancestor of HEAD. Diff against base: `.github/dotnet-coverage.settings.xml` (new), `.github/workflows/SonarCloud.yml` (one comment line, `--settings` added to `dotnet-coverage collect`), and the run's `sdd/work/` handovers. This matches `01-implementer.md`. `scripts/lane-check.sh tooling` gives `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. The text-only proof reports `FAIL — 2 of 5 changed file(s) carry compiled behavior`, so the full audit applies.

Evidence I gathered myself:
- I ran the workflow's *Test* command for `Reihitsu.Tooling.Test` with the committed settings file, using `dotnet-coverage` 18.12.0 against the current Release build (`--no-build`, same arguments as the workflow). No repository script runs this command, so no timing-log line was written. Result: 485 passed. The report holds exactly six modules: `Reihitsu.Tooling.Test`, `Tooling`, `Analyzer`, `Core`, `Formatter`, `CodeFixes`. Their line coverage is identical to the Release copies in the implementer's report without settings (`/tmp/cov/tooling.xml`): 97.62, 89.88, 13.03, 17.26, 41.32, 13.13. The Debug copies, `Reihitsu.ApplyFix.dll`, and `verify-text-only.dll` are gone. The settings file as committed parses and works.
- Loss check: I compared the implementer's no-settings Tooling report with the implementer's merged report with settings (`/tmp/cov/full/coverage.xml`). The Debug copies cover 746 lines under `src/` that the merged Release modules do not cover. For 0 of them does the Release build have a range. The excluded copies therefore covered no line that the Release modules measure. They only added lines (braces and the like) that exist only in Debug. The exclusion removes no real coverage.
- Cause confirmed: during the implementer's Tooling run, `src/{Core,Analyzer,Analyzer.CodeFixes,Formatter,Tooling}/bin/Debug` were created (12:18). Those are exactly the projects `scripts/apply-fix/apply-fix.cs` references through `#:project`. Copies of them sit in `~/.local/share/dotnet/runfile/apply-fix-<hash>/bin/debug/`. That path is lowercase `debug`, so the regex does not match it.
- No `binaries/` module appears in any report (the issue's own hypothesis is refuted).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `.github/dotnet-coverage.settings.xml`, comment lines 6–9 | FC-031 | – | PR-introduced | The comment makes two factual claims that are wrong. (a) "builds them and the Reihitsu projects they reference in Debug, outside the solution's output directories": the referenced projects are built into their own `src/<project>/bin/Debug/` (observed for Core, Analyzer, Analyzer.CodeFixes, Formatter, Tooling). Only the app and the copies it loads lie outside the repository, under `~/.local/share/dotnet/runfile/<app>-<hash>/bin/debug/`. (b) "they carry sequence points on braces, which the Release build has none of": the Release `Reihitsu.Core.dll` carries ranges on 28 brace lines (out of 2012 single-line ranges), e.g. `DirectivePairSplitScan.cs:63` (constructor end) and `DeclarationModifierUtilities.cs:188` (iterator end). Debug carries a range on every brace. Comment-only: the settings element, and so the measurement, is unaffected. | Reword to: the app is built in Debug together with the projects it references, and the app loads copies of them from its own output directory outside the repository. The Debug copies carry sequence points on nearly every brace, where the Release build has only a few. |

Finding #1 is why the verdict is `pass, text cleanup`. It sits in an XML comment that dotnet-coverage ignores, so it cannot reach compiled behavior, diagnostics, rule metadata, or the measurement.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which instrumented module is measured (`ModulePaths/Include` = `.*[\\/]bin[\\/]Release[\\/].*`) | The full path of each loaded module | The workflow's *Build* step (`dotnet build --configuration Release` → `src/*/bin/Release`, `tests/*/bin/Release`) and the *Test* step's `--configuration Release` | Agree. Every module the tests load from the Release build matches, including the CLI child process in `CliDeepNestingEndToEndTests`, which starts `Reihitsu.Cli.dll` from `AppContext.BaseDirectory` = `tests/Reihitsu.Cli.Test/bin/Release/net11.0`. The `dotnet run` file-based apps (`apply-fix`, `compile-fixture`, `lane-check`, `verify-text-only`) load from `runfile/<app>-<hash>/bin/debug/`, which does not match. No file-based app under `scripts/` sets `Configuration` in a `#:property` directive, so none builds into a `release` path that the case-insensitive match would admit. If the Build step's configuration ever changes, the measurement drops to nothing and the gate fails loudly. The new workflow comment names the link. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What the SonarCloud coverage measures | `rg -i "dotnet-coverage\|vscoveragexml\|coverlet\|runsettings\|CodeCoverage"`: only `.github/workflows/SonarCloud.yml` (collect, merge, `sonar.cs.vscoveragexml.reportsPaths`) and `.github/dotnet-coverage.settings.xml`. There is no other coverage collection in `scripts/` or the other workflows. | one owner, holds |

## Assertion adequacy
_N/A — the diff adds and changes no test. The workflow has no tests (lane decision 1 in `00-lead.md`). The one test that reads the workflow's test loop, `TestScriptProjectSelectionTests`, passed in the implementer's architecture run (331 passed)._

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-016, FC-044: no C# guard or predicate changed. The one new predicate (the module-path regex) is traced under *Guard scope*, on both sides of its boundary: `bin/Release` admitted, `bin/debug` and `runfile` refused.
- FC-015: one owner (see *Policy ownership*).
- FC-004, FC-005, FC-019–FC-021: no edit of C# trivia or directives.
- FC-006, FC-022–FC-029, FC-036, FC-045: no rewrite, analyzer, or formatter code changed.
- FC-007–FC-009, FC-018, FC-030, FC-043: no code fix changed.
- FC-010–FC-014: no formatter phase or layout rule changed.
- FC-038–FC-042: no unsupported shape declared or touched.
- FC-046: no code on the analyzer path changed.
- FC-017, FC-033, FC-034, FC-035: no test added or changed.
- FC-031: applies to the new comment; see finding #1.
- FC-032: no compiled change. My coverage run used the Release build of the current C# sources, which the diff does not touch.
- FC-037: no text-only claim is made. The proof was run through `scripts/lane-check.sh` and reports `FAIL` (configuration files).

## Architecture findings
_None._

## Hints
- What the gate reports on SonarCloud is not provable locally. It shows only in the PR's `sonarcloud` job (`new_coverage`, and line hits for brace lines of a changed file). The local evidence above shows that the coverage report SonarCloud reads no longer contains the Debug duplicates.
- Uncertain, pre-existing, and unrelated to the coverage numbers: the `dotnet run` file-based apps build `src/` projects in Debug between `sonarscanner begin` and `end`. I did not check whether the scanner's MSBuild hooks also analyze those Debug builds as extra project entries.

## Follow-up candidates
_None._
