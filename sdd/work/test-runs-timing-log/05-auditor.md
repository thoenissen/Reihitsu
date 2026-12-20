Role: auditor
Commit: 4bfe200f4ca3c8e66ccde350f16ecc0d725120ec
Verdict: findings (#2341: findings; #2345: findings)

The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore.

## Scope

Head 4bfe200 (checkout verified); base `origin/main` 1b07ee5df9d6f281cc1d00f08c5da07fd134469d, fetched and equal to the prompt's SHA, an ancestor of the head. Full audit. The diff (`git diff 1b07ee5..HEAD`) is what handovers 01 and 02 describe: `scripts/test.sh`, `scripts/README.md`, `squad/{README,lanes,lead}.md`, `squad/notes/README.md`, `squad/roles/{implementer,test-implementer,validator}.md`, `.claude/agents/validator.md`, `tests/Reihitsu.Tooling.Test/Helpers/TimingLogFixture.cs`, `tests/Reihitsu.Tooling.Test/Unit/TestScriptFailureReportTests.cs`, and `sdd/work/test-runs-timing-log/`. No test re-run: no finding turns on one (the cleaner's 47/47 and the implementer's tooling 421/421 and architecture 302/302 are trusted). Check 10 is N/A: `scripts/test.sh` output is not a visible surface (`squad/maintainer.md`). Check 11 is N/A: no code within *Special cases do not grow the source*. Check 9: every changed path is in the tooling lane's admitted categories (tooling, test, text); the spec checker's lane check at 2b634c1 holds, since only `sdd/work/` changed after it.

## thoenissen/Reihitsu#2341

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `squad/roles/validator.md`, *Run* ("run only the architecture tests, which check the documents against the code"); `squad/lanes.md`, *Order* | FC-001 | – | PR-introduced | The text-only exception decides "no local test can fail" by `scripts/verify-text-only.sh`, which passes every Markdown file (`.md`/`.MD`, case-insensitive, `scripts/proof/verify-text-only.cs` line 618). But three classes outside `Reihitsu.ArchitectureTests` read repository Markdown: `Reihitsu.Analyzer.Test.SelfHosting.RuleDocumentationConventionTests` (footer, no formatter mention, on every `documentation/rules/RH*.md`), `RuleDocumentationExampleTests` (compiles and analyzes each page's examples, via `RuleDocumentationExampleDiscovery`), and `AnalyzerPackageMetadataTests` (rule-page heading vs. title resource, `src/Reihitsu.Analyzer.Package/README.MD` rows, via `AnalyzerMetadataDiscovery`). Counterexample: a tooling-lane run that edits `.claude/commands/create-rule-doc.md` and `documentation/rules/RH3202.md`, changing the page's `#` heading so it no longer matches `RH3202Title`, or dropping the footer: the proof prints PASS, the validator runs only `--project architecture`, and the failure first shows in CI after publishing. Before this diff the validator's default run caught it in every lane but docs. Members: rule-page edits and package-README edits fail this way; edits of `sdd/**` (checked by the architecture tests), `squad/**`, `scripts/**/*.md`, `.claude/**` hold (no test outside the architecture tests reads them; `Reihitsu.Tooling.Test` reads no repository Markdown; `WorkingDocumentsTests` is in the self-hosting project, outside the default run anyway). The docs lane already skips the validator, so its gap is pre-existing. The sentence "which check the documents against the code" is also factually incomplete. | Either run `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"` in addition on a text-only diff that touches `documentation/rules/**` or `src/Reihitsu.Analyzer.Package/README.MD` (and admit that filter in *Must not*), or accept the issue's stated CI risk explicitly; in both cases correct the sentence so it names what the architecture tests do not check. |
| 2 | medium | `squad/roles/implementer.md`, step 6, linking `.claude/commands/add-resource-texts.md`, *Validation* (lines 85–91) | FC-015 | – | same requirement | Item 1's rule ("never run a whole Analyzer or Formatter test project") now has a contradicting second owner on the implementer's path: step 6 sends a new-rule run's implementer to `add-resource-texts`, whose *Validation* says `scripts/test.sh --project analyzer` and, for code-fix or formatter-coupled behavior, `scripts/test.sh --project formatter`. Counterexample: a new-rule run; the implementer follows step 6 and the command's validation and runs the 12–14 min Analyzer project, the exact cost item 1 removes. Step 7 says "never", step 6's link says "run"; nothing states which wins. | State in step 6 (or step 7) that the command's *Validation* section is replaced by step 7 inside a squad run, or make the command's validation defer to the role file when a squad role follows it. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Validator runs only the architecture tests | `verify-text-only.sh` verdict over merge base with `origin/main` .. `HEAD`; exit `0` only; exit `1`/`2` fall back to the default run | The set of repository files read by tests outside `Reihitsu.ArchitectureTests` (rule pages, package README in `Reihitsu.Analyzer.Test.SelfHosting`) | Disagree: the proof calls those files text, the Analyzer test project tests them | finding #1 |
| A project counts as failed (`scripts/test.sh` loop) | the exit status of the one `dotnet test` call, in both branches (timing log on: `reihitsu_timing_run_test ... || status=$?`; off: `"${test_command[@]}" || status=$?`) | the timing log's `result` field (`status -eq 0` → success) | Agree: same `status` variable feeds both | ok |
| Exit code of the run | first non-zero `status` in run order (`first_failure_status`) | single-project run (one iteration) | Agree: a single failing project keeps its own code | ok |
| Line-count rows on a text-only diff | `git diff --numstat` first column on test-project C# files | the `--no-build` of the line-count command | Agree: the text requires `scripts/build.sh` first | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Implementer/test implementer run focused tests only | `squad/roles/implementer.md` step 7, `squad/roles/test-implementer.md` line 60, `squad/lanes.md` *Order* (summary, links the validator file); contradicting: `.claude/commands/add-resource-texts.md` *Validation* reached from implementer step 6 | finding #2 |
| When the validator narrows to the architecture tests | `squad/roles/validator.md` (owner), `squad/lanes.md` (summary + link), `squad/README.md` role row and `.claude/agents/validator.md` description (one-clause summaries) | consistent with each other; content is finding #1 |
| Which projects the default run covers | `scripts/README.md`, *The default test run*, and the `all)` branch (owners, kept equal by `TestScriptProjectSelectionTests`); copy in `TestScriptFailureReportTests._defaultRunProjects` | see Hints |
| How `test.sh` reports failures | `scripts/test.sh` header and loop, `scripts/README.md` *Failing projects* and *The timing log* | consistent; stale "stops at a failing project" wordings gone (`rg -n "stops at a failing|before a failing run ends"`: none) |
| Text-only proof | `scripts/verify-text-only.sh` / `scripts/README.md` *The text-only proof*; the validator only calls it | single owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DefaultRunContinuesAfterAFailingProjectAndReportsIt` (6 rows) | a failure at first, middle, or last position does not stop the run; exit code is the failure's; stderr names the failing project and no passing one | the recorded project list stops early; exit 0 or another code; stderr missing the name or naming a passing project | `TimingLogFixture` (`RecordTestProjectRuns`, `FailProjects`) records every `.csproj` the stand-in `dotnet` receives | adequate; log on/off both sides (FC-003) |
| `DefaultRunReportsEveryFailingProjectAndExitsWithTheFirstFailure` (4 rows) | every failing project is reported; exit code = first in run order | exit with the larger or the last code (3/5 vs 5/3 rows falsify both); a missing name | same | adequate |
| `DefaultRunWithAFailingProjectLogsEveryProject` | one log line per project in run order with correct result and counts | a missing line after the failure; wrong `result`/`failed`/`passed` | `TimingLogLine.ReadAllAsync` | adequate |
| `DefaultRunWithEveryProjectPassingReportsNoFailure` (2 rows) | all-pass: exit 0, every project runs, stderr names none | a spurious report or non-zero exit | same | adequate (boundary side) |
| `FailingSingleProjectRunKeepsItsExitCodeAndReportsTheProject` (4 rows) | single-project run keeps the code and reports | another code; no report | same | adequate |
| `TimingLogFixture` stand-in changes | records the project and fails chosen ones without changing the earlier `SetDotnetResult` behavior | existing `TestScriptTimingLogTests` / `BuildScriptTimingLogTests` rows breaking | — | adequate; existing rows passed unchanged (01, 03) |

Not asserted, by decision: the report's position relative to stdout and its header text (`n of m test project(s) failed`); neither is a decided output.

### Failure classes dismissed
- FC-001/FC-015: not dismissed — findings #1 and #2.
- FC-003: covered — log on/off, pass/fail, single/several projects, failing position first/middle/last, one and two failures.
- FC-016: `scripts/build.sh` has one invocation and no project loop; no other script loops over test projects (`rg -n "test\.sh" .github scripts`); `SonarCloud.yml` runs its own `dotnet test` loop and is untouched.
- FC-017: see the table; assertions match the guarantee.
- FC-031: the `test.sh` header and loop comments, the `TimingLogFixture` summaries, and the stale README sentence all describe the new behavior.
- FC-033/FC-035: the stand-in `dotnet` receives the real `test.sh` arguments; expected values come from decision 3, not from a patched script.
- FC-037: no text-only claim is made for a `.cs` file.
- FC-002, FC-044: no predicate over syntax or a computed compiler result.
- FC-004–FC-014, FC-018–FC-030, FC-036, FC-038–FC-043, FC-045, FC-046: formatter, analyzer, code-fix, trivia, semantics, unsupported-shape, and analyzer-path cost classes; the diff changes a Bash script, Markdown, and Tooling test code, none of which reaches those components.
- FC-032: no compiled production change.
- FC-034: the tests reproduce the reported shape itself (a failing project in the default run).

### Architecture findings
_None._ Finding #2 is two statements of one rule, but the second (`add-resource-texts`) predates the run and serves users outside the squad; it is an ordinary finding against the run's new rule.

## thoenissen/Reihitsu#2345

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `squad/lead.md` line 78, *Continue or spawn fresh*: "The prompt of a fresh follow-up names the handovers to read (the role's own earlier handover among them), the commit, and the change asked for." | – | – | same requirement | Section 4 now puts the timing-log prefix into the prompt of "each role of the lane", but the follow-up paragraph lists the full contents of a fresh follow-up's prompt without it. Repair rounds and CI repairs are spawned fresh by that paragraph; a lead following its list literally leaves those runs out of the log — the repair-round runs #2341 item 4 wants recorded, and the gap #2345 closes. | Add "and the timing-log prefix of section 4" to that sentence. |

### Guard scope
_N/A — no predicate; Markdown only._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Roles prefix every build and test run with `SQUAD_ROLE`/`REIHITSU_TIMING_LOG` | `squad/README.md` *Rules for every role* (rule), `scripts/README.md` *The timing log* (format), `squad/lead.md` section 4 (links the rule) | single owner per aspect; follow-up prompt gap is finding #3 |

### Assertion adequacy
_N/A — no test; Markdown only (decision 2)._

### Failure classes dismissed
Every class: the change is one Markdown sentence in the lead's playbook; no code, script, or test reaches it.

### Architecture findings
_None._

## Whole run

### Hints
- `scripts/test.sh` now continues after a non-zero project status, so an interrupt that `dotnet test` handles and turns into a normal non-zero exit (rather than dying by the signal) moves on to the next project instead of ending the run: Bash, waiting for a foreground child, exits on SIGINT only when the child dies of it. Uncertain — not checked against the real `dotnet test`. If it holds, a human pressing Ctrl-C in the default run has to press it once per project; agents' timeouts kill the process tree and are unaffected.
- `TestScriptFailureReportTests._defaultRunProjects` is a third statement of the default run's projects and order, next to the `all)` branch and `TestScriptProjectSelectionTests`. It fails loudly, not silently, when the set changes, so it is no defect.

### Follow-up candidates
_None._ (Finding #1's docs-lane part — rule-page edits in the docs lane already skip the validator — predates the run; it is part of finding #1's decision, not a separate candidate.)

### Memory
No user memory was used; the memory index held no note.
