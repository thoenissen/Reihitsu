Role: implementer
Commit: 49c0cfb
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | `HasMatchingBaseConstructor` takes the compilation, reads `InstanceConstructors` only, and asks `Compilation.IsSymbolAccessibleWithin` for the declaring type | RH8203-001, RH8203-003 |
| `src/Reihitsu.Analyzer/Core/ConstructorSignatureUtilities.cs` (new) | Compares `__arglist`, parameter count, reference kinds, and parameter types | RH8203-003 |

## Policy owners
- Base constructor matching: `git grep -n "HasMatchingBaseConstructor" -- '*.cs'` finds one owner, `DocumentationAnalysisUtilities`. Its caller `CanInheritDocumentation` also serves RH8201, which registers no constructor.
- Type and signature comparison: `git grep -n "SymbolEqualityComparer\|RefKind\|IsSymbolAccessible\|SignatureComparer" -- 'src/*.cs'` finds no other signature comparison. `IsSymbolAccessibleWithin` is also used by `RecordPositionalParameterUtilities`, for another decision.

## Production diff size
 2 files changed, 139 insertions(+), 36 deletions(-). New type: `ConstructorSignatureUtilities` (internal, 127 lines).

## Deleted special cases
_N/A._

## Tests run
Before the change: RH8203 classes 79 failed, 98 passed; cost classes failed. After it, all in Debug:

- `--project analyzer`, RH8203 and RH8201 classes: 280 passed, 0 failed
- `--project cost`, RH8203 cost class: 6 passed, 0 failed
- `--project architecture`: 367 passed, 0 failed

## Disputed tests or scope
No test is disputed. Scope: the change adds one internal type, `ConstructorSignatureUtilities`, used only by `DocumentationAnalysisUtilities`. It serves RH8203 alone, so no shared spec names it; the `Code owners` row of `RH8203.md` does not name it either.

## Architecture findings
`ConstructorSignatureUtilities.AreSameType` restates a decision of the compiler: when two parameter types are one signature. RH8203-003 requires that decision, and no public API found returns it. `Compilation.ClassifyConversion(...).IsIdentity` is the closest: in a throwaway probe it was true for `object`/`dynamic` and for tuple element names, and false for `delegate*<ref int, void>`/`delegate*<in int, void>`, which RH8203-003 requires to match. The tests check each expected value of their 76 rows against CS0111, so a drift in those rows is noticed. No two components of this repository share the decision.

## Follow-up candidates
_None._
