Role: implementer
Commit: 04c0e07 (the production change; its child carries this handover)
Verdict: tests pass

All 53 red cases of `36-test-implementer.md` pass, and no test I ran is red. No test was changed. The task text carried no suspected cause or hoped-for verdict; its instructions restate decisions 27 to 29. The code is shared by thoenissen/Reihitsu#962, #1533, and #2111, so there is one section.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `KeptDocumentationComments.cs` | `JoinDocumentationLines` and its call are removed, without a condition in their place. Two `///` comments that lost their blank line stay two | FMT-PIPE-021, FMT-DOC-003 |
| `UsingDirectiveOrderingRewriter.cs` | `JoinOrSeparateDocumentationComments` replaces `SeparateDocumentationComments`. With `JoinDocumentationComments` it joins the comments that lead one directive (header and lead, lead and inserted comment), writes the blank line behind another token, and writes none behind `{` | FMT-USING-010, FMT-USING-007, FMT-BLANK-007 |
| `UsingLeadingTriviaBuilder.cs` | `InsertDocumentationLines` no longer restores comments; the method above does | FMT-USING-006 |
| `CleanupPhase.cs` | `CleanWhitespaceBeforeEndOfLine` walks from the end with one flag, so it is linear | FMT-CLEAN-001, FC-046 |
| `sdd/formatter-architecture.md` | The renamed method in the using row | – |

My first version passed every test but did not join `/** a */ /// b` in the header with a `///` lead, because the `/// b` is settled at that point. The generated shapes showed it; the join now restores the comments first. No test holds this shape.

## Policy owners

- What becomes of two `///` comments directly below each other: `rg -n "JoinDocumentationComments\(|ContinuesDocumentationComment\(" src -g '*.cs'`: one owner, `JoinOrSeparateDocumentationComments` in `UsingDirectiveOrderingRewriter`.
- Settled comments back to documentation: `rg -n "RestoreComments\(" src -g '*.cs'`: one owner, `KeptDocumentationComments`.

## Production diff size

- This step, `src`: 4 files changed, 63 insertions(+), 61 deletions(-), so two lines more. `KeptDocumentationComments` loses 35 lines, the using rewriter gains 36 (the join, and the restore it now needs).
- Run, against `origin/main`: 18 files changed, 1129 insertions(+), 569 deletions(-). No new type and no new public member.

## Deleted special cases

_N/A._

## Tests run

Release, on the committed code; the build has no warning, and `scripts/format.sh` changes none of the four files.

- `--project formatter`, classes with `DocumentationComment`, `UsingDirective`, `PhaseTreeRoundTrip`, `BlankLine`, `Indentation`, `LayoutComputer`, `TrailingComma`, `Cleanup`, `CommentBehindOpeningBrace`, `SeveralComments`, or `Whitespace` in the name: 4576 passed.
- `--project analyzer`, RH5020, RH5022, RH5205, RH6025, RH7201 to RH7207, RH8301 to RH8307: 1277 passed.
- `--project architecture`: 368 passed.
- `--project cost`, `DocumentationCommentsBehindStatementsGrowLinearly`, on its own: 2 passed.

Finding 9, one token below 20,000 lines `// x`, one run each on this machine: 15.4 s now, 17.1 s on b81a4f0, 16.6 s on 7252c77. One run each does not separate the three; that the lookahead is gone follows from the code.

### Generated shapes

21,175 files: 30 brace and statement positions with `///` or `/** */ ///`, no blank line, one, two, or a directive, and six forms of the second comment in two columns; and 14,000 random using blocks with leads, headers, extern aliases, directives, and namespace braces. Each ran twice and in CRLF, with the tree check of every phase, and once as a twin with ordinary comments of the same width.

- **Stable:** every file. No CRLF difference and no whitespace at a line end. 206 files are not stable on 7252c77.
- **Lost comments:** none. My check matched 407 files because of the `// r` the region phase adds.
- **Tree check:** the using phase passes on every file; 1391 fail there on 7252c77. In 468 files the blank-line phase is reported, see *Disputed tests or scope*, 1.
- **Brace positions, against 7252c77:** all identical.
- **Using blocks, against 7252c77:** 272 differ. 203 only by whitespace at a line end (FMT-CLEAN-001). In 69 a `/** a */ /// b` header now forms one comment with the `///` lines below it. That comment stands behind `/** a */`, so a blank line below it stays as for `//` (51 files, FMT-DOC-014), or a later line keeps its written column (18 files, FMT-DOC-003). FMT-USING-010 asks for the joined comment's layout, and 67 of the 69 are as on b81a4f0. The other two differ from b81a4f0 behind a namespace brace, where `/// L` is now placed with the block (finding 6).
- **Against the twin, brace positions:** three causes. The source holds a `///` run, which is one comment (FMT-DOC-003); a comment behind the brace of a type, enum, or namespace documents the member and moves (FMT-DOC-001); in the other 432 only the blank line between two `///` comments on lines of their own differs, as on 7252c77. Without a run, no column differs outside the three moving positions.
- **Against the twin, using blocks:** every difference beyond blank lines has a documentation comment behind a directive or a `///` run in the source: the run travels as one comment (FMT-DOC-003, FMT-USING-006), or the comment would document the type and goes above its directive (FMT-USING-006, FMT-DOC-015) or stays with the type. I sorted these by such checks and read samples, not every file.

Sample of the older shapes, 1,500 each of the auditor's three generators: against 7252c77, 74 of 76 differing outputs differ by whitespace at a line end only; I did not read the other two (one using block, one with directives). 12 are not stable, on 7252c77 too; the three I read have the known `#region` shape.

The generator, scripts, and results are in `/tmp/tmp.XmOxX2G0YK`.

## Disputed tests or scope

1. **The comparison helper is stricter than FMT-PIPE-021 reads to me.** `/// h`, blank line, `using Beta;`, `/// v`, `using Alpha;`: the reorder keeps the header's blank line, and the blank-line phase removes it, so the comments stay two. FMT-USING-010 names only a header *without* a blank line at its end as joined, and FMT-PIPE-021 lets two comments that lost their blank line stay two. `SeparatedDocumentationComments` accepts that only when both stood in one gap of the source, so it reports this input. The output is the same on 7252c77, b81a4f0, and `main`. No existing test I ran holds the shape. The test implementer or spec author has to say which is meant.
2. **Decision 27's reason has a gap.** The structural transforms bring two `///` comments together too, when they remove the `;` in `class C { } /// x`, `;`, `/// y`, `class D`. The tree then holds two comments, which FMT-PIPE-021's exception does not name. Same text and same result on 7252c77, b81a4f0, and `main`. I added nothing for it, as decision 27 says.
3. **No test covers** a header `/** a */ /// b` above the `///` lead of the new first directive.

## Architecture findings

_None._ Item 2 is a second place that brings such comments together; it does not decide anything about them.

## Follow-up candidates

- `register`, by extending `doc-comments-separated-by-blank-line-at-end-of-file`: with an XML element split over the two comments (`/// <summary>x` and `/// y</summary>`), items 1 and 2 above change their text in a second run (FMT-PIPE-004). Also on `main`. Damages no code; corpus not searched.
- The `issue` candidate on `{ using Alpha;`, `// v`, `using System;` in `00-lead.md` has a second member: `namespace N; using Beta;`, `// v`, `using Alpha;`. The final text is right there (`// v` leads `using Alpha;`), but the using phase's tree does not parse back (FMT-PIPE-021). Also on `main`.
