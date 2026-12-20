Role: implementer
Commit: (the commit that carries this handover; production base 911d729)
Verdict: tests pass

My prompt gave no intended fix, suspected cause, or hoped-for verdict. The issue text's "the fix is in the shared predicate" was treated as a proposal; the shared predicate turned out to be where both reached callers ask.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/TokenSeparationUtilities.cs` | `WouldMergeIntoOneToken(string, string)` also answers "merge" when the left text's last lexed element and the right text's first are both `DotToken`. XML summaries of the class, both overloads (FC-031) now say "would not read back as" and name `..` + `..`. | FMT-BREAK-031, RH3002-008 (SHARED-FIX-003, FMT-PIPE-021) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakTriviaUtilities.cs` | XML summary of `CreateJoinSeparator` only: lists "dots the parser would compose across the gap" among the outcomes. No code change. | FMT-BREAK-031 |

### Why a dot-kind check, not a lexer-error check
I probed Roslyn 5.13 `SyntaxFactory.ParseTokens` (temporary project, deleted):
- `..` lexes as two `DotToken`s, `....` as four, and `.. ..` as four with a space trivia. **No token carries a diagnostic.** The parser composes `..` out of two touching dot tokens and reports CS8635 for `...`; `ParseExpression("a[....]")` gives `CS8635` from the parser.
- So the clarified spec wording "an error of the lexer" (FMT-BREAK-031, RH3002-008, FMT-SPACE-040) does not match where Roslyn reports it, and a lexer-diagnostic comparison cannot see the case (I tried it first; the two core tests stayed red).
- The predicate therefore adds the parser's own composition fact as a cheap token-kind check on what `Lex` already returns: dot tokens that touch across the boundary are composed by the parser, so they never read back as the two given tokens. No text parsing, no new type. It answers true for `..`+`..`, `..`+`.`, `.`+`.`, `.`+`..`; it cannot fire when either side ends/starts in trivia, and `..`+`.5` / `..`+`5` keep their previous answers (true / false).

## Policy owners
- `rg -n "WouldMergeIntoOneToken" src` — owner `Reihitsu.Core.TokenSeparationUtilities`; callers `LineBreakTriviaUtilities.CreateJoinSeparator`, `RH3002...Analyzer.CreateReplacement` (both sides), `ExpressionBodyToBlockConverter` (left is always `return`).
- `rg -n "DotToken|StartsWith\(\"\.\"|EndsWith\(\"\.\"" src` for private copies of the dot decision — `RangeOperatorSpacingRule.TouchesWithADot` (formatter, already in the deferred-register decision 5) and `TriviaFreeMinifier.IsLexedApart` (tooling, follow-up decision 4). Neither changed.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` before commit: empty (no earlier production change in the run). This commit: 2 files changed, 28 insertions(+), 15 deletions(-) (mostly XML docs; code +10 lines). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
All with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=…/timing.log`, Debug:
- `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~Reihitsu.Core.Test"` — Passed 1013, Failed 0.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.RangeOperatorJoinTests|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.LineBreaks.LineBreakTriviaUtilitiesTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Spacing.RangeOperatorSpacingTests|FullyQualifiedName~ExpressionBodyToBlock"` — Passed 71, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"` — Passed 570, Failed 0 (all RH3002 classes, the new SpreadOfRange class included).
- `scripts/test.sh --project architecture` — Passed 331, Failed 0.

## Disputed tests or scope
- **Spec wording (for the spec author, via the lead).** FMT-BREAK-031, RH3002-008, and FMT-SPACE-040 as clarified in this run say the pair carries "an error of the lexer" / "for which the lexer reports an error". Roslyn lexes `....` as four dot tokens with no diagnostic; the **parser** composes `..` and reports CS8635. The behavior and tests are unaffected; the cause in the statements should say the parser (or "the pair does not parse back") so it matches the code's stated reason. Test doc comments that say "lexer error" (e.g. the core test's assertion message "read back only with a lexer error") carry the same imprecision; not changed by me.
- No test disputed.

## Architecture findings
_None new._ The check adds the shared owner's statement of the dot-composition fact; `RangeOperatorSpacingRule.TouchesWithADot` and `TriviaFreeMinifier.IsLexedApart` remain private copies, as decisions 4 and 5 of `00-lead.md` already route them. With the owner now correct, `TouchesWithADot` can ask `WouldMergeIntoOneToken` in that cleanup.

## Follow-up candidates
_None_ beyond those in `01-skeptic.md`.
