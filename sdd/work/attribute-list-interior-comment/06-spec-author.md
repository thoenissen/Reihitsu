Role: spec author
Commit: b7f116e
Verdict: change doc written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This is the change-doc amendment of decision row 10 in `00-lead.md`, from items "A changed output that the change doc does not name: RH5111" and the `UnionDeclarationStructuralTests` bullet of `05-test-implementer.md`.

## Changed requirements

_None._ No spec statement contradicts the two outputs: RH5111-005 says only that a comment in an attribute list does not withhold the fix and shows no such list; FMT-STRUCT-028 says only that `[A /* c */, B]` stays one list, not where it is placed; FMT-BREAK-069 already states that a list the split leaves whole is placed like every other.

Change doc `sdd/changes/2026-12/attribute-list-interior-comment.md` (stays `Accepted`):

- *What*, fixes that format a declaration: RH5111 added, as the fix that formats an enum member with its enum as context.
- *Visible output changes* 4: RH5111 added to the checked fixes, with an input / before / after block — `[System.Obsolete /* c */] A = 1,` becomes `[System.Obsolete /* c */]⏎A = 1,`.
- *Visible output changes* 6 (new): `[A /* c */, B] struct S;` and `[A /* c */, B] union U(int, string);` — the declaration now starts its own line behind the list; RH5507 reports each list before and nothing after; RH5508 reports each list before and after with no fix (SHARED-ATTR-019).

## Examples for the tests

None new; both examples are the existing tests `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.VerifyCommentInTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix` and `UnionDeclarationStructuralTests.UnionAttributeListWithACommentInsideStaysOneList`, already changed by 05.

## Examples checked

Not run: the prompt forbids a build, and an implementer works in the same tree. The inputs, the *before* outputs, and the *after* outputs are copied from those two tests: *before* is the expected output both tests asserted, passing, on `main` and at 6807c36 (05 reports both red on the unchanged tree only in the gap behind `]`); *after* is the expected output 05 wrote from FMT-BREAK-069. The RH5507 / RH5508 diagnostic statements of section 6 are derived from RH5507's spec example on a union, RH5508-001, and SHARED-ATTR-019/SHARED-ATTR-029, not from a run; the validator or auditor may confirm them with `scripts/apply-fix.sh --diagnostics-only RH5507` and `RH5508` on the section-6 input (C# 15, `A` and `B` declared as attribute classes).

## Output questions

_None._ Both outputs follow answer A, as row 10 records.

## Internal choices

- Added RH5111 to the *What* paragraph's list of formatter-based fixes as well as to section 4, so the change doc does not name it in one place and omit it in the other. Alternative: section 4 only.
- The struct/union case got its own section 6 rather than a line in section 2, because it shows the diagnostics of different rules (RH5507, RH5508). Alternative: a sentence under section 2.

## Follow-up candidates

_None._
