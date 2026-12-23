Role: implementer
Commit: 224d290
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rewriter/HorizontalSpacingRewriter.cs` | A token in front of the first token the entry point writes back is returned unchanged: one position comparison, no comment predicate | FMT-PIPE-010, FMT-PIPE-017, FMT-SPACE-046 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/HorizontalSpacingPhase.cs` | That first token is the target's marked first token when there is a context, and the root's first token otherwise, as before | FMT-PIPE-010, FMT-PIPE-024 (existing target-position fact, no new fact) |

RH5111 is not changed and keeps its fix. `FormatNodeInDocumentAsync`, `FormatNode`, and whole-document formatting behave as before: no token stands in front of their first written token. Missing spaces behind the target are still inserted in the context's layout; they are not written back, and no line of the target takes its column from them.

## Why every gap in front of the target, not only the comment's space
Row 14 asks that a missing space outside the target stays missing during the layout. I first withheld only `CommentSpaceWriter` in front of the target. That was not enough:

- `v[/* c */0]?.B` stayed red: its space comes from the bracket rule (FMT-SPACE-045), not from `CommentSpaceWriter`. `a[0,/* c */1]` and `(a/* c */+ a)` failed the same way through the comma and operator rules.
- `a/* c */ ?.B`, which `14-auditor.md` records as right on the branch, became one column off again.

Leaving all spacing in front of the target alone covers these with a smaller check. FMT-PIPE-017 already states that what the phases write in front of the target "decides no column of the result".

## Visible effect beyond comments
The wrapped link is now also aligned correctly behind a receiver with other extra or missing whitespace. Seen with `scripts/apply-fix.sh RH5111`, LF and CRLF: `a  .B?.B`, `a[0,  1]?.B`, and `(a+a)?.B` were off before this commit and are right now. No test pins these three, nor `a/* c */ ?.B`, `a[0,/* c */1]?.B`, and `(a/* c */+ a)?.B`.

## Policy owners
- First token written back: `rg "TargetAnnotation|RootFirstTokenColumn" src -g '*.cs'` finds `FormattingContext` (the facts), `LayoutComputer.UseTargetPosition` (the column), and `HorizontalSpacingPhase`. Both readers look up the same annotation; neither copies a decision.
- Space next to a comment: `CommentTouchUtilities` and `SpacingPolicy`, unchanged.

## Production diff size
Whole run, `origin/main` to the final code: 32 files changed, 1085 insertions(+), 542 deletions(-). This round: 2 files changed, 38 insertions(+), 19 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
Debug. Before the change: `ReihitsuFormatterNodeColumnTests` 1 failed, 60 passed; `RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests` 12 failed, 40 passed, as handed over. On the final code:

- The two classes of the handover: 61 passed and 52 passed, 0 failed.
- Formatter, filter `ReihitsuFormatter|HorizontalSpacing|UnsupportedSyntaxEntryPoint|NodeLevelStructural|SpacingTests`: 1767 passed, 0 failed.
- Analyzer, filter `RH5111|RH3208|RH5201|RH5115|RH7101|RH6025|RH3202`: 1500 passed, 0 failed.
- Analyzer, filter `RH5112|RH5115|RH5116|RH5201` (all rules that reach the context entry point through the two shared chain helpers): 398 passed, 0 failed.
- Architecture: 367 passed, 0 failed.

## Disputed tests or scope
No test is disputed. Statements that no longer match the code; I changed none of them:

- `sdd/formatter-architecture.md`, row `HorizontalSpacingPhase`: "except in the leading trivia an entry point writes back (FMT-PIPE-010)" is too narrow. With a context, the phase changes no spacing in front of the target.
- FMT-PIPE-017 in `sdd/specs/formatter/pipeline.md`, second way (line 694): it says the context's layout changes the spacing in front of the target, "which the layout puts one space behind it", for a declarator, a parameter, and an RH3208 local function behind several spaces. The layout now keeps those spaces.
- The same requirement's example text (line 851): "The context's layout puts one space behind `L:`". It no longer does.

The outputs these passages demand are unchanged. The normative sentences of FMT-PIPE-010, FMT-PIPE-017, FMT-PIPE-024, and FMT-SPACE-046 match the code. The XML summaries of some column tests describe the same old mechanism, for example `DeclaratorTargetBehindItsTypeAndSeveralSpacesKeepsThemAndAlignsTheWrappedArgumentUnderTheFirstArgument`; their assertions hold.

Scope for the lead: the follow-up candidate `a  .B?.B` in `00-lead.md` is fixed by this commit and can be dropped. It has no test yet.

## Architecture findings
_None._

## Follow-up candidates
_None._
