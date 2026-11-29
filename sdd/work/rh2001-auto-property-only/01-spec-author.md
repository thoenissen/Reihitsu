Role: spec author
Commit: e624ec4
Verdict: change doc written

Change doc: `sdd/changes/2026-11/rh2001-auto-property-only.md` (Status: Draft). Its visible output changes 1, 2, and 4 are covered by the maintainer's answers to thoenissen/Reihitsu#1251 Q4 and Q5, recorded in its `Decisions` section; change 3 is "unchanged". Rule page `documentation/rules/RH2001.md` updated (Description only): the `field` case changes what is reported in the normal C# 14 case, and the issue's *Done when* asks the page to state both exemptions.

The prompt carried no intended fix or verdict to ignore.

## Changed requirements

- RH2001-001 — A private auto-implemented property is reported — changed: coverage sentence says "attribute list" and points to RH2001-013 and RH2001-002; the spec's summary line names both kinds of reported property.
- RH2001-002 — Other properties are not reported — changed: an attribute list anywhere on the declaration exempts the property, on the property with no target, `property:`, or `field:`, and on an accessor with no target, `method:`, `return:`, or `param:`; new example block.
- RH2001-013 — A property whose accessors only read and write `field` is reported — added (placed after RH2001-002).
- RH2001-014 — The fix is withheld for a property with an accessor body — added (placed after RH2001-005); clarification of today's behavior.

Ledger: `RH2001-013`, `RH2001-014` inserted. No `Uses` row or code owner changed.

## Examples for the tests

- RH2001-002: the new block "an attribute list on the backing field and on an accessor" (five properties, not reported). The existing `[Obsolete]` block stays.
- RH2001-013: the positive block (Other, Plain, Mixed, Blocks, Name — reported) and the negative block (Value, Text, Ignored, Guarded, Shared — not reported).
- RH2001-014: Value with `set => field = value;` and Plain `=> field` — reported, no code fix.

All of these need C# 14 (`field`). The existing test at `RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests.cs` line ~1631 sets `LanguageVersion.Preview`; `AnalyzerTestsBase` has `VerifyNoCodeFixIsOffered(source, LanguageVersion)` and `CreateLanguageVersionTransform`.

## Examples checked

Fixtures in the scratchpad, one file per example (positive RH2001-013 split into one property per file):

- RH2001-002 attribute block — `compile-fixture.sh`: compiles; `apply-fix.sh RH2001`: `no-fix-offered` (reported today, as the change doc's "before" states; "after" not built).
- RH2001-013 positive (Other, Plain, Mixed, Blocks, Name, each alone) — compiles; `no-fix-offered` each, which matches the requirement (reported, fix withheld under RH2001-014).
- RH2001-013 negative block — compiles; `no-fix-offered` today (reported), "after" not built.
- RH2001-014 block — compiles; `no-fix-offered`, matches.
- Change-doc entries 1 and 2 "before" — Ignored, Value, Text (`[param: DisallowNull]`), Covered, each alone: compile; `no-fix-offered` each, so each is reported today without a fix.

`compile-fixture.sh` compiles against .NET 11; `NotNull`, `DisallowNull`, `ExcludeFromCodeCoverage`, and `NonSerialized` also exist in the .NET 9 reference assemblies the tests use.

`scripts/test.sh --project architecture`: 280 passed, 1 failed — `RequirementCoverageTests`: RH2001-013 and RH2001-014 have no covering test yet (expected; the test implementer adds them). No other spec-structure failure.

## Output questions

### Q1 — `field` or `value` in parentheses or behind `!` in an accessor

RH2001-013 leaves these unspecified through its coverage sentence; the tests do not need the answer, so the run is not blocked.

Input:

```csharp
class C
{
    private int Wrapped { get => (field); set => field = (value); }

    private string Forgiven { get => field!; set => field = value; } = "";
}
```

Real output: both reported, no code fix (the analyzer decides by backing field today).

Why it is in question: the maintainer's principle says "replaceable without losing logic". Parentheses lose nothing, and `!` changes only nullable analysis, yet neither is what an auto-implemented accessor writes. Touches RH2001-013.

- Reading A, exact forms (recommended): only the forms RH2001-013 names count as no logic. Neither property is reported:

  ```csharp
  private int Wrapped { get => (field); set => field = (value); }
  private string Forgiven { get => field!; set => field = value; } = "";
  ```

- Reading B, see through parentheses and `!` (as SHARED-DIAG-005 does for values): both reported, no code fix:

  ```csharp
  private int {|RH2001:Wrapped|} { get => (field); set => field = (value); }
  private string {|RH2001:Forgiven|} { get => field!; set => field = value; } = "";
  ```

Recommendation: A. It is one exact syntactic check, nobody writes these shapes on purpose, and leaving a rare shape unreported costs nothing. SHARED-DIAG-005 is not referenced wholesale because its `throw`-branch clause would make `get => ok ? field : throw …`, a guard, count as no logic.

## Internal choices

- The two decisions go into new requirements (RH2001-013 for `field` properties, both sides of "adds no logic" in one requirement per FC-002) and a broadened RH2001-002 for attributes, instead of rewriting RH2001-001. Alternative: one rewritten RH2001-001. This choice keeps the existing `[Requirement("RH2001-001")]` and `("RH2001-002")` tags valid.
- An accessor without a body next to one with logic (`{ get; set { } }`) is decided by RH2001-013 (not reported), not by RH2001-002, because the property has a backing field.
- "No logic" is decided by syntax of the accessor body. A comment in the body is not logic. A conditional directive in a body follows SHARED-DIAG-008 (judged as the build compiles it); nothing new is written for it.
- The fix stays withheld for every property with an expression body or accessor body (RH2001-014), so nothing changes there. Alternative: build a fix that turns trivial `field` accessors into a field; rejected as a rare shape (policy, *Code-fix coverage*).
- Rule page: the Description changes; "How to fix it" does not (withheld fixes stay off the page).

## Follow-up candidates

### A `partial` private property

RH2001-013 says "It does not decide a `partial` property". The run's issue does not name it.

Input:

```csharp
partial class C
{
    private partial int P { get; set; }

    private partial int P { get => field; set => field = value; }
}
```

Real output (`apply-fix.sh RH2001`, e624ec4): reported, no code fix.

Why it looks wrong: a partial property exists for its other part, often written for or by a source generator. A field cannot replace it without removing both parts, so it may not be "replaceable without losing logic". RH2001-001 and RH2001-013 do not cover it. Under SHARED-DIAG-012 the diagnostic would stand on one part.

- Reading A (recommended): never report a `partial` property. Output: not reported.
- Reading B: judge it by the implementing part's accessors under RH2001-013. Output: `private partial int {|RH2001:P|} { get; set; }` reported once, on the defining part (SHARED-DIAG-012), without a fix.
