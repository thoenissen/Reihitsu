Role: implementer
Commit: aa34a50
Verdict: tests pass

The handed-over tests were not run before the change: they did not compile without the four types, as `05-test-implementer.md` says.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer.cs` | New analyzer | RH5126-001, -002, -003, -006 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.cs` | New analyzer. It asks for the syntax-error verdict before it looks inside the arguments, so a list nested in an argument of another one, which exists only in a file with a syntax error, is not walked once per level | RH5127-001, -002, -003, -006 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5126FirstAttributeArgumentShouldBeOnSameLineCodeFixProvider.cs` | New provider with Fix All, using the layout call and the guard of the RH5118 fix | RH5126-004, -005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider.cs` | New provider with Fix All, same layout call and guard | RH5127-004, -005 |
| `src/Reihitsu.Analyzer/AnalyzerResources.resx`, `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx`, `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.cs` | Titles, messages, code-fix titles | output question 5, answer A |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs`, `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | Summaries only: they name the new rules, and `IsPartlyWrapped` says why RH5127 does not use it | FC-031 |
| `.editorconfig`, `Reihitsu.sln` | One entry per new rule | |

The rule pages and the package README rows were already in the branch. Each new type is named under *Code owners* of its spec and in the index.

## Policy owners

`rg -n 'MayLayOutAroundArguments\(|GetArgumentParts[,)]|IsPartlyWrapped\(' src` and `rg -n 'static .*(EndOfLine|LineBreak|UnjoinableTrivia)\w*\(' src/Reihitsu.Core src/Reihitsu.Analyzer`:

- Layout and parts of an argument-list fix: `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` and `GetArgumentParts`. Reused.
- Guard of an argument-list fix: `ConstructPartsCodeFixUtilities.MayLayOutAroundArguments`. Reused.
- Line break between two tokens: `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`. Reused.
- Trivia that holds a token on its line: `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`. Reused.
- Syntax errors of a file: `SyntaxTreeErrorVerdictCache`. Reused.
- Partly wrapped list: `SyntaxNodeUtilities.IsPartlyWrapped` (RH5102, RH5109). Not reused, because RH5127-001 and RH5127-002 define a different reading.

## Production diff size

`10 files changed, 480 insertions(+), 11 deletions(-)`. New types: the two analyzers and the two providers.

## Deleted special cases

_N/A._

## Tests run

All in Debug, with the timing prefix:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5126|FullyQualifiedName~RH5127|FullyQualifiedName~SelfHosting|FullyQualifiedName~ResourcesTests|FullyQualifiedName~PackageMetadata"`: 326 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~WrappedListAnalysisCostTests|FullyQualifiedName~AttributeArgumentListLayoutCodeFixCostTests"`: 25 passed, 0 failed.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

After these runs, only two documentation comments were rewrapped (`ConstructPartsCodeFixUtilities.cs`, `SyntaxNodeUtilities.cs`); `scripts/build.sh` then gave 0 warnings and 0 errors, and the tests were not repeated.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
