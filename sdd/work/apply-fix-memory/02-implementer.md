Role: implementer
Commit: 3daaabf87ec7de76fbf2cdfba0eb96507fda2672
Verdict: tests pass

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/FixtureRunner.cs` | The metadata references of the ad-hoc projects are created once per process (`_hostReferences`, `CreateHostReferences`) and shared by every project; before, `CreateDocument` created a new set from the assembly files for each project | none (tool) |
| `scripts/README.md` | One clause in *The code-fix fixture runner*: the fixtures share one set of loaded reference assemblies, and what a sweep of 200 peaks at. No existing statement became untrue | none |

## Sweep of 200 fixtures

Fixtures of 23 lines: one class, one combined field declaration, one documented property, one documented method. Script `scripts/apply-fix.sh`, 4 cores, 16 GB, nothing next to it, app already built, runtime settings untouched. Peak is the largest `VmHWM` of the app process alone, sampled about every 50 ms, in MiB. Wall time includes the script's up-to-date build. One run each before; the two last-column values of a cell are the run after the change and a repeat on the final code.

| Sweep | Peak before | Peak after | Wall before | Wall after |
|---|---|---|---|---|
| `--diagnostics-only RH8302`, 200 fixtures, no diagnostic | 9581 | 322, 323 | 18.9 s | 4.3 s, 4.3 s |
| `--diagnostics-only RH7101`, 200 fixtures, 400 diagnostics | 3430 | 363 | 20.6 s | 4.9 s |
| code fix `RH7101`, 200 fixtures, 400 fixed | 5956 | 481, 482 | 57.0 s | 11.2 s, 13.0 s |
| `--diagnostics-only RH8302`, 1 fixture | 268 | 184 | 3.2 s | 3.0 s |

## Output unchanged

Standard output, standard error, and exit code of the unchanged and the changed tool were compared with `cmp`; all eight pairs are byte-identical: the four sweeps above, and four over a mixed directory of 8 fixtures (four source files of `Reihitsu.Tooling`, one that does not parse, one with compile errors, one that uses Roslyn and LINQ types, one in a subdirectory with a file name that does not match its type) with `RH7101` and `RH4001`, each in both modes. The mixed runs end with exit code 2 and cover `fixed` (a rename included), `no-fix-offered`, `no-diagnostic`, `parse-error`, and listed diagnostics. The final code was compared again for the two sweeps with a repeat. Not covered by the comparison: `not-converged`, `no-progress`, `invalid-result`, `analyzer-failure`, `--config`, and `--lang-version`; the test classes below run them.

## Policy owners

The host reference set: `rg -n 'TRUSTED_PLATFORM_ASSEMBLIES' src tests scripts -g '*.cs'`

- `tests/Reihitsu.Formatter.Test/Helpers/HostMetadataReferences.cs`: owner for the tests; already creates the references once and shares them.
- `src/Reihitsu.Tooling/FixtureRunner.cs`: the known private copy, because a project under `src/` must not reference a test project; its comment moved to the field.
- `tests/Reihitsu.Playground.Test/ComplexityReference.cs` and `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs`: also read the value; not touched.

## Production diff size

 1 file changed, 28 insertions(+), 7 deletions(-); no new type.

## Deleted special cases

_N/A._

## Tests run

- Before the change, `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~ApplyFixScriptMemoryTests|FullyQualifiedName~CodeFixRunCommandSweepTests"`: failed 2 (3196 MB and 3645 MB), passed 3, as handed over.
- After, the same project with `ApplyFixScriptMemoryTests|CodeFixRunCommand|FixtureRunner|ApplyFixScriptDeepNesting|CompileFixtureCommandTests`: passed 142, failed 0. Only the wording of one XML summary in the C# file changed after this run.
- `scripts/test.sh --configuration Debug --project architecture`: passed 368, failed 0. After this run only the unit "GB" became "GiB" in `scripts/README.md`.

## Notes

- `compile-fixture.sh` uses the same projects, so it shares the references too; its memory was not measured.
- No prescribed fix or suspected cause was in the prompt.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
