Role: test implementer
Commit: 63e38c52e58adb1f13e360570fc8de18a36b54e6
Verdict: tests written

Repair round 4, finding 5 of `20-auditor.md`. No script is changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TestScriptLaneTests.DefaultRunPrintsTheOutputOfEveryProjectUnchanged` | FC-017, no requirement (a tool) | `TestLaneFixture.EndOutputWith` (new): every project ends its output on both streams with the text | pass |

The text holds a line indented with blanks, a line between tabs, a line with trailing blanks, a line with backslashes inside and at its end, and a last line without a line feed. On each stream, the test expects it exactly once per project, with the next project's output or the end of the stream directly behind it.

Shown to fail: in a clone under `/tmp`, since deleted, `print_output` called an altered copy of `print_file` for one stream at a time. The unaltered copy passes on both. Each alteration below fails on both streams, at the assertion of the altered stream.

| Alteration | Fails on |
|---|---|
| `while read line` and no `printf` of the last line (the auditor's loop) | number of texts found |
| `read` without `IFS=` | number of texts found |
| `read` without `-r` | number of texts found |
| No `printf` of the last line | number of texts found |
| Only leading blanks stripped | number of texts found |
| Only trailing blanks stripped | number of texts found |
| A line feed added to the last line | text behind the last project |

## Not covered, and why
- The run with the timing log on: there `reihitsu_timing_run_test` adds a line feed to a last standard output line that has none, before `print_file` reads it. Its comment says such a line is passed on like every other line. The maintainer limited this round to one test.
- NUL characters, which Bash drops, as the comment of `print_file` states.

## Commands
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScriptLaneTests"`: 54 passed, 0 failed.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Follow-up candidates
_None._
