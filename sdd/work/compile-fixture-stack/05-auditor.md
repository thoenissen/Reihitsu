Role: auditor
Commit: 1b1aa63c2ce6021ace429cb825ebac2dab59d36e
Verdict: pass

## Scope
Full audit of `origin/main` a3b5b2559ed525d6fe18617bdc1a9003458cb3c0 .. head 1b1aa63c2ce6021ace429cb825ebac2dab59d36e for thoenissen/Reihitsu#2372 (`agent-filed`). State verified: the checkout is the head SHA, `origin/main` is an ancestor of it, and the diff is the one the handovers describe — `scripts/compile-fixture/compile-fixture.cs` (`Task.Run`), `scripts/compile-fixture/Directory.Build.props` (`System.Threading.DefaultStackSize` = 67108864), one sentence in `scripts/README.md`, the new `tests/Reihitsu.Tooling.Test/Unit/CompileFixtureScriptDeepNestingTests.cs`, and the handovers under `sdd/work/compile-fixture-stack/`. `scripts/lane-check.sh tooling`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling` (`TEXT-ONLY PROOF: FAIL — ... 3 of 9 changed file(s) carry compiled behavior`, so a full audit was the right depth). My prompt carried no intended fix or verdict.

Check 1, issue requirements: run the command through `Task.Run` — done; set the default thread stack size as `apply-fix` does — done, same value and item; one `scripts/README.md` sentence — done, worded as the apply-fix sentence (line 77 vs. line 145); a test under `ulimit -s 1024` that expects a per-file report and no crash, modelled on `ApplyFixScriptDeepNestingTests` — done, and it also asserts the same report as under 8192 KB (the issue's "the same one as under the default stack"). Nothing is out of scope. No spec covers the tool.

Checks 8 to 11: the two new comments describe the new code (props comment matches apply-fix's mechanism statement; shim comment matches its line); no `TODO`, no tracker number in the diff; no edit outside the run's scope; no visible surface (`squad/maintainer.md`) is touched, so no expected value needs a decision; the change is tooling, outside the scope of *Special cases do not grow the source*.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Fixed 64 MB stack for a fixture tool's work (`rg -n "DefaultStackSize\|maxStackSize\|new Thread\(\|Task\.Run\(\|ulimit"`) | `scripts/apply-fix/Directory.Build.props` + `scripts/apply-fix/apply-fix.cs` (pre-existing); `scripts/compile-fixture/Directory.Build.props` + `scripts/compile-fixture/compile-fixture.cs` (this run); statements in `scripts/README.md` lines 77 and 145. No owner in `src/Reihitsu.Tooling`; no `new Thread` or explicit `maxStackSize` in `src/` that would bypass the runtime default. | Two owners, justified by decision 2 in `00-lead.md` (each file-based shim has its own runtimeconfig; a shared `CodeStyle.props` would hand the option to shims that do not need it). Parity holds: same item, same value 67108864, same `Task.Run` placement, and both props comments state the same mechanism. Accepted; see the follow-up candidate, which would be a third copy. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CompileFixtureScriptDeepNestingTests.CompileReportsADeeplyNestedFixtureTheSameWayUnderEveryStackSize(6400)` | Under a process stack of 1024, 2048, and 8192 KB the script prints no `Stack overflow`, the line `== Deep.cs == compiles`, the exact summary line, exits 0, and the report and exit code are identical across the three sizes | A shim without `Task.Run` (main thread keeps the 1 MB limit) or without the props option (thread pool thread gets the `ulimit -s` stack) overflows at 1024 KB: no report line, stderr `Stack overflow.` — observed by the test implementer at 91cc759 and by the implementer with the fix removed (`Failed: 2`). At 6400 the unpatched shim also overflows at 8192 KB in binding, so the default-stack arm is covered too | `RepositoryScriptRunner.RunProcessAsync` through `bash -c 'ulimit -s "$1" && shift && exec bash "$@"'`; a refused `ulimit` fails the `&&` chain and the test, so an environment cannot make it pass silently | Adequate. Exact line and summary matching, not substring of the whole output; the cross-size equality pins "the same report in every environment". |
| same, `(1600)` | as above | Unpatched: `Stack overflow.` at 1024 KB in `LanguageParser.ScanType`, the issue's own top frames, while 8192 KB compiles — the case where the report differs by environment | same | Adequate. Together with 6400 it covers the parse-time overflow the issue names (FC-034: the issue's shape is a deep nesting reaching `ScanType`; this fixture reaches it). |

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-044 — no guard or predicate added or changed.
- FC-004, FC-005, FC-019, FC-020, FC-021 and the trivia matrices — no edit of user code; the tool only reads fixtures.
- FC-006, FC-022 to FC-029, FC-036, FC-045 and their matrices — no rewrite, no analyzer, no code fix, no formatter phase in the diff.
- FC-007, FC-008, FC-009, FC-018, FC-030 — no code fix touched.
- FC-010 to FC-014 — no formatter phase or analyzer touched.
- FC-038 to FC-043 — no unsupported shape declared or precheck changed.
- FC-046 — the change adds no walk or recursion; it raises the stack the existing compilation runs on.
- FC-015 — two owners, justified and at parity (*Policy ownership*).
- FC-016 — the sibling `scripts/apply-fix` already carries the fix; the remaining sibling with the same hazard, `scripts/trace`, is outside the issue and is a follow-up candidate below.
- FC-017 — assertions are exact and cross-size (*Assertion adequacy*).
- FC-031 — both new comments and the README sentence describe the new code; the test's summaries describe what it runs.
- FC-032 — no project result gathered before the change is relied on; the roles' focused runs are on the changed shim (cleaner at 7fed83d after the last code change 4ed4729).
- FC-033 — the harness does not normalize the scenario away: the stack limit is applied to the real `scripts/compile-fixture.sh` process, not to an in-process call; line endings do not change stack depth here (the command does not split by line ending).
- FC-034 — the 1600 arm reproduces the issue's parse-time `ScanType` overflow at 1024 KB.
- FC-035 — the expected `compiles` is derived from the fixture being valid C# (and observed on the unpatched shim for 1600 at 8192 KB); the test implementer's patched throwaway copy only showed feasibility and was deleted. The cross-size equality check would expose any value that depends on the patch's stack.
- FC-037 — no text-only claim is made; the proof line above reports FAIL, as expected for this diff.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
- **`scripts/trace.sh` crashes or reports differently on a deeply nested file depending on `ulimit -s`** (tooling; not filtered by the follow-up filter). Probe at head, outside the repository: the same 6400-level fixture the new test generates (`/tmp/audit-cfs/Deep.cs`, nested parenthesized `dynamic` invocations, valid C#), `scripts/trace.sh <file> --passes 1 --no-install`. Under `ulimit -s 1024`: `Stack overflow.` in `SyntaxParser.FetchCurrentToken` (repeated 3801 times), exit 2, no pass report. Under `ulimit -s 8192`: `trace: pass 1: Formatting phase 'StructuralTransformPhase' failed. Insufficient stack to continue executing the program safely.`, exit 2. Structural cause: `scripts/trace/trace.cs` runs `PipelineTraceCommand.ExecuteAsync` on the main thread and `scripts/trace/Directory.Build.props` sets no `System.Threading.DefaultStackSize` — the same cause this run removed from `compile-fixture`. It would be the third copy of the setting; a shared props file under `scripts/` imported only by the fixture tools could own it. Not checked: `scripts/trivia-free` (runs on corpus files, not fixtures) and the `reihitsu-format` CLI (a visible surface; its handling of a nesting that overflows the stack was the subject of the closed thoenissen/Reihitsu#1887).
