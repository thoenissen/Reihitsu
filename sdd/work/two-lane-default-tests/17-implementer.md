Role: implementer
Commit: 99abee1
Verdict: tests pass

Repair round 3: the CI failure of 72cb0ba.

## Cause

`print_output` printed the collected output with `cat`. The `cat` of uutils, which Ubuntu 26.04 installs, sets the size of the pipe it writes to to 1 MiB before it splices (`uucore` 0.10.0, `features/pipes.rs`, `fcntl_setpipe_size`). The output of a project in the failing test, 10000 lines, is larger than the default pipe of 64 KiB but fits in 1 MiB. So `cat` had written all of it and exited with 0 before the reader closed, no write failed, and the script waited for the next print, which the held tests never allow. Measured with a 200000-byte file and a reader that closes after 4096 bytes:

| `cat` | Pipe before and after | End |
|---|---|---|
| GNU 9.4 (sandbox) | 65536, 65536 | `SIGPIPE` |
| uutils 0.8.0 and 0.10.0 (Ubuntu 26.04 packages) | 65536, 1048576 | 0 |

The `tee` of uutils 0.10.0 does the same; no script uses `tee`.

## Reproduction

A chroot of the Ubuntu 26.04.1 base image in `/tmp/uu` (Bash 5.3.9, `rust-coreutils` 0.10.0-1ubuntu2~26.04.2 from the Ubuntu archive), with this checkout, the SDK, and the NuGet cache bind-mounted; the mounts are removed again. The job log does not name the coreutils version of the CI image; the 0.8.0 of the base release enlarges the pipe too. The run is all of `TestScriptLaneTests`:

| Environment | Script | Result |
|---|---|---|
| Ubuntu 26.04 | before the repair | the four rows of `DefaultRunEndsWhenItsReaderClosesInTheMiddleOfAProject` fail as in CI: the script and both lanes still run after 15 s |
| Ubuntu 26.04 | repaired | 53 of 53 pass |
| Sandbox (Ubuntu 24.04, GNU coreutils 9.4, Bash 5.2) | repaired | 53 of 53 pass |

The first chroot runs had no `/dev/pts`, so both rows of `DefaultRunEndsOnATerminalThatStopsBackgroundOutput` failed there with the old and the new script; with it mounted they pass. That is the 53 of 53 above.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/test.sh` | New function `print_file`, which prints a file line by line with Bash's `read` and `printf` and ends at the first failed write; `print_output` uses it for standard output and standard error in place of `cat` | D10, D11, D17 |

These two were the only places in `scripts/test.sh` that used `cat`. Everything else that writes to the caller's streams there is Bash's `echo` or `printf`, or `dotnet` itself. `scripts/README.md` stays true and is unchanged: the run ends the next time it prints.

Checked by hand in both environments with the functions of the script: byte-identical output for an empty file, blank lines, backslashes, tabs, CRLF, invalid UTF-8, and a last line without a line feed; 100000 lines print in 0.7 s; a write to a closed pipe ends with 141, or with 1 when `SIGPIPE` is ignored; `SIGTERM` ends a print whose reader reads nothing, at once and with 143 (decision 14).

Limits:
- Bash drops NUL characters, as the timing log's `reihitsu_timing_run_test` already does; the comment says so.
- Output that fits in the pipe as a whole is written before a close can be noticed, so such a close is noticed at the next print, or never after the last one. That holds for any program that prints, and held for `cat`.

## Policy owners
`rg -n '\b(cat|tee)\b' scripts/*.sh scripts/lib/*.sh`: the two places above, and `scripts/usage.sh`, which reads a file into a variable and writes to no pipe of the caller.

## Production diff size
None under `src`. Round: one file, `scripts/test.sh`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project tooling --configuration Debug --filter "FullyQualifiedName~TestScriptLaneTests"`: 53 of 53, sandbox and Ubuntu 26.04
- The same with `TestScriptCostSelectionTests`, `TestScriptFailureReportTests`, and `TestScriptTimingLogTests`: 53 of 53, sandbox and Ubuntu 26.04
- `scripts/test.sh --project architecture --configuration Debug`: 375 of 375

No test changed. The four failing rows pin the contract on an image with uutils, as in CI. On a machine with GNU coreutils they pass with `cat` too, so no local test would notice a return to `cat`. A local regression test could put a stand-in `cat` that enlarges the pipe on the script's `PATH`; I see no need for it, because CI runs the tooling tests on every pull request.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
