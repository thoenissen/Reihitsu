Role: auditor
Commit: d2175402406abc253833b6803c50f6c6a540f336
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit. Head `d217540` (the checkout, `git rev-parse HEAD`); base `origin/main` `9d2887a4c4f863071ac494aba78564f4571a0fbb`, equal to the SHA in the prompt and an ancestor of the head (`git merge-base --is-ancestor`). The diff outside `sdd/work/` matches what `02-implementer.md` and its repair-round note describe: `scripts/ThreadStack.props` (new), the three `Directory.Build.props` of `apply-fix`, `compile-fixture`, and `trace`, comment lines in `apply-fix.cs` and `compile-fixture.cs`, `Task.Run` in `trace.cs`, two sentences in `scripts/README.md`, and the new `tests/Reihitsu.Tooling.Test/Unit/TraceScriptDeepNestingTests.cs`. `scripts/lane-check.sh tooling`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

Issue thoenissen/Reihitsu#2389 (`agent-filed`), "Done when": `scripts/trace.sh` on the deeply nested fixture prints the same per-pass report and exits with the same code under `ulimit -s` 1024, 2048, and 8192, with no `Stack overflow.`, and a test pins it. Addressed: `trace.cs` runs `PipelineTraceCommand.ExecuteAsync` through `Task.Run`, so every line of the command, its `ConfigureAwait(false)` continuations included, runs on runtime-started threads; `scripts/trace/Directory.Build.props` imports `ThreadStack.props`, and the cached build's `Reihitsu.Trace.runtimeconfig.json` carries `"System.Threading.DefaultStackSize": 67108864`. The issue's three "Files or areas" items (trace shim and props, one README sentence, a test modelled on `ApplyFixScriptDeepNestingTests`) are all present. The issue's optional shared props file is taken (`00-lead.md`, decision 1). Its "Not checked: `scripts/trivia-free`" is decided in `00-lead.md`, decision 2.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption. It moves one MSBuild item into a shared file and moves the trace command onto a thread pool thread. The test's exit-code check (`stable ? 0 : 1`) mirrors `PipelineTraceCommand.ExecutePasses`: `Stable after pass` returns `ExitCodes.Success`, `Not stable after` returns `FormattingNeeded`, which `trace.cs` sends as 11 and `trace.sh` maps to 1. A phase failure returns `Error` with no closing line, so the summary assertion rejects it._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Thread stack size of the script apps (`System.Threading.DefaultStackSize`) | `rg -n "DefaultStackSize" scripts src tests`: `scripts/ThreadStack.props:14` only; imported by `scripts/{apply-fix,compile-fixture,trace}/Directory.Build.props` | One owner (FC-015 holds); the two former private copies are removed |
| Statements of the 64 MB behavior in documentation | `scripts/README.md:51` (trace, new), `:77` (apply-fix), `:145` (compile-fixture), `:55` (trace implementation paragraph, names `ThreadStack.props`); the three props header comments; the comments in the three `.cs` shims | All agree with the tree. No README paragraph still says that `Directory.Build.props` holds the option (`rg -n "Directory.Build.props" scripts/README.md`: lines 9, 55, 69, 187, 261, none about the stack) |
| Running the command on a thread pool thread | `rg -n "Task\.Run" scripts`: one line each in `apply-fix.cs`, `compile-fixture.cs`, `trace.cs` | One entry-point line per shim. Each shim has its own entry point, so there is nothing to share; not a duplicate policy |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TraceScriptDeepNestingTests.TraceReportsADeeplyNestedFileTheSameWayUnderEveryStackSize(6400)` | Under 1024, 2048, and 8192 KB, the trace of the issue's own fixture shape prints `Pass 1`, ends with a closing line, exits with the code that line states, and shows no `Stack overflow` or `Insufficient stack` on stderr; stdout and exit code are byte-identical across the three | Each failure mode that `01-test-implementer.md` observed on `main` fails a separate assertion. The crash (no `Pass 1`, stderr `Stack overflow`) fails at 1024 KB, the false `Skipped (syntax errors)` (no `Pass 1`) at 2048 KB, and the phase failure (stderr `Insufficient stack`, no closing line) at 8192 KB. A report that differs between stack sizes fails the cross-stack `AreEqual` | `RepositoryScriptRunner.RunProcessAsync` through `bash -c 'ulimit -s "$1" && … exec bash <script>'`, the same launcher as both sibling tests; real `trace.sh` with `--no-install` | Adequate: it pins the issue's "Done when" exactly. `Assert.Contains(FirstPassHeader, lines)` is element equality on a `List<string>`, which matches the exact `Pass {pass}` line `PipelineTraceCommand` writes and is not a substring match on a diff line |
| `...(1600)` | Same, at a depth where the 1024 KB run falsely skips the file as a syntax error, not a crash | `Skipped (syntax errors)` at 1024 KB, or a phase failure at 2048 KB | same | Adequate. It covers the second wrong answer the issue did not name |

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-005, FC-016, FC-044: no guard or predicate is added or changed (see *Guard scope*). For FC-016, the sibling shapes of the hazard are the other script apps: `apply-fix` and `compile-fixture` already had the setting and keep it through the import. `trivia-free` and `proof/verify-text-only` run on the main thread, but no input of theirs is known to be deeply nested (see *Hints*; `00-lead.md`, decision 2).
- FC-015: holds. One owner, see *Policy ownership*.
- FC-004, FC-019, FC-020, FC-021, FC-022, FC-023, FC-024, FC-025, FC-026, FC-027, FC-029, FC-006, FC-036, FC-045: no rewrite, trivia handling, or semantic code is touched. Only script hosting and a test change.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix is touched.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028: no formatter phase, analyzer, or entry point is touched. The trace is a read-only observer of `FormattingPipeline.Execute`, and only the thread it runs on changes.
- FC-038 to FC-042: no unsupported shape is declared or checked.
- FC-046: the diff adds no walk or recursion. The nesting recursion in Roslyn's parser and in formatter phases is the cause the change works around by giving the stack room; it is not changed.
- FC-017: see *Assertion adequacy*. The run uses LF only, which is legitimate here: no line-ending condition is added or moved, and the stack setting is independent of line endings (`01-test-implementer.md`, *Not covered*).
- FC-031: every changed comment describes the code it sits on. Checked: `trace.cs` (pool thread with the `ThreadStack.props` stack, main thread follows `ulimit -s`); `apply-fix.cs` and `compile-fixture.cs` (owner renamed to `ThreadStack.props`); the three props headers; `ThreadStack.props` (its importers match the three `Import` lines; `trivia-free` does not import it, see `scripts/trivia-free/Directory.Build.props`; "each app runs its command on a thread pool thread" holds for all three importers); the README sentences.
- FC-032: no project result from before the compiled change is reused. The trace test runs the rebuilt file-based app, and the runtimeconfig in the run-file cache carries the option.
- FC-033, FC-034: the test uses the issue's own fixture shape (byte-identical `CreateNestedSource` to `ApplyFixScriptDeepNestingTests`, 6400 levels) through the real wrapper `trace.sh` under a real `ulimit -s`, the surface the issue reports.
- FC-035: the expected values are not taken from a patched copy. The test pins invariants (closing line, exit-code consistency, equality across stacks), not output text.
- FC-037: no text-only claim is made. This is a full audit.

## Architecture findings
_None._

## Hints
- `scripts/trivia-free/trivia-free.cs` and `scripts/proof/verify-text-only.cs` also parse C# with Roslyn on the main thread, without `ThreadStack.props`. Their results would depend on `ulimit -s` for an input nested as deeply as this fixture. No such input of theirs is known: the trivia-free corpus is `src/` and `thoenissen/Scruffy`, and the proof reads the changed `.cs` files of a diff. The test fixtures here are generated at runtime and never committed. Uncertain, not observed; `00-lead.md`, decision 2, already decided `trivia-free`.

## Follow-up candidates
- Cleanup (test code of the tooling; `squad/findings.md`, *Architecture findings*, "Cleanups are not follow-up issues", with its exception for a cleanup of the scripts or the tooling): the three deep-nesting tests now each hold their own copies of three helpers. In `tests/Reihitsu.Tooling.Test/Unit/{ApplyFix,CompileFixture,Trace}ScriptDeepNestingTests.cs`:
  - `CreateNestedSource`, byte-identical in all three;
  - the stack-limited Bash launcher (`"ulimit -s \"$1\" && shift && exec bash \"$@\""` inside `RunScriptAsync`), identical apart from the `$0` label;
  - `SplitLines`.

  The new test adds the third copy of each. No defect: the copies agree. A shared helper in `tests/Reihitsu.Tooling.Test/Helpers/` (for example, a stack-limited run method next to `RepositoryScriptRunner.RunProcessAsync`, and one fixture builder) would remove them. The lead decides between the deferred register and a tooling follow-up issue.
