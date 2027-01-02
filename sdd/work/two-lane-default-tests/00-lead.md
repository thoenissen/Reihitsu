Role: lead
Commit: c5c7e88
Verdict: in progress

## Run

- Issue: thoenissen/Reihitsu#2593 (`agent-filed`: its goals are proposals)
- Slug: `two-lane-default-tests`; branch: `claude/issue-2593-two-lane-default-tests`; PR: #2600 (draft)
- Lane: tooling — the issue changes `scripts/`, `squad/roles/validator.md`, and tests of the scripts; no production path, no resource text.
- Roles run: test implementer (`scripts/test.sh` has tests), implementer, cleaner (when a C# or build file changed), spec checker, auditor, validator. Skipped by the lane: spec author, skeptic.
- Intake check, read on `main` (c5c7e88): `scripts/test.sh` runs its projects in one serial loop; `squad/roles/validator.md` says to run in the background and wait and names no time limit; it runs only the `RH2008`/`RH2111` rows, and only when a test file gains lines. No goal holds yet.

## Contract the change keeps

The issue asks for two lanes with "one summary, one exit code, readable output per project, and correct timing-log lines". What `scripts/README.md` states today (*Scripts that run at the same time*, *Failing projects*, *Hang timeout*, *Test-host memory*, *Test artifacts directory*, *The timing log*) stays true unless a row under *Decisions taken* says otherwise.

## Maintainer answers

| # | Kind | Question | Answer |
|---|---|---|---|
| 1 | Escalation 7 | A fourth repair round, limited to one test and one comment; or publish without the test; or go back to `cat` and drop the guarantee for a close in the middle of an output | The fourth round, with that limit (the recommended option) |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | start | Which selections run in two lanes | Only the default run (`all`); every named selection stays serial, `cost` in particular | The issue names the default set; the cost tests need an idle machine | Repository script | – |
| 2 | start | Which failing project decides the exit code when lanes finish in any order | The first failing project in the order of the `all)` list, whatever finished first; the summary names them in that order too | Keeps the stated contract and makes the result deterministic | Repository script | – |
| 3 | start | What "readable output per project" means | The output of one project is never interleaved with that of another; each project's output follows its `==> <project>` line | Smallest testable reading | Repository script | – |
| 4 | start | A project that does not compile | It is reported as failed like today and the other projects still run | The stated contract of *Failing projects* | Repository script | – |
| 5 | start | The role files forbid the default run to the implementer, but the issue asks for a measurement | The implementer runs the default run for the measurements the issue asks for (duration, peak memory, time-sensitive tests on 4 cores and 15 GB) and the self-hosting rows of every analyzer | The documents state the measured numbers, so they must exist before the audit | Internal process | – |
| 6 | test implementer | What a timing line of the default run covers once all builds end before the first test | The project's test run alone: `start` is the start of its tests, `seconds` their duration. `scripts/README.md` says so for the default run, and that its lines are appended in the order the projects finish; a named selection keeps the stated meaning | One line cannot hold two separate intervals; the squad's default run uses `--no-build`, so its numbers stay comparable | Repository script | – |
| 7 | test implementer | Whether clean-up on interrupt belongs to the change | Yes: an interrupted (`SIGINT`) or terminated (`SIGTERM`) default run ends both lanes with the processes they started and leaves no temporary file; it gets a test | Background jobs ignore `SIGINT`, so the two lanes would otherwise introduce orphaned test hosts that the serial run did not leave | Repository script | – |
| 8 | implementer | Whether `BuildConfigurationTests` and `RuleSeverityTests` belong to the rows the validator runs next to the rows of every analyzer | Yes | The issue cites a CI failure of `BuildConfigurationTests`; the two classes add 60 tests and took 3 s | Internal process | 8d63d38 |
| 9 | implementer | Whether the clean-up also covers `SIGHUP` | Yes | Same orphaned test hosts when a terminal closes | Repository script | 8d63d38 |
| 10 | auditor | What happens when the reader of standard output closes it during the default run | The run ends at its next print, as the serial script on `main` does: both lanes and everything they started end, no temporary file remains, and the exit code is not 0, whether the caller hands `SIGPIPE` down at its default or ignored | Keeps `main`'s behavior and follows decision 7; a run nobody reads does not go on for 14 minutes | Repository script | – |
| 11 | auditor | Exit codes of a stopped run | 130 for `SIGINT`, 143 for `SIGTERM`, 129 for `SIGHUP`, as `scripts/README.md` states; tests pin them | The README states them | Repository script | – |
| 12 | auditor | The stale sentence on the SonarCloud workflow in `scripts/README.md` | Adjacent fix: the implementer corrects the sentence, no follow-up issue | One sentence in a file the run changes, and its step now runs in two lanes | Repository document | – |
| 13 | auditor | The audit's four hints | Not acted on | None blocks; CI covers the trigger gap, the rest is rare or outside the issue | Internal | – |
| 14 | implementer, repair 1 | Whether a reader that stays open but reads nothing gets a test | No | The repair handles it and the implementer checked it by hand; the hang of finding 1 is pinned by its own tests | Repository script | 5ff6c35 |
| 15 | implementer, repair 1 | The comment in `.github/workflows/SonarCloud.yml` that repeats the untrue sentence of decision 12 | Adjacent fix: the cleaner corrects the comment, nothing else in the file | The same fact in a second place, one line | Comment in a workflow | – |
| 16 | spec checker, repair 1 | The head comment of `.github/workflows/ToolingTests.yml`, which repeats the untrue sentence of decision 12 | Corrected by the cleaner together with the next correction, if one is due; otherwise left | One comment in a file the diff does not touch; not worth a stage of its own | Comment in a workflow | – |
| 17 | auditor, repair 1 | Finding 4 repeats the class of finding 2 (an exit code no test pins) | Repaired as round 2, no structural change: the tests pin 141 for a closed output, as `scripts/README.md` states; this makes decision 10's "not 0" exact | The cause is one missing assertion, and the auditor shows 141 is the last exit code of `stop_lanes` without a test, so the class is complete | Repository script | – |
| 18 | repair 2 | Whether the spec checker and the auditor run one after the other on the second repair | At the same time | The delta is one assertion and one workflow comment; neither role changes a file the other reads | Internal process | – |

## Follow-up candidates

_None._ (The candidate of `05-spec-checker.md` is decision 12.)

## Earlier rounds

Rounds 1 and 2 are done; their handovers 01 to 16 are in the branch history at f8e09fe and later (`git show <commit>:sdd/work/two-lane-default-tests/<file>`). Audited and published: fd740ac; published head 72cb0ba.

## Repair round 3 (CI of 72cb0ba, run 53327149246, job `tooling`) — the last round

704 of 708 tooling tests pass. All four rows of `TestScriptLaneTests.DefaultRunEndsWhenItsReaderClosesInTheMiddleOfAProject` fail: `WaitUntilProcessesEndedAsync` finds the script still running after 15 s. Observed in the job log:

- The processes left are the script, both lanes with their held `dotnet` stand-ins, and a `sleep 0.2`, the poll of `run_two_lanes`. No process that prints is left.
- The other closed-output rows pass there. All four rows pass locally, in every run so far.
- Environment: the job runs on the image `ubuntu-26.04` (20261220.41.1). The local sandbox has GNU coreutils 9.4. Ubuntu 26.04 installs the Rust implementation of coreutils (uutils) by default.

| Finding | Owner |
|---|---|
| The run does not end when its reader closes in the middle of a project's output, on the CI image | Implementer |

Decisions of round 3: the cleaner is skipped, because the repair changes no C# and no build file; the spec checker and the auditor run at the same time, as in decision 18; `main` is merged now (fdd8624 or later), because the repair needs a push anyway.

## Repair round 4 (audit of 9803a49, `20-auditor.md`; `19-spec-checker.md`), allowed by maintainer answer 1

Limited to these two items; the script's behavior does not change, and anything further goes back to the maintainer.

| Finding | Owner |
|---|---|
| 5 (medium): no test checks that a default run prints a project's output unchanged on both streams | Test implementer |
| `19-spec-checker.md`, 1: the comment of `print_file` states an exit status that holds only with `SIGPIPE` ignored | Cleaner |

## Next step

Test implementer (21), cleaner (22), spec checker (23) and auditor (24) on the repair, validator (25), publish again.
