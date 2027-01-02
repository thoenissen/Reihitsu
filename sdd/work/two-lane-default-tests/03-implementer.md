Role: implementer
Commit: 8d63d38
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/test.sh` | The default run builds all projects, then tests the analyzer project in one lane and the others in a second, tooling first; output collected per project; exit code and report in selection order; `HUP`/`INT`/`TERM` end both lanes. Named selections stay serial | Issue 1; D1 to D4, D6, D7 |
| `scripts/README.md` | New *The two lanes*; *The line-count rows* became *The analyzer rows*; *Failing projects*, *Test-host memory*, *The timing log*, *Scripts that run at the same time*, and the examples follow the script | Issue 1, 3; D6 |
| `squad/roles/validator.md` | 60-minute limit for the background run, "never split it by hand", the analyzer rows for every diff that changes C# or a build file, with a check command that fails closed | Issue 2, 3 |
| `.claude/agents/validator.md` | Description names the analyzer rows and their trigger | Issue 3 |

Choices inside the decisions:

- Each project is still built on its own, one after another, so a build failure stays with its project (D4). The output of a failing build is printed at once, behind the project's heading. Its timing line covers the build, as it has no test run.
- `HUP` is trapped like the two signals of D7: each lane is a process group of its own, so a closed terminal would otherwise leave them running.
- The analyzer rows also hold `BuildConfigurationTests` and `RuleSeverityTests`. The issue's item 3 names only "the self-hosting rows of every analyzer", but its problem names a CI failure of `BuildConfigurationTests` (#2391), and the former filter held two severity rows. They add 60 tests and took 3 seconds on their own. The formatter rows of the files named after RH2008 and RH2111, which the former filter also matched, stay with CI.
- "Build file" is the list of `squad/lanes.md` plus `reihitsu.json`, which the build passes to the analyzers.

## Measurements

4 cores, 15 GB (`free -m`: 16087 MB), no swap, Release, this tree, nothing else started beside them. Memory was sampled once a second: "in use" is `MemTotal - MemAvailable` of `/proc/meminfo`, "hosts" the summed RSS of all `testhost` processes from `ps`.

| Command | Duration | Result | Peak memory |
|---|---|---|---|
| `scripts/build.sh` | 71 s | 0 warnings, 0 errors | – |
| `scripts/test.sh --no-build` | 843 s (14:03) | exit 0, no failed test | in use 6.15 GiB (3.93 GiB before the run, mostly build servers), at least 9.56 GiB available; hosts 3.18 GiB |
| analyzer rows with the two configuration classes (the documented command) | 107 s | 442 passed | hosts 2.76 GiB |
| analyzer rows alone (`Name~AnalyzerReportsNoViolationsOnOwnSourceCode`) | 102 s | 382 passed | hosts 2.74 GiB |
| former rows (`Name~RH2008\|Name~RH2111`) | 100 s | 16 passed | hosts 2.76 GiB |
| the two configuration classes alone | 3 s | 60 passed | – |

The default run per project, from the timing log:

| Project | Lane | Seconds | Passed / failed / skipped | Peak RSS of its host |
|---|---|---|---|---|
| Analyzer | 1 | 688 | 29095 / 0 / 0 | 1.87 GiB |
| Tooling | 2 | 513 | 683 / 0 / 0 | 1.00 GiB |
| Formatter | 2 | 164 | 15570 / 0 / 0 | 1.24 GiB |
| Core | 2 | 13 | 1292 / 0 / 0 | – |
| CLI | 2 | 75 | 935 / 0 / 4 | – |
| Architecture | 2 | 60 | 375 / 0 / 0 | – |
| Playground | 2 | 17 | 332 / 0 / 0 | – |

- **Time-sensitive tests:** none failed under two lanes, in one run; nothing was rerun. One run does not exclude a rare failure.
- **No serial run was made for comparison.** The lanes summed are 1530 s, but each project is slowed by the other lane, so that is not a serial duration.
- **Later edit:** after the default run I changed only `stop_lanes`, so that both lanes share one 5-second limit; the focused tests and the stop check below ran after it.

**Stop check with the real test hosts:** `scripts/test.sh --no-build`, signalled at the script alone after 35 s, for `TERM`, `INT`, and `HUP`, each with the log off and on. All six ended in 1.7 to 2.1 s with 143, 130, and 129, left no running process and no `reihitsu-*` directory, and wrote no timing line.

## Policy owners
The selection of test projects stays in the `all)` branch of `scripts/test.sh`; the lanes name only the two projects with a fixed place. `rg -i "line-count row|the-line-count"` finds no reference left outside `sdd/changes/` and `squad/notes/`, which are history.

## Production diff size
No path under `src`, no new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~TestScript|FullyQualifiedName~ScriptConcurrentBuildTests"`: 21 failed, 97 passed, as the two handovers say.
- After it, same command, on the final script: 118 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`, on the final documents: 375 passed, 0 failed.
- `scripts/test.sh --filter "FullyQualifiedName~CasingUtilities"`, the default run with its builds: exit 0 in 30 s.

## Disputed tests or scope
No test is disputed. For the lead to confirm: the two configuration classes among the analyzer rows, and the `HUP` trap, both described above.

Limits, stated in `scripts/README.md`: a process that a test moved into a session of its own is not ended with the lanes (`StoppedDefaultRunLeavesNoProcessAndNoTemporaryFile` starts its script that way, so a default run stopped during that test can leave a stand-in process behind), and `SIGKILL` to the script leaves the lanes running.

Not checked: macOS and Bash 3.2. The script uses no newer syntax I know of, but it ran only under Bash 5.2.

## Architecture findings
_None._

## Follow-up candidates
_None._
