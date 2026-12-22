Role: auditor
Commit: 001cace1143576f96f1b45b09c47b1b65e2fb056
Verdict: findings

## Scope

Repair delta `a3b7807..001cace`, repair round 1. The checkout was the head SHA, `git ls-remote` gives 709b14e for `main`, it is merged, and the diff is what the handovers describe. `lane-check.sh tooling`: confirmed. The repair stayed inside the four findings; the scripts themselves did not change. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2421

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | The first limit in `scripts/README.md` names both collisions without `flock` and the remedy. Its statement about `lane-check.sh` holds: the script keeps only the verdict line (`lane-check.sh:115-117`) and prints `not available (exit code 2)`, as the top of the page says |
| 2 | closed | I held the real lock of the repository during the whole class: 35 of 35 passed in 18 s. Every fixture of the class gets `_checkout`, and `reihitsu_repo_root` resolves to the copy |
| 3 | closed | I deleted each option of the split in `test.sh` alone, all 37 alternatives, and ran the 12 rows against the extracted split outside the test: at least one row fails for each. The one exception is `--no-build`, which `TestScriptDoesNotBuildWhenTheCallerPassesNoBuild` covers |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | low | `tests/Reihitsu.Tooling.Test/Helpers/ScriptCheckoutFixture.cs:74`, `RunGitAsync` | FC-015 | – | PR-introduced | The new helper copies `TextOnlyProofFixture`: the six environment variables that keep the machine's git configuration away from a fixture repository, and the method that runs git and asserts exit code 0. The copies already differ in form (`/dev/null` here, an empty file there). Neither the diff nor 07-test-implementer.md gives a reason, and the new class already takes `RequireGit` from the old one. No test result is wrong today | Keep the environment and the git call in one helper that both fixtures use |

Class of #5, owners of "git without the machine's configuration" in the tooling tests: `TextOnlyProofFixture`, `ScriptCheckoutFixture` (the copy). `TriviaFreeCommandArgumentTests` (pre-existing) passes `-c` options for another need and is not a copy.

## thoenissen/Reihitsu#2164

Finding 4: closed. `FixtureRunner` has one `RunAsync` and one `CollectDiagnosticsAsync`; both callers in `CodeFixRunCommand` pass `configurationText` in the right position, the 19 test calls pass `null`, and no assertion changed. No `…WithConfigurationAsync` name is left in code or documentation. No new finding.

## Whole run

### Guard scope
_N/A — the repair changes no predicate, guard, or exemption; the rows of 05-auditor.md stand, since `scripts/*.sh` and `scripts/lib/` are byte-identical._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Git without the machine's configuration in test fixtures | `TextOnlyProofFixture`, `ScriptCheckoutFixture` | two owners, #5 |
| Limits of the build turns | `scripts/README.md`; the comment in `dotnet-env.sh` agrees | ok |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TestScriptKeepsTheOptionsOfTheTestRunFromTheBuild` | The build gets no option of the test run; the test run gets all arguments in order | The `build` call does not end in exactly `--verbosity minimal -p:Sample=1`, or the `test` call lacks the argument text | `ReadCalls` | ok |
| The other tests of `ScriptConcurrentBuildTests` | As in 05-auditor.md; now also independent of the real lock | Unchanged assertions; the scripts of one test still share one lock (07-test-implementer.md: all ten rows of `ScriptsStartedAtOnceSucceed` fail without the lock) | `ScriptCheckoutFixture`, copied from the repository for each test | ok |

### Failure classes dismissed
- FC-001, FC-002, FC-044: no guard changed.
- FC-003, FC-017: see #3 and the assertion table.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046, and every class matrix: no analyzer, code fix, or formatter code changes.
- FC-016: the README names every member the enumeration of #1 listed.
- FC-031: the summaries of the changed methods and test classes describe the new code.
- FC-032: the cleaner's full tooling run (629 passed) is on 56be589; only Markdown handovers follow.
- FC-033 to FC-035: the expected calls come from the arguments of the row, not from a patched script.
- FC-037: no text-only claim is made.

### Architecture findings
_None._ The copy in #5 causes no defect.

### Hints
- Each option with an attached value is tested with `:` or with `=`, not both. The split handles both through one pattern, `[:=]`.
- The two hints of 05-auditor.md are unchanged.

### Follow-up candidates
_None._
