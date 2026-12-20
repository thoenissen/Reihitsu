Role: auditor
Commit: a2256e1205a32c18ffd68bed179785cb1fb755f1
Verdict: #2293: pass; #2315: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `a2256e1205a32c18ffd68bed179785cb1fb755f1` is checked out, and the tree is clean. `origin/main` is `4826d7111d5b0b5dadae3fdf9a47dfe631497335`, which matches the prompt and is an ancestor of the head. The diff against it is what 01–04 describe:
- `src/Reihitsu.Tooling/FixtureRunner.cs`
- `scripts/apply-fix/Directory.Build.props`
- `scripts/apply-fix/apply-fix.cs`
- `scripts/README.md`
- two new test helpers and three new test classes under `tests/Reihitsu.Tooling.Test`
- `sdd/work/fixture-runner-robustness/*`

`scripts/lane-check.sh tooling` printed `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## thoenissen/Reihitsu#2293

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | none | – |

Check 1 (the issue's requirements), traced against the code:
- **"A withheld first fix no longer hides an offered later one."** This holds. `RunIterationAsync` calls `RegisterFirstOfferedActionsAsync` (FixtureRunner.cs:351). That method asks the provider about each diagnostic in turn, in the order `SelectDiagnostics` produces (span start, ties in analyzer order). It returns the actions of the first diagnostic that gets any, and the iteration applies `actions[0]`. No `diagnostics[0]` is left in `src/` (rg).
- **"Covered by a `Reihitsu.Tooling.Test` test."** This holds: see the fake-provider tests and the RH3005 test on the reported shape.
- **"Report per diagnostic / say which diagnostic produced the result."** This is out of scope. 00-lead.md decision 3 drops it; the issue is `agent-filed`, and tooling output is not a visible surface.

How the change interacts with the rest of the runner:
- **Termination.** Each iteration applies at most one action, and `GetDiagnosticTerminalResult` still applies the `maximumIterations` cap. An iteration where no diagnostic gets an action returns `NoFixOffered`.
- **No-op actions.** A later action that changes nothing is still caught by the `madeProgress` check (`NoProgress`).
- **Stale positions (FC-008).** Every diagnostic is asked about against the `document` of the analysis that produced it, and every iteration analyzes again.
- **`RegisteredActions`.** It is taken from the list of the first fixed diagnostic when `Iterations == 0`. This matches the updated README row and the existing doc of `FixtureRunResult.RegisteredActions` ("first fixed diagnostic").

Comments (check 8): the `RunAsync`, `RunIterationAsync`, and `RegisterFirstOfferedActionsAsync` summaries describe the new code. The diff adds no `TODO` and no tracker reference.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether an iteration ends as `NoFixOffered` | every diagnostic of the ID left after this iteration's analysis (`actions.Count == 0` after `RegisterFirstOfferedActionsAsync`) | `GetDiagnosticTerminalResult`'s `diagnostics.IsEmpty` (→ `Fixed`/`NoDiagnostic`) on the same `diagnostics` array | Same array, same iteration. `NoFixOffered` can only follow a non-empty array | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which diagnostic's code actions the runner applies | `rg -n "RegisterActionsAsync\|RegisterCodeFixesAsync\|diagnostics\[0\]" src scripts --glob '*.cs'`: only `FixtureRunner.RegisterFirstOfferedActionsAsync` → `RegisterActionsAsync`. `CodeFixRunCommand` is the only caller of `FixtureRunner.RunAsync` (CodeFixRunCommand.cs:395) | one owner |
| Meaning of `no-fix-offered` / `fixed (N action(s), …)` | `scripts/README.md` status table and the new paragraph, `FixtureRunner` summaries, `FixtureRunResult.RegisteredActions` doc, `FixtureOutcome.NoFixOffered` doc (see Hints) | consistent |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncAppliesTheFixOfTheSecondDiagnosticWhenTheFirstIsWithheld` (LF, CRLF) | a withheld first fix does not hide the second | `NoFixOffered` with 0 iterations, or any other final text | `FixtureRunner.RunAsync` with marker fakes; exact `FinalSource`, `Iterations`, `Outcome`, `PreservedLineEnding` | adequate |
| `…TheThirdDiagnosticWhenTheFirstTwoAreWithheld` | the loop goes past more than one withheld diagnostic | the third left unfixed | same, exact text | adequate |
| `…AppliesEveryOfferedFixBehindAWithheldFirstDiagnostic` | the fix is applied again after the text shifted | 1 iteration, or C left unfixed | same, exact text, 2 iterations | adequate |
| `…AppliesTheEarliestOfferedFixFirst` | source order among the offered fixes | C fixed before B under cap 1 | same, exact text | adequate |
| `…AppliesTheFixOfTheFirstDiagnosticWhenALaterOneIsWithheld`, `…ReportsNoFixOfferedWhenEveryDiagnosticIsWithheld`, `…FixesEveryDiagnosticWhenNoneIsWithheld` | the other sides of the boundary (FC-003) | wrong outcome, count, or text | same, exact text | adequate |
| `CodeFixRunCommandSeveralDiagnosticsTests.DiagnosticsOnlyListsBothComparisonsOfTheWithheldThenFixableFixture` | the RH3005 fixture really holds the withheld diagnostic first and the fixable one second | other spans or count | `CodeFixRunCommand.ExecuteAsync --diagnostics-only` | adequate |
| `CodeFixRunCommandSeveralDiagnosticsTests.ExecuteAsyncAppliesTheFixOfALaterDiagnosticWhenTheFixOfTheFirstIsWithheld` | the reported shape on a shipped rule (FC-034): the later fix is shown in the diff in both arms, and the commented comparison is untouched | no diff line, a `/* kept */` line changed, other status or exit code | `CodeFixRunCommand.ExecuteAsync`, exact diff lines counted per arm | adequate |

### Failure classes dismissed
- **FC-001, FC-002:** the one changed decision is in the guard-scope table, and the requirement carries no qualifier the loop lacks.
- **FC-003:** both sides are covered (first withheld or fixable; none, some, or all withheld).
- **FC-008:** traced, every iteration analyzes again.
- **FC-011:** the cap and `NoProgress` are unchanged and still reached.
- **FC-015, FC-016:** one owner. The sibling entry point `compile-fixture` picks no actions.
- **FC-026:** the fake fix edits by span, and the RH3005 fixture's two comparisons sit in different methods. Same-span diagnostics keep analyzer order, and each is asked separately.
- **FC-017, FC-033, FC-034, FC-035:** the tests assert exact values, run both line endings, use the reported RH3005 shape, and were red on 75993d8 (01) before the implementation existed.
- **FC-031:** traced, see Comments above.
- **FC-046:** the runner is tooling, not the analyzer path.
- **FC-004 to FC-007, FC-009, FC-010, FC-012 to FC-014, FC-018 to FC-030, FC-032, FC-036, FC-038 to FC-045:** these concern analyzer, code-fix, or formatter output, rewrites, trivia, or the precheck. The diff changes none of them; it changes only which diagnostic the tooling runner asks for actions.
- **FC-037:** no claim in the run is a text-only proof.

### Architecture findings
_None._

### Hints
- `FixtureOutcome.NoFixOffered`'s summary ("The analyzer reported the diagnostic and no code action was registered for it") does not mention that fixes may have been applied before. That was already true before this change (a fix whose result reports a withheld diagnostic), and the README now states it. This is not a finding.
- `RegisteredActions` is not asserted for a `Fixed` arm whose first fixed diagnostic is not the first reported one. 01 left its value undecided, and that case only arises when applying a later fix also removes the withheld diagnostic. This is not a finding.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2315

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Tooling.Test/Unit/ApplyFixScriptDeepNestingTests.cs`, class summary, last sentence | FC-031 | – | PR-introduced | It says `ulimit -s` "decides the stack of the main thread and of the threads the runtime starts". For the process under test that is no longer true. `scripts/apply-fix/Directory.Build.props` fixes the runtime's threads at 64 MB, so `ulimit -s` decides only the main thread, which does no work. The sentence contradicts the props comment and `scripts/README.md`. Only comment text, so it cannot reach compiled behavior | State that `ulimit -s` is the stack limit the process starts with, which the runtime's threads would get without the shim's fixed stack size, and that the main thread keeps it |

Check 1 (the issue's requirements):
- **"Reports a classification and an exit code for N = 6400."** This holds. `apply-fix.cs` runs `CodeFixRunCommand.ExecuteAsync` inside `Task.Run`, so every step, continuations included (no synchronization context, `ConfigureAwait(false)`), runs on thread-pool threads. `Directory.Build.props` gives those threads `System.Threading.DefaultStackSize` = 64 MB through the runtimeconfig.
- **"N = 1600 gives the same result on repeated runs."** This holds. The work never runs on the main thread, whose usable stack is the one input that still varies with the environment. The test checks it across 1024, 2048, and 8192 KB.
- **"A test covers both."** This holds.

**Executed, because a finding turned on it.** The question was whether the tests also pass on a cold cache under `ulimit -s 1024`, where the first `dotnet run` builds `Reihitsu.Tooling` and its references in Debug inside the 1 MB process. That is the situation of CI's SonarCloud job, which runs the default set with `Reihitsu.Tooling.Test`. I ran it in a fresh detached worktree at a2256e1 (`/tmp/audit-wt-fr`, removed afterwards) with `SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=… scripts/test.sh --project tooling --filter "FullyQualifiedName~ApplyFixScriptDeepNestingTests"`: `Passed! - Failed: 0, Passed: 3, Skipped: 0, Total: 3, Duration: 1 m 32 s`. No finding.

Code quality (check 7):
- The `Task.Run` wrapper changes neither exception propagation nor the exit-code mapping.
- The two shim comments each name the other half of the mechanism, and both are accurate.
- The README sentence sits in the apply-fix section only, so it does not cover `compile-fixture.sh`, which is right.

### Guard scope
_N/A — the change adds no predicate, guard, or exemption. It sets a runtime option and moves the entry call onto the thread pool._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Stack size of the fixture runner's threads | `rg -n "DefaultStackSize\|maxStackSize\|new Thread\(" src scripts tests`: `scripts/apply-fix/Directory.Build.props` (the option) with `scripts/apply-fix/apply-fix.cs` (`Task.Run`, so the option applies). The other hit, `RH3002…AnalysisCostTests`, is a test thread of its own. `scripts/compile-fixture/Directory.Build.props` has no option: that is the recorded follow-up, not a second owner | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ApplyFixScriptDeepNestingTests.DiagnosticsOnlyClassifiesADeeplyNestedFixtureTheSameWayUnderEveryStackSize` (6400, 1600) | every arm classified, LF = CRLF, exit code matches the status, and the listing and exit code are identical at 1, 2, and 8 MB | `Stack overflow` on stderr, a missing arm or summary, LF ≠ CRLF, a listing that differs between stack sizes | `RepositoryScriptRunner.RunProcessAsync` through `bash -c 'ulimit -s …'`, the real script with `--no-install` | adequate. The stack size is the variable behind the issue's run-to-run variation, and the 1 MB rows were red before the fix (01) |
| `ApplyFixScriptDeepNestingTests.CodeFixRunClassifiesADeeplyNestedFixtureUnderASmallStack` | the code-fix entry (`RunAsync`) classifies N = 6400 at 1 MB with a matching exit code | crash, missing arm, LF ≠ CRLF, exit code ≠ status | same | adequate for the issue's requirement (classification and exit code). Equality with the 8 MB result is pinned by the diagnostics-only test |

### Failure classes dismissed
- **FC-033:** this is the class the tests target. Varying `ulimit -s` brings the environment back into the scenario instead of normalizing it away.
- **FC-016:** the sibling entry point `compile-fixture.sh` crashes the same way. It is outside the issue's scope (apply-fix's runner) and already a follow-up candidate in 00-lead.md.
- **FC-017:** see the assertion table.
- **FC-031:** finding #1. The props and `apply-fix.cs` comments are accurate.
- **FC-011:** no loop changed.
- **FC-046:** tooling, not the analyzer path.
- **Every analyzer, code-fix, trivia, rewrite, formatter-stability, and unsupported-shape class (FC-001 to FC-010, FC-012 to FC-015, FC-018 to FC-030, FC-032, FC-034 to FC-045):** the change touches only the tooling shim's runtime configuration and entry call, not any rule, fix, or formatter.

### Architecture findings
_None._

### Hints
- The README says a deeply nested fixture "is classified the same way in every environment". A fixture deep enough to exhaust 64 MB in an unguarded parser path (02 names `LanguageParser.ScanType`) still crashes, though now the same way everywhere. Reaching that depth needs far more nesting than N = 25600, which already took 4 minutes on `main` (01). This is not a finding.

### Follow-up candidates
_None_ beyond the `compile-fixture.sh` candidate already recorded in 00-lead.md.

## Whole run

- **Check 9 (scope):** the lane check is confirmed for tooling. Every changed path is tooling, text, tests, or the run's work directory. The `scripts/apply-fix/` files are covered by decision 6.
- **Check 10:** _N/A — the tooling runner's output is not a visible surface (`squad/maintainer.md`), and the diff changes no rule page._
- **Check 11:** _N/A — the diff changes no code a code fix or the formatter runs._
- **Verdict per issue:**
  - #2293: pass.
  - #2315: `pass, text cleanup`. Finding #1 is confined to a test's XML summary and cannot reach compiled behavior, diagnostics, or rule metadata.
- **Memory:** nothing used. The user memory snapshot held no notes.
