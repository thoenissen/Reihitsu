Role: test implementer
Commit: 57d4bc2
Verdict: tests written

Tooling lane: the change is one build-configuration line in `.editorconfig`, and the build configuration has tests in `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's proposed value is `false:silent`. The tests check only the option value `false`, which prefers block bodies. They do not check the severity: every severity of `false` agrees with RH3208 and FMT-STRUCT-005.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BuildConfigurationTests.RootEditorConfigPrefersBlockBodiedLocalFunctionsInEveryCSharpFile`: the root `.editorconfig` sets `csharp_style_expression_bodied_local_functions` once, in a section that matches every C# file, with the option value `false` (the severity suffix is ignored) | — (tooling; no tag) | file read (`ReadEditorConfigEntries`, new `GetOptionValue`) | red: `expected "false", actual "when_on_single_line"` (`.editorconfig:88`) |
| `BuildConfigurationTests.NoEditorConfigBelowTheRootPrefersExpressionBodiedLocalFunctions`: no nested `.editorconfig` sets the key to anything other than `false`, or sets `root = true` | — (tooling; covers the issue's "no other build setting asks for expression-bodied local functions") | file read | green: no nested `.editorconfig` exists. To watch it fail, I added a temporary `tests/tmpnested/.editorconfig` with `when_on_single_line:silent`; the test failed and named that entry, and I then deleted the file |

I also extended the class summary so it names the new check (FC-031).

## Scenarios (bug fix)
Not a bug-fix run, so there are no scenarios.

## Not covered, and why
- The "Done when" item says a formatted single-line expression-bodied local function builds without IDE0061. A file-reading test cannot show that, because MSBuild and Roslyn compute the result. The class summary states this limit for IDE0005 too. The implementer or validator can check it by hand: write the shape, run `scripts/format.sh`, run `scripts/build.sh`, then revert.
- `dotnet_diagnostic.IDE0061.severity` and `WarningsAsErrors`/`NoWarn` entries in build files: no file sets them (`rg IDE0061` hits only squad notes and the lead handover). With the option set to `false`, a raised IDE0061 severity would report expression bodies, which agrees with RH3208, so it cannot recreate the conflict. I wrote no guard for it.
- `.globalconfig`: none in the repository.
- The FC catalog and the matrices for every change are about analyzers, code fixes, and formatter phases. This change touches none of them, so none apply.
- `csharp_style_expression_bodied_lambdas = when_on_single_line:warning` (line 87) is outside the issue. RH3208 and FMT-STRUCT-005 cover local functions, not lambdas.

## Commands
```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/editorconfig-local-functions/timing.log scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Reihitsu.SelfHosting.Test.Repository.BuildConfigurationTests"
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/editorconfig-local-functions/timing.log scripts/test.sh --project architecture
```
Current results: BuildConfigurationTests 20 passed, 1 failed (the expected red test); architecture 331 passed.

## Follow-up candidates
_None._
