Role: implementer
Commit: 921789b
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I followed lead decisions 1–6 and maintainer answer B in `00-lead.md`.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/ValueTransparencyUtilities.cs` (new) | The one owner of SHARED-DIAG-005 (lead decision 3). It holds `SkipTransparentWrappers`, `GetOutermostTransparentWrapper`, `DoValueBranchesSatisfy`, and the private `GetTransparentOperand`, moved unchanged from `EqualityComparerArgumentUtilities` | SHARED-DIAG-005 |
| `src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs` | Removed the four moved methods and the unused `Microsoft.CodeAnalysis.CSharp` using. The three operation walks and the wrapper skip of the comparer argument now call `ValueTransparencyUtilities`. The class summary no longer claims to own the transparency; it points to the new owner. Casts, `??`, constant conditions, conditional access, and `GetReachableBranches` stay here unchanged (lead decisions 2 and 6) | SHARED-EQUAL-002, SHARED-DIAG-005 |
| `src/Reihitsu.Analyzer/Rules/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.cs` | Call sites and the two `<see cref>` summaries now name `ValueTransparencyUtilities`. No change in behavior | RH1001-003 |
| `src/Reihitsu.Analyzer/Core/DebugMessageTextAnalysisUtilities.cs` | Deleted the private `SkipTransparentWrappers` copy and the tri-state `Classify` / `ClassifySwitchExpression` / `Combine`. `IsMessageWithoutText` now skips wrappers through the shared owner, keeps the constant test, and judges a conditional's two branches or a `switch`'s arms through `DoValueBranchesSatisfy`, recursing into itself. Anything else goes to `IsStringEmptyField`. A nested conditional or `switch` that never produces a value now returns `false` (counts as having text) instead of being skipped like a `throw`. This is answer B. The constant condition and casts stay out of the Debug path. The summary is rewritten for the new code (FC-031) | SHARED-DEBUG-003, SHARED-DIAG-005 |

Equivalence of the Debug rewrite for every other input: the old tri-state returned `true` / `false` / `null`, and `IsMessageWithoutText` mapped only `true` to `true`. `DoValueBranchesSatisfy` returns `true` exactly when at least one value branch exists and every value branch has no text. That matches the old `true` for every input except a nested no-value branch, where the old code skipped the branch and the new code counts it as a branch that fails. A top-level `throw` as the whole message does not compile (`01-skeptic.md`), so dropping its special case changes no compiled input.

## Policy owners

- `rg -n "SkipTransparentWrappers|GetOutermostTransparentWrapper|DoValueBranchesSatisfy|GetTransparentOperand" src`: only `ValueTransparencyUtilities` declares them. The callers are `EqualityComparerArgumentUtilities`, the RH1001 analyzer, and `DebugMessageTextAnalysisUtilities`.
- `rg -n "SuppressNullableWarningExpression|ThrowExpressionSyntax" src/Reihitsu.Analyzer`: besides the owner, the hits are `FluentChainAnalyzerBase` (fluent-chain layout), RH3002 (parentheses necessity), RH3002 type-argument utilities, and RH5116 (layout). None of them judges a value. The skeptic made the same finding: these are not copies.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: `4 files changed, 130 insertions(+), 217 deletions(-)`, a net deletion of 87 lines. One new type: `ValueTransparencyUtilities` (internal static).

## Deleted special cases

_N/A._ (No shape is declared unsupported.)

## Tests run

- On the head before my change, with the change stashed: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH2006DebugAssert|FullyQualifiedName~RH2007DebugFail"` → `Failed: 7, Passed: 32`. These are the 7 tests `02-test-implementer.md` names.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH2006DebugAssert|FullyQualifiedName~RH2007DebugFail|FullyQualifiedName~RH1001TypesUsedAsKeys|FullyQualifiedName~RH1002TypesUsedForEquality"` → `Passed! - Failed: 0, Passed: 157`
- `scripts/test.sh --configuration Debug --project analyzer` → `Passed! - Failed: 0, Passed: 13188`
- `scripts/test.sh --configuration Debug --project architecture` → `Passed! - Failed: 0, Passed: 282`
- `scripts/format.sh` over the four changed files: 0 of 4 files formatted. The Debug build is warning-free after I removed a trailing newline (RH5603) from the new file.

## Disputed tests or scope

_None._

## Architecture findings

_None._ The run itself is the structural change the skeptic reported. After it, SHARED-DIAG-005 has one owner in code.

## Follow-up candidates

_None._
