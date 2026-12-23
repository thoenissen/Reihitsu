Role: implementer
Commit: a3613502623891826d455444641519547849afd5
Verdict: tests pass

Repair round 1, batch 2 answer.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.cs` | `GetInheritdocOfPart`, its syntax reading of later comments, and the partial-member branch are gone; every declaration is judged by `XmlDocumentationExpander.GetExpandedDocumentation` | none: batch 2 answer (SHARED-DOC-020 for the owner) |
| `src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs` | `IsSameDeclaration` moved in front of the private methods, which ends the RH7110 error; its text is unchanged | none |

Cost: RH8203 now compiles the comments of a defining part whenever both parts have one, and no longer only when the part has an `<include>`. The rules under SHARED-DOC-020 already do so. Not measured.

## Policy owners
Which documentation a declaration is judged by: `rg "GetExpandedDocumentation\(|GetExpandedDocumentationOf|GetDocumentationComments\(" src` — one owner, `XmlDocumentationExpander.GetExpandedDocumentation`. RH8203 holds no reading of its own any more.

## Production diff size
Run:  3 files changed, 106 insertions(+), 125 deletions(-). Round, this handover:  2 files changed, 17 insertions(+), 71 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PartialMemberDocumentationTests|FullyQualifiedName~RH8203|FullyQualifiedName~PartialMemberUtilities|FullyQualifiedName~XmlDocumentationExpander"`: 291 passed, 0 failed. The failing state before the change is taken from `15-test-implementer.md` (26 rows) and was not run again.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.
- `scripts/build.sh` (Release): fails with one error, in the test file; see below. RH7110 is gone.

## Disputed tests or scope
No disputed test. The Release build still fails: `tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberDocumentationTests.cs(23,14)`, RH2111, the type has 3099 lines of code and the limit is 3000. The RH7110 error hid it before. I left the test file alone: the class has to be split, which belongs to the test implementer or the cleaner. The RH8203 tests are a natural second class.

## Architecture findings
_None._

## Follow-up candidates
_None._
