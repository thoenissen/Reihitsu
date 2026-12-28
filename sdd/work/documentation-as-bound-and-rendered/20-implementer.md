Role: implementer
Commit: c5e532c
Verdict: tests pass

Repair round 1, findings 1 and 2 of `17-auditor.md`. `Commit` is the commit this work started from. The prompt carried no intended fix or hoped-for verdict.

## Changes
Files are in `src/Reihitsu.Analyzer/Core/`.

| File | What changed | Requirement |
|---|---|---|
| `DocumentationText.cs` | Finding 1: the `<include>` elements are expanded on their own only when the documentation the compiler already keeps does not show that every element with the tag name has text (`HasOnlyElementsWithText`). Finding 2: an `@` in a written attribute value counts, also where the identifier it belongs to is empty | SHARED-DOC-010, SHARED-DOC-014, RH8030-003, RH8031-002; FC-046 |
| `XmlDocumentationExpander.cs` | `GetKeptDocumentation`: the expansion the symbol keeps, or the shared one of an extension declaration; `null` where there is none to use. The condition for the defining part of a partial member moved unchanged to `IsHiddenDefiningPart`, which both use | FC-046 |
| `ExtensionDocumentation.cs` | Passes the documentation it has just computed | FC-046 |

The kept documentation alone would change verdicts in three cases, so each is left to the separate expansion:

- An `<Include>` in another letter case next to an `<include>` in the element: its content does not count (SHARED-DOC-010), but the kept documentation does not tell it apart.
- An element whose only text is `*`: the compiler may keep the `*` that starts a line of a `/** */` comment.
- A union whose documentation the compiler may fail to expand (SHARED-DOC-019), the defining part of a partial member with a comment on both parts, and malformed documentation: the symbol does not carry the documentation.

For a partial type, the kept documentation is that of all parts, because RH8030 also reports a part marked `[GeneratedCode]`, which the documentation of the hand-written parts leaves out.

## Measurements

Scenario of finding 1: one file entry and one `<include>` per method, documented correctly, Release, analyzers not concurrent, milliseconds, the last two of three runs. The measurements before and after ran the same program with the assembly of each state.

| Methods | All RH8 without RH8030, before | All RH8, before | RH8030 alone, before | All RH8 without RH8030, after | All RH8, after | RH8030 alone, after |
|---|---|---|---|---|---|---|
| 500 | 723, 584 | 1842, 1222 | 905, 570 | 640, 601 | 684, 651 | 511, 589 |
| 1000 | 2631, 2264 | 4883, 4339 | 2179, 2248 | 2472, 2282 | 2193, 2335 | 1946, 2004 |
| 2000 | 9349, 9728 | 18693, 19683 | 11269, 9456 | 8949, 11003 | 8758, 10193 | 8860, 9607 |

Reads of the file by all RH8 rules: 1001, 2001, 4001 before; 501, 1001, 2001 after, the same as without RH8030. RH8030 alone still needs one read per declaration. The growth with the square of the declarations is the compiler's and remains.

The two shapes `19-test-implementer.md` did not measure, and others. "Others" are all RH8 rules but the five that ask for text; the counts are for the whole source:

| Shape | Others | All, before | All, after |
|---|---|---|---|
| Two merged extension declarations, a top-level `<include>` each, or one in each `<summary>`, or one more declaration that is malformed | 2 | 4 | 2 |
| The same, one `<include>` brings in an empty summary | 2 | 4 | 4 |
| Partial member, comment on both parts, a top-level `<include>` each | 6 | 8 | 7 |
| Partial member, comment on both parts, an `<include>` in `<summary>`, `<param>`, and `<returns>` of each | 6 | 12 | 9 |
| Partial type, two parts with an `<include>` | 2 | 3 | 2 |
| Class, the `<include>` brings in an empty summary | 2 | 3 | 3 |
| Class, malformed documentation with an `<include>` | 0 | 1 | 1 |

- Merged extension declarations no longer add a read, unless a summary without text is among them.
- For a partial member with a comment on both parts, the implementing part adds none. The defining part adds one for each `<include>` that is judged, as before: the compiler keeps its documentation nowhere, and expanding the whole comment would read at least as much.

## Comparison of the verdicts

The five rules before and after this round on 6000 generated files (LF; `///` and `/** */` with and without `*` or `**`; include elements in three letter cases, nested, missing, and malformed; partial and `[GeneratedCode]` types, partial methods, merged extension declarations, unions; both documentation modes; no `@`): no difference, no exception. The same comparison on 3000 of the files finds 144, 112, and 148 of them with a difference when the case for `*`, for `<Include>`, or for the generated part is taken out. The program is deleted.

## Policy owners
- What counts as text: `DocumentationText` only, as in `06-implementer.md`.
- Which documentation the symbol of a declaration carries: `rg -n "GetDocumentationCommentXml|IsHiddenDefiningPart" src -g '*.cs'` finds `XmlDocumentationExpander` only.

## Production diff size
Whole run, this round included: `git diff --shortstat origin/main -- src`: 12 files changed, 681 insertions(+), 145 deletions(-). This round: 3 files changed, 153 insertions(+), 36 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `IncludedDocumentationReadCountTests` and `DocumentationTextTests`, Debug, before the change: 27 failed, 180 passed, as handed over.
- The filter of `06-implementer.md` with RH8105, RH8107, RH820x, and `IncludedDocumentationReadCountTests`, Debug, on the final code: 1469 passed, 0 failed. `VerifyRule` runs LF and then CRLF, so the red ones of finding 2 have run under both. The read-count tests have LF only.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"`, Release, next to no other build: 7 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/build.sh`, Release: 0 warnings, 0 errors.
- `scripts/format.sh` on the three files: the last run formatted none.

One line in `timing.log` is a build of this role that failed on a compile error.

## Disputed tests or scope
Test gap, for the lead. No test fails when the cases for `*` and `<Include>` are taken out: `SummaryWithoutTextTests`, `DocumentationTextTests`, `ExtensionDeclarationDocumentationTests`, and `PartialTypeDocumentationTests` stay green (294). The case of the generated part was not run against the tests. Inputs that a test could pin; the verdict of each is reported, before this round and now, where `doc/empty/*` brings in `<para/>` and `doc/words/*` brings in text:

- `<summary><Include file='docs.xml' path='doc/words/*'/><include file='docs.xml' path='doc/empty/*'/></summary>`
- a `/** */` comment in which some lines start with `*` and some do not, with `<summary><include file='docs.xml' path='doc/empty/*'/>`, a line break, and ` * </summary>`
- a `[GeneratedCode]` part of a partial type with a top-level `<include>` that brings in `<summary></summary>`, next to a hand-written part with a comment

## Architecture findings
_None._

## Follow-up candidates
_None._
