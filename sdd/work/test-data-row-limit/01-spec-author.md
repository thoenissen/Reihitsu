Role: spec author
Commit: 059d7819d1a5235eaf0cf65d6a3f0ccf47352327
Verdict: change doc written

The change doc is `sdd/changes/2026-12/test-data-row-limit.md` (`Status: Draft`). It and the specs are written on the recommended option of every output question below. No question blocks the draft; each answer is needed before tests lock the outputs in.

Written: `sdd/specs/analyzer/RH2010.md` (new), `sdd/specs/analyzer/RH0001.md`, `sdd/specs/shared/configured-limits.md` (one sentence naming the rules it covers), `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`, `documentation/rules/RH2010.md` (new), the rule's row in `src/Reihitsu.Analyzer.Package/README.MD`. The new resource entries (title, message format, wrapper properties) are the implementer's; the texts are in question 3 and in the package README row ("Test methods should not exceed the data row limit.").

## Changed requirements

- RH2010-001 — The limit is `design.maximumTestMethodDataRows` — added
- RH2010-002 — A data row is one data-row attribute written on the method — added
- RH2010-003 — Cases from a data source are not counted — added
- RH2010-004 — Every method with data rows is judged, and nothing else — added
- RH2010-005 — One diagnostic per method, located on its name — added
- RH2010-006 — The diagnostic names the data source of the method's test framework — added
- RH0001-007 — The `design` section holds the line, complexity, and data row limits — changed (sixth setting; title widened)
- RH0001-008 — A section or setting written more than once is reported — changed ("the six limits in `design`")

## Examples for the tests

RH2010-001 to RH2010-006; RH0001-007 (both examples changed); RH0001-008 for a repeated `maximumTestMethodDataRows` (its statement, no example of its own).

## Examples checked

No RH2010 analyzer exists yet, so no diagnostic was run; reported spans and counts are derived from the statements. Two checks were made on every example, markup removed:

- `scripts/compile-fixture.sh <fixtures>`: every fixture parses, none compiles. The fixture project references no test framework: the errors are unresolved framework names (CS0246, CS0234, CS0103) and, where an example derives from or aliases `DataRowAttribute`, what follows from them (CS1729, CS0616). The test implementer's tests have to supply the framework types.
- A throwaway Roslyn program outside the repository, C# `preview`, with references to MSTest.TestFramework 4.0.2, NUnit 4.4.0, and xunit.extensibility.core 2.9.3: no compile error in any of them. It also printed the attributes of each method symbol, which gives the counts below.

| Example | Attributes on the symbol |
|---|---|
| RH2010-001 | `M` 11 `DataRow`, `N` 10 |
| RH2010-002, MSTest | `Inherited` in `B` 2, `Resolved` 1 `DataRow` and 1 `SpecialRow`, `Inherited` in `C` none, `Unrelated` 2 of `Other.DataRowAttribute` |
| RH2010-002, NUnit | `M` 2, the generic one included |
| RH2010-002, xUnit | `M` 2 |
| RH2010-003 | `M` 0 rows, `N` 2 rows and `DynamicData` |
| RH2010-004 | `M` 2; the attributes on `Local` compile |
| RH2010-005, partial | the symbol of either part of `M` and of `N` holds all 3 rows |
| RH2010-005, `#if` | `M` 2 without `SLOW`; the build with `SLOW` was not run |
| Rule page, violation and both corrections | 4, 2 and 2, 0; compiled with a `Calculator` and a test class around them |
| Change doc, items 3 and 4 | compile; 2 and 2, 2 and 1 rows |

Framework facts read from the assemblies' metadata: `DataRowAttribute` (MSTest 2.2.10 and 4.0.2) and `TestCaseAttribute` (NUnit 3.14.0 and 4.4.0) are not sealed; NUnit 4.4.0's `TestCaseAttribute<T>` and its variants with up to five type arguments derive from `TestCaseAttribute`; `Xunit.InlineDataAttribute` has the same full name in xUnit 2.9.3 and v3 3.2.0 and is sealed in both.

`scripts/test.sh --project architecture`: 365 passed, 3 failed. `EveryCodeOwnerNamesAnExistingType` and `AnalyzerSpecHeaderMatchesItsRule` name only RH2010, whose analyzer does not exist yet; `EveryRequirementOfAnEnforcedSpecIsCovered` names only RH2010-001 to RH2010-006, which have no tests yet.

## Output questions

**1 · RH2010 (new) · Test methods should not exceed the data row limit — the default limit**

Input: a test method with *n* `[DataRow]` attributes, and no `reihitsu.json`.

Before (`main`): not reported; the rule does not exist.

After:

| Data rows | A: default 10 (recommended) | B: default 15 | C: default 20 |
|---|---|---|---|
| 10 | not reported | not reported | not reported |
| 11 | reported | not reported | not reported |
| 15 | reported | not reported | not reported |
| 16 | reported | reported | not reported |
| 20 | reported | reported | not reported |
| 21 | reported | reported | reported |
| Methods reported in this repository's own tests, of 5,348 with data rows | 287 (5.4 %) | 110 (2.1 %) | 56 (1.0 %) |

The largest method has 51 rows. The issue's figures (3,300 methods, 140 over 10, 20 over 20) are lower; these were counted with a parser on this branch.

Why A: ten rows are still seen at a glance together with the test, about 95 % of this repository's data-driven tests stay within it, and moving a longer list to `[DynamicData]` is a small change.

**2 · RH2010 (new) · Test methods should not exceed the data row limit — the setting's name**

Input, with the name of each option:
```json
{ "design": { "maximumTestMethodDataRows": 3 } }
```

Before (`main`): RH0001 reports "Unknown configuration setting 'design.maximumTestMethodDataRows'."

After, A (recommended): `maximumTestMethodDataRows`; the limit is 3.

After, B: `maximumDataRows`; the limit is 3 under that name, and the name in A stays unknown.

Why A: it reads like the existing `maximumTestMethodLines` and says what the rows belong to.

**3 · RH2010 (new) · Test methods should not exceed the data row limit — the message for NUnit and xUnit**

Input, with a limit of 3:
```csharp
[TestCase(1)]
[TestCase(2)]
[TestCase(3)]
[TestCase(4)]
public void M(int value)
{
}
```

Before (`main`): not reported.

After, on `M`:

- A (recommended): "This test method has 4 data rows, which exceeds the limit of 3. Split the test method, or supply its cases with [TestCaseSource]." An MSTest method gets `[DynamicData]` in that place, an xUnit method `[MemberData]`; the list is complete.
- B: the same text ending in `[DynamicData]` for every framework, as the issue words it.
- C: "This test method has 4 data rows, which exceeds the limit of 3."; the ways out are only on the rule page.

Why A: `[DynamicData]` does not exist in NUnit or xUnit, so there the hint in B would send the user to an attribute they cannot use.

**4 · RH2010 (new) · Test methods should not exceed the data row limit — what counts, and where**

Input: each row is a method on `main` not reported today, with a limit of 1. The rows are complete for what the rule newly decides beyond the plain case.

| Case | A (recommended) | B |
|---|---|---|
| `[DataRow(1)]` and `[SpecialRow(2)]`, a project's own attribute derived from `DataRowAttribute` | reported, 2 rows | not reported: only the frameworks' own attributes count |
| `[DataRow(1)]` and `[DynamicData(nameof(Cases))]` | not reported, 1 row | not reported, 1 row |
| two `[DataRow]` on a method without `[TestMethod]` | reported | not reported |
| two `[DataRow]` on a local function | not reported | not reported |
| a partial method with one `[DataRow]` on each part | reported once, on the part without a body | not reported: each part is counted alone |
| two `[DataRow]` in a project that is not a test project | reported | not reported |

Each row can be answered on its own.

Why A: every row the test framework would run, and a reader has to survey, counts wherever the method stands.

## Internal choices

- The rule's ID is RH2010, the next free number behind RH2009 among the rules about methods; no source, page, or spec uses it. Alternative: a number in the RH21xx range, which holds rules about types.
- One setting for every project, not a pair as for RH2008. A pair would have no use, because a data row marks a test method in either kind of project (its visible side is the last row of question 4).
- A method that mixes data rows of several frameworks: the count adds them, and which data source the message names is left unspecified. Alternative: fix an order. No real test does this.
- The spec for the message's framework-dependent part is a requirement of its own (RH2010-006), although the rulebook leaves the wording of messages to the resources, because which attribute is named is behavior.
- The rule page of RH0001 is unchanged: it lists no settings.

## Follow-up candidates

- This repository's own tests: with the default of 10, 287 test methods exceed the limit. Two existing tests bear on the choice: `RootConfigurationSetsNoLimitAtOrAboveTheShippedDefault` fails for a limit in the root `reihitsu.json` that is not below the shipped default, and `RootConfigurationSetsOnlyTheProductionTypeLimitOfFiveHundred` pins the file's only setting. The issue's comment asks that the rule is tried on these tests before the release; whether this run or a follow-up brings them within the limit is the lead's to decide.
