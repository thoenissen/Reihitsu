Role: spec author
Commit: 09f74d7
Verdict: spec written

Amendment of handover 02 for *Internal choices* 1, 2, and 5 of handover 03, as decisions 3 and 4 of `00-lead.md` decide them. The change doc is `Accepted` (decision 6). RH2011 is the final rule ID; nothing is renumbered. What handover 02 says and this one does not mention still holds.

## Changed requirements

All are new in this run; the wording and examples below are changed against handover 02.

- RH2011-002 — A use of one of four methods is reported — changed: the name counts as the compiler resolves it, whatever type a method group is converted to and also with a `dynamic` argument; the `Why:` calls the four the common ones and the list closed by decision
- RH2011-003 — Every other way to the directory is not reported — changed: names `SpecialDirectories.Temp`, in the statement and the example, and covers any other member, not only methods
- RH2011-004 — A mention that is no use is not reported — changed: limited to a `nameof` expression; a method the code itself names `nameof` is the other side

The change doc carries the same three points, and its facts on `TestContext.TestRunDirectory` now name the MSTest version (4.5.3 and 4.0.2).

The rule page is unchanged: it names the four methods without calling them all there are, and "often the build output directory" holds for both MSTest versions.

## Examples for the tests

RH2011-001 to RH2011-005. New since handover 02:

- RH2011-002: `object get = Path.GetTempPath;` and `Directory.CreateTempSubdirectory(prefix)` with `dynamic prefix`, one block each
- RH2011-003: `SpecialDirectories.Temp` in the existing block
- RH2011-004: a type's own method `nameof` that receives the method group, reported

## Examples checked

The rule is not built, so no diagnostic was run. All ten blocks of the spec were extracted with the markup removed.

- RH2011-001, -002 (five blocks), -003, -004 (two blocks), -005: `scripts/compile-fixture.sh`: 10 of 10 compile. Compiled only.
- How the compiler resolves the three new reported uses is taken from the table in handover 03, not run again.
- The MSTest 4.0.2 fact is taken from handover 03, not run again.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, the same three as in handover 02, which wait for the analyzer and its tests: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`. After that run, only one clause each in the `Why:` of RH2011-002 and in the change doc's *Decisions* was removed.

## Output questions

_None._

## Internal choices

- The `nameof` method example stands in RH2011-004, next to the case it bounds. Alternative: RH2011-002.
- `Computer().FileSystem` of Windows Forms is named only in the change doc, because its example does not compile in the test projects. Alternative: name it in RH2011-003 too; the statement covers it already.
- The claim that hardly any C# test uses `SpecialDirectories.Temp` is left out of both documents, because nobody measured it.

## Follow-up candidates

_None._
