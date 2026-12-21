Role: test implementer
Commit: 8c3c6a1
Verdict: tests written

Repair round 1: auditor finding #1 (`05-auditor.md`) and the auditor's hint on the class summary. The prompt carried a suggested change, which the finding marks as a suggestion only. The prompt carried no intended fix, suspected cause, or hoped-for verdict. I derived the change below myself. It touches only `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`.

## Change
- New private helper `FindNestedEditorConfigEntries(repositoryRoot, predicate)`. It is now the one owner of the nested-file selection: every `.editorconfig` except the root one, outside the build output and outside `.git`. It also owns the violation text `<relative path>: <key> = <value>`. Both nested tests had copied this code; now both call the helper, so neither copies it.
- The `root = true` check now lives in one place, a test of its own: `NoEditorConfigBelowTheRootStopsTheLookupAtItsDirectory`. It uses the same predicate as before, a top-level entry (empty section) whose key is `root`. Its summary says that the cut-off would remove every root setting, naming the IDE0005 severity and the local function body style. The two key tests dropped their `root` arm. Each summary points to the new test through `<see cref>`. A nested `root = true` now fails one test, not two with near-identical messages.
- Every assertion means what it did before. A nested IDE0005 severity, a nested non-`false` local function body style, and a nested `root = true` each still fail the suite, with the same file selection and the same predicates. Only the failure message now names the one violation each test checks.
- Hint: the class summary's limit sentence now names both diagnostics. It says the checks "cannot show that a build reports IDE0005 or does not report IDE0061; MSBuild and Roslyn compute both, and a build setting the checks do not list can still change either result".

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BuildConfigurationTests.NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity` (changed: `root` arm moved out) | — (tooling; FC-015 repair) | `FindNestedEditorConfigEntries` | green. Red when I added a temporary nested file with `dotnet_diagnostic.IDE0005.severity = none`, and the message named that entry |
| `BuildConfigurationTests.NoEditorConfigBelowTheRootStopsTheLookupAtItsDirectory` (new: the `root = true` check from both tests) | — (tooling; FC-015 repair) | `FindNestedEditorConfigEntries` | green. Red when I added a temporary nested file with `root = true`, and the message named `root = true` |
| `BuildConfigurationTests.NoEditorConfigBelowTheRootPrefersExpressionBodiedLocalFunctions` (changed: `root` arm moved out) | — (tooling; FC-015 repair) | `FindNestedEditorConfigEntries`, `GetOptionValue` | green. Red when I added a temporary nested file with `when_on_single_line:silent`, and the message named that entry |

The temporary file was `tests/tmpnested/.editorconfig`, and I deleted it after the run. All three tests failed on it, and each named only its own entry.

## Scenarios (bug fix)
Not a bug-fix run, so there are no scenarios.

## Not covered, and why
Nothing new. The limits from `01-test-implementer.md` still hold: a file-reading test cannot show the IDE0061 build result, and the class summary now states that limit.

## Commands
```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/editorconfig-local-functions/timing.log scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Reihitsu.SelfHosting.Test.Repository.BuildConfigurationTests"
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/editorconfig-local-functions/timing.log scripts/test.sh --project architecture
```
Results: 22 of 22 BuildConfigurationTests passed (21 before, plus the new test), and 331 of 331 architecture tests passed. `scripts/format.sh` on the test file changed nothing.

## Follow-up candidates
_None._
