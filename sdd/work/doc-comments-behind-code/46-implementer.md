Role: implementer
Commit: 73493ab (the production change; its child carries this handover)
Verdict: tests pass

All 12 red cases of `45-test-implementer.md` pass, and no test I ran is red. No test was changed. The handovers name the condition of decision 32 and the auditor's check of it; I took the condition from the spec and checked it on inputs of my own. The code is shared by thoenissen/Reihitsu#962, #1533, and #2111, so there is one section. I did not run the red cases on the old code; that they failed is taken from `45-test-implementer.md`.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/UsingDirectives/Rewriter/UsingDirectiveOrderingRewriter.cs` | `JoinDocumentationComments` joins two `///` comments only where what stands in front of the first one ends its line, or nothing does. Its summary and the one of `JoinOrSeparateDocumentationComments` say so | FMT-USING-010, FMT-USING-006, FMT-DOC-003, FMT-PIPE-021 |

## Policy owners

- What becomes of two `///` comments directly below each other: `rg -n "JoinDocumentationComments\(|ContinuesDocumentationComment\(" src -g '*.cs'`: one owner, `JoinOrSeparateDocumentationComments` in this rewriter.
- What ends a line: `SyntaxTriviaUtilities.EndsLine` in `Reihitsu.Core`, reused.

## Production diff size

- This step, `src`: 1 file changed, 14 insertions(+), 7 deletions(-). No new type or member.
- Run, against `origin/main`: 18 files changed, 1136 insertions(+), 569 deletions(-).

## Deleted special cases

_N/A._

## Tests run

Release, on the committed code; the build has no warning, and `scripts/format.sh` changes nothing in the file.

- `--project formatter`, classes with `DocumentationComment`, `UsingDirective`, `PhaseTreeRoundTrip`, `BlankLine`, `Indentation`, `LayoutComputer`, `CommentBehindOpeningBrace`, or `SeveralComments` in the name: 4154 passed.
- `--project analyzer`, RH7201 to RH7207 and RH8301 to RH8307: 868 passed.
- `--project architecture`: 368 passed.

### Generated using blocks

24,000 blocks in six surroundings (compilation unit, both namespace forms, a namespace brace with a comment behind it, extern aliases): headers, leads, and trailing comments of the four kinds and of two on one line, one-line and two-line, with and without a blank line between, each line in column 0, 2, 4, 6, or 9. The block stands in column 0 or 4. Each ran twice, once more in CRLF, with the tree check of every phase, and on the formatter without this change.

- **Second run:** changes nothing in any file. No CRLF difference.
- **Lost comments:** none.
- **Column:** no `///` line that starts its line stands outside the block's column, except the 2,888 that FMT-DOC-003 keeps: later lines of a run that starts behind other text in the source and still does in the output. Without this change, 294 files have a line in a wrong column.
- **Changed outputs:** 342. 261 differ in columns only. In 81 a blank line between two comments of one lead goes, as `43-auditor.md` reports for its patched copy; I read three of them.
- **Tree check (FMT-PIPE-021):** 25 files are reported, the same 25 without this change. See below.

Inputs, generator, checks, and results are in `/tmp/tmp.ndUb2uxm4g`.

## Disputed tests or scope

1. **The comparison helper rejects one more shape than FMT-PIPE-021 reads to me.** A blank line stands below the `///` lead of a directive, and the comment behind that directive moves below the lead (FMT-USING-006):

   ```csharp
   using System;
   /// a

   using Zeta; /// b
   using Alpha;

   class C
   {
       int x;
   }
   ```

   The using phase keeps the blank line between `/// a` and `/// b`, and the blank-line phase removes it, so the tree holds two comments. FMT-USING-010 joins only where nothing but the reorder's own layout stands between the two, and FMT-PIPE-021 lets two comments stay two when a phase removed the source's blank line. `SeparatedDocumentationComments` accepts this for a header, not for a lead. All 25 files are this shape; the text is right and stable. The snippet above is reduced from them and is reported too. No test I ran holds the shape. I changed nothing for it.

## Architecture findings

_None._

## Follow-up candidates

_None._
