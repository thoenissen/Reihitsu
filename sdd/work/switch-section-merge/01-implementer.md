Role: implementer
Commit: cf9522d33b2a7a4fa912a72adaffda31efe942f3
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `ControlFlowBraceTransform.cs` | Both conflict hunks take `main`'s side; the file equals `main`'s | FMT-STRUCT-003 |
| `BlockWrapTriviaUtilities.cs` | This branch's `ContainsConditionalDirective` and `CanBeContinuedBehindIfDirective` are gone, and so is the class-summary sentence about them; the file equals `main`'s | FMT-STRUCT-003, FMT-SWITCH-010 |
| `SyntaxTriviaUtilities.cs` (Core) | `CanBeContinuedBehindIfDirective` is extracted from `CouldBracesChangeAnotherBuild`, which now calls it; it absorbs the private `EndsInContinuableStatement`. Same logic, now callable for a section's last statement | FMT-STRUCT-003, FMT-SWITCH-010 |
| `SwitchCaseBraceRewriter.cs` | Calls the Core owner; the two searches for a conditional directive test `ContainsDirectives` and then `ContainsConditionalCompilationBoundary`, as the deleted wrapper did | FMT-SWITCH-010 |
| `sdd/formatter-architecture.md` | The `SwitchCaseBracePhase` row names the Core owners | - |

No test was changed. Everything else merged without a conflict.

## Policy owners
`git grep -nE 'CanBeContinuedBehindIfDirective|EndsInContinuableStatement|StartsConditionalGroup|CouldBracesChangeAnotherBuild|ContainsConditionalDirective' -- src`: every definition is in `SyntaxTriviaUtilities`; callers are `ControlFlowBraceTransform`, `SwitchCaseBraceRewriter`, `StatementBracesCodeFixProviderBase`, and `ReihitsuFormatter`. No reference to a removed member is left.

## Production diff size
 2 files changed, 88 insertions(+), 33 deletions(-); no new type.

## Deleted special cases
_N/A._

## Tests run
`scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. Then `scripts/test.sh --configuration Debug --no-build`:
- analyzer, RH5205, RH5405, RH5406, RH5407, RH7501: 598 passed
- formatter, `SwitchCaseBrace`, `SwitchBrace`, `SwitchSection`, `EmbeddedStatement`, `ControlFlowBrace`: 445 passed
- core, `SyntaxTriviaUtilities`: 122 passed
- architecture: 368 passed

`scripts/format.sh` over the three changed C# files (`BlockWrapTriviaUtilities.cs` is `main`'s): 0 changed.

## Disputed tests or scope
`SyntaxTriviaUtilities.CanBeContinuedBehindIfDirective` is a new public member of `Reihitsu.Core`. It has no direct Core test; the `CouldBracesChangeAnotherBuild` tests and the switch-section formatter tests cover it.

## Architecture findings
_None._

## Follow-up candidates
_None._
