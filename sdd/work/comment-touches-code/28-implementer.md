Role: implementer
Commit: ea2936d
Verdict: tests pass

The prompt carried no hoped-for verdict. Its "one refusal in an existing code fix" matches row 17.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs` | `HasTabInFrontOfWrappedAssignment` and its helper `IsInsideLine`, called where the fix is registered | RH5111-007 |

The guard reads the links of `FluentChain` and the whitespace trivia between the chain's first token and the assignment. No type, no prediction of a column.

## Policy owners
- Tab in whitespace: `rg "'\\t'" src -g '*.cs'`. No shared helper fits: `TabReplacementPhase.ContainsWhitespaceTab` is private to a phase, which a code fix may not call (FMT-PIPE-009); the `HoldsTabInFrontOf…` helpers of `SyntaxIndentationUtilities` and `ConstructPartsCodeFixUtilities` look at the start of a line, the opposite case.
- Whether a link starts a line: `FluentChainLink.StartsLine` and `HasInnerLineBreak`, reused.
- Whitespace-only text: `FormattingTextAnalysisUtilities.IsWhitespaceOnly`, reused.

## Production diff size
Whole run: 33 files changed, 1138 insertions(+), 542 deletions(-). This round: 1 file changed, 53 insertions(+). No new type.

## Deleted special cases
_N/A._

## Tests run
Debug. Before the change, the new class: 34 failed, 25 passed, as handed over. After it:
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"`: 543 passed, 0 failed
- `scripts/test.sh --project architecture`: 367 passed, 0 failed

Only the wording of an XML summary was rewrapped after these runs; the build passes.

## Disputed tests or scope
No test is disputed. Two points about the boundary of RH5111-007, both seen with `scripts/apply-fix.sh RH5111` under LF and CRLF, neither covered by a test:

1. **A link whose `!` ends the line in front of its dot.** In `a[0,→1]?.B!⏎.C =⏎5`, `.C` starts a line, but the link's operator `!.` starts at the `!`. The layout moves the `!` down and aligns it, so behind a tab it missed the anchor by three columns. I read it as "a link that starts a line" and withhold the fix. The spec does not say so expressly; a test and half a sentence would pin it.
2. **A wrapped link in front of the assignment only. Not changed, still misplaced.** RH5111-007 says the fix stays when no link of the left side starts a line, because then "no line of the assignment is aligned to code in front of it". That reason is wrong when a link in front of the assignment is wrapped: the layout then wraps the links of the left side as well.

   ```csharp
   // before
   a[0,→1].E(0)
          .E(1)?.E(2).E(3).C =
       5;
   // after the fix: .E(3) and .C are three columns too far right
   a[0,→1].E(0)
          .E(1)?.E(2)
             .E(3)
             .C = 5;
   ```

   With a space instead of the tab the result is right. Withholding here contradicts the requirement's text, so it needs the spec first. The check stays cheap: ask whether any link of the chain starts a line (`FluentChain.IsWrapped`) instead of a link of the left side. That would also withhold the fix for `…⏎.E(1)?.C =⏎5`, which is right today.

## Architecture findings
_None._

## Follow-up candidates
_None._
