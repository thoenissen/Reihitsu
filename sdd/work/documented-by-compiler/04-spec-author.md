Role: spec author
Commit: 628f13d
Verdict: change doc written

This handover replaces 02-spec-author.md. The change doc `sdd/changes/2026-12/documentation-as-compiled.md` and the specs state every maintainer answer of batches 1 and 2 and decisions 1 to 10. Every listed output change has an answer, so its status is Accepted. No new output question came up. My prompt carried no intended fix or hoped-for verdict.

## Changed requirements

Complete against `origin/main`. This amendment changed SHARED-DOC-002, -011, -023, -024, -025, -027, RH8107-001, RH8204-001, RH8309-003, and RH8309-007; the others stand as in commit 6648753.

- RH8001-002 — The diagnostic is on the class name — changed
- RH8002-002 — The diagnostic is on the class name — changed
- RH8003-002 — The diagnostic is on the struct name — changed
- RH8004-002 — The diagnostic is on the struct name — changed
- RH8005-002 — The diagnostic is on the interface name — changed
- RH8006-002 — The diagnostic is on the interface name — changed
- RH8007-002 — The diagnostic is on the record name — changed
- RH8008-002 — The diagnostic is on the record name — changed
- RH8009-002 — The diagnostic is on the record struct name — changed
- RH8010-002 — The diagnostic is on the record struct name — changed
- RH8030-001 — A summary without text is reported — changed
- RH8031-001 — An extension declaration without a summary is reported — changed
- RH8031-002 — An extension declaration whose summary has no text is reported — changed
- RH8031-003 — Where the diagnostic is — changed
- RH8035-002 — The diagnostic is on the union name — changed
- RH8036-002 — The diagnostic is on the union name — changed
- RH8104-001 — A `<param>` element without text is reported — changed
- RH8105-001 — A missing return value description is reported — changed
- RH8106-001 — A `<returns>` element without text is reported — changed
- RH8107-001 — A `<returns>` element on a `void` member is reported — changed
- RH8107-006 — The fix removes the element and only the lines it owns — changed
- RH8108-001 — An undocumented type parameter is reported — changed
- RH8108-002 — The diagnostic is on the type parameter name — changed
- RH8111-001 — A `<typeparam>` element without text is reported — changed
- RH8201-001 — A documented member that inherits its documentation is reported — changed
- RH8201-004 — The diagnostic covers the documentation comment — changed
- RH8201-005 — The fix replaces the comment with `<inheritdoc/>` — changed
- RH8202-001 — A `<value>` element is reported — changed
- RH8202-003 — The fix removes the element — changed
- RH8203-001 — `<inheritdoc>` on a declaration that inherits nothing is reported — changed
- RH8203-002 — The diagnostic is on the element or on the declaration's name — changed
- RH8203-004 — A part of a partial member gets the verdict of a declaration in one part — changed
- RH8204-001 — A `<placeholder>` element is reported — changed
- RH8305-001 — A summary on fewer than three lines is reported — changed
- RH8305-002 — Other summaries are not reported — changed
- RH8306-001 — The summary of a property or indexer is checked — changed
- RH8309-001 — An element out of the prescribed order is reported — changed
- RH8309-003 — One diagnostic per declaration, on the first element out of order — changed
- RH8309-007 — The fix is withheld for a later documentation comment — changed
- RH8309-008 — A comment that documents nothing is not reported — changed
- SHARED-DIAG-004 — A partial declaration is one declaration — changed
- SHARED-DOC-001 — Every declaration of the rule's element kind is checked — changed
- SHARED-DOC-002 — Private and non-private groups — changed
- SHARED-DOC-004 — The documentation comments of a declaration precede it — changed
- SHARED-DOC-005 — A top-level `<summary>` or `<inheritdoc>` documents the element — changed
- SHARED-DOC-006 — A later documentation comment counts too — changed
- SHARED-DOC-007 — An included documentation file counts — changed
- SHARED-DOC-011 — Parameters are checked only on documentation without `<inheritdoc>` — changed
- SHARED-DOC-012 — A parameter is documented by a top-level element with its name — changed
- SHARED-DOC-013 — Merged extension declarations share their documentation — changed
- SHARED-DOC-015 — Parameter descriptions follow the order of the parameters — changed
- SHARED-DOC-016 — A parameter description names its parameter — changed
- SHARED-DOC-017 — An end tag with another name is no end tag of its own — changed
- SHARED-DOC-018 — A removed element takes only the lines it owns — changed
- SHARED-DOC-020 — Documentation elements are checked on every declaration that can be documented — changed
- SHARED-DOC-022 — A part of a partial member is judged by its own documentation — changed
- SHARED-DOC-023 — Documentation tags are matched exactly — added
- SHARED-DOC-024 — Malformed XML documents nothing — added
- SHARED-DOC-025 — A partial type has one documentation and one report — added
- SHARED-DOC-026 — The elements of every documentation comment are checked — added
- SHARED-DOC-027 — Removing an element does not turn a remark into documentation — added

The `-001` requirements of RH8001 to RH8029, RH8032 to RH8036, and RH8101 change their output through the shared requirements, without a change to their text.

What the amendment decides, for the test implementer and the implementer:

- **SHARED-DOC-025.** Only hand-written parts document a type. A part is generated when its file is, or when it is marked with `[GeneratedCode]` itself; it changes neither whether nor where the type is reported, malformed XML included, but its modifiers count for the group. With a malformed hand-written part, all diagnostics stand on the first such part, and RH8108 reports every type parameter there. RH8101 on a primary constructor is not covered: pin nothing new.
- **SHARED-DOC-023 and RH8204-001.** `placeholder` keeps matching in any letter case, with any prefix, and in any namespace. The exact comparison holds for nested elements too, also when an element around them carries the `xmlns`.
- **SHARED-DOC-024.** For RH8203, only an `<inheritdoc>` in the first documentation comment is covered when the XML is malformed. One in a later comment stays unspecified; today it is not reported.
- **SHARED-DOC-027.** The fix is withheld when removing all elements the rule reports would change which other comments document the declaration. `/** */` and an empty `///` line that stay behind keep the fix offered; `/***/` does not count as documentation.
- **RH8309-003.** At most one report per declaration, across its comments; each part of a partial declaration counts alone.

Rule pages: RH8001 to RH8010, RH8035, RH8036, RH8108, and RH8031 as in 6648753; `general-notes.md` gains the section of answer 8 of batch 2, behind *Generated code*. No diagnostic or code-fix text changes.

## Examples for the tests

- Every example of SHARED-DOC-023 to SHARED-DOC-027. SHARED-DOC-025 has one example with a generated second file and one with `[GeneratedCode]`.
- The new or changed examples of SHARED-DOC-002, -004, -007, -011, -017, -022, RH8030-001, RH8031-001, RH8105-001, RH8107-001, RH8201-001, RH8203-001, RH8204-001, RH8305-002, RH8306-001, RH8309-001, RH8309-003, RH8309-007, and RH8309-008.
- The inputs of the change doc show the same boundaries, one group per entry. Entry 9 (merged extension blocks, one malformed) has rows for RH8032 and RH8033 that no spec example shows; entry 8 has the included file for RH8031.

Existing tests whose expectation changes, a list by name that is not complete:

- `VerifyNoDiagnosticForClassWithMalformedAmpersandInDocumentation` and `VerifyNoDiagnosticForClassWithUnclosedTagInDocumentation` (RH8001);
- `VerifyNoDiagnosticForEnumMemberWithMalformedAmpersandInDocumentation` (RH8013);
- `VerifyElementsOfFirstCommentNextToMalformedXmlCountForTheirOwnPart` and the tests of the SHARED-DOC-022 examples (`PartialMemberOpenDocumentationTests`);
- `VerifyUndocumentedPartWithoutAccessibilityOfPublicPartialClassIsReported` (RH8002);
- `VerifyNoCodeFixForReturnsElementClosedByEndTagDifferingOnlyInCase` (RH8107).

To check: `VerifyDiagnosticForMissingTypeParameterDocumentationOnPartialType` (RH8108) and `VerifyPartsOfPartialTypeShareTheirDocumentation`. The union tests with a parameter element in another letter case (RH8035, RH8036, RH8108) must stay green.

## Examples checked

- The 35 C# examples that differ from `origin/main` and all 19 C# blocks of the change doc: `scripts/compile-fixture.sh` compiles all 54, each file on its own.
- Both sets under `scripts/apply-fix.sh --diagnostics-only` on today's code, for RH8001 to RH8004, RH8020 to RH8022, RH8026, RH8030 to RH8033, RH8035, RH8101 to RH8111, RH8201 to RH8205, RH8305, RH8306, and RH8309. The spec examples differ from their marked spans only where this change means them to. For the change doc I read the output of entries 2, 3, 4, and 7, which this amendment touches, against *Before*; it matches.
- Generated parts: the script analyzes generated files and runs one file at a time, so I built a project with a generated and hand-written files with the 5.13.0 compiler and today's analyzer. It shows RH8001 on `None`, nothing on `Remarks` and `List`, RH8002 on `Inner`, and, for `[GeneratedCode]`, RH8001 on the marked part of `Settings` and on the unmarked part of `Context`. These are the *Before* values of entry 3.
- Fixes on today's code: RH8107 and RH8202 leave `/** */`, `/***/`, or `///` as SHARED-DOC-027 states; RH8204 unwraps `<PlaceHolder>`, `<x:placeholder>`, and `<placeholder xmlns>`. A documentation build shows that `/***/` publishes the comment above `// Note` and takes away a summary in front of it, and that `/** */` and an empty `///` do neither.
- Not run: the *After* results, which are not built; and `<include>`, which `apply-fix.sh` does not resolve. That RH8031 reads no included file today comes from its previous coverage sentence, so a test with the file has to confirm it.
- `scripts/test.sh --project architecture`: 367 of 368 pass. `EveryRequirementOfAnEnforcedSpecIsCovered` fails for SHARED-DOC-023 to SHARED-DOC-027, which have no test yet. One later rewording of a sentence in SHARED-DOC-027 changed no ID or reference.

## Output questions

_None._

## Internal choices

1. A part marked with `[GeneratedCode]` counts as a generated part. Batch 2 showed only a generated file, but SHARED-DIAG-001 names both as generated code, and the answer says that only hand-written parts document the type. Output: `Settings` in entry 3 loses its report on the marked part, `Context` keeps its report. Alternative: treat the whole type as generated, as SHARED-DOC-022 does for members; `Context` would lose its report. Worth a line under `Review notes`.
2. Malformed XML in a generated part changes nothing, by the reason of the same answer. Alternative: the type counts as undocumented, with a report on a part that is correct.
3. SHARED-DOC-027 also withholds the fix when it would leave `/***/` between two documentation comments, because the summary in front of it would be lost. Same rare class and policy as decision 7. Alternative: only the case of decision 7.
4. Corrected after the commit of this handover (decision 12): the pages of RH8001 to RH8010, RH8035, RH8036, and RH8108 now say that the documentation has to stand on a hand-written part and that documentation in generated code does not count. Still open for the lead: entry 3 of the change doc quotes the earlier paragraph ("can be on any part") and says of the RH8108 page only that one part with the tag is enough; the correction was limited to the pages and this file.
5. A summary on a merged extension block in a generated file counts for RH8031, because answer 7 names RH8001 to RH8010, RH8035, RH8036, and RH8108 only, and answer 3 says that another merged block counts.

For the lead: `squad/deferred/documentation-element-in-second-comment-unreported.md` is answered by batch 2, answer 1 (03, *Internal choices* 7). I left the file, because the lead writes the register.

## Follow-up candidates

- RH8203 reports a partial type twice when one part has a summary and another `<inheritdoc/>`: on the name and on the element. Input: `/// <summary>H</summary> public partial class H<T> { }` and `/// <inheritdoc/> public partial class H<T> { }`. It damages no user code; no corpus hit (03). One report on the element would match answer 3A. The build above adds a more common form: with `<inheritdoc/>` only in a generated part, RH8203 reports the name of the hand-written part, for example of a documented class without a base list. No corpus hit is known for it.
- RH8203 on `<inheritdoc/>` of a partial type whose base list is on another part (01-spec-author.md). It damages no user code; no corpus hit (03).
