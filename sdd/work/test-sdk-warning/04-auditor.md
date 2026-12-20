Role: auditor
Commit: 03ba875d2c3a2de06adcfdf8b81fc4347cc7558a
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit. Head 03ba875 (checked out, clean tree); base `origin/main` 4826d7111d5b0b5dadae3fdf9a47dfe631497335, confirmed with `git ls-remote origin refs/heads/main` and merged into the head. The diff against the base is `scripts/test.sh` (+14), `scripts/README.md` (+4), and the run's `sdd/work/test-sdk-warning/` files, which is what `02-implementer.md` and `03-spec-checker.md` describe. Issue: thoenissen/Reihitsu#2356 (`agent-filed`).

Counterpart opened outside the diff: the SDK's `Microsoft.DotNet.Cli.Commands.Test.VSTestArtifactsDirectory` (`$HOME/.dotnet/sdk/11.0.101/dotnet.dll`, decompiled with `ilspycmd`), `scripts/lib/timing.sh`, `scripts/lib/dotnet-env.sh`, and the workflows under `.github/workflows/`.

Check 1: the issue's *Done when* holds. `SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=… scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.CasingUtilitiesTests.ToCamelCaseTest"` exited 0, printed `Passed! … Passed: 15`, held no `VSTEST_ARTIFACTS` line, and left no `/tmp/reihitsu-vstest-*` directory. Dropping the package-bump goal is recorded as decision 2 in `00-lead.md`. The decompiled SDK code backs that decision: `GetBaseDirectory` reads `VSTEST_ARTIFACTS_BASE_DIRECTORY` and falls back to `/run/user/{geteuid()}`, and `GetLinuxRuntimeDirectory` throws an `IOException` when that directory is missing. `GetOrCreate` catches the exception and returns `null`, so no package version can change the outcome.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether `test.sh` supplies a base directory (`scripts/test.sh:172`) | `uname -s` is `Linux`; `VSTEST_ARTIFACTS_BASE_DIRECTORY` unset (`${…+set}`); `-d "/run/user/$(id -u)"` is false | SDK `GetBaseDirectory`: the variable is used when it is non-null and not whitespace. Otherwise on Linux, `Directory.Exists("/run/user/{geteuid()}")` is checked, and a failure throws and suppresses `VSTEST_ARTIFACTS_DIRECTORY` | The platform matches: the SDK only throws on Linux. The uid matches: `id -u` is the effective uid, like `geteuid()`. `-d` and `Directory.Exists` both follow symlinks. Two edges differ: a caller value that is empty or whitespace counts as set for the script but as unset for the SDK; and a `/run/user/<uid>` that exists but cannot hold a 0700 subdirectory passes the script's guard and then fails in the SDK's `Create` (Hints 1 and 2) | holds for every input a caller of the repository produces |
| Cleanup (`trap … EXIT`, line 175) | Set only in the branch that created the directory; the trap body uses single quotes, so it expands at exit | No other `trap` in `scripts/test.sh` or `scripts/lib/` (`rg -n "trap" scripts/lib scripts/test.sh`), so nothing replaces it | The trap does not change the exit status that `exit "$first_failure_status"` sets, and a failed `mktemp` stops the script under `set -e` before the trap exists | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Supplying the vstest artifacts base directory | `rg -n --hidden "VSTEST\|run/user\|dotnet test"` over the repository: only `scripts/test.sh:172-176`. The other direct `dotnet test` caller, `.github/workflows/SonarCloud.yml:69`, sets nothing | One owner. The SonarCloud gap is already a follow-up candidate in `00-lead.md`, not a second owner |

## Assertion adequacy
_N/A — the diff adds and changes no test. The test implementer recorded "no new test", and the lead confirmed it as decision 1. The existing environment blocks in `scripts/test.sh` (`GLIBC_TUNABLES`, hang timeout) have no test either (`rg -n "GLIBC_TUNABLES|blame" tests/Reihitsu.Tooling.Test tests/Reihitsu.ArchitectureTests` gives no hit). The effect is checked by the focused run above, and the validator's default run checks it again; see Hint 3._

## Failure classes dismissed
- FC-001, FC-002, FC-003 — the one predicate the diff adds is traced against the SDK's predicate under *Guard scope*. The boundary sides are the directory present (block skipped; SDK uses it) and absent (block runs; the warning is gone, as the run above shows). No other qualifier exists.
- FC-004, FC-005, FC-019, FC-020, FC-021 — no trivia, directive, or token edit. The diff is Bash and Markdown.
- FC-006, FC-022 to FC-029, FC-036, FC-045 — no C# rewrite, rename, or type reading.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043 — no code fix changed.
- FC-010 to FC-014, FC-028, FC-038 to FC-042 — no formatter phase, precheck, or analyzer changed.
- FC-015, FC-016 — one owner (see *Policy ownership*). The sibling direct caller (SonarCloud) is a recorded follow-up candidate.
- FC-017 — no test added or changed.
- FC-031 — the new comment at `scripts/test.sh:164-171` and the README section describe the code: Linux only, the caller's value wins, `mktemp -d`, removal at exit, and the SDK behavior verified in the decompiled type. The script's header comment lists no environment setting and needs no change.
- FC-032 — the result above was gathered on the audited head.
- FC-033, FC-034, FC-035 — no reproduction test. The reproduction is the observed output of the real SDK.
- FC-037 — no text-only claim. The diff changes no `.cs` file.
- FC-044 — the guard reads the same fact the SDK reads (the directory exists), not a model of a computed result.
- FC-046 — not on the analyzer path.

## Architecture findings
_None._

## Hints
1. A caller who exports `VSTEST_ARTIFACTS_BASE_DIRECTORY` as an empty or whitespace string keeps that value. The script counts it as set, the SDK counts it as unset, so the warning comes back. This matches the `GLIBC_TUNABLES` convention, and the README's sentence "keeps its own value" holds. No caller of the repository does this.
2. `/run/user/<uid>` can exist and still be unusable, for example when it is not writable by the user. The script then skips its block, the SDK's `Create` fails, and the warning appears. This is a rare environment and nothing in the repository produces it.
3. Two behaviors of the block could be pinned with the existing fake-`dotnet` fixture regardless of the host: a caller's value reaches `dotnet` unchanged, and no directory is created. Behavior that depends on whether `/run/user/<uid>` exists cannot be pinned the same way on every machine. Consistent with the untested sibling blocks, this is not a finding.

## Follow-up candidates
_None beyond the SonarCloud candidate already in `00-lead.md`._
