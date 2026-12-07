Role: implementer
Commit: 042d1cb
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/KeywordSpacingRule.cs` | `SyntaxKind.CaseKeyword` added to `IsSpacedKeyword`, so the rule returns 1 for every pair with the `case` keyword on the left (none of its exceptions — `return;`/`throw;`, `new()`, `new[]` — matches `case`); class summary and `IsSpacedKeyword` summary state the `case` keyword and FMT-SPACE-033 (FC-031) | FMT-SPACE-033 |

Owner choice (lead decision 4): the existing keyword rule, not a new rule type. The `case` keyword token occurs only in a `CaseSwitchLabel`, a `CasePatternSwitchLabel`, and a `GotoCaseStatement`, so the token kind alone states the rule's scope; no parent check is needed. No rule earlier in `SpacingPolicy._rules` decides a pair with `case` on the left: `NoSpaceSpacingRule` decides only the gap behind `(`/`[` and in front of closing/punctuation tokens, and the rules that do decide such a pair (FMT-SPACE-009 brace, FMT-SPACE-031 `@` identifier) put one space as well — the focused tests pin both. `KeywordSpacingRule` is already a code owner of FMT-SPACE in the spec header and in `sdd/specs/README.md`, so neither changes. FMT-SPACE-012's text is unchanged; FMT-SPACE-033 stays its own requirement, carried by the same type.

## Policy owners
- `rg -n "CaseKeyword" src` (before the change): no hit — no other code decides or special-cases the gap behind `case`.
- `rg -l "KeywordSpacingRule" src`: `SpacingPolicy.cs` (the ordered list) and the rule itself; `VerbatimIdentifierKeywordSpacingRule`, `QueryKeywordSpacingRule`, `PrefixKeywordSpacingRule` are separate keyword rules for other pairs.
- `rg -n "OpenParenToken|OpenBracketToken|CaseKeyword" Rules/NoSpaceSpacingRule.cs Rules/OperatorSpacingRule.cs Rules/SingleSpaceSpacingRule.cs Rules/CommaSpacingRule.cs`: only `NoSpaceSpacingRule` lines 32–33, the gap *behind* `(`/`[`, not in front of it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 5 insertions(+), 2 deletions(-). No new type, no new member.

## Deleted special cases
_N/A._

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~CaseKeywordSpacingTests|FullyQualifiedName~VerbatimIdentifierKeywordSpacingTests|FullyQualifiedName~OneSpaceAroundACombinatorInASwitchArmAndInACaseLabel"` — Failed: 12, Passed: 44 (as 05 states).
- After: the same filter — Passed: 56, Failed: 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests"` — Passed: 26, Failed: 0.
- Full projects, Debug: formatter 9079 passed / 0 failed; analyzer 13966 / 0; architecture 282 / 0; cli 482 passed, 1 skipped, 0 failed; core 1003 / 0.
- `scripts/format.sh` on the changed file: `Formatted 0 of 1 file(s).`

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
