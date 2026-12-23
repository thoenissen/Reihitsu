# Test implementer — wrap-remaining-constructs, test type split and full run

Role: test implementer
Commit: 95dedc4
Verdict: tests written

The Release build is green with 0 warnings. Every test project ran in full in Release; the only failure is `WorkingDocumentsDirectoryContainsNoFiles`. The prompt carried no intended fix or suspected cause.

Issues thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 share this step; everything is in *Whole run*.

## Whole run

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3202ExpressionStyleMethodsShouldNotBeUsedSharedLineTests` (new class): 22 test methods moved from `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests` | unchanged: SHARED-FIX-007, RH3202-002; one method had no tag and has none | `BatchCodeFixTestsBase` | pass |
| Its `FixAllCorrectsEveryDiagnostic` (inherited, new scenario: two methods that share their lines with fields) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `GetFixAllScenario` | pass |
| Its `CodeFixProvidesFixAllProvider` (inherited) | none | `BatchCodeFixTestsBase` | pass |

The group is the tests of a method that shares a line with a brace of its type, the member in front of it, or the member behind it, with and without a comment in the gap. The private helper `VerifyUnderBothLineEndings` had no other caller and moved along.

**No test lost or changed.**

- Every member of the old class, compared as text with its comment and attributes: 126 before; 103 left and 24 in the new class, where only `GetFixAllScenario` is in both. No text differs, apart from the new class's own `GetFixAllScenario`.
- Listed test names, data rows included, of `Reihitsu.Analyzer.Test`: the new list is the old one plus one `FixAllCorrectsEveryDiagnostic` and one `CodeFixProvidesFixAllProvider`. The default run grew from 17262 (`14-implementer.md`) to 17264.
- The fully qualified names differ only in the 22 moved methods and these two.

**Size.** RH2111 reported 3030 lines with a limit of 3000. My own count of non-blank lines without `//` lines, which is not the count of the rule, fell from 2870 to 2322, so the old class should be about 500 lines below the limit; the new one has 587 by the same count. No suppression.

### Scenarios

_N/A, no bug fix in this step._

### Not covered, and why

No new behavior in this step.

### Test runs

Release, on the tree of 95dedc4, after one `scripts/build.sh`; the projects ran with `--no-build`, at most three side by side, the cost tests alone afterwards.

| Project | Result |
|---|---|
| Analyzer | 17264 passed, 0 failed |
| Formatter | 12763 passed, 0 failed |
| Tooling, `TraceScriptDeepNestingTests` included | 629 passed, 0 failed |
| CLI | 703 passed, 0 failed, 1 skipped (Windows only) |
| Core | 1071 passed, 0 failed |
| Architecture | 367 passed, 0 failed |
| Playground | 179 passed, 0 failed |
| Self-hosting | 7130 passed, 1 failed: `WorkingDocumentsDirectoryContainsNoFiles` |
| Cost tests | Analyzer 33 passed, Formatter 35 passed, 0 failed |

Every run completed; none was aborted. The self-hosting row of RH2111 passes.

### Commands

```shell
scripts/build.sh
scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH3202"
scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"
```

### Processes

One compiler server started during my runs was stopped. No process of my runs is left.

### Follow-up candidates

_None._
