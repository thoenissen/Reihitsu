Role: test implementer
Commit: d313b9f (tests written on this head; committed on top of it)
Verdict: tests written

Repair round 1. The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the auditor's suggested changes as suggestions only, and the tests below are derived from the contract in `01-test-implementer.md` and from decision 7 in `00-lead.md`.

## Contract additions the tests pin

- **Summary indicators (finding #1).** `passed`/`failed`/`skipped` come from the `dotnet test` summary line whatever its indicator is. That covers `Skipped!` too, which VSTest prints with one space before the dash when every test that ran ended skipped or inconclusive. `-` still means only that no summary was printed.
- **Failed append (finding #2a).** When `REIHITSU_TIMING_LOG` names a file in a directory that does not exist, `test.sh` and `build.sh` still exit with `dotnet`'s exit code (0 or non-zero), still pass its output through, name the log path on stderr, and create no file or directory.
- **Exit-code passthrough (finding #2b).** The exit code is `dotnet`'s own value, not a normalized `1`. Exit code 3 is now tested next to 1.
- **Milliseconds (finding #3).** Within a prompt the duration is the floor of the exact millisecond difference. Responses at `.900` and, 1.2 s later, at `.100` give `1` / `0:00:01`, not the `2` that whole-second subtraction gives.
- **Per-prompt sum (decision 7, finding #4).** A spawn's `duration_seconds` is the sum over its prompts of each prompt's first-to-last response span. The time between prompts is excluded. A prompt with no response or one response adds 0. A response belongs to the latest prompt that started before it, as `turns_of` already assigns it. Every existing fixture has one prompt per spawn, so the earlier expectations (94542, 3725, 1200, 0, `null`; the tier spans of the validator fixture) are unchanged and still pin "over every model tier" within a prompt.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TestScriptTimingLogTests.SkippedRunIsRecordedWithItsSummaryCounts` | FC-016, FC-003 (third summary indicator; finding #1) | `TimingLogFixture.SkippedSummary` (verbatim real line), `TimingLogLine` | fail: `passed` is `-` |
| `TestScriptTimingLogTests.UnwritableLogIsReportedAndKeepsTheExitCode` (`Passed!`/0, `Failed!`/3) | FC-017 (finding #2a) | `TimingLogFixture.EnableUnwritableLog` | pass (the guarantee holds today) |
| `BuildScriptTimingLogTests.UnwritableLogIsReportedAndKeepsTheExitCode` (success/0, error/3) | FC-017 (finding #2a) | same | pass |
| `TestScriptTimingLogTests.FailingRunIsRecordedWithItsCountsAndKeepsItsExitCode` (1, 3) | FC-017 (finding #2b); was exit code 1 only, now a data row | `TimingLogFixture` | pass |
| `TestScriptTimingLogTests.RunWithoutASummaryIsRecordedWithUnknownCounts` (1, 3) | FC-017 (finding #2b); now a data row | same | pass |
| `BuildScriptTimingLogTests.FailedBuildIsRecordedAndKeepsItsExitCode` (1, 3) | FC-017 (finding #2b); now a data row | same | pass |
| `UsageScriptDurationTests.JsonReportsTheDurationOfASpawnAsTheSumOfItsPrompts` (`spec-author` continued, 1190) | decision 7, FC-003 (wait between prompts excluded) | `RepositoryScriptRunner` | fail: 14995 |
| same (`test-implementer`: three prompts, one without a response and one with a single response, 60) | decision 7, FC-003 (prompts that add nothing) | same | fail: 7220 |
| same (`auditor`: fractions `.900` → `.100`, 1) | FC-017 (finding #3) | same | pass (pins the fraction term) |
| `UsageScriptDurationTests.MarkdownShowsTheDurationOfASpawnAsTheSumOfItsPrompts` (`0:19:50`, `0:01:00`, `0:00:01`) | same three cases in the Markdown column | same | fail, fail, pass |

No test carries a `[Requirement]` tag because no spec covers the scripts.

**Mutation check, reverted before commit.** Three mutations, each applied and then restored by copying the original file back (`git status` clean for `scripts/`): `reihitsu_timing_write` without its `|| echo …` / `return 0`, `reihitsu_timing_run_test` returning `1` for every failure, and `epoch_ms` without the fraction term. Every new test that is green now turned red under them: both `UnwritableLog…` tests (all four rows), the exit-code-3 rows, and the `auditor` rows. None of the expected values came from these mutants.

**Observed on this head:** `--project tooling`: 5 failures, all of them the intended ones (one `Skipped!`, four per-prompt cases), and 395 passing. `--project architecture`: 302 passed. `scripts/build.sh`: no warning.

**Adjacent cleanup (decision 8).** New `tests/Reihitsu.Tooling.Test/Helpers/RepositoryPaths.cs` (`RepositoryPaths.FindRepositoryRoot`). It replaces the private copy in `LaneClassifierTests` and the copy in `RepositoryScriptRunner`, and both now call it. The copies in other test projects are left alone, because decision 8 scopes the cleanup to this project.

The doc comments of `UsageScriptDurationTests` (class summary and the single-prompt JSON test) now describe the per-prompt sum (FC-031).

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **Rounding across prompts.** Decision 7 leaves open whether the whole seconds are the floor of the exact millisecond sum or the sum of per-prompt floors. The multi-prompt fixtures use whole-second timestamps, so both readings give the same value, and the only fractional fixture has one prompt. The implementer may choose either reading. It should state its choice in `scripts/README.md` and the `usage.sh` header.
- **Lead row with several prompts.** `rg -n 'context_of' scripts/usage.sh` shows that one jq filter, `context_of`, computes the duration for the main transcript (line 172) and for every subagent transcript (line 188). The subagent cases therefore exercise the shared filter. If the implementer moves the computation, it has to stay one filter for both call sites.
- **A continued spawn whose prompts use different tiers.** Spanning tiers is pinned within one prompt by the validator fixture, and the summing across prompts is tier-independent in the shared filter.
- **Non-three-digit fractions** (`.05Z`, `.123456Z`). Real transcripts carry three digits (ISO strings from JavaScript). The auditor checked the others by hand, and they are not part of the finding.
- **An unterminated summary line fused with the exit marker** (auditor hint). It is not in the worklist, and `dotnet test` always ends its output with a line feed.
- **Failure-class catalog.** FC-003, FC-016, FC-017, and FC-031 apply (above). The rest concern C# analyzers, code fixes, formatter phases, or unsupported shapes, and Bash/jq script changes do not reach them, as in `05-auditor.md`, *Failure classes dismissed*.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TimingLogTests|FullyQualifiedName~UsageScriptDurationTests|FullyQualifiedName~LaneClassifierTests"
scripts/test.sh --project tooling
```

## Follow-up candidates

_None._ The `FindRepositoryRoot` copies in other test projects are test-only duplication with no defect. That does not pass the follow-up filter.
