Role: implementer
Commit: 556d98013f7e975a2dc193af6337bfcb300bf89b
Verdict: tests pass

Repair round 1: findings 1 and 2 of `08-auditor.md`, decisions 11 to 13.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/XmlDocumentationExpander.cs` | Only a defining part is expanded on its own, and only when both parts have a comment; an implementing part is read from its symbol again, as on `main`. The compiled text keeps an empty `//` line for every leading trivia other than documentation comments, white space, and line breaks, so the compiler chooses which comments count. `GetExpandedDocumentationOfPart` is now `GetExpandedDocumentationOfDefiningPart`. The `<remarks>` of finding 2 is rewritten and names the defining part without a comment | SHARED-DOC-020 |
| `src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs` | `IsSameDeclaration` is internal, to tell the defining part | SHARED-DOC-020 |
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.cs` | `GetInheritdocOfPart` also reads the later comments from the syntax when the part has an `<include>` whose expansion holds no `<inheritdoc>` | none: decision 13 |

Why RH8203 changed: `main` reports an `<inheritdoc/>` written directly in a later comment in front of a separator also when the part has an `<include>` elsewhere. That report came from the joined expansion, which the repair of finding 1 ends, so without this change it would disappear. Decision 13 keeps it.

RH8203 was compared with `main` (dedcf31) through `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF: 6 shapes of a direct `<inheritdoc/>` (later comment in front of the separator, with an `<include>` in front, behind, or absent; behind the separator; in the first comment; with malformed XML), 6 separators and none, one part and either part, the other part with and without a comment. The output is identical.

## Policy owners
- Which documentation a part is judged by: `rg "GetExpandedDocumentation\(|GetExpandedDocumentationOf" src` — one owner, `XmlDocumentationExpander.GetExpandedDocumentation`; every other hit is a caller.
- Which comments the compiler attaches to a declaration: the compiler, for both parts.
- Whether two nodes are the same declaration: `rg "IsSameDeclaration" src` — `PartialMemberUtilities`, reused.

## Production diff size
Run:  3 files changed, 112 insertions(+), 77 deletions(-). Round:  3 files changed, 46 insertions(+), 33 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PartialMemberDocumentationTests"`: 49 failed, 122 passed, as handed over.
- After the change, one filter over `PartialMemberDocumentationTests`, the test classes of RH8017, RH8018, RH802x, RH803x, RH8101, RH8105, RH8108, RH8203, RH2002, and RH2004, `XmlDocumentationExpanderTests`, `DocumentationAnalysisUtilitiesTests`, and `PartialMemberUtilities`: 640 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.

## Disputed tests or scope
No disputed test. For the lead: the report that decision 13 keeps has no test, with or without an `<include>`. Only the comparison above shows it, so the RH8203 change is not pinned.

One remaining difference to `main` for RH8203, derived from the code and not run: a part with an `<include>`, a later comment with a direct `<inheritdoc/>`, then a separator, where only a comment in front of the separator is malformed XML. `main` reports nothing, because the joined text cannot be parsed; now it is reported, as it already is without an `<include>`. RH8203-001 does not cover malformed XML.

## Architecture findings
_None._

## Follow-up candidates
_None._
