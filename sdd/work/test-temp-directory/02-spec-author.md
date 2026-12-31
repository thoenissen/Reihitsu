Role: spec author
Commit: 34d7de9
Verdict: change doc written

The change doc is `sdd/changes/2026-12/test-temp-directory.md` (Status: Draft), the new spec `sdd/specs/analyzer/RH2011.md`. Both follow the maintainer's answers 1A to 5A in `00-lead.md`.

## Changed requirements

- RH2011-001 — The code of a test project is judged — added
- RH2011-002 — A use of one of four methods is reported — added
- RH2011-003 — Every other way to the directory is not reported — added
- RH2011-004 — A mention that is no use is not reported — added
- RH2011-005 — The diagnostic is on the method as written — added

`sdd/specs/shared/line-count.md` changes only in its introduction, which now says that RH2011 uses SHARED-LINES-003; no requirement of it changes.

## Examples for the tests

RH2011-001 to RH2011-005. Every example is test code (SHARED-LINES-003), so a test sets `build_property.IsTestProject = true`, as the RH2111 tests do; RH2011-001 also has the production side. The message text is in the change doc, section *Visible output changes*, number 3.

## Examples checked

The rule is not built, so no diagnostic was run.

- RH2011-001, -002 (three blocks), -003, -004, -005: extracted from the spec with the markup removed, `scripts/compile-fixture.sh`: 7 of 7 compile. Compiled only.
- In a scratch Roslyn program, every name marked in RH2011-001 and -002 binds to a method of the list, and the names in -003 bind to other methods. The binding is there under `nameof` only as a candidate (`MemberGroup`), and under `cref` as a bound symbol, so a `cref` name does resolve to the listed method.
- `Directory.CreateTempSubdirectory(d)` with a `dynamic` argument also resolves to the listed method, and is covered by RH2011-002. `(Path.GetTempPath)()` does not compile.
- Rule page, violation and correction: both compile with stand-ins for `Settings`, `Assert`, `TestMethod`, and `TestContext`.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, each because the analyzer and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

_None._ The answers decide every case the spec states. A `cref` was not named in the questions; answer 2 (only calls and method groups, complete list) gives "not reported". The change doc lists it for the lead's check.

## Internal choices

- The code owner is named `RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer`. Alternative: any other name in the pattern of its neighbours.
- SHARED-LINES-003 stays in the line-count spec and is referenced. Alternative: a shared spec of its own for test code; a requirement keeps its ID, so a move would leave a SHARED-LINES ID in a spec with another prefix. If the decision moves out of `LineCountAnalyzerBase` into a type of its own, that type becomes a code owner of `shared/line-count.md`, there and in `sdd/specs/README.md`.
- The mention without a use (RH2011-004) is a requirement of its own, apart from the other ways to the directory (RH2011-003), because its reason differs.
- The rule page recommends a uniquely named directory per test, because the test directory is often shared between runs. It lists the four methods and what a test project is, and leaves out the unreported cases.
- The change doc lies in `2026-12`. If the merge falls into January, it moves to `2027-01` and its `Date` changes.

### Places that carry the rule ID

Replace `RH2011` in all of them if the coordinator assigns another number:

- `sdd/specs/analyzer/RH2011.md` — file name and content
- `sdd/specs/requirement-ids.txt` — RH2011-001 to RH2011-005, at their sorted position
- `sdd/specs/README.md` — the row of the index
- `sdd/specs/shared/line-count.md` — the introduction
- `sdd/changes/2026-12/test-temp-directory.md` — content
- `documentation/rules/RH2011.md` — file name and content
- `src/Reihitsu.Analyzer.Package/README.MD` — the row of the rule

Not written yet, and will carry it: the analyzer and its resources, the tests, the `Reihitsu.sln` entry of the rule page, and the severity line in `.editorconfig`.

### Facts for the next roles

- `RuleDocumentationExampleTests` analyzes the page's violation in a project that is not marked as a test project; RH2008, RH2010, and RH2111 have an entry in `RuleDocumentationExampleOptOuts` for settings that a standalone example lacks.
- `scripts/apply-fix.sh --diagnostics-only` has no way to mark its project as a test project (`FixtureRunner` writes no such option), so it will show no diagnostic of this rule.

## Follow-up candidates

_None._
