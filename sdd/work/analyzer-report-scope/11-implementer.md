Role: implementer
Commit: c1061b5
Verdict: #973: tests pass; #1298, #1300, #1350, #1452: no change in this round

Repair round 1. I worked from `00-lead.md` (answers 3 and 4, decisions 8 and 9), `08-auditor.md` finding #1, `09-spec-author.md`, `10-test-implementer.md`, and the RH1003 spec at af1c439. The prompt named no intended fix, suspected cause, or hoped-for verdict. No code fix, formatter phase, or CLI formatting flow is touched, so *Code-fix coverage* and `formatter-architecture.md` do not apply. No shape is declared unsupported.

## thoenissen/Reihitsu#973

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Performance/RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.cs` | `IsStringExpression` and `IsNestedInsideLargerStringConcatenationChain` are replaced by one definition used by the head check, the nested check, and the flattening. `IsFlattenableAddition`: an addition whose own type is `string` or `dynamic`. `HasChainHeadType`: the own type is `string`, or the converted type of the outermost parenthesized form is `string`. `IsFlattenedIntoEnclosingChain`: the addition is flattenable, and the enclosing addition (through parentheses) is part of a chain. `IsPartOfChain`: flattened, or has the head type. So a `dynamic` parent that is not a head (converted to `dynamic` or `object`) does not absorb its `string` sub-chain. `EnumerateChainSegments` now always splits the head's own operands. Below the head, `EnumerateOperandSegments` flattens parentheses and flattenable additions, and any other addition is one segment. New private helpers: `GetOutermostParenthesizedExpression`, `GetEnclosingAddition`. Every changed method's summary describes the new code. | RH1003-001, RH1003-003, RH1003-004, RH1003-005 |

### Policy owners
`rg -n "TypeKind.Dynamic|SpecialType.System_String" src/Reihitsu.Analyzer/Rules/Performance/RH1003*`: the only owners are `HasChainHeadType` (head) and `IsFlattenableAddition` (flattening and the nested check). The nested check and the flattening share `IsFlattenableAddition`, and "part of a chain" is defined once in `IsPartOfChain`. No `Reihitsu.Core` helper decides "string concatenation operand" (05-implementer).

### Production diff size
- `git diff --shortstat origin/main...HEAD -- src` before this round: 9 files changed, 238 insertions(+), 46 deletions(-).
- Delta of this round: 1 file changed, 118 insertions(+), 36 deletions(-).
- No new type and no new public member.

### Deleted special cases
_N/A._

### Tests run
- `scripts/test.sh --configuration Debug --no-build --project analyzer --filter "FullyQualifiedName~RH1003"`: Passed! Failed: 0, Passed: 27. The four tests from a441750 that were red are now green.
- `scripts/test.sh --configuration Debug --no-build --project analyzer`: Passed! Failed: 0, Passed: 12619.
- `scripts/test.sh --configuration Debug --project architecture`: Passed! Failed: 0, Passed: 281.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. `scripts/format.sh` on the changed file: 0 of 1 files formatted.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1298

No change in this round.

## thoenissen/Reihitsu#1300

No change in this round.

## thoenissen/Reihitsu#1350

No change in this round.

## thoenissen/Reihitsu#1452

No change in this round.
