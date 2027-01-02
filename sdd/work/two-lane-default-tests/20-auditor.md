Role: auditor
Commit: 9803a49e8fc17fc344d10038985211f5d76dd8a0
Verdict: findings

## Scope
Repair round 3: repair delta against `8e3faa9`, head `9803a49e8fc17fc344d10038985211f5d76dd8a0`, base `fdd86243abf86c78b1e3f1776296c65087eb90f2` (`git ls-remote origin refs/heads/main`, merged). The checkout was the head when the audit started; the spec checker then committed its handover 19 on top. Outside `sdd/work/`, the delta is `print_file` and its two calls in `scripts/test.sh`, as `17-implementer.md` describes. Since the last audit (`fd740ac`), `scripts/`, `.github/`, and the tooling tests changed nowhere else. `scripts/lane-check.sh tooling`: confirmed. The scope did not grow.

| Previous finding | Status | Evidence |
|---|---|---|
| 1 (high): hang after standard output closes | closed | The hang of CI run 53327149246 has the same symptom from another cause, the `cat` of uutils. The repaired script no longer uses it |
| 2 (medium), 3 (low), 4 (medium) | closed | Closed in `11-auditor.md` and `15-auditor.md`; the code they concern is unchanged |

Run by me, with Bash 5.2 and GNU coreutils:
- `TestScriptLaneTests` on the repaired script: 53 passed, 0 failed.
- `print_file` alone: byte-identical for an empty file, blank lines, indentation, backslashes, tabs, CRLF, control characters, a last line without a line feed, a line of 400000 characters, and 360 generated files of valid UTF-8.
- `print_file` run in the background and waited for, as `print_output` does: a reader that closes in the middle ends it, with `SIGPIPE` at its default and ignored; `SIGTERM` ends a print whose reader reads nothing.

Not run by me: Ubuntu 26.04 with uutils. That the repair works there rests on the 53 of 53 in `17-implementer.md` and on reading: each line is a write of its own by Bash, and nothing enlarges the pipe. CI decides it.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `scripts/test.sh`, `print_file`; missing in `tests/Reihitsu.Tooling.Test/Unit/TestScriptLaneTests.cs` | FC-017 | – | PR-introduced | The repair replaces `cat`, which copies bytes, with a hand-written copy loop, and no test pins that it copies faithfully. Confirmed by mutation in a clone: with `while read line` instead of `while IFS= read -r line`, and without the `printf` of the last line, all 121 `TestScript*` tests still pass. That script strips the indentation of every line (stack traces, assertion messages), drops backslashes, and loses a last line without a line feed. The stand-in prints only plain, unindented lines that end with a line feed. The shipped loop is right; only the test is missing | Test implementer: one test of the default run in which a project prints an indented line, a line with a backslash, and a last line without a line feed, on both streams, and the output holds them unchanged. No change to the script |

Members of finding 5: unpinned are indentation, trailing blanks, backslashes, and the last line without a line feed, on both streams. Pinned are the order of the lines, the stream, and the end on a closed output. It repeats no earlier finding: findings 2 and 4 were about exit codes of `stop_lanes`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `printf ... \|\| return 1`: a write failed | every line and the last piece | `wait "$!" \|\| stop_lanes 141` in `print_output` | a print ended by `SIGPIPE` gives 141, a failed write 1; both end the run with 141 | ok |
| The same on standard error | the same | `\|\| true` | differs on purpose, as the comment and the README state | ok |
| `stop_lanes` targets | the print is now a subshell of the script, still one process in the script's own group | its comment says so | traps are reset in the subshell, so it neither runs `stop_lanes` nor removes the run directory | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Printing of the collected output | `print_output` through `print_file`; no other `cat` or `tee` writes to a caller's stream in `scripts/` | ok |
| Reading output line by line | `print_file`; `reihitsu_timing_run_test` in `scripts/lib/timing.sh`, which also parses the summary and the exit code | the same `read` form, different jobs; no shared rule to drift |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DefaultRunEndsWhenItsReaderClosesInTheMiddleOfAProject` (4 rows, unchanged) | the run ends when its reader closes in the middle of a project | processes left after the deadline, seen in CI with `cat` | `AssertEndsWithoutPassingAsync` | ok; it catches a return to `cat` only where coreutils is uutils, as on the CI image, which runs it on every pull request |
| `DefaultRunKeepsTheOutputOfEveryProjectTogether` (unchanged) | the output of a project stays together | a mixed or missing line | compares plain lines only | does not cover finding 5 |

## Failure classes dismissed
- FC-031: traced. The comments of `print_output`, `print_file`, and `stop_lanes` and *The two lanes* in `scripts/README.md` describe the code.
- FC-016: both prints of `print_output` are repaired; no sibling is left.
- FC-046: linear; 100000 lines print in under a second.
- Every other class and every class matrix: the delta is one Bash function; it changes no analyzer, code fix, formatter phase, or C#.

No test of a visible surface and no rule page changes.

## Architecture findings
_None._

## Hints
- In a UTF-8 locale, `read` of Bash 5.2 altered a file of random bytes with few line feeds. Short invalid sequences and all valid UTF-8 came through unchanged. `dotnet` writes valid UTF-8, so I found no caller that reaches it, and `reihitsu_timing_run_test` reads the same way.

## Follow-up candidates
_None._

The prompt carried no intended fix, cause, or hoped-for verdict.
