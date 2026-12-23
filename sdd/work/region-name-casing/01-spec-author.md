Role: spec author
Commit: e42cbe8
Verdict: change doc written

The change doc is `sdd/changes/2026-12/region-name-casing.md` (`Draft`); the spec diff is written with it.

## Changed requirements

- FMT-REGION-001 — Region descriptions start with an upper-case letter — retired
- FMT-REGION-008 — A region description is kept as written — added
- FMT-REGION-002 — `#endregion` repeats the region description — changed
- FMT-REGION-003, -004, -005, -006, -007 — references, `Why:`, or examples changed; -006 now applies only FMT-REGION-002, -007 already covers excluded branches itself
- FMT-TAB-002, FMT-INDENT-010, FMT-PIPE-028 — stale examples and wording updated
- SHARED-REGGROUP-007 — A region name the grouping rules prescribe — added
- SHARED-REGGROUP-002 — A region name matches the type's simple name — clarified: the carve-out for lower-case names is gone; the code already matches them ordinally
- RH7302-006, RH7306-005, RH7307-003 — A region name that another rule prescribes is not reported — added
- RH7302-001, RH7306-001, RH7307-001 — changed (except a prescribed name)
- RH7302-004 and -005 are unchanged, although the issue lists -004: the fix writes what it wrote before.
- Text only: the non-goal of RH7301 on how the formatter writes the comment, and `sdd/formatter-architecture.md` (region phase row, non-destructive paragraph).

## Examples for the tests

FMT-REGION-002, -003, -005, -006, -007, -008; FMT-TAB-002; FMT-INDENT-010; SHARED-REGGROUP-002 (the `myBase` example), SHARED-REGGROUP-007, RH7302-006, RH7306-005, RH7307-003.

`Reihitsu.ArchitectureTests` fails until the tests follow, in two tests only: `EveryRequirementOfAnEnforcedSpecIsCovered` (the five added IDs) and `EveryRequirementReferenceNamesAnActiveRequirement` (nine `[Requirement("FMT-REGION-001")]` tags in `RegionFormattingRequirementTests`, `RegionFormattingTests`, `RegionLineFormTests`, `RegionFormattingPhaseTests`, and `RegionNamingRewriterTests`). The other 365 pass.

For the implementer: a new type that implements SHARED-REGGROUP-007 becomes a code owner of `shared/member-region-grouping.md`, in its header and in `sdd/specs/README.md`. The comments of `RegionNamingRewriter` still name the capitalization and FMT-REGION-001.

## Examples checked

Fixtures outside the repository, one file per block. `scripts/compile-fixture.sh` on all 44 (blocks whose placeholder characters stand for whitespace left out): all compile. `scripts/apply-fix.sh --diagnostics-only` on `main`'s code reported no `parse-error`.

- SHARED-REGGROUP-002 — RH7401 and RH7409 report exactly the marked spans, `myBase`/`MyBase` included; already true today.
- SHARED-REGGROUP-007, RH7302-006, RH7306-005, RH7307-003 — every marked span is reported today at that place; the unmarked regions are also reported today, which is the change to build.
- FMT-REGION-002, -003, -005, -006, -007, -008, FMT-TAB-002, FMT-INDENT-010 — `scripts/format.sh --force`, twice: the second run changes nothing, and each result equals the example's output apart from the first letter of the region name, which is the change to build, and the final line break of the fixture file. The FMT-REGION-007 blocks that show whitespace by a placeholder were not run; their text is not changed.
- FMT-REGION-006 `Why:` — RH7301 does report a mismatched `#endregion` in an excluded branch (run).
- FMT-PIPE-028's tab example — not run; its changed sentence follows from FMT-REGION-007 and FMT-REGION-008.

## Output questions

The visible changes 1 and 2 of the change doc, and 4 (RH7306, RH7307), are the maintainer's recorded decision: prescribed names are ignored by RH7302 "and any other region-naming rule", and the formatter keeps the casing. Change 3 follows from the same words, which judge the name; it is listed so the lead can show it next to question 1 as the other side of the boundary. The spec holds the recommended option of each question.

**1 · RH7302 · #region description should start with an uppercase letter — region and override in a branch the build does not compile**

Input:
```csharp
class myBase
{
    public virtual void M()
    {
    }
}

class C : myBase
{
#if false
    #region myBase

    public override void M()
    {
    }

    #endregion
#endif
}
```

Before (`main`): RH7302 reports `#region myBase`; the fix writes `#region MyBase`.

After, A (recommended): as before. In a build that compiles the branch, the region is not reported.

After, B: not reported. In a branch the build does not compile, a region that carries the name of any base type or interface of the type is ignored.

Neighbour, the same under A and B: when `C` also overrides a member of `myBase` in code the build compiles, the region in the excluded branch is not reported.

Why A: a rule judges code as the current build compiles it, and there no member asks for the name. The cost of A: in a project that compiles the branch only for some target frameworks, the other targets still report the region, and applying the fix makes RH7401 report the member where the branch is compiled.

Touches SHARED-REGGROUP-007, SHARED-DIAG-008, RH7302-001. Under B, SHARED-REGGROUP-007's last sentence on excluded branches and its second example change.

**2 · RH7302 · #region description should start with an uppercase letter — the rule page**

Input: `documentation/rules/RH7302.md`, section *Description*.

Before (`main`): "This rule checks that the description text following a `#region` directive starts with an uppercase letter. Consistent casing in region descriptions improves readability and maintains a professional code style."

After, A (recommended): unchanged.

After, B: the section gains the sentence "A region named after a base type or an interface, as RH7401–RH7404 and RH7409–RH7412 ask for, keeps the exact name of that type and is not reported."

Why A: rule pages describe the normal case, and types whose names start with a lower-case letter are an exception. The issue's text asks for B.

## Internal choices

- FMT-REGION-001 is retired and FMT-REGION-008 added, instead of turning FMT-REGION-001 into its opposite under the same ID.
- The prescribed name is one shared requirement in `shared/member-region-grouping.md`; the alternative, one definition per rule, would be stated three times.
- The severity of the grouping rules does not count; the alternative makes one rule's verdict depend on another rule's configuration.
- "The type" of a directive is the innermost declaration whose braces enclose it, as SHARED-TYPEREGION-006 assigns regions, so a region inside an enum nested in `C` is not excepted by `C`'s overrides.
- The pages of RH7306 and RH7307 stay unchanged: the exception is a corner case.

## Follow-up candidates

**RH7308 · Standard regions should contain only their matching member kind — a base type named like a member kind.** RH7308 judges members, not region names, so it is outside the decision on region-naming rules. It does not damage user code; `no corpus hit` (searched `src/` and `thoenissen/Scruffy` for types named like a member kind). Touches RH7308-002, SHARED-REGGROUP-002.

Input:
```csharp
class Fields
{
    public virtual void M()
    {
    }
}

class C : Fields
{
    #region Fields

    public override void M()
    {
    }

    #endregion // Fields
}
```

Before (`main`): RH7308 reports `M` ("The standard region 'Fields' should contain only field declarations."); RH7401 reports `M` when it lies in any other region.

After, A (recommended): a region whose name a member of the type prescribes is not a standard region, so nothing is reported.

After, B: as before.

Why A: no region name satisfies both rules.
