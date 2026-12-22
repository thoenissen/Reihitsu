# Run: scripts-build-output-stderr

- Issue: thoenissen/Reihitsu#2417 (`agent-filed`; its goals are proposals)
- Branch: `claude/clever-lovelace-jf98ii`; draft PR: thoenissen/Reihitsu#2427
- Lane: tooling. Only `scripts/`, `scripts/README.md`, and `tests/Reihitsu.Tooling.Test` are named; no production path.
- Roles: test implementer, implementer, cleaner (tests are C#), spec checker, auditor, validator; issue manager when a candidate is marked `issue`. Skipped by the lane: spec author, skeptic.
- Intake check: the goal does not hold on `main` (1eda53f). Read in the files: only `scripts/trace.sh` builds its app with the output on standard error; the seven listed wrappers call `dotnet run` with an implicit build, and `reihitsu_ensure_dotnet` prints its installation message on standard output with `--quiet`.
- Maintainer clarifications: none (the one issue comment is agent text: runs after thoenissen/Reihitsu#2410, which is closed).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Tests | Exit code of `verify-text-only.sh` when its own build fails | `2` instead of today's `1` | Its header documents `2` for a tool error and `1` for a completed, failed proof; the issue's "exit codes are unchanged" is about builds with warnings | Scripts are internal tooling, not a visible surface | 2a764fa |
| 2 | Tests | Exit code of `format.sh` when its build fails | `2` instead of today's `1`, and its header states it | `1` is the CLI's code for files that need formatting, so a failed build read as a result | Scripts are internal tooling, not a visible surface | 2a764fa |
| 3 | Tests | `lane-check.sh` drops the build warnings of the proof it runs | Kept | It prints only the proof's verdict line by design; nothing reaches standard output | Scripts are internal tooling, not a visible surface | none |
| 4 | Implementation | Two `verify-text-only.sh` runs at once can collide on the build record file (2 of 24) | Accept and document, no lock | The failure is loud (exit 2, names the file), a rerun works, and every test that starts such a script is `[DoNotParallelize]`; a portable lock needs stale-lock handling | Scripts are internal tooling, not a visible surface | 2a764fa |
| 5 | Implementation | Building on every run costs about 1.5 s for a cached `verify-text-only.sh`, and `format.sh` prints a build summary on standard error | Accept | Same pattern as `trace.sh`; standard output stays clean | Scripts are internal tooling, not a visible surface | 2a764fa |
| 6 | Implementation | One helper `reihitsu_build_app` owns the stream, `trace.sh` included | Accept (adjacent) | One owner instead of eight copies | Scripts are internal tooling, not a visible surface | 2a764fa |
| 7 | Spec check | README overstates `lane-check.sh` when the build of its inner proof app fails | Correct the README, keep the script | The verdict still comes from the paths and the output says that the proof is not available; this handling existed before the run | Scripts are internal tooling, not a visible surface | 807d922 |

## Follow-up candidates

None.

## State

- Done: test implementer (01, reproduced; 30 red cases). Implementer (02, tests pass; code 2a764fa). Do not run roles that call the scripts in parallel. Cleaner (03, clean). Spec checker (04, 1 finding).
- Repair round 1 (05; only `scripts/README.md`, so the cleaner was skipped), re-check consistent (06).
- Audit 1 (07) of a0c580d: 2 findings, tests only. Repair round 2 (08, 3a19945), cleaner (09, clean), spec checker (10, consistent), audit 2 (11, pass).
- Audited SHA: 9919716ecb6ffc232d691ef0eaefab9e3f16ed50. No test class or caller hangs on the branch that does not on `main`.
- Next: validator, publish.
