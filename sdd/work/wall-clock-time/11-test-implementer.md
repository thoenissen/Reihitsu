Role: test implementer
Commit: 8bc7fbc (tests written on this head; committed on top of it)
Verdict: tests written

Architecture fix after audit 2 (decision 10 in `00-lead.md`; finding #5 and hint 5 of `10-auditor.md`). The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from decision 9: the whole seconds are the floor of the exact millisecond sum, taken once.

## Contract the tests pin

- **Rounding across prompts (decision 9, finding #5).** Every fixture with several prompts now has fractional spans, chosen so that three readings give three different values: the floor of the exact sum (expected), the sum of per-prompt floors, and the whole-second subtraction of the timestamps.
  - `ContinuedTranscript` (`spec-author`): two prompts of 594.8 s each. Expected `1189` / `0:19:49`. Per-prompt floors give 1188, and whole seconds give 1190.
  - `MixedPromptTranscript` (`test-implementer`, renamed from `ThreePromptTranscript`): 60.6 s, a prompt with no response, a prompt with one response at `.700`, and 0.7 s. Expected `61` / `0:01:01`. Per-prompt floors give 60, and whole seconds give 62. A fourth prompt was needed because a prompt with one response or none spans exactly 0, so the old fixture had only one span that could carry a fraction.
- **The class, by its cause.** `EveryMultiPromptFixtureTellsTheFloorOfTheSumFromTheSumOfFloors` uses reflection to collect every `const string …Transcript` of `UsageScriptDurationTests`. For each one with more than one prompt, it computes the prompt spans independently in C# (a response belongs to the latest prompt that started before it) and asserts that the floor of the sum differs from the sum of the floors. It also asserts that at least one such fixture exists. A future multi-prompt fixture with whole-second or non-distinguishing timestamps fails this test, not the audit. It checks a property of the fixtures only. It computes no expected value of `usage.sh`.
- **Unterminated last summary line (hint 5).** When `dotnet test`'s output ends without a line feed, the last line is fused with the exit-code marker. Even then: its counts are recorded, the line reaches the caller whole and ending in a line feed, neither the marker character (`\x1e`) nor `exit=` leaks into the output, and the exit code is `dotnet`'s own. There are three rows (`Passed!`/0, `Failed!`/3, `Skipped!`/0), so the fused line covers every indicator and a non-zero exit code. The terminated side is already pinned by the existing summary tests.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsageScriptDurationTests.JsonReportsTheDurationOfASpawnAsTheSumOfItsPrompts` (`spec-author` 1189, `test-implementer` 61; `auditor` 1 unchanged) | FC-017, FC-003 (decision 9; finding #5) | `RepositoryScriptRunner` | pass |
| `UsageScriptDurationTests.MarkdownShowsTheDurationOfASpawnAsTheSumOfItsPrompts` (`0:19:49`, `0:01:01`; `0:00:01` unchanged) | same | same | pass |
| `UsageScriptDurationTests.EveryMultiPromptFixtureTellsTheFloorOfTheSumFromTheSumOfFloors` (new) | FC-016 (every member of the axis, by its cause) | reflection over the class's fixtures | pass |
| `TestScriptTimingLogTests.UnterminatedLastSummaryLineIsRecordedAndPassedThrough` (new; `Passed!`/0, `Failed!`/3, `Skipped!`/0) | FC-003, FC-017 (hint 5) | `TimingLogFixture.LeaveLastLineUnterminated` (new) | pass |

No test carries a `[Requirement]` tag, because no spec covers the scripts.

Helper change: the stand-in `dotnet` in `TimingLogFixture` now prints `FAKE_DOTNET_OUTPUT` and adds the line feed only when `FAKE_DOTNET_UNTERMINATED` is unset. The output of every existing test is unchanged.

**Every test passes on this head.** Decision 9 and the fused-line handling are already implemented, so these tests pin existing behavior. **Mutation check** (each mutant restored by copying the original back; `git diff scripts` is empty):
1. `usage.sh` line 156 changed to per-prompt floors (`map((… ) / 1000 | floor) | add`): 4 rows fail (`spec-author` and `test-implementer`, JSON and Markdown).
2. `timing.sh` drops the fused remainder (`continue` on every marker line): all 3 `UnterminatedLastSummaryLine…` rows fail.
3. `ContinuedTranscript` changed back to whole-second timestamps: the guard test fails, naming the fixture (and the two `spec-author` rows fail).

None of the expected values came from a mutant.

Runs on this head: `--project tooling` 404 passed; `--project architecture` 302 passed.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **Single-prompt fixtures** (`LeadTranscript`, `ImplementerTranscript`, `ValidatorTranscript`, `FractionTranscript`). With one span, the floor of the sum and the sum of the floors are the same value, so the rounding question does not exist for them. The guard test skips them on purpose. `FractionTranscript` still pins the fraction term within one span (finding #3).
- **Unterminated last line that is not a summary**, and **output that is empty**. The first runs the same branch as the summary case: the remainder is non-empty, so it is printed and then matched. The second is pinned by `RunWithoutASummaryIsRecordedWithUnknownCounts` and the build tests (no output gives an empty remainder).
- **`build.sh`.** `rg -n reihitsu_timing_run_test scripts` shows that only `test.sh` calls the parsing loop, so the fused-line path is not reachable from `build.sh`.
- **Hints 1–3 (decision 11).** That decision changes documentation only, so it needs no test.
- **Failure-class catalog.** FC-003, FC-016, and FC-017 apply (see above). The rest concern C# analyzers, code fixes, formatter phases, or unsupported shapes, which Bash/jq script tests do not reach, as in `10-auditor.md`, *Failure classes dismissed*.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TimingLogTests|FullyQualifiedName~UsageScriptDurationTests"
scripts/test.sh --project tooling
```

## Follow-up candidates

_None._
