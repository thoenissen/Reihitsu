Role: spec author
Commit: 29e0f55
Verdict: spec written

The draft follows the maintainer's answers 1A, 2A, and 3A (`00-lead.md`, *Maintainer answers* 2) and decision row 3 (the new shared spec). I found one new output question: my 01 handover wrongly said explicit interface implementations take part in no RH7103 comparison "as today". In fact RH7103 compares them today with every other member that has no modifier. The draft keeps today's behavior where the answer leaves room (question 1 below). The run can continue: only one example of SHARED-ORDACC-004 and one of RH7103-003 depend on the answer.

Files:
- `sdd/changes/2026-11/ordering-effective-accessibility.md` — change doc, `Status: Draft`.
- `sdd/specs/shared/ordering-accessibility.md` — new spec, prefix SHARED-ORDACC, no code owners (`—`; `OrderingDeclarationUtilities` already belongs to SHARED-ORDER).
- `sdd/specs/analyzer/RH7102.md`, `RH7103.md`, `RH7109.md`, `RH7110.md`.
- `sdd/specs/README.md` (index row), `sdd/specs/requirement-ids.txt` (6 IDs, sorted).
- `documentation/rules/RH7102.md`, `RH7103.md`, `RH7109.md`, `RH7110.md`.

## Changed requirements

- SHARED-ORDACC-001 — A stated accessibility decides the group — added. Restates the list the four rules each repeated. A `file` member is left unspecified by a coverage sentence; see *Internal choices*.
- SHARED-ORDACC-002 — A member without a stated accessibility counts with its default accessibility — added (answer 1A).
- SHARED-ORDACC-003 — A static constructor has no accessibility group — added (answer 2A).
- SHARED-ORDACC-004 — Explicit interface implementations form a group of their own — added (answer 3A; the reading is output question 1).
- RH7102-001 — A constant after a field of the same accessibility is reported — changed: it uses SHARED-ORDACC, with a new example for a class and an interface.
- RH7103-001 — A static member after a matching instance member is reported — changed: the group definition now names the static-constructor group.
- RH7103-003 — retitled from "Only members of the same written accessibility are compared" to "Only members of the same accessibility are compared" — changed: it uses SHARED-ORDACC, with new examples for fields without a modifier (Fix All result) and for explicit implementations.
- RH7103-009 — A static constructor is compared with every instance constructor — added (answer 2A).
- RH7109-001 — A readonly field after a field of the same group is reported — changed: it uses SHARED-ORDACC, with a new class example.
- RH7110-001 — A member after a member later in the accessibility order is reported — changed: members without a modifier now take part, with a new example for a class and an interface.
- RH7110-005 — Static constructors and explicit interface implementations are not compared — added (answers 2A and 3A).

Rule pages: all four say a member without a modifier counts with its default accessibility. RH7103 adds the static-constructor sentence, and RH7110 drops its "ignored" sentence. The change doc's *Visible output changes* section 7 lists these page changes.

## Examples for the tests

SHARED-ORDACC-001, SHARED-ORDACC-002, SHARED-ORDACC-003, SHARED-ORDACC-004, RH7102-001, RH7103-003, RH7103-009, RH7109-001, RH7110-001, RH7110-005.

## Examples checked

- Every C# block of the five specs and the change doc: I extracted them with the markup stripped and ran `scripts/compile-fixture.sh`. Result: 88 fixtures, 87 compile. The one failure is the existing RH7110-004 operator example, which states that it does not compile (CS0558 ×2).
- The change is not built yet. I checked the unchanged parts by running `scripts/apply-fix.sh` on each new example with the default modifier written out, which today's code already groups the same way. Results:
  - RH7102-001: class and interface. Both constants are moved in front of the field, as the after block shows.
  - RH7103-003, fields: Fix All gives `_b, _d, _a, _c`, matching the after block.
  - RH7103-003, explicit implementations, and SHARED-ORDACC-004 example 2: reported today, as written (the members have no modifier). The fix moves `J.S` in front of `I.M`.
  - SHARED-ORDACC-001: `B` is reported today, and the fix moves it in front of `A`.
  - SHARED-ORDACC-002 example 1, interface part: with `public void Run();`, `Create` is reported and moved in front of `Run`.
  - SHARED-ORDACC-004 example 1: no RH7103 diagnostic today.
  - RH7103-009: today, with every constructor written without a modifier, the static constructor is reported and moved in front of the first instance constructor, matching the after block's layout.
  - RH7109-001: `_id` is moved in front of `_count`.
- The location of `J.{|RH7103:S|}` (method identifier) is not verified by a tool. `apply-fix.sh` prints no locations.
- RH7110 examples, SHARED-ORDACC-003, and the partial-method example: compile only. `apply-fix.sh RH7110` stops because the rule has no fix provider, and `private partial void Log();` would need an implementation.
- `scripts/test.sh --project architecture`: the structure and consistency tests pass (26/26 on the focused re-run after I fixed RH7110's `Uses`). `EveryRequirementOfAnEnforcedSpecIsCovered` fails, as expected before tests exist, for RH7103-009, RH7110-005, and SHARED-ORDACC-001 to SHARED-ORDACC-004.

## Output questions

**1 · RH7103 Static elements must appear before instance elements — a static explicit implementation after an instance explicit implementation**

Answer 3A was given on my statement that explicit implementations take part in no comparison "as today". In fact, today RH7103 compares them with every member that has no modifier, explicit implementations included. Touches SHARED-ORDACC-004 and RH7103-003.

Input:
```csharp
interface I
{
    void M();
}

interface J
{
    static abstract void S();
}

class C : I, J
{
    void I.M()
    {
    }

    static void J.S()
    {
    }
}
```

Before (`main`): reported, and the fix moves `J.S` in front of `I.M`:
```csharp
class C : I, J
{
    void I.M()
    {
    }

    static void J.{|RH7103:S|}()
    {
    }
}
```

After, A (recommended; the draft): as before. Explicit implementations are compared with each other, and with no other member.

After, B: not reported. Explicit implementations are compared with nothing.

Why A: answer 3A keeps explicit implementations out of the accessibility comparison, and A changes nothing for code that has no member without a modifier besides them.

## Further visible output changes (from the answers, no question needed)

- **RH7103 loses a diagnostic.** A static member without a modifier after an explicit implementation (change doc, section 4) was reported until now and no longer is, under either reading of question 1, because the member is now private. Every such input has a member without a modifier in a class, which RH2004 reports.
- **The RH7102, RH7103, and RH7109 rule pages** gain the default-accessibility sentence, and the RH7103 page gains the static-constructor sentence. Both follow from answers 1A and 2A; only the RH7110 page change was asked explicitly.

## Internal choices

- **RH7103-003 drops `file` from its group list.** SHARED-ORDACC-001 leaves a member that carries `file` unspecified, because C# allows `file` only on top-level types, so such a member never compiles. Alternative: keep `file` as a group, which RH7110's order would then have to place.
- **The rule pages say "a class, struct, or record"**, leaving out record struct and union for brevity. The specs name all five.
- **The change doc is filed under `2026-11`.** Move it if the merge falls in December.
- **No requirement for destructors, operators, or extension blocks.** They are never compared in a way that changes output: at most one destructor per type, operators without `public` do not compile, and extension blocks are in no compared kind.

## Follow-up candidates

_None._
