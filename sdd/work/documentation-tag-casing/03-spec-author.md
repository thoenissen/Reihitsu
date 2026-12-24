Role: spec author
Commit: 4016022b41bb6fecd87afd7efed0cc4957d0b132
Verdict: spec written

Follow-up on 01-spec-author.md with the maintainer's answers to batch 1 (1A, 2A, 3A, 4B, 5A, 6A, 7A), decisions 2 and 3 of 00-lead.md, and the RH8205-004 boundary of 02-skeptic.md. The change doc is `Accepted`.

## Changed requirements

- RH8205-001 — A known tag in another casing is reported — changed: `a`, `b`, `br`, `i`, `u` are known tags (4B); the reason and the non-goal about HTML tags are gone (decision 3)
- RH8205-004 — Tags that do not belong together are not reported — changed: an element with a start tag inside an element of the same name, ignoring case, that no end tag of that name closes is not reported (2A), stated by its cause, with examples on both sides
- RH8205-005 — The content of `<code>` and `<c>` is not reported — clarified: an outer tag that is never closed counts (3A), with examples
- RH8205-006 — One diagnostic per element, on the name — clarified: the diagnostic reports every wrong tag of the element and is located on one (decision 2); SHARED-FIX-003 added to `Uses`
- RH8205-002, -003, -007, -008 — unchanged; answers 1A, 6A, and 7A confirm the draft

Other files: `sdd/changes/2026-12/documentation-tag-casing.md` (output changes, one decision per answer, alternatives, status) and `documentation/rules/RH8205.md` (`<BR/>` named as an example). The package README row, the spec index, and the ID ledger needed no change.

Still the implementer's: the resource entries, the `.editorconfig` row, and the rule page's entry in `Reihitsu.sln`.

## Examples for the tests

RH8205-001 to RH8205-008, all of them, and the matrix and candidate inputs of 02-skeptic.md, whose open cells answers 2A, 3A, and 4B now decide.

## Examples checked

- All 26 C# blocks of the spec, the change doc, and the rule page: `scripts/compile-fixture.sh` — 26 compiled, 0 with errors.
- `scripts/apply-fix.sh RH8205` cannot run yet: no analyzer reports the ID. A throwaway program outside the repository applied the requirements with the SDK's Roslyn (11.0.101): in all 24 blocks of the spec and the change doc, the reported spans equal the marked ones; the fix result equals the *after* block of RH8205-008, of the five pairs of the change doc, and of the rule page. The program is this role's own reading of the requirements, not evidence about the implementation.
- `scripts/test.sh --project architecture`: 365 passed, 3 failed — `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`. All three fail only because the rule and its tests do not exist yet.
- That the casing also breaks `<BR/>`, `<B>`, and the like in quick info rests on the skeptic's run; it was not repeated.

## Output questions

_None._

## Internal choices

- RH8205-004 applies the same-name condition only to an element with a start tag. An empty element inside an unclosed element of the same name is reported: `See` in `<remarks>One <see cref="C"> and <See cref="C"/></remarks>`. The wording in 02-skeptic.md, "an element is not judged", would leave it out. Answer 2A decides the case by its reason: which start tag the end tag belongs to is undecidable, and an empty element claims no end tag. The lead records it as a case that follows answer 2.
- RH8205-004 counts an unclosed element of the same name at any depth, not only the nearest one, and compares names with their prefix.

## Follow-up candidates

_None._
