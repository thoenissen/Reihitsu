Role: implementer
Commit: a8659dc8 (parent; the changes are in the commit that adds this file)
Verdict: tests pass

Repair round 1, worklist: finding #1 of 09-auditor.md. My prompt carried no hoped-for verdict; the suggested change in 09 was checked against the code, not taken as given. The finding concerns the code both issues share.

## thoenissen/Reihitsu#1155

No change of its own; see `## Whole run`.

## thoenissen/Reihitsu#1649

No change of its own; see `## Whole run`.

## Whole run

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/AssignmentExpressionUtilities.cs` (new) | `AssignmentExpressionKinds`, moved from RH6023's analyzer: the same 13 kinds in the same order; the summary names every rule that registers for all assignment expressions as its reader | RH5111-001, RH6023-001 |
| `src/Reihitsu.Analyzer/Rules/Spacing/RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.cs` | The field is removed; the registration reads the new owner (the formatter wrapped the call) | RH6023-001 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.cs` | The registration reads the new owner; no `using` of another rule's namespace is left | RH5111-001 |
| `tests/Reihitsu.Analyzer.Test/Formatting/RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzerTests.cs` | `VerifyRegisteredKindsCoverEveryAssignmentExpressionKind` names the new owner, with its `using` and the realigned continuation line; assertion, input, and expected value are unchanged | RH6023-001 |

No reported diagnostic or fix changes.

### Policy owners
- Which kinds are assignment expressions: `rg -n "AddAssignmentExpression|AssignmentExpressionKinds" src` finds one list, in `AssignmentExpressionUtilities`, and its two readers, RH5111 and RH6023.
- The new type is named under no spec's `Code owners`: no shared spec states this behavior, so it is a general-purpose syntax utility, which `sdd/README.md` (*Spec format*) assigns to no spec.

### Production diff size
- `git diff --shortstat origin/main -- src`: 5 files changed, 67 insertions(+), 55 deletions(-).
- This round: 3 files changed, 47 insertions(+), 31 deletions(-); one new type, `AssignmentExpressionUtilities` (internal).

### Deleted special cases
_N/A._

### Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111|FullyQualifiedName~RH6023"`: 490 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._
