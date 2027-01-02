Role: implementer
Commit: 5ff6c35
Verdict: tests pass

Repair round 1: finding 1 of `06-auditor.md`, every failing member, and decision 12.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/test.sh` | The lanes only collect output and record each finished project with its exit code in one file; the main shell reads that file every 0.2 seconds and prints. The `printing` lock and the `.status` files are gone. A failed print to standard output calls `stop_lanes 141`. `stop_lanes` also ends a print that still runs | Finding 1; D7, D10 |
| `scripts/README.md` | New item *A closed output* under *The two lanes*; *Failing projects* names the exception | Finding 1; D10 |
| `scripts/README.md` | *The tooling tests in CI* and *Hang timeout*: only the coverage loop of the SonarCloud workflow leaves the tooling tests out and calls `dotnet test` itself; a pull request from a fork runs the default run there | D12 |

How each failing member is repaired:

| Member | Why it holds now |
|---|---|
| Reader closes after the first line, or in the middle of a project; `SIGPIPE` at its default or ignored; log off or on | The print is a `cat` of its own process. It fails under either disposition, and the main shell then ends both lanes |
| The same during the builds, or before the last project | The same print function; the exit code is 141 although every test passed |
| Terminal with `stty tostop` | The print runs in the foreground process group of the script; no lane writes to the terminal |

The print runs in the background and is waited for: a blocked foreground `cat` in the main shell would have kept a signal to the script alone from ending the run while a reader such as `less` reads nothing.

**No default run was made.** The commands, lanes, order, and builds that were measured are unchanged. New is only a loop that reads one file and sleeps 0.2 seconds, which adds at most 0.2 seconds behind a project. The measured numbers in `scripts/README.md` therefore stay, and the validator's default run exercises the script as a whole.

## Policy owners
Printing of the default run: `rg -n "print_output|printing" scripts` finds the one function in `test.sh`, called for a failed build and for a finished project. Ending a run: `stop_lanes` alone.

## Production diff size
No path under `src`, no new type. Delta of the round: 2 files changed, 69 insertions(+), 42 deletions(-).

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScript|FullyQualifiedName~ScriptConcurrentBuildTests"`, on the final script: `Passed!  - Failed: 0, Passed: 143, Skipped: 0, Total: 143`. It holds the 19 rows that fail on the former script by `07-test-implementer.md`; I did not repeat that failing run.
- `scripts/test.sh --project architecture`, on the final documents: `Passed!  - Failed: 0, Passed: 375, Skipped: 0, Total: 375`.

By hand, final script in a copy of `scripts/` with a stand-in `dotnet`, Bash 5.2:

| Case | Result |
|---|---|
| Reader that reads nothing, signal to the script alone while the print blocks | `TERM` 143, `INT` 130, `HUP` 129, each within 2 seconds; no temporary file, no process left |
| `test.sh \| head -1` while the analyzer tests would run 30 seconds | ends after 2 seconds with 141, no temporary file |
| Reader closes standard error | all 7 projects printed, exit 0 |
| The second lane's shell is killed | its 5 unfinished projects are reported as failed, exit 1 |

No test covers the first row. It is a regression the repair would have introduced with a foreground `cat`, so the lead may want one.

## Disputed tests or scope
No test is disputed. Limits:

- During the builds no signal is trapped, as before. When a signal ends the script there while the output of a failed build is printed to a reader that reads nothing, that one `cat` stays until the reader reads on or ends. By reading, not run.
- A named, serial selection is unchanged.
- Not run on macOS or under Bash 3.2.

Adjacent-fix candidate, one comment line, left alone because decision 12 names the README only: `.github/workflows/SonarCloud.yml` says "No test of this workflow runs Reihitsu.Tooling", which is untrue for a pull request from a fork. The conclusion, that its coverage is not measured, holds.

## Architecture findings
_None._

## Follow-up candidates
_None._
