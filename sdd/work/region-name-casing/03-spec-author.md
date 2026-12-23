Role: spec author
Commit: 1aa0b1e
Verdict: change doc written

The maintainer's five answers and decisions 3 to 6 are carried into `sdd/changes/2026-12/region-name-casing.md`, now `Accepted`, and into the specs. No question is open. This handover covers the difference to 01-spec-author.md; its FMT statements still hold.

## Changed requirements

- SHARED-REGGROUP-007 — A region name the grouping rules prescribe — changed: stated by its cause (a member RH7401–RH7404 or RH7409–RH7412 check); generated parts count; record-parameter properties, synthesized members, and operators do not; complete list of the rules that leave a prescribed name out
- SHARED-REGGROUP-008 — A region name in a branch the build excludes — added (RH7302, RH7306, RH7307 only)
- RH7302-006, RH7306-005, RH7307-003 — changed: also refer to SHARED-REGGROUP-008
- RH7308-004 — A region whose name another rule prescribes is not checked — added; RH7308-001 — changed (excepts it); second half of a non-goal reworded
- RH7311-004 — Two prescribed names that differ in casing are not compared — added; RH7311-001 — changed (excepts it)
- Text: `src/Reihitsu.Analyzer.Package/README.MD`, RH7302 row, *Formatter* ✔ to ❌. No rule page changes.

## Examples for the tests

SHARED-REGGROUP-007, SHARED-REGGROUP-008, RH7308-004, RH7311-004, in addition to the list in 01-spec-author.md. The generated-part example of SHARED-REGGROUP-007 needs two files, one of them generated. For RH7311-004, a third region with an unprescribed casing (`MYBASE`) next to `myBase` and `MyBase` is reported wherever it stands, or makes the later ones reported, because the comparison is pair by pair.

Facts for the tests and the implementation:

- `RH7302RegionsShouldStartWithAUpperCaseLetterFormatterTests` still exists, so `PackageReadmeFormatterColumnMatchesDiscoveredFormatterCoverage` is expected to fail until it is removed (read, not run).
- RH7405 today reports `N` below in `#region B`, while RH7402 reports nothing: the set that RH7405–RH7408 use holds the property of the positional parameter, which SHARED-REGGROUP-007 says prescribes no name. The two uses of the shared set (decision 3) therefore differ in this member as well as in explicit implementations, and RH7405 keeps its diagnostic. Nothing pins this in SHARED-REGGROUP-006.

  ```csharp
  abstract record B
  {
      public abstract int P { get; init; }
  }

  record D(int P) : B
  {
      #region B

      public void N()
      {
      }

      #endregion
  }
  ```

- `Reihitsu.ArchitectureTests`: 365 pass, 2 fail until the tests follow. `EveryRequirementOfAnEnforcedSpecIsCovered` names the eight new IDs: RH7302-006, RH7306-005, RH7307-003, RH7308-004, RH7311-004, FMT-REGION-008, SHARED-REGGROUP-007, SHARED-REGGROUP-008. `EveryRequirementReferenceNamesAnActiveRequirement` names the nine tags of FMT-REGION-001. Prose of SHARED-REGGROUP-007 and -008 was edited after that run, without a requirement ID added or removed.

## Examples checked

Every block of the four requirements above and of the change doc, one file each, outside the repository: `scripts/compile-fixture.sh` compiles all 18. `scripts/apply-fix.sh --diagnostics-only` with today's code, LF and CRLF, no `parse-error`:

- SHARED-REGGROUP-007, SHARED-REGGROUP-008 — RH7302 reports every marked span, and also the unmarked `myBase` and `iFoo` regions, which is the change to build. The two files of the generated-part example were run separately, not as one project. RH7401, RH7402, RH7409, and RH7410 report nothing in the record and operator example.
- RH7308-004 — RH7308 reports the marked spans, and `Name` and `_a` in `Created`, which is the change to build.
- RH7311-004 — RH7311 reports the marked spans, and the first `#region myBase` of `C`, which is the change to build.
- Change doc — the "Before" of changes 2 to 7 is what RH7302, RH7306, RH7308, and RH7311 report today. The `Member` variant of change 4 was not run.

## Output questions

_None._

## Internal choices

- SHARED-REGGROUP-008 is a requirement of its own, because its reason differs from that of SHARED-REGGROUP-007.
- In an excluded branch, the base interface of an interface counts too (`J` in the example of SHARED-REGGROUP-008). Answer 3 says "any base type or interface of the type" without an exception; leaving interfaces out would be a narrower reading than its words, although no grouping rule checks an interface.
- RH7308 leaves out every member of a region with a prescribed name, not only the prescribing one, as answer 1 words it; the alternative judges the others against a label that is a type's name.
- RH7311 compares pair by pair; the alternative, skipping every region with a prescribed name, contradicts answer 2.
- An override in another part or in a generated part counts for RH7308 and RH7311 as well, through the one definition; the alternative is a second definition and contradicts SHARED-DIAG-009.
- A directive's type is looked for among the declarations the build compiles, so a region of a nested type that is excluded as a whole belongs to the type around it; anything else needs parsing disabled text.

## Follow-up candidates

_None new._
