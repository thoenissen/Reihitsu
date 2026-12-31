Role: implementer
Commit: 2069088
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Design/RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer.cs` | new analyzer; it registers nothing outside a test project, and asks the compiler only for names that read like a listed method | RH2011-001 to RH2011-005 |
| `src/Reihitsu.Analyzer/AnalyzerResources.resx` | `RH2011Title`, `RH2011MessageFormat` | RH2011; message of the change doc, *Visible output changes*, 3 |
| `.editorconfig` | severity line of RH2011 (warning) | `RuleSeverityTests` |
| `Reihitsu.sln` | entry of the rule page | – |

The rule page, the README row, the spec, and its index row existed already.

## Policy owners
- Which code is test code (SHARED-LINES-003): `rg "IsTestProject|IsTestingPlatformApplication" src` finds one owner, `LineCountAnalyzerBase.IsTestCode`, and the two `CompilerVisibleProperty` items of the package. RH2011 calls that method. It was not moved into a type of its own (decision 5 leaves the choice open): the call needs no change to RH2008, RH2111, or the code owners of `shared/line-count.md`.
- Which methods are reported: `rg "GetTempPath|GetTempFileName|CreateTempSubdirectory" src` finds the list of the new analyzer only, besides the two production uses in `TriviaFreeCommand`, which stay.

## Production diff size
` 3 files changed, 163 insertions(+)`. One new type, the analyzer.

## Deleted special cases
_N/A._

## Tests run
All in Debug. The red state was not run again: without the type, the test project does not compile, as handover 05 says.

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH2011TestsShould|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting|FullyQualifiedName~AnalyzerResourcesTests"`: 77 passed, 0 failed
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH2011"`: 3 passed, 0 failed
- `scripts/test.sh --configuration Debug --project architecture`: 375 passed, 0 failed
- `scripts/test.sh --configuration Debug --project selfhosting --filter "FullyQualifiedName~RuleSeverityTests|FullyQualifiedName~BuildConfigurationTests|FullyQualifiedName~RepositoryRootTests|FullyQualifiedName~AnalyzerViolationReportTests"`: 85 passed, 0 failed

The self-hosting scan of the whole repository was not run with this analyzer.

## Disputed tests or scope
_None._

For information: the analyzer asks for the symbol of each listed name, so the cost handover 05 measured for listed calls nested in each other's arguments (400 deep: 38 ms, 100 deep: 4 ms) applies to it as well; no test covers that shape.

## Architecture findings
_None._

## Follow-up candidates
_None._
