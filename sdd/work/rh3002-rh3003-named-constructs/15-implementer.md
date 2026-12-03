Role: implementer
Commit: see the commit that adds this file (repair round 1, on top of e832f7f)
Verdict: tests pass

Repair round 1. Worklist: audit finding #1 as RH3002-004 now states it (decision 9, decision 12, `13-spec-author.md`), and audit finding #2 (rename). My prompt carried no intended fix beyond the worklist and decision 9's constraint that the refusal be a cheap syntactic check on the cause.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` | New `WouldJoinTypeArgumentListAcrossOperands`: walks up from the pair while the pair's `(` stays the first token. It is true when the pair is, or starts, an operand of a binary `<` that has a later binary `>` in the same range followed by `(`, `[`, `&`, or `^`, or the left operand of such a `>` with an earlier `<` in the same range. Its helpers are `HasJoiningOperator`, `IsFollowedByJoiningToken`, and `GetOperatorRange`. The range is the outermost expression, or the whole argument list, bracketed argument list, attribute argument list, or tuple when that expression is one of its arguments. | RH3002-004, second paragraph |
| same file | `WouldJoinTypeArgumentListAcrossArguments` and its helpers (`GetArguments`, `IsPrecededByOpeningArgument`, `ClosesPrecedingTypeArgumentList`, `CanOpen…`, `CanContinue…`, `CanClose…`, `GetDeclarationEnd`) now take `SyntaxNode` and also accept `AttributeArgumentSyntax`. New `IndexOf`, `GetArgumentExpression`, `IsPositionalArgument` (an attribute argument with `name:` or `Name =` is not positional). This fixes the audit's P3. | RH3002-004, first paragraph (attribute argument lists) |
| same file | `CanCloseTypeArgumentList` now calls `IsFollowedByJoiningToken` instead of its own inline `IsTypeArgumentListFollower ∩ (prefix-unary or ( or [)` expression. The two computed the same set; one owner now (FC-015). Summaries of the class and the changed methods updated (FC-031). | RH3002-004 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `IsUnnecessary` calls the new guard after `WouldJoinTypeArgumentListAcrossArguments`; comment updated. | RH3002-004 |
| same file | Audit #2: `IsSafeChainExpression` renamed to `IsPrimaryContent`; `<returns>` reworded. | RH3002-002 |

The guard reads only the parent chain, the operator kinds, operator positions, and one next token. It does not re-parse or scan types. The scan for the opposite operator enumerates the range's nodes and runs only for pairs that are, or start, an operand of `<` or `>`.

## Policy owners

- `rg -n --type cs "LessThanExpression" src`: RH3002 utilities (owner of the generic reading), RH3005 analyzer and code fix (readable conditions, unrelated), RH6024 (spacing, unrelated).
- The set of tokens behind `>` that join (`(`, `[`, `&`, `^`): it had been computed inline in `CanCloseTypeArgumentList`. It is now owned only by `IsFollowedByJoiningToken`, and both guards use it.
- `rg -n --type cs "AttributeArgumentListSyntax" src/Reihitsu.Analyzer`: RH5038 (comments in argument lists, unrelated) and the RH3002 utilities.

## Production diff size

- `git diff --shortstat origin/main -- src` (with this round): 3 files changed, 302 insertions(+), 54 deletions(-).
- Delta of this round: 2 files changed, 196 insertions(+), 42 deletions(-). About half of that is XML documentation.
- No new type. No new public member; one new `internal` method (`WouldJoinTypeArgumentListAcrossOperands`) on the existing internal utility class.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests"`: before the change, 29 failed and 9 passed, as `14-test-implementer.md` says. After it: `Passed! - Failed: 0, Passed: 38, Total: 38`.
- `… --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: `Passed! - Failed: 0, Passed: 387, Total: 387`.
- `… --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3003"`: `Passed! - Failed: 0, Passed: 63, Total: 63`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 13277, Total: 13277`, on the final code.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282, Total: 282`.
- `scripts/test.sh --configuration Debug --project selfhosting --filter "Name~RH3002|Name~RH3003"`: `Passed! - Failed: 0, Passed: 50, Total: 50`.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. `scripts/format.sh` on both files: no change.

## Disputed tests or scope

_None._ The change stays within the two RH3002 files that the handovers name.

## Architecture findings

_None._ The audit's architecture finding (FC-044) is handled by decision 9's refusal by cause; this round builds that refusal and does not model the parser further.

## Follow-up candidates

_None new._ The middle-receiver main defect (`F(a < b, (x).Length, (z).Length, c > (d + 1))`) is already listed in `00-lead.md`.
