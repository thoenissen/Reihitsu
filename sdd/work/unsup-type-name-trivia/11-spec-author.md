Role: spec author
Commit: 31e3701
Verdict: change doc written

Repair round 1: the finding in 10-spec-checker.md (finding 1), with the measurement in 07-test-implementer.md (*Not covered*). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements
None. Only `sdd/changes/2026-12/unsupported-declaration-head-trivia.md`, section 8, last paragraph before *Special cases*, changed:
- Removed: RH5107's and RH5109's fixes "lose it for a comment inside a parameter's type".
- Now: nothing changes for these two fixes for a comment or a directive inside a parameter's type, because each already withholds its fix for a comment or a directive anywhere inside the list (RH5107-004, RH5109-004).
- I checked RH5107 too, not only RH5109. On the run's base dc12bb4, `RH5107…CodeFixProvider.MayOfferFix` already calls `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(list)`, as RH5107-004 requires. So neither fix newly loses anything there. The finding allowed two repairs: name only the fixes that newly lose the fix, or say they already withhold it. Since no fix newly loses it, the text says the second.
- I also narrowed the kept-fix clause from "a comment in front of the list's `(`" to "a comment behind the token in front of the list's `(`, on that token's line". RH5107-004 and RH5109-004 already withhold the fix for a comment on its own line in front of the `(`, so the old wording claimed more than holds. The kept case is the one pinned by `RH5109…VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix`.
- No visible output change is added or altered: the before and after of both fixes are today's behavior.

## Examples for the tests
None new.

## Examples checked
- I ran no examples because the sentence names no C# example.
- I read the guards in the code on dc12bb4: `RH5107…MayOfferFix` and `RH5109…RegisterCodeFixesCoreAsync`, which calls `LeadingAndInteriorContainsCommentOrDirective(parameterList)`.
- The test implementer measured on c66e9af that RH5109 already withholds the fix for `void Method(List<int /* note */> first, int second,⏎int third)` (07).

## Output questions
_None._

## Internal choices
- Since no fix newly loses the fix, I wrote that RH5107 and RH5109 already withhold it. The alternative was to drop the sentence, which would leave a reader unsure whether these fixes change.

## Follow-up candidates
_None._
