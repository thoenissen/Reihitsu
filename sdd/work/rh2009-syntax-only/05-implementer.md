Role: implementer
Commit: the commit that adds this file
Verdict: tests pass

Neither the prompt nor the handovers carried an intended fix beyond the maintainer's answers and decision 5. No test was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs` | No semantic model. Only `&&` and `\|\|` are logical operators. Recursion is a call by the own name (`ValueText`) with no receiver, or, for a method, on `this`, seen through parentheses, `!`, and `?.`. The walker derives the own name from the member's declaration; an explicit interface implementation has none | RH2009-003, RH2009-008 |
| `src/Reihitsu.Analyzer/Core/FluentChainAnalysisHelper.cs` | `GetConditionalAccess` is internal and also takes a member binding; body unchanged | RH2009-003 (`this?.M(…)`) |
| `src/Reihitsu.Analyzer/Core/CognitiveComplexityJudgment.cs` | `Body`, `Member`, and `SemanticModel` deleted; only the deleted Playground code read them | – |
| `src/Reihitsu.Analyzer/Rules/Design/RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.cs` | Passes the declaration, no symbol. With the internal callback constructor, which only the Playground uses, it reports a diagnostic on every judged member. `HasJudgedPart` deleted | RH2009-008, PLAY-021 |
| `src/Reihitsu.Playground/PlaygroundComplexityCounter.cs` | Shows a judgment only when the compiler returns its diagnostic, which fixes the accessors of marked members (decision 5). Suppressed diagnostics come back too, so those members keep their notes (decision 9). The code references a small compilation with the attribute and the keyword types instead of the download; the implicit usings are gone | PLAY-021, PLAY-022 |
| `src/Reihitsu.Playground/Pages/Home.razor`, `Home.razor.cs`, `PlaygroundComplexity.cs`, `Program.cs` | Download, its two lines, the line about unknown types, and the HTTP client deleted | PLAY-016, PLAY-021, PLAY-022, PLAY-025 |
| `src/Reihitsu.Playground/Reihitsu.Playground.csproj` | The targets that pack and publish `dotnet-types.zip` deleted | PLAY-022 |
| `src/Reihitsu.Playground/PlaygroundTypeInformation.cs`, `PlaygroundUnknownNames.cs` | Deleted | PLAY-023, PLAY-024 (retired) |

## Policy owners
- The conditional access in front of a binding: `rg "GetConditionalAccess|MemberBindingExpressionSyntax" src`. Owner `FluentChainAnalysisHelper.GetConditionalAccess`, reused. `FluentChain` in Core reads the previous token for its own chain model; not touched.
- What counts, which members are judged, the limit: `rg "CognitiveComplexity" src`. Owners are the walker, `MemberBodyUtilities`, and the analyzer; the Playground holds no copy.
- Which marked code is judged: the compiler alone. The Playground reads what becomes of the diagnostic and models nothing.

## Production diff size
`12 files changed, 208 insertions(+), 912 deletions(-)`. No new type.

## Deleted special cases
_N/A._

## Tests run
All in Debug.

- On the unchanged code: analyzer, `FullyQualifiedName~RH2009`: 58 failed, 271 passed; Playground, `FullyQualifiedName~Complexity`: 141 failed, 7 passed. Both as handed over.
- After the change: analyzer, RH2009 and the 16 rules that use `CommentPositionUtilities`, the caller of the changed helper: 2457 passed.
- Playground, whole project: 332 passed.
- `scripts/test.sh --project architecture`: 368 passed.

Not run: a Release build, a publish of the Playground, and the page in a browser. That the published site lacks the types file is read from the project file only.

## Disputed tests or scope
- Scope: `FluentChainAnalysisHelper.cs` is a shared helper no handover names. Its change is the visibility and the parameter type, instead of a second copy of the walk.

## Architecture findings
_None._

## For the lead
- Probed with a throwaway test, no output question: code that declares `GeneratedCodeAttribute` itself, marking a property with a `get` accessor, has no notes on it. A member behind `#line hidden` has no notes, with and without the new filter, and RH2009 does not report it either.
- `squad/deferred/bool-or-nullable-bool-check-copies.md`: the copy in the walker is gone. `playground-unknown-name-in-lambda-rejected-as-a-whole.md`: its subject is deleted. Both are left for section 8, as `00-lead.md` plans.

## Follow-up candidates
_None._
