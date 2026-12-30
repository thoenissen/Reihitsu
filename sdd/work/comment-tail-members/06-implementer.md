Role: implementer
Commit: b4b745e
Verdict: tests pass

The prompt and the handovers held no intended fix that had to be ignored. No test was changed; the Fix All iteration counts of the two RH5417 tests hold as written.

## Changes

All under `src/Reihitsu.Analyzer.CodeFixes`.

| File | What changed | Requirement |
|---|---|---|
| `Core/BlankLineCodeFixUtilities.cs` | The gap test of `IsMultiLineCommentGapToSiblingMember` is now the public `IsMultiLineCommentGap(left, right)`; same logic. Summaries point to SHARED-FIX-020 | SHARED-FIX-020 |
| `Base/TargetAttributePlacementCodeFixProviderBase.cs` | New private `SharesLineAcrossMultiLineComment`, asked in `TryGetFixableAttributeList` for separate-line rules only: the sibling gaps of the member that carries the list, and, for the first list of an enum member, the gap behind the comma in front of it | SHARED-FIX-020, SHARED-ATTR-026, SHARED-ATTR-032 |
| `Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs`, `Base/ExpressionBodyToBlockCodeFixProviderBase{TNode}.cs`, and the RH2001, RH3202, RH3203, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419 providers | One condition when the fix registers: `SharesLineWithSiblingMemberAcrossMultiLineComment(member)`. RH5110 and the expression-body base ask it only for a `MemberDeclarationSyntax` (not for a local function), RH5111 only for a property. Inline comments that list the reasons were brought up to date | SHARED-FIX-020, RH2001-007, RH5110-006, RH5111-005, RH5113-005 |
| `Base/GetOnlyMemberExpressionBodyCodeFixProviderBase.cs` | Summary only: also names SHARED-FIX-020 | SHARED-GETONLY-008 |

## Policy owners

- `rg -n "HasLineBreakBetween\(" src -g '*.cs'`: "the gap's only line breaks lie inside a comment" has one owner, `BlankLineCodeFixUtilities.IsMultiLineCommentGap`. The other two uses in that file test for a gap on one line.
- `rg -n "IsMultiLineCommentGap\(|SharesLineWithSiblingMemberAcrossMultiLineComment\(" src -g '*.cs'`: "a multi-line comment joins a member to a sibling" has one owner, `BlankLineCodeFixUtilities`, read by all 15 registration sites (the 14 of `03-skeptic.md` and the RH3209/RH3210 base).
- `rg -n "FormatMemberOnLinesOfItsOwnAsync" src -g '*.cs'`: every provider that calls it now asks the question when it registers.

## Production diff size

16 files changed, 86 insertions(+), 23 deletions(-). No new type. One new public member of an internal class (`IsMultiLineCommentGap`).

## Deleted special cases

_N/A._

## Tests run

All `scripts/test.sh --configuration Debug`.

| Filter | Result |
|---|---|
| `05-test-implementer.md`, first command, before the change | 107 failed, 34 passed, as handed over |
| the same, after the change | 141 passed, 0 failed |
| Classes of RH2001, RH3202, RH3203 | 782 passed |
| Classes of RH3205 to RH3210, RH7101 | 713 passed |
| Classes of RH5110, RH5111, RH5113 | 1178 passed |
| Classes of RH540x, RH541x | 1330 passed |
| Classes of RH55xx | 2373 passed |
| `--project architecture` | 368 passed |

The first row after the change ran before `scripts/format.sh` re-wrapped three files and one summary changed; the class runs, on the committed tree, contain those tests except the one in RH6024, which was run again on it and passes (2 cases).

`scripts/apply-fix.sh` on inputs with several diagnostics, where the test helper stops at the first offered fix (LF and CRLF endings, both runs the same result):

- RH5412, types of a file and of a namespace (`03-skeptic.md`): neither gets a fix.
- RH5517, change doc section 6, `E` to `N` in one file: `E`, `F`, `G` get no fix; `H` to `N` give the *after* text of the change doc.
- RH5113, the five fields of `03-skeptic.md`: `_q` and `_t` fixed; `_r`, `_u`, `_v` get no fix.
- RH5417, two accessors in front of `/* */`, and `P`, `Q`, `R` of the Fix All input: the accessors and `Q` get no fix; `P` and `R` are fixed and separated from the member behind them.

The Release build was not run; its warnings are the cleaner's.

## Disputed tests or scope

_None._

For the spec checker: `BlankLineCodeFixUtilities`, which owns the check of SHARED-FIX-020 and already the separation of SHARED-FIX-007, is not named under `Code owners` of `sdd/specs/shared/code-fixes.md`. It is an existing type, so the rule for new types does not require it.

## Architecture findings

_None._

## Follow-up candidates

_None._
