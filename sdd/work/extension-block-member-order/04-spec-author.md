Role: spec author
Commit: b8d5002
Verdict: spec written

This is an amendment. It carries the batch 2 answer (question 4, **A**) and decisions 2 and 3 of `00-lead.md` into the spec and the change doc. The change doc `sdd/changes/2026-12/extension-block-member-order.md` is now `Status: Accepted`. I did not touch decision 4, the doc comment of `RegionDirectiveUtilities.GetOwningTypeDeclaration`: it belongs to the cleaner. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- SHARED-ORDER-004 — A region boundary is not crossed — changed:
  - The block's top-level regions are now defined by reference: "the ones SHARED-TYPEREGION-006 states for a type declaration, with the block in place of the type". This replaces the restated rule (decision 2).
  - A region whose directives lie between a block's members belongs to the block, not to the containing type. For an ordering rule, the containing type's top-level regions are the ones SHARED-TYPEREGION-006 gives as if the block held no region directive (decision 3). That is what `GetTypeRegions`/`GetOwningTypeDeclaration` compute today.
  - `Why:` gains one clause on that point.
  - New example: a region of the containing type around the whole block does not divide the block's members (RH7103 reported and fixed). This is the other side of the question 4 boundary, which the maintainer was shown as "same under A and B".
  - SHARED-TYPEREGION-006 is not widened.
- Change doc:
  - `Decisions`: the region entry now records question 4, answer A, together with the reference-not-restatement choice.
  - `What` and `Why`: updated to match.
  - New visible-output entry 6: the class region around the block. The rule pages entry is renumbered to 7.
  - `Alternatives considered`: three entries added — ignoring the regions inside a block (answer B), restating the region rule, and widening SHARED-TYPEREGION-006.
- No requirement IDs added, no `Uses` rows, code owners, rule pages, or resource texts changed.

## Examples for the tests

Unchanged from 02-spec-author.md: RH7103-010 (three), RH7110-006 (two), SHARED-ORDACC-002 (block example), SHARED-ORDER-004 (two-regions block example). New: SHARED-ORDER-004's region-around-the-block example, which is the skeptic's candidate row 6.

## Examples checked

- SHARED-ORDER-004, region around the block (`/tmp/ebmo4/in/order-004-wrap.cs`, `/tmp/ebmo4/out/order-004-wrap.cs`):
  - `scripts/compile-fixture.sh`: both compile.
  - `scripts/apply-fix.sh RH7103`: no-diagnostic on the input today (LF and CRLF), as expected before the build.
  - Class form (`/tmp/ebmo4/cls/wrap.cs`, a `#region` in `E` around a nested class with the same two members): `fixed (1 action(s), 1 iteration(s))` under LF and CRLF, into exactly the layout of the example's output.
- `scripts/test.sh --project architecture`: 281 passed. Only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, naming RH7103-010 and RH7110-006, as before, until their tests exist.

## Output questions

_None._

## Internal choices

- I added the region-around-the-block example to SHARED-ORDER-004 and as change-doc entry 6, rather than leaving it only in the skeptic's handover. It is the other side of the boundary that question 4 settled (FC-002), and the maintainer saw it in the question.
- I wrote decision 3 as two clauses in one sentence: the region belongs to the block, and the containing type's regions are computed as if the block held none. One clause alone would leave the containing type's region scope undefined, because SHARED-TYPEREGION-006's condition excludes a type with a region in a nested block. The alternative was to edit SHARED-TYPEREGION-006, which decision 2 rules out.

## Follow-up candidates

_None new._ The two in `00-lead.md` stand. Follow-up 2, the region-rule side of SHARED-TYPEREGION-006, stays open: this amendment closes only the ordering-rule side.
