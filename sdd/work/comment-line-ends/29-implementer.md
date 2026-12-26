Role: implementer
Commit: this commit (production change and handover)
Verdict: test disputed

Repair round 3: finding 3 of `26-auditor.md`, row 19 of `Decisions taken`. All 46 failing rows of `28-test-implementer.md` pass. One existing test now fails, because it asserts what SHARED-USING-012 forbids (*Disputed tests or scope*). The maintainer's messages copied into the prompt as background were not used.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/UsingDirectiveCodeFixUtilities.cs` | New internal `CanOrganizeScopeUsings`: the block may be reordered, and `LineEndingUtilities.HoldsOtherLineBreak` finds no other line ending in the span SHARED-USING-012 names | SHARED-USING-012, SHARED-USING-009, SHARED-FIX-008 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/UsingDirectiveOrderingCodeFixProviderBase.cs` | Registers the fix only when `CanOrganizeScopeUsings` allows it | RH7201-004 to RH7206-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider.cs` | Same | RH7207-004 |

## Policy owners
- Whether a using fix is offered — `rg 'CanOrganizeScopeUsings|CanSafelyReorder\(' src`: `CanOrganizeScopeUsings` for both providers; `UsingDirectiveOrderingSafety.CanSafelyReorder` stays the owner of what may be reordered, for the formatter too.
- Another line ending in a span — `rg 'HoldsOtherLineBreak\(' src`: `LineEndingUtilities.HoldsOtherLineBreak`, reused.
- Whether a trivia ends its line — `rg 'EndsLine\b' src`: `SyntaxTriviaUtilities.EndsLine`, reused.

## Production diff size
Run: 20 files changed, 407 insertions(+), 122 deletions(-). This round: 3 files changed, 31 insertions(+), 2 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
In Debug, built without warnings:
- Before the change, analyzer, `RH720` and `UsingDirectiveCodeFixUtilitiesTests`: 46 of 624 fail, as `28-test-implementer.md` says.
- After it, the same filter plus `RH5604`: 712 of 713 pass; the one failure is the disputed test.
- `scripts/test.sh --project architecture`: 368 of 368 pass.

## Disputed tests or scope
`RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests.ReorderKeepsDelimitedDocumentationCommentBeforeParagraphSeparatorOnItsLine`, an existing test that `28-test-implementer.md` did not find.

- It asserts: in a document of `\n`, the fix is offered for a block whose second directive's line ends in `U+2029`, and keeps that character.
- The spec says: SHARED-USING-012 withholds the fix when the block's text holds a line break other than the detected line ending. `U+2029` is a line terminator (`LineEndingUtilities.IsLineTerminator`), the detected line ending is `\n`, and the character stands between two directives of the block.
- They disagree because the test keeps the second line ending in the fixed code, which is what SHARED-FIX-008 forbids.
- Not worked around: an exception for this character would be a special case against both requirements. Suggested: expect no code fix here. If the test's purpose, that a comment stays on its line in front of a paragraph separator, is still wanted, it holds for the formatter's using phase, which still reorders such a block. `UsingDirectiveOrderingRewriterTests` of the formatter already has rows with `U+2028` and `U+0085` behind such a comment, next to one with `U+2029` inside a comment; the test implementer decides whether they are enough.

## Architecture findings
_None._

## Follow-up candidates
_None._
