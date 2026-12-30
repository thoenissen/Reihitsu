Role: implementer
Commit: 753d06d9
Verdict: blocked

The implementer's part is done. The self-hosting row of RH2010 stays red, because three test methods still exceed the limit (*Disputed tests or scope*); splitting them is a test edit.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `.editorconfig` | RH2010 from `none` to `warning` | issue, *Files or areas* |
| `scripts/README.md`, *The default test run* | "one test row per analyzer": the scan exempts none | – |
| `scripts/README.md`, *The line-count rows* | the severity test is `EditorConfigReportsDesignRuleAsWarning`; the stated 16 tests still hold | – |

I searched the tracked text files for the exemption, for RH2010, and for the name of every test method the run removed or renamed, leaving out `sdd/changes/`, `squad/notes/`, and `sdd/work/`. No other statement is out of date. The `ToCamelCaseTest` filter in `AGENTS.md` is a prefix of both new names and still matches.

## Policy owners
_None:_ the change touches no policy in code.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty. No new type.

## Deleted special cases
_N/A._

## Tests run

| Command | Result |
|---|---|
| `scripts/build.sh`, after the change | 0 warnings, 0 errors; it loads the analyzers of `binaries/`, which do not hold RH2010 (decision 3), so it proves nothing about the rule |
| the three self-hosting classes of slice E, before the change | 394 passed, 2 failed: the severity row and the scan row of RH2010 |
| the same, after the change | 395 passed, 1 failed: the scan row of RH2010, 3 violations |
| `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008\|Name~RH2111"` | 16 passed |
| `scripts/test.sh --no-build --project architecture` | 368 passed |

The self-hosting scan needs the whole solution restored. In the fresh checkout, `test.sh --project selfhosting` alone failed 363 rows with "Could not find project assets file"; after `scripts/build.sh` it ran.

## Disputed tests or scope

Three test methods, all in `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`, still exceed the limit. The run has not changed this folder, and the handovers of slices A to D do not list these two files. It belongs to slice D by the lead's table (`tests/Reihitsu.Analyzer.Test/`, except `Formatting/`); a likely cause, not checked, is that the exclusion was read as any `Formatting/` folder.

| File | Method | Data rows |
|---|---|---|
| `RH5601UseTabsCorrectlyFormatterTests.cs:447` | `VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnActiveDirective` | 19 |
| `RH5601UseTabsCorrectlyFormatterTests.cs:480` | `VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnInactiveDirective` | 16 |
| `RH6025CommentsMustNotTouchCodeFormatterTests.cs:56` | `VerifyFormatterFixesViolation` | 28 |

They need a test implementer. The scan row then has to be run again; nothing else of the implementer's work depends on it.

## Architecture findings
_None._

## Follow-up candidates
_None._
