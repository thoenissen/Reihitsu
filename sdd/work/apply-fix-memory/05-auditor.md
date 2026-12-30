Role: auditor
Commit: 18eac251ef1280e705e94c76c75c5594f8731e81
Verdict: pass

## Scope

Full audit of the whole diff. Head `18eac25`; base `origin/main` `b6708279c4e2b8610fb8ce0b88c3afe1c52ae301`, equal to `git ls-remote origin refs/heads/main` and an ancestor of the head. Tree clean, diff as the handovers describe. `scripts/lane-check.sh tooling`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. The prompt carried no intended fix, cause, or hoped-for verdict.

The issue's requirement ("a sweep of 200 small fixtures completes with a peak memory far below today's") holds. Measured again at the head through `scripts/apply-fix.sh`: own fixtures of 23 lines (the RH4106 ones 9 lines), 4 cores, default runtime settings, nothing next to it, `VmHWM` of the app sampled every 50 ms. Every run ended with exit code 0 and its summary line.

| Sweep | Peak |
|---|---|
| `--diagnostics-only RH8302`, 1 / 200 / 600 fixtures | 186 / 325 / 439 MiB |
| code fix `RH7101`, 1 / 200 / 600 fixtures | 213 / 482 and 483 / 504 MiB |
| code fix `RH4106` (a rename), 100 fixtures | 471 MiB |

The "before" values are the implementer's (9581 and 5956 MiB for 200); not measured again. The 600-fixture runs bear out the README's "memory grows little with their number", and the 200-fixture runs its "below 0.5 GiB in either mode".

## Findings

_N/A — no finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which entries of `TRUSTED_PLATFORM_ASSEMBLIES` become references (`CreateHostReferences`) | every entry that is not empty | the removed `string.IsNullOrEmpty` filter; `HostMetadataReferences.GetPaths` | same set, same order; a missing value gives an empty set in all three | ok |
| Which process is the app (`PeakMemoryScriptRunner.FindProcessDirectory`) | whole command line: the fixture path, unique per run, and an argument whose file name is the assembly name with or without `.dll` | the command lines of the shell and of `dotnet run`, which name `apply-fix.sh` and `apply-fix.cs` | neither matches; an app never seen gives 0, which fails the test | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The host reference set, created once and shared | `HostMetadataReferences` (tests); `FixtureRunner._hostReferences` (private copy); `RewriteBindingUtilitiesTests` (local copy, not shared) | ok: a pre-existing copy the register holds, justified at the field (`src/` must not reference a test project), parity read; `00-lead.md` decision 1 keeps it |
| References to the runtime directory only | `ComplexityReference.CreateReferences` (Playground tests) | another set, not a copy |

Every project of the runner goes through `CreateDocument`, the only reader of `_hostReferences`: diagnostics, code-fix iteration, compile check, and `compile-fixture`.

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DiagnosticsOnlySweepDoesNotAddUpMemoryOverItsFixtures` | memory does not add up over 40 arms | references per project: 3197 MB against 768 MB (red in handovers 01 and 02) | `PeakMemoryScriptRunner`; fixed generation 0 budget, exit code and summary asserted first, an unmeasured run fails | adequate |
| `CodeFixSweepDoesNotAddUpMemoryOverItsFixtures` | the same over 12 arms of four projects each (traced: fixture compiled and analyzed, result compiled and analyzed) | 3645 MB against 768 MB | same | adequate |
| `DiagnosticsOnlyReportsEveryArmInOrdinalPathOrder` | whole output, order, exit code | any changed line; `B.cs` before `a.cs` sorts so only ordinally | exact sequence | adequate |
| `CodeFixRunReportsEveryArmInOrdinalPathOrder` | every arm header, summary, exit code | any changed header or count; diffs are left to existing tests, as the summary says | exact sequence of the filtered lines | adequate |
| `CodeFixRunDoesNotShowAFixtureTheOtherFixtures` | each fixture is the only document of its project | a shared project withholds the rename (`TargetDocumentAlreadyExists` in the RH4001 provider), so the renamed lines are missing | line count of 2 | adequate |

The two expected limits come from the unchanged tool, not from the changed one (FC-035 holds). The memory tests end inconclusive outside Linux; CI runs them on `ubuntu-latest`.

## Failure classes dismissed

- FC-001, FC-002, FC-003: the only production predicate is unchanged in meaning (*Guard scope*).
- FC-015: known copy, parity read (*Policy ownership*). FC-016: all four consumers share the one creation point; both modes measured.
- FC-044: no guard models a computed result.
- FC-004 to FC-006, FC-019 to FC-030, FC-036, FC-045: no rewrite, no trivia, no rule changes.
- FC-007 to FC-009, FC-018: no code fix changes; the runner's convergence loop is untouched.
- FC-010 to FC-014, FC-038 to FC-043: no formatter phase, precheck, or analyzer changes.
- FC-046: no walk or recursion added; the reference set is built once instead of per project.
- FC-017, FC-033, FC-034, FC-035: *Assertion adequacy*; the tests run the real script in both modes under LF and CRLF. They use fewer fixtures than the issue; the 200-fixture case was measured by the implementer and here.
- FC-031: the comments of `_hostReferences`, `CreateHostReferences`, and `CreateDocument` describe the new code; the old inline comment moved with it.
- FC-032: no shipped assembly changed; the cleaner's results are from the audited code.
- FC-037: no comment-only claim is made.
- Class matrices: none applies; the diff touches no token, trivia, node type, or analyzer path.

Also traced: the shared references are immutable and carry no language version, output kind, or configuration, so no state passes from one fixture to the next through them; a failed creation is cached by the `Lazy` and rethrown, and `ExecuteAsync` ends such a run at the first throw, as before. Check 10: `apply-fix.sh` is not a visible surface. Check 11: no code fix or formatter code. No edit outside the run's scope.

## Architecture findings

_None._

## Hints

- `squad/deferred/trusted-platform-reference-set-copies.md`, *Output today*, still says "only `HostMetadataReferences` caches the set", which the diff makes untrue. Decision 1 in `00-lead.md` schedules the correction for the note's commit; it has to land before publishing.

## Follow-up candidates

_None._
