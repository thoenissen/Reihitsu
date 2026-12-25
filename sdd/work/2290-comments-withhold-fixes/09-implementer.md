Role: implementer
Commit: dbc5260
Verdict: tests pass

The prompt carried no intended fix or suspected cause beyond the lead's recorded decisions 1 and 4. No test was changed.

Before the change, a sample of the handed-over classes (RH5104, RH4107, RH4103, RH3202) failed as the handovers say: 84 of 673.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `Base/ReihitsuCodeFixProviderBase.cs` | In a document that holds a comment RH5104 reports, each registered action is applied and its text compared; it is passed on only when no such line changed. `CreateFixAllProvider` leaves out the diagnostics whose own fix is withheld. New property `IsWithheldForCommentsOnChangedLines` | SHARED-FIX-017 |
| `Core/CommentLineUtilities.cs` (new) | The lines of the reported comments, and the comparison | SHARED-FIX-017 |
| `Base/CasingCodeFixProviderBase{T}.cs` | The casing Fix All marks a name as withheld when its own rename changes such a line; it stays a member of its group | SHARED-FIX-017, SHARED-CASING-010 |
| Providers of RH3201, RH5104, RH5601, RH6025, RH8401 | Excepted through the new property | SHARED-FIX-017 |
| `RH5104...Analyzer.cs` | `GetReportedCommentSpans` split out of the analysis, so that the fixes use RH5104's own definition; nothing reported changes | SHARED-FIX-017 |
| `RH5104...CodeFixProvider.cs` | Finds the target line and judges the withheld cases there, on the root with parsed documentation comments | RH5104-004 to RH5104-008, RH5104-010 |
| `RH5114...CodeFixProvider.cs` | Comment handling deleted, see below | SHARED-FIX-017 |
| `sdd/specs/shared/code-fixes.md`, `sdd/specs/README.md` | `CommentLineUtilities` named as code owner | |

How a line is judged: lines are compared without the whitespace at their start and without their line break. Equal lines at the start and the end of the two texts are set aside; between them, a comment line must occur in the result as often as before. The lines of a comment that spans lines are compared as one block, so an empty line inside it needs no case of its own.

**Limit of the comparison.** When one of two equal lines between the first and the last changed line is lost, the text does not tell which. If only one of them holds a reported comment (the other stands in a multi-line interpolated string, for example), the fix is withheld even when the other line was the one changed. The opposite error needs a fix that changes the line and writes its exact old text elsewhere; I found no such fix. No test covers the first case.

## Cost of the check

Measured once, in Release, with a throwaway test that is deleted again: one Fix All over a document, without any reported comment and with one on a line no fix changes. Without one, the check ends after the comments are looked up, so that column stands for the old cost. Single runs, so expect noise.

| Fix All | Diagnostics | Lines | Without a comment | With a comment |
|---|---|---|---|---|
| RH5103, batch | 100 | 504 | 1.0 s | 2.1 s |
| RH5103, batch | 400 | 2004 | 3.1 s | 3.0 s |
| RH5103, batch | 800 | 4004 | 6.6 s | 11.4 s |
| RH3202, document order | 100 | 204 | 0.3 s | 0.7 s |
| RH3202, document order | 200 | 404 | 0.7 s | 1.4 s |
| RH3002, joint | 100 | 504 | 2 ms | 28 ms |
| RH3002, joint | 400 | 2004 | 5 ms | 0.3 s |
| RH4115, casing | 50 | 354 | 0.6 s | 1.8 s |
| RH4115, casing | 100 | 704 | 1.7 s | 2.9 s |

The check applies each fix once more, so a Fix All that already applies its fixes one by one takes up to about three times as long. The joint ones (RH3002, RH7101, RH7303, RH7310, RH8205, and the attribute-list rules) go from one application to one per diagnostic: a large factor, a small absolute time for RH3002. The others were not measured.

## Policy owners

- Which comments count: `rg GetReportedCommentSpans src` finds the RH5104 analyzer (owner, and its own use) and `CommentLineUtilities`.
- Whether a fix may be offered: `rg MayOfferFixesAsync src` finds `ReihitsuCodeFixProviderBase` (owner) and the casing base.
- Which comment documents a declaration: `DocumentingCommentUtilities`, reused.
- Copied indentation (SHARED-FIX-016): `BlankLineCodeFixUtilities.CopyLineIndentation`, reused; the private copy in the RH5104 fix is gone.
- Attribute lists of an owner: `AttributeTargetUtilities.GetAttributeLists`, reused.
- Elements of a comma-separated list: `rg SeparatedSyntaxList src/Reihitsu.Core` finds no owner, so the RH5104 fix names the list kinds itself.

## Production diff size

 10 files changed, 781 insertions(+), 129 deletions(-). New type: `CommentLineUtilities`.

## Deleted special cases

Decision 4 allows only cases no input reaches any more. One provider has them, the RH5114 fix (using directives that share a line):

- keeping the comments between the two directives in the result, with the helper `IsWhitespace`;
- withholding the fix for a documentation comment in front of the moved directive.

Why no input reaches them: both directives stand on one line, so every comment between them shares a line with code. RH5104 reports it, because a using directive takes no documentation, no interpolated string can hold one, and a directive line cannot stand there. The fix always splits that line, so SHARED-FIX-017 withholds it.

Read and kept, because an input still reaches them:

| Special case | Input that reaches it |
|---|---|
| Comments in the gaps of statements and expressions (RH3004, RH3103, RH3208, RH5403, RH7004, RH7501, trailing commas, spacing, braces) | a comment in an interpolated string that spans lines |
| Comments between modifiers, in parameter and attribute lists, in front of a `;` or `=` (RH2001, RH2005, RH5105 to RH5109, RH5111, RH5113, modifier order, empty types) | a comment on a line of its own; the same checks also serve directives |
| Members joined by a comment that spans lines (`SharesLineWithSiblingMemberAcrossMultiLineComment`), and comments kept when members are separated | a `/** */` or `///` comment that documents the next member |
| Documentation comments around the `;` of an empty type | one on its own line in front of the `;`, or one behind it that documents the next member |
| Old header of RH8402 | a header on its own lines; the line break written in front of code also serves a file without a header |

I searched by `rg -i comment` and `rg Trivia` over the providers, not by proof for each branch.

## Tests run

- `scripts/test.sh --no-build --project analyzer` (whole project, as the prompt asks; Release build of this commit): 21027 passed, 0 failed.
- `scripts/test.sh --no-build --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --no-build --project cost --filter "ClassName~CommentOnChangedLineCheckCostTests|ClassName~RH5104"`: 11 passed, 0 failed.
- `scripts/build.sh`: succeeds without a warning.
- `apply-fix.sh RH5104` on two ad-hoc fixtures with comments behind headers, loops, lists, lambdas, and closing braces: the results agree with RH5104-010.

## Disputed tests or scope

- **RH5114-003** still says the fix keeps a comment that trails the previous directive on its line. No input reaches that sentence any more; whether it goes is the spec author's.
- **RH5104-007, second paragraph**, names only members. For a local function whose attribute list starts behind another statement (`a++; [Obsolete]` / `void L() { } // l`), the fix is offered and puts the comment above `a++;`. This follows the words of the requirement; no test covers it.
- **New type** `CommentLineUtilities`, and a new protected property on the public base of every provider.

## Architecture findings

_None._

## Follow-up candidates

_None._
