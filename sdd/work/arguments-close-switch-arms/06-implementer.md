Role: implementer
Commit: 44db592
Verdict: tests pass

No intended fix, suspected cause, or hoped-for verdict was in the prompt. Before the change, `Reihitsu.Analyzer.Test` failed to compile (CS0246 on the four missing types), as 05-test-implementer.md states.

## thoenissen/Reihitsu#2145

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer.cs` | New: compares the start line of each arm with the end line of the arm in front; nothing is reported inside a single-line interpolation | RH5117-001 to RH5117-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesCodeFixProvider.cs` | New: lays out the switch expression with the governing expression and the arms as parts; withheld when the formatter refuses it | RH5117-004, SHARED-FIX-010 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln` | Texts of the change doc's table, severity row, rule page | RH5117 |

### Policy owners

- Interpolation that cannot hold a line break: `rg IsInsideSingleLineInterpolation src` — `StringInterpolationUtilities` is the owner, reused.
- Layout around parts: `rg FormatAroundPartsAsync src` — `ConstructPartsCodeFixUtilities`, reused. SHARED-FIX-011 and SHARED-FIX-017 have no guard in the provider; the shared base covers them, as the tests of both show.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None_ beyond the Fix All cost that `00-lead.md` records.

## thoenissen/Reihitsu#2144

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.cs` | New: compares the line of the closing parenthesis with the end line of the token in front of it, for `ArgumentList` and `AttributeArgumentList` | RH5118-001, RH5118-002, SHARED-JOIN-001, SHARED-JOIN-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider.cs` | New: lays out the list with its arguments as parts; the guard reads the trivia around each direct child of the list, never the trivia inside an argument | RH5118-003, RH5118-004, SHARED-FIX-010 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | Decision 3: `GetArgumentParts` (both list types) and `MayLayOutArgumentList`; the body of `MayLayOutParameterList` moved into a private `MayLayOutList` that both guards call | RH5101-003, RH5101-004, RH5102-003, RH5102-004, RH5118-003 |
| `RH5101…CodeFixProvider.cs`, `RH5102…CodeFixProvider.cs` | Private `GetParts` and guard copies removed; they call the shared owner. No output change | RH5101-003, RH5101-004, RH5102-003, RH5102-004 |
| `RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.cs` | Documentation comment ends in "last parameter", as the title does | RH5106 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln` | Texts of the change doc's table, severity row, rule page | RH5118 |

### Policy owners

- Parts and guard of an argument list: `rg "\.Arguments\.Select\(static argument => argument\.Span\)|LeadingAndInteriorContainsCommentOrDirective\(" src -g '*.cs'` — `ConstructPartsCodeFixUtilities` is the only code that uses the guard's predicate. RH5307 selects the parts of a bracketed argument list, a different list type, in its own provider; not changed.
- Trivia that holds the parenthesis on its line: `rg "ContainsUnjoinableTrivia\(" src/Reihitsu.Core` — `SyntaxTriviaUtilities`, reused by the analyzer (`WouldJoinAcrossUnjoinableTrivia`) and the fix.
- Syntax error verdict: `SyntaxTreeErrorVerdictCache`, reused.

### Disputed tests or scope

No disputed test. Decision 3 names the argument-list parts; the guard copies went to the shared owner in the same step, because the deferred entry `argument-list-parts-and-guard-copies.md` covers both. Nothing in that entry is left to do.

### Architecture findings

_None_ beyond decision 3, which is carried out.

### Follow-up candidates

_None._

## Whole run

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 12 files changed, 506 insertions(+), 57 deletions(-). New types: the two analyzers and the two code fix providers the specs name.

### Deleted special cases

_N/A._

### Tests run

All in Debug.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH510|FullyQualifiedName~RH5117|FullyQualifiedName~RH5118|FullyQualifiedName~RH5206"`: 1857 passed, 0 failed (RH5101, RH5102, and the parameter-list rules that share the guard included).
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting|FullyQualifiedName~AnalyzerResourcesTests"`: 20 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5118|FullyQualifiedName~WrappedListAnalysisCostTests|FullyQualifiedName~RH5101"`: 12 passed, 0 failed.
- Not run: the Release build, the `Reihitsu.SelfHosting.Test` scans, and the whole test projects.
