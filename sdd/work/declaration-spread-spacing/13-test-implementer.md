Role: test implementer
Commit: 2695f5ca
Verdict: tests written

Repair round 2. The test was outdated; the production code is right. The prompt carried no intended fix, cause, or hoped-for verdict.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CliTokenAloneGapEndToEndTests.CommentsNextToTheNewGapsAreNotReported` (changed) | FMT-UNSUP-017 | `Program.Main` with `--check` | pass |

- Why the test: its input is FMT-UNSUP-017's example of the supported side, in formatted form. The accepted change doc `spread-slice-spacing.md` changes that example from `[1, /* c1 */ ..xs]` to `[1, /* c1 */ .. xs]` (FMT-SPACE-044, answer 2A), and the spec already shows the new text. Observed: exit code 1 instead of 0. The formatter's only change to the old input is that one space.
- Change: that one space in `NeighboursSource`. The assertions are unchanged, so the test still checks that comments next to the gaps are neither reported nor changed. No tag added: the spacing is incidental here.

## Second find: a source file in the old format

`FormatterSelfHostingTests.FormatterProducesNoChangesOnSourceFile` failed for `tests/Reihitsu.Analyzer.Test/Verifiers/WarningWaveDiagnostics.cs`: the test helper holds a tight spread, `..fixedDiagnostics.GroupBy(...)`. The default run leaves this project out, but CI runs it. The output is FMT-SPACE-044's, so I ran `scripts/format.sh` on the file: one space, and two chained lines one column right. No behavior changes.

## Search for further pins

| Project | How | Result |
|---|---|---|
| `Reihitsu.Cli.Test` | whole project run after the change | 683 passed, 1 skipped (Windows only) |
| `Reihitsu.SelfHosting.Test` | `FormatterSelfHostingTests` | 6585 passed, 1 failed (above); its 3 rows pass after the repair |
| cost tests, Analyzer and Formatter | `--project cost` | 33 and 30 passed |
| `Reihitsu.ArchitectureTests` | whole project run | 331 passed |
| Tooling, Core, Playground | the validator's default run, not repeated | passed |
| CLI, Tooling, Core, Playground, SelfHosting, Architecture | `rg`-style search for a tight `..` and for a spaced `(` or `[` of a declaration, type, or attribute | no other expected value; `delegate ()` in Core's `RewriteBindingUtilitiesTests` is input that is never formatted |

## Not covered, and why

- No new test: `UnsupportedTokenAloneGapCommentTests` and `SpreadAndSliceSpacingTests` pin the output.
- The analyzer part of the self-hosting project was not run; CI runs it.

## Commands

```shell
scripts/test.sh --project cli --filter "FullyQualifiedName~CliTokenAloneGapEndToEndTests"
scripts/test.sh --project selfhosting --filter "Name~WarningWaveDiagnostics"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~WarningWave"
```

## Follow-up candidates

_None._
