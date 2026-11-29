Role: implementer
Commit: a44fa24
Verdict: #973: tests pass; #1298: tests pass; #1300: tests pass; #1350: tests pass; #1452: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01 to 04, and the accepted specs RH1003, SHARED-DEBUG, RH2002, RH8501, and RH2109.

No code fix, formatter phase, or CLI formatting flow is touched, so *Code-fix coverage* and `formatter-architecture.md` do not apply. No shape is declared unsupported.

## thoenissen/Reihitsu#973

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Performance/RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.cs` | `IsStringExpression` now reads the expression's own type (`TypeInfo.Type`) instead of `ConvertedType ?? Type`. So a chain converted to `object` is judged a `string` chain at the head. `EnumerateChainSegments` (and `CountSegments`, `ContainsNonConstantSegment`, which call it) now take the semantic model and flatten a nested addition only when its own type is `string`; any other addition is one segment, with or without parentheses. The summaries of `IsStringExpression` and `EnumerateChainSegments` describe the new code. | RH1003-001, RH1003-005 |

### Policy owners
`rg -n "SpecialType.System_String" src/Reihitsu.Analyzer/Rules/Performance/RH1003*`: the rule's own `IsStringExpression` is the only owner of "a string addition" for RH1003. No `Reihitsu.Core` helper decides "string concatenation operand" (matches 02-skeptic). I reused `IsStringExpression` for both the head check and the flattening check, so they share one definition of "type".

### Tests run
`scripts/test.sh --configuration Debug --no-build --project analyzer --filter "FullyQualifiedName~RH1003|…"`: see *Whole run*.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1298

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/DebugMessageTextAnalysisUtilities.cs` | `IsConstantMessageWithoutText` renamed to `IsMessageWithoutText`, because the old name became wrong (FC-031). It classifies the message as without text, may have text, or no value (`bool?`). It looks through parentheses and `!`. A `throw` gives no value, and a constant is judged as before. A conditional or `switch` expression combines its branches or arms: a branch with text decides, and a no-value branch leaves the decision to the others. Then `string.Empty` (an `IFieldSymbol` named `Empty` on `System.String`, reached through a member access or an identifier) has no text. An expression whose branches all have no value comes out as "no value" and counts as having text (decisions 3 and 7). New private helpers: `Classify`, `ClassifySwitchExpression`, `Combine`, `SkipTransparentWrappers`, `IsStringEmptyField`. | SHARED-DEBUG-001, -002, -003, SHARED-DIAG-005 |
| `src/Reihitsu.Analyzer/Rules/Design/RH2006DebugAssertMustProvideMessageTextAnalyzer.cs` | Follows the rename; `ShouldReport` summary updated. | RH2006-001 |
| `src/Reihitsu.Analyzer/Rules/Design/RH2007DebugFailMustProvideMessageTextAnalyzer.cs` | Follows the rename; `ShouldReport` summary updated. | RH2007-001 |

### Policy owners
- `rg -n "SuppressNullableWarningExpression" src`: private SHARED-DIAG-005 walks in `EqualityComparerArgumentUtilities` (line 227) and `RH1001…Analyzer` (lines 164, 265). They are not reusable as they are: each folds in its own rule's judgement (cast handling, constant-condition branch). This is the third copy that decision 5 accepted as a narrow fix. The unification is follow-up F3, already in `00-lead.md`.
- `rg -ln "IsStringEmpty|StringEmpty" src`: no existing detector of the `string.Empty` field. RH3003 and its fix only produce it.

### Tests run
See *Whole run*.

### Disputed tests or scope
_None._ The change stays inside the spec's code owner. The new private helpers are not shared members.

### Architecture findings
_None._ F3 stands as the lead recorded it.

### Follow-up candidates
_None new._ F2 and F3 stand.

## thoenissen/Reihitsu#1300

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Design/RH2002AsyncVoidShouldNotBeUsedAnalyzer.cs` | `OnMethodSymbol` also admits `MethodKind.ExplicitInterfaceImplementation`. Its summary names both kinds. The location stays `symbol.Locations`, which is the identifier after the explicit-interface specifier; the location tests pass. | RH2002-006, RH2002-005 |

### Policy owners
_N/A_: there is one `MethodKind` filter, in this analyzer.

### Tests run
See *Whole run*.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1350

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.cs` | `IsSuppressMessageAttribute` also accepts `System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute`, by the same full-name comparison, so a source-declared polyfill counts. Its summary is updated. New `IsJustificationWithoutReason`: blank as before, or an ordinal member of the new field `_placeholderJustifications`, a `HashSet<string>` with `StringComparer.Ordinal`. That set holds `<Pending>` and the 13 translations. I extracted them by script byte-exact from `sdd/specs/analyzer/RH8501.md`, and the 14-entry test passes. | RH8501-001, RH8501-002, RH8501-004 |

### Policy owners
`rg -n "Pending>" src` (outside RH8501): none. `rg "SuppressMessageAttribute" src/Reihitsu.Analyzer`: only this analyzer decides the suppression attribute types.

### Tests run
See *Whole run*.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1452

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Design/RH2109RazorCodeBlocksShouldNotBeUsedAnalyzer.cs` | The pattern is renamed `_codeDirectivePattern` → `_blockDirectivePattern`, now `\G(?<name>@(?:code|functions))\s*\{` with `ExplicitCapture`, still `InfiniteMatchTimeout`, and still a single quantifier, so its comment holds. `FindCodeDirectives` → `FindBlockDirectives` returns the span of the matched name (5 or 10 characters) instead of a position, and `OnCompilation` reports that span. The class summary now reads "RH2109: Razor @code and @functions blocks should not be used" (the stale comment 02 and 03 named), and the summaries of the pattern and the finder name both directives. | RH2109-001, -003, -004 |

### Policy owners
_N/A_: the directive reading (SHARED-DIAG-003 skipping, `StartsLine`) has one owner, this finder, and both directives share it unchanged.

### Tests run
See *Whole run*.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src` at a44fa24: 9 files changed, 238 insertions(+), 46 deletions(-). Two of the files, `AnalyzerResources.resx` and the package `README.MD`, carry the spec author's texts. No new type and no new public or internal member, apart from the rename `IsConstantMessageWithoutText` → `IsMessageWithoutText` of an existing internal member (two callers, both in this run). The production paths are the six code owners the handovers named, plus the two RH2006/RH2007 call sites.

### Deleted special cases
_N/A._

### Tests run
- `scripts/build.sh --configuration Debug`: 0 errors, 0 warnings. A first build had four Reihitsu warnings in my new code: RH2107 (nested enum), RH5409, RH5411, and RH2009 (complexity 21). I removed them by restructuring before the commit: `bool?` instead of a nested enum, the `switch` walk and the wrapper skip as their own methods, and no trailing commas.
- `scripts/format.sh` over the seven changed source files: 2 reformatted, committed in the formatted state.
- `scripts/test.sh --configuration Debug --no-build --project analyzer --filter "FullyQualifiedName~RH1003|FullyQualifiedName~RH2002|FullyQualifiedName~RH2006|FullyQualifiedName~RH2007|FullyQualifiedName~RH2109|FullyQualifiedName~RH8501"`: `Passed! - Failed: 0, Passed: 158, Skipped: 0, Total: 158`. All 41 tests that were red in 04 pass.
- `scripts/test.sh --configuration Debug --no-build --project analyzer`: `Passed! - Failed: 0, Passed: 12613, Skipped: 0, Total: 12613`.
- `scripts/test.sh --configuration Debug --no-build --project architecture`: `Passed! - Failed: 0, Passed: 281, Skipped: 0, Total: 281`.
