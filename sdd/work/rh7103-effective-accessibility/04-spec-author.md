Role: spec author
Commit: a6872c3
Verdict: spec written

This round carries the maintainer's second-batch answers (1A 2A 3B 4A 5A, `00-lead.md`, *Maintainer answers* 3) into the change doc and specs, and sets the change doc to `Status: Accepted`. My prompt restated the answers and the requested change. It carried no intended fix or verdict to set aside.

Files:
- `sdd/changes/2026-11/ordering-effective-accessibility.md`: `Status: Accepted`. *What* now lists four declarations without a default group. *Why* explains extension blocks, partial types, and moved fix targets. *Visible output changes* §4 adds the static explicit implementation that stays reported (1A); new §7 covers extension blocks and partial nested types (2A, 3B); new §8 covers the moved fix target for RH7102, RH7103, and RH7109 (4A); §9 is the rule pages (was §7). *Decisions* has one entry per second-batch answer. *Alternatives considered* adds 1B, 2B, 3A, and 3C.
- `sdd/specs/shared/ordering-accessibility.md`: SHARED-ORDACC-005 and SHARED-ORDACC-006 added. SHARED-ORDACC-002 now names them as exceptions, and the intro says they are excluded from every rule's comparison.
- `sdd/specs/analyzer/RH7103.md`: RH7103-003 references 005/006. RH7103-006 gains the moved-target example. `Uses` updated.
- `sdd/specs/analyzer/RH7110.md`: RH7110-001 references 005/006. `Uses` updated.
- `sdd/specs/requirement-ids.txt`: SHARED-ORDACC-005 and SHARED-ORDACC-006 added.
- Rule pages are unchanged in this round; see *Internal choices*.

## Changed requirements

- SHARED-ORDACC-002 — A member without a stated accessibility counts with its default accessibility — changed. The exception list adds extension blocks and `partial` type declarations, and says that a nested type without `partial` counts with its default.
- SHARED-ORDACC-004 — Explicit interface implementations form a group of their own — unchanged. Its static-after-instance example is now the decided behavior (1A), not a draft.
- SHARED-ORDACC-005 — An extension block is not compared — added (2A).
- SHARED-ORDACC-006 — A `partial` type declaration without a stated accessibility is not compared — added (3B), with examples on both sides: multi-part, single-part, and a non-partial type without a modifier.
- RH7103-003 — Only members of the same accessibility are compared — changed: it references SHARED-ORDACC-005 and SHARED-ORDACC-006.
- RH7103-006 — The fix moves the member in front of the first matching instance member — clarified: an example added, normative text unchanged (4A).
- RH7110-001 — A member after a member later in the accessibility order is reported — changed: it references SHARED-ORDACC-005 and SHARED-ORDACC-006.

## Examples for the tests

SHARED-ORDACC-004 (static explicit implementation after an instance one: reported), SHARED-ORDACC-005, SHARED-ORDACC-006 (all three examples), RH7103-006 (new example). Change doc §4 (second block), §7, and §8 for RH7102 and RH7109. The RH7102 and RH7109 variants have no spec example, so the test implementer derives them from §8. Existing tests may already pin the old behavior: an RH7103 test with an extension block or a modifier-less partial nested type, or a test with a moved fix target.

## Examples checked

Fixtures are in `/tmp/claude-0/-home-user-Reihitsu/21bbfe78-459d-5cfc-b969-a42ed5799fc0/scratchpad/s4/`. Every "before" was run on this branch, which has no production change.

- All C# blocks of the shared spec, RH7103, RH7110, and the change doc, markup stripped: `scripts/compile-fixture.sh` gives 69 fixtures, 68 compiled. The one failure is the existing RH7110-004 operator example (CS0558 ×2), which states that it does not compile.
- Change doc §8 / RH7103-006: `apply-fix.sh RH7103 t7103`. Before: `fixed`, `_b` moved in front of `_a`. Same input with `private` written on every member (`s7103`): moved in front of `_x`, as the after block shows.
- §8 RH7102 (`t7102`/`s7102`) and RH7109 (`t7109`/`s7109`): same pattern. Today the member moves in front of `_a`; with the modifiers written out, in front of `_x`.
- §7 extension block (`ext`): `apply-fix.sh RH7103` → `fixed` today, moving `Cache` in front of the block. The "after" (not reported) is not built yet.
- §7 / SHARED-ORDACC-006 single-part partial (`part`): `fixed` today, moving `S` in front of `N`. The "after" is not built yet.
- §7 / SHARED-ORDACC-006 other side, non-partial `class N` (`sim_np`, with `private` written on `N`): `fixed`, `S` moved in front of `N`.
- `scripts/test.sh --project architecture`: 280 of 281 pass. `EveryRequirementOfAnEnforcedSpecIsCovered` fails, as expected before tests exist, for RH7103-009, RH7110-005, and SHARED-ORDACC-001 to SHARED-ORDACC-006.

## Output questions

_None._ I found no further visible output change beyond those the answers decide. The newly listed ones are the RH7103 diagnostic lost on a modifier-less `partial` nested type after which a modifier-less static nested type follows (§7, which follows from 3B), and the new RH7103 diagnostic on a static nested type after a modifier-less non-partial nested type (§7, which follows from 1A). Both are in the change doc for the PR description.

## Internal choices

- **Rule pages unchanged in this round.** Extension blocks and partial types are corner cases and exceptions (spec-author role, step 4). The moved fix target does not change how the pages describe the fix. Alternative: add an exception sentence to the RH7103 and RH7110 pages.
- **SHARED-ORDACC-005 and SHARED-ORDACC-006 state "not compared" in the shared spec itself**, not per rule, because the answer holds the same for every rule. RH7103-003 and RH7110-001 only reference them. Alternative: an RH7103 and an RH7110 requirement each.
- **Skeptic's spec-structure note: SHARED-ORDACC keeps `Uses | RH7103-009, RH7110-005`.** Shared specs already list rule requirements under `Uses` (for example `shared/code-fixes.md` and `shared/ordering-move-safety.md`), and SHARED-ORDACC-003 needs the pointer to say where each rule decides the static constructor. Alternative: drop the references and have SHARED-ORDACC-003 point at no rule.
- **Change doc header: RH7103-006 not listed under *Affected requirements*.** It gained an example, but its normative text is unchanged.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
