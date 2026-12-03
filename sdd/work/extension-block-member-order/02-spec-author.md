Role: spec author
Commit: 4cf1544
Verdict: spec written

The draft follows the maintainer's answers 1A, 2A and 3A and decision 1, as `00-lead.md` records them. The answers are in the change doc's `Decisions`. Change doc: `sdd/changes/2026-12/extension-block-member-order.md`, `Status: Draft`.

## Changed requirements

- RH7103-010 — The members of an extension block are compared with each other — added
- RH7110-006 — The members of an extension block are compared with each other — added
- RH7103-001 — now points to RH7103-010 for extension blocks — changed
- RH7103-004 — region scope "of the type or extension block" — changed
- RH7110-001 — covers extension blocks (RH7110-006), and its default-accessibility list names the extension block — changed
- RH7110-003 — region scope "of the type or of the extension block (SHARED-ORDER-004)" — changed
- SHARED-ORDACC-002 — `private` is the default also for a member declared directly in an extension block; one new example (RH7110) — changed
- SHARED-ORDACC-005 — one sentence: the block's members are compared only with each other (RH7103-010, RH7110-006). What the requirement decides about the block itself is unchanged — clarified
- SHARED-ORDER-004 — also covers a rule that orders an extension block's members, and states the top-level regions of an extension block; one new example — changed
- Non-goals of RH7103 and RH7110: no comparison between a block and its containing type, or between two blocks.
- Ledger: RH7103-010 and RH7110-006 inserted in sorted order.
- Spec header `Uses` rows: SHARED-ORDACC gains RH7103-010 and RH7110-006. Every other ID the edits reference was already listed.
- Rule pages `documentation/rules/RH7103.md` and `RH7110.md`: the default-accessibility sentence names the extension block, and one sentence says the members inside a block are compared with each other and with nothing else. Updated because what is reported changes in the normal case.
- No code owner changes, and `sdd/specs/README.md` is unchanged.
- No resource texts change.
- No formatter output changes. No other code fix formats a block differently; the RH7103 fix moves a block member as SHARED-ORDER-001/002 state.

## Examples for the tests

RH7103-010 (three examples), RH7110-006 (two examples), SHARED-ORDACC-002 (the new extension-block example), SHARED-ORDER-004 (the new extension-block regions example).

`scripts/test.sh --project architecture` fails only on `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, naming RH7103-010 and RH7110-006. That is expected until their tests exist. The other 281 tests pass, the spec-structure and `Uses` checks included.

Existing tests stay valid. The extension-block cases in `RH7103StaticElementsMustAppearBeforeInstanceElementsDefaultAccessibilityTests` and `RH7110MembersMustBeOrderedByAccessibilityDefaultAccessibilityTests` each hold blocks with a single member, so the new requirements report nothing new there.

## Examples checked

Fixtures are in `/tmp/ebmo2/`, outside the repository. Each was run with `scripts/compile-fixture.sh`. The rules are not built yet, so `apply-fix.sh RH7103` shows `no-diagnostic` on every input, which is today's output. Each fix output was checked on the class form of its input, where RH7103 already runs.

- RH7103-010, example 1 (`in/rh7103-010-a.cs`, `out/rh7103-010-a.cs`): both compile. The class form (`cls/a.cs`) is fixed in 1 iteration into exactly the layout of the example's output.
- RH7103-010, example 2 (`in/rh7103-010-b.cs`, `out/rh7103-010-b.cs`): both compile. The class form (`cls/b.cs`) is fixed by Fix All in 2 iterations into exactly that order and layout.
- RH7103-010, example 3 (`in/rh7103-010-c.cs`): compiles; no-diagnostic today.
- RH7110-006, examples 1 and 2 (`in/rh7110-006-a.cs`, `in/rh7110-006-b.cs`): both compile. RH7110 has no fix, so `apply-fix.sh` cannot run it.
- SHARED-ORDACC-002, new example (`in/ordacc-002-block.cs`): compiles.
- SHARED-ORDER-004, new example (`in/order-004-block.cs`): compiles; RH7103 no-diagnostic today.
- Default accessibility in a block: `/tmp/ebmo/defacc/01.cs` gives CS1061 when called from another class, so the member is private (01-spec-author.md).

## Output questions

_None new._

One point needs the lead's judgment. The region scope inside a block (SHARED-ORDER-004; change doc entry 5) was not shown in batch 1. I wrote it as part of answers 1A and 2A, "as in a class", because a class is checked one top-level region at a time. If the lead reads it as not covered, it is one question:
- Input: change doc entry 5.
- A (as drafted): not reported.
- B: regions inside a block are ignored, and RH7110 reports `Zero` and `Thrice`.

## Internal choices

- I put the block's top-level regions in SHARED-ORDER-004, not in SHARED-TYPEREGION-006. TYPEREGION-006 is shared by the region rules (RH7305, RH7311, …). Adding blocks there would widen those rules, which this run does not ask for.
- I put the block's default `private` in SHARED-ORDACC-002, as recommended in 01-spec-author.md, not in each rule's spec.
- I wrote new requirements RH7103-010 and RH7110-006 and only pointed to them from RH7103-001 and RH7110-001. The alternative was to widen 001's normative sentence, which would mix the block boundary into the type rule.

## Follow-up candidates

_None._
