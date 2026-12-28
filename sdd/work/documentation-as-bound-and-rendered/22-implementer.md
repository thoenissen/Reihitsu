Role: implementer
Commit: f61d00e
Verdict: tests pass

Repair round 1, row 17 of *Decisions taken*. The prompt carried no intended fix or hoped-for verdict.

## Changes
Files are in `src/Reihitsu.Analyzer/Core/`.

| File | What changed | Requirement |
|---|---|---|
| `DocumentationText.cs` | `GetElementsWithoutText` and `GetSummariesWithoutText` return nothing for a declaration that is, or lies in, a part marked `[GeneratedCode]`. Asked only when there is an element without written text or a top-level `<include>` | SHARED-DIAG-001, SHARED-DOC-026 |
| `PartialTypeDocumentation.cs` | New `IsInMarkedPart`. The lookup of the attribute and the check whether a part carries it moved out of `GetGeneratedPartPredicate`, unchanged, so both use them | SHARED-DIAG-001 |
| `XmlDocumentationExpander.cs` | `GetKeptDocumentation` uses `GetExpandedDocumentation`. Its own reading of the symbol existed only because a marked part was judged (guard 3 of `20-implementer.md`) | FC-046 |

- `IsInMarkedPart` does not go through `PartialTypeDocumentation.Get`: that expands the documentation, which can fail for a union with a `<param>` (SHARED-DOC-019).
- `GetIncludesOfSummaryWithoutText` has no check, because `ExtensionDocumentation` uses it to decide whether an extension declaration is documented. With a check there, RH8031 would report the keyword in a marked part instead.

## Members and nested types inside a marked part

Scratch program (deleted), compiler and analyzers of each state, the five rules that ask for text, LF and CRLF with the same result. The marked part of a partial class holds a method, constructor, property, field, nested type with a method, nested partial type with two parts, delegate, enum, and enum member; the marked part of a static partial class holds an extension declaration with a method. Number of reports:

| Place | Element | `main` (efa8bef) | Branch before (78f6469) | Now |
|---|---|---|---|---|
| Marked part | written `<summary></summary>`, `<param>`, `<returns>`, `<typeparam>` | 24 | 24 | 0 |
| Marked part | the same with an `<include>` that brings in `<para/>` | 0 | 24 | 0 |
| Marked part | top-level `<include>` that brings in `<summary></summary>` | 0 | 11 | 0 |
| Marked static part, extension declaration and its method | written | 4 | 4 | 0 |
| The same | `<include>` in the element | 0 | 4 | 0 |
| The same | top-level `<include>` | 1 (RH8031) | 2 (RH8030, RH8031) | 0 |
| Hand-written part next to a marked one | the three elements | 24, 0, 0 | 24, 24, 11 | 24, 24, 11 |
| Marked type of one part | all | 0 | 0 | 0 |

- RH8030 reported every one of these members and nested types, RH8104 and RH8111 each that can have the element. This run added the reports for included text, so they are removed.
- RH8106 on members and RH8031 on extension declarations had the same added reports. They ask the same owner, so they are covered as well.

## Policy owners
- What counts as text: `DocumentationText` only.
- Which part of a type is marked: `rg -n "GeneratedCodeAttribute" src -g '*.cs'` finds `PartialTypeDocumentation` only.

## Production diff size
Whole run: `git diff --shortstat origin/main...HEAD -- src`: 13 files changed, 734 insertions(+), 155 deletions(-). This step: 3 files changed, 68 insertions(+), 25 deletions(-). No new type.

## Deleted special cases
_N/A._ No shape is declared unsupported.

## Tests run
The 8 red tests were not run again before the change; `21-test-implementer.md` and the last lines of `timing.log` show them failing on the same production code.

- `DocumentationTextTests`, `PartialTypeDocumentationTests`, `IncludedDocumentationReadCountTests`, Debug: 307 passed, 0 failed. The 8 red tests are among them, under LF and CRLF.
- The filter of `20-implementer.md`, Debug: 1504 passed, 0 failed.
- `scripts/build.sh`, Release: 0 warnings, 0 errors.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"`, Release, next to no other build: 7 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/format.sh` on the three files: 0 formatted.

## Disputed tests or scope
- Wider than row 17, for the lead: the row names RH8030, RH8104, and RH8111 on the part itself. The check also covers what lies inside the part, RH8031 and RH8106, and written elements there, which `main` reports. One check gives all of it; removing only the added reports would need a second condition that separates included from written elements, and would keep reports that SHARED-DIAG-001 forbids.
- Test gap: no test covers a member, a nested type, or an extension declaration inside a marked part, nor RH8031 and RH8106 there. The rows of the table above are the inputs.

## Architecture findings
_None._

## Follow-up candidates
_None._ That other rules still report in a marked part is the candidate already listed in `00-lead.md`.
