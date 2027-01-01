Role: auditor
Commit: 7637e1012be4e6336b0bd356c4b0f1b35bcd1fbe
Verdict: pass

## Scope

Repair round 1 of thoenissen/Reihitsu#2544, the delta against `232e6443562aa711adc799b985405a4bc7a10318`. Head `7637e1012be4e6336b0bd356c4b0f1b35bcd1fbe`; `origin/main` `d50842aa534fa62dc8d9a293bc516f8dda7394ed`, confirmed with `git ls-remote` and merged into the branch. The delta is what handovers 11 to 13 describe: 8 C# files, all under `tests/`, and the handovers. No production code, spec, or rule page changed, so the scope did not grow, and the evidence of handover 10 on the analyzer stands.

Findings and hints of handover 10:

| Item | Status | Evidence |
|---|---|---|
| Finding 1 | closed | The mutation of handover 10 (`configurationPath == null ? 77`), repeated in a separate worktree of this head, fails 7 of the 149 cases of the CLI length and configuration tests; before the repair it failed none. Members below |
| Hint on the trace tests (taken in by decision 10) | closed | The fixture of `Reihitsu.Tooling.Test` ends both searches one directory above the test files; read, and handover 11 shows the difference with a broken `reihitsu.json` in `bin` |
| Hint on the cost of nested listed calls | left as it is, decision 11 | – |

Members of finding 1:

- Pinned again, each fails under the mutation: `FileBelowNoConfigurationFileIsPassedNoLength`, `EachFileTakesTheLengthOfItsOwnNearestConfigurationFile`, `EveryDegreeOfParallelismPassesTheSameLengths` (2 rows), `ConfigurationFileOfNoSelectedFileIsNotChecked` (3 rows).
- The CLI-027 row `absent`: moved to `AbsentConfigurationFileLetsTheCheckRunGoOn`, which checks the exit code, the error output, and the summary.
- Still on a file without the setting, and now described so: the end-to-end rows of `CliMaxLineLengthEndToEndTests` and the row `null, null` of `PipelineTraceCommandMaximumLineLengthTests`. The reason of handover 11 holds: `FormatCommandHandler` and `PipelineTraceCommand` both call `FileSettingsLookup.CheckAsync`, the one caller of `ConfigurationFileLookup.CheckAsync`, which gives `null` for both cases, so nothing behind it can tell them apart.

## Findings

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which files the double hides (`RecordingFileSystem.HideConfigurationFilesAbove`) | `reihitsu.json` of every directory above the given one, up to the root, asked through `FileExists` | `ConfigurationFileLookup.FindNearest`: the same walk with `Path.GetDirectoryName`, the same `Path.Combine`, and `FileExists` as its only question | same paths; the given directory itself stays visible, as the summary says. A path that did not match would fail the assertions on the files read | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which files end the search above a test directory | the `TemporaryDirectoryFixture` of `Reihitsu.Cli.Test` and that of `Reihitsu.Tooling.Test` | two test helpers, a copy that `main` already has; the two projects share no helper project, and the lines are the same. No defect; a cleanup, see *Follow-up candidates* |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FileBelowNoConfigurationFileIsPassedNoLength` | no length without a configuration file | a length, or a `reihitsu.json` read | `RecordingFileSystem` | ok, fails under the mutation |
| `EachFileTakesTheLengthOfItsOwnNearestConfigurationFile` | each file its own nearest file, `D.cs` none | another length, or a fourth file read | same | ok, fails under the mutation |
| `EveryDegreeOfParallelismPassesTheSameLengths` | the lengths do not depend on the degree | another length, or a third file read; the hidden paths are written before the run and only read during it | same | ok, fails under the mutation |
| `ConfigurationFileOfNoSelectedFileIsNotChecked` | the file with the problem is not read | any `reihitsu.json` read, an error line | same | ok, stricter than before |
| `AbsentConfigurationFileLetsTheCheckRunGoOn` | the run goes on without a configuration file | another exit code, error output, or summary | same, with a formatter double that returns the file unchanged | ok |
| `ValidConfigurationFileLetsTheCheckRunGoOn` | the same with a valid file, with and without a byte order mark | same | `Program.Main` | ok, the two rows are unchanged |
| Tests on the changed tooling fixture | no file of this repository applies to a traced file | another trace result | fixture with `root = true` and `{}` above | ok; no test of the project reads a file above `fixture.Path`, and disposing removes the whole directory |

Visible output: the expected values of the moved and changed tests are those of CLI-026 and CLI-027, which the run does not change.

## Failure classes dismissed

- FC-017, FC-033 — checked with the mutation and in *Assertion adequacy*.
- FC-031 — the summaries of every changed test, fixture, and helper read against the code; the remaining summaries of both projects that speak of an absent or nearest `reihitsu.json` are true.
- FC-001, FC-002, FC-003, FC-016 — see *Guard scope* and the members of finding 1.
- FC-015 — see *Policy ownership*.
- FC-032 — no compiled production change; handover 12 built after the last C# change.
- FC-034, FC-035 — the cases are those of the spec examples; no value comes from changed code.
- FC-037 — no text-only claim.
- All other classes and every class matrix — no analyzer, code fix, formatter, or shared helper changed.

## Architecture findings

_None._

## Hints

- Not run on Windows, by this audit or by an earlier role.

## Follow-up candidates

- Cleanup, no defect: `TemporaryDirectoryFixture` exists in `tests/Reihitsu.Cli.Test/Helpers` and in `tests/Reihitsu.Tooling.Test/Helpers`. Both copies are older than the run; the repair adds the same isolation lines to the second one. It belongs in the deferred register, not in the tracker (`findings.md`, *Architecture findings*).
