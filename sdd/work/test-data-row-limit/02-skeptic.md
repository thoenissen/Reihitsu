Role: skeptic
Commit: 8d9b94b616c24c071f9119ff68b3c50b0cf65bc4
Verdict: output question

The rule is worth making and the draft holds in its main lines. Before tests are written: question 1 needs evidence the spec author's text leaves out and a different recommendation, questions 3 and 4 miss cases, one requirement states its boundary as a list, and the lead has to decide what happens to this repository's own tests, because the pull request's CI fails without that decision.

## Premise

- **Real.** No rule counts attributes: `rg "DataRow|TestCase|InlineData" src sdd/specs` finds only the new RH2010 texts; RH2008-002 excludes a declaration's attributes from its count. The caller is the analyzer in every build and IDE.
- **Figures of the issue are stale; the spec author's are right.** Counted again with a separate Roslyn parse of `tests/`: 5,348 methods with data rows; 287 above 10 (165 files), 185 above 12, 110 above 15 (81 files), 56 above 20 (47 files), 31 above 25, 18 above 30; largest 51; 95th percentile 11, 99th percentile 21. Of all 26,113 test methods, 287 are 1.1 %, 110 are 0.42 %, 56 are 0.21 %.
- **The stated harm is only partly visible in this repository.** Of 7 methods with 11 to 20 rows drawn at random, most test one behavior with rows that differ in one input (each directive kind, each operand position); two mix expected results that a split would separate (`OnlyAnInvocationByTheOwnNameIsRecursion`, 20 rows, expects 3 or 4). A small sample, read by eye.
- **Default 10 is out of line with how the sibling limits were set.** The accepted change docs chose defaults "where few declarations reach": RH2008 production 60 with 18 of 2,514 over it (0.72 %), RH2009 15 with 19 of 2,609 (0.73 %), both just above the 99th percentile. The test type default was raised from 1000 to 3000 because 9 % exceeded it (`enable-line-count-rules.md`, `enforce-complexity-rule.md`). RH2010 at 10 is over for 5.4 % of the methods it judges; the 99th percentile points at 20.
- One corpus only: `thoenissen/Scruffy` could not be read from this session, and this repository's tests are unusually heavy in rows, since each row is a code fixture.
- Severity and the missing code fix are right: Warning like the sibling limits; no fix is a supported end state.

## Mechanism and candidates

_N/A._ (new rule)

## Breaking inputs

Framework facts, read from the assemblies of the newest releases (MSTest.TestFramework 4.5.3, NUnit 5.1.0, xunit.v3.extensibility.core 4.0.4) and xunit.core 2.9.3: the three attribute classes keep their full names; `TestCaseAttribute<T>` to `<T1..T5>` still derive from `TestCaseAttribute`; `InlineDataAttribute` is sealed; among the attributes whose name holds "Data", "Case", "Row", or "Argument", no other writes a single row on a method. The repository's tests reference MSTest 4.5.3 and no NUnit or xUnit, so the test implementer supplies those types.

Which declarations accept the attribute was decided by compiling (Roslyn, C# preview, MSTest 4.5.3; no compile error in the first two rows):

| Declaration | `[DataRow]` compiles | Draft |
|---|---|---|
| method of a class, struct, record, interface; `extern`; explicit interface implementation; classic extension method; method in an `extension` block | yes | judged |
| finalizer, operator, conversion operator, `get`/`set`, `add`/`remove`, `[method: DataRow]` on a field-like event | yes | not judged; the finalizer and the event form are missing from the list in RH2010-004 |
| constructor, primary constructor (`[method: …]`), property, field, type, `[return: …]` | no, CS0592 | reachable only with a derived attribute whose `AttributeUsage` is wider, which compiles; undecided in the draft |

Failure classes that can reach the change, with the inputs to cover. Existing test for every RH2010 row: none found.

- **FC-002, FC-003 (boundary):** 10 and 11 rows without a file; limit, limit + 1 with a configured limit.
- **FC-002 (what is a row):** alias, qualified name, suffix `Attribute`, several in one list, derived class, `TestCase<T>`, an unrelated `DataRowAttribute`, an unresolved attribute, a row with `IgnoreMessage`, a data source beside rows.
- **FC-016, FC-027, *Parents of the handled node*:** each declaration of the first two table rows, plus a local function and a lambda.
- **FC-024 (partial, `extension`):** the parts added up; one part over the limit alone, on either side; a partial method with only a defining part, whose symbol still holds its rows (observed: 2); a part in a generated file, where SHARED-DIAG-012 puts the diagnostic on the other part. A method in an `extension` block has two method symbols that both carry the rows, the declared one and an implicitly declared static one (observed), so pin exactly one diagnostic. RH2002, a symbol-based rule, reports such a method once (`scripts/apply-fix.sh --diagnostics-only RH2002`, observed 1 under LF and CRLF).
- **FC-020:** `#if` around a row, in both builds.
- ***Cost on the analyzer path* (FC-046):** list length is the only axis: several thousand rows on one method, and on one part of a partial method. No recursion.
- **RH0001:** the settings are pinned by data rows in `RH0001ConfigurationFileMustBeValidAnalyzerTests` — `LimitAtTheBoundsOfTheRangeIsValid`, `InvalidValueIsReportedForEverySetting`, `DesignSettingWrittenTwiceIsReportedOnSecondName` — which need a row each for the new setting, and by the tests of the two examples of RH0001-007, which change.
- Already pinned, no new test: title, rule page heading, package README row (`AnalyzerPackageMetadataTests`), resources (`AnalyzerResourcesTests`).

Not reached: the trivia, rewrite, formatter, unsupported-shape, and code-fix classes; the rule edits nothing. FC-013 and FC-014 do not apply: the formatter does not judge the number of attributes.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must change: RH2010; one more setting in `ConfigurationCategoryDesign` and `ConfigurationManager`. `ConfiguredLimitUtilities` (SHARED-LIMIT) and `PartialMemberUtilities.GetReportedPart` (SHARED-DIAG-012) already own the limit and the choice of part |
| Resources | must change: title, message |
| Rule page, package README | changed by the spec author; the default and message texts follow the answers |
| `.editorconfig` | must change: `EditorConfigListsEveryShippedRule` fails without an entry for RH2010 |
| Self-hosting scan, this repository's tests | must change, see *Internal choices* 1 |
| `binaries/`, root `reihitsu.json` | must stay |
| Formatter, code fixes, Fix All, `Reihitsu.Core`, CLI, Playground | not involved; the CLI validates `reihitsu.json` through the same loader and accepts the new setting with it |

## Refuse option

- **Do not make the rule.** Saves one analyzer class, one setting, and the work on this repository's tests; long lists stay unreported. Not recommended: the construct is common, the rule small, and any project can raise the limit.
- **No default, or off by default.** Rejected for the sibling rules by an accepted decision (`line-count-rules.md`, 2B).
- **Smaller: one message text for every framework** (question 3, option D below). Drops RH2010-006's mapping and its unspecified case.
- Declaring a shape unsupported is no option: the formatter is not involved.

## Output questions

Questions 1 to 4 of `01-spec-author.md` are the run's questions. Question 2 stands as written. The others change as follows.

**1 · RH2010 (new) · Test methods should not exceed the data row limit — the default limit**

Input, table, and options as in `01-spec-author.md`, with **C, default 20, recommended**.

Why C: 1.0 % of this repository's data-driven tests exceed it, close to the share that was accepted for the defaults of RH2008 and RH2009 (0.7 %); at 10 it is 5.4 %. A default of 10, which the issue names, is the pick when the rule is meant to push cases into data sources early rather than to mark outliers.

**3 · RH2010 (new) · Test methods should not exceed the data row limit — the message**

Two additions to the options of `01-spec-author.md`; A stays recommended.

- To A: a method with rows of more than one framework, which the draft leaves unspecified although the text is visible, gets the attribute that belongs to its first data row: `[TestCase(1)]` above `[InlineData(2)]` names `[TestCaseSource]`.
- New option D: "This test method has 4 data rows, which exceeds the limit of 3. Split the test method, or supply its cases from a data source." for every framework; the rule page names the attributes.

**4 · RH2010 (new) · Test methods should not exceed the data row limit — what counts, and where**

The question calls its rows complete; they are not. Rows the draft also decides, with a limit of 1 (`main`: none reported):

| Case | A (recommended, as drafted) | B |
|---|---|---|
| `[DataRow(1)]` and `[DataRow(2, IgnoreMessage = "…")]` | reported, 2 rows | not reported: an ignored row does not count |
| `[TestCase(1)]` and NUnit's own `[TestCase<int>(2)]` | reported, 2 rows | reported, 2 rows; only a project's own derived attribute is in question |
| xUnit: an overriding method with one `[InlineData]`, the overridden method with one | neither reported | the overriding method reported, 2 rows: xUnit's attribute is inherited |
| two `[DataRow]` on an operator, accessor, finalizer, or lambda expression | not reported | not reported |
| two `[Arguments]` of TUnit | not reported | reported: a fourth framework |

Why A: it counts what stands in the attribute list in front of the reader, for the three frameworks the issue names. (That the xUnit attribute is inherited is read from its `AttributeUsage`; MSTest's and NUnit's set `Inherited = false`. No test was run.)

## Internal choices

1. **This repository's own tests.** The spec author hands this over as a follow-up candidate; it cannot wait. `AnalyzerReportsNoViolationsOnOwnSourceCode` runs every analyzer built from source over `tests/`, on every pull request (`SelfHosting.yml`), so its RH2010 row fails with 287, 110, or 56 violations, depending on question 1. The default test run does not include that project, so no local default run shows it. The issue's way out, a higher limit of the repository's own, is closed:
   - an accepted decision forbids a repository limit above the default (`enable-line-count-rules.md`, 2A), and two `BuildConfigurationTests` pin it;
   - the build's committed analyzers do not know the setting. With `"maximumTestMethodDataRows": 20` in the root file, a Release build of `Reihitsu.Core` in a throwaway worktree failed with "error RH0001: … Unknown configuration setting 'design.maximumTestMethodDataRows'."; without it, it passed.

   What is left:
   - (a) bring the methods within the limit in this run: 56 in 47 files at 20, 287 in 165 files at 10;
   - (b) exempt RH2010 in the self-hosting scan and set it to `none` in `.editorconfig`, with a follow-up, as the RH2009 run did on the maintainer's decision. The scan has no exemption list today, so one has to be added. The follow-up has to land before the release's version bump, if the rule is to be enforced from then on.

   Recommended: (b) at 10 or 15, (a) or (b) at 20. (b) keeps the new rule reviewable apart from a wide test change. Nothing an end user sees differs.
2. **RH2010-004 states its boundary as a list** (local function, lambda expression, operator, accessor) and misses the finalizer, the field-like event, and, for a derived attribute with a wider `AttributeUsage`, constructor and property. The cause: the rule judges a method declaration and nothing else that can carry the attribute, because test frameworks run only methods. Same output for every listed member; recommended.
3. **RH2010-002 says "written on its own declaration".** Read literally, a derived attribute behind `[return: …]` counts, although it applies to the return value. Recommended: "that apply to the method". No framework attribute compiles there.
4. **The quoted RH0001 texts** in question 2 and in the change doc leave out the prefix the user sees, "The reihitsu.json configuration is invalid: ". RH0001-007 abbreviates the same way; the change doc could quote the full text, as `method-complexity-rule.md` does.
5. RH2010 as the ID, one setting for every kind of project, and RH2010-006 as a requirement of its own: agreed.

## Issue goals

- "By default, a test method may have 10 data rows": change to 20 (question 1). Visible.
- "set a higher limit of its own" for this repository: drop, see *Internal choices* 1. Not visible.
- The hint to `[DynamicData]` in the message: change to the framework's own attribute (question 3). Visible.
- The rest stands.

## Architecture findings

_None._ The limit and the partial-member choice have shared owners the rule can use.

## Follow-up candidates

- Only under *Internal choices* 1 (b): this repository's own tests exceed the limit of RH2010 (repository work, not filtered by the follow-up filter).
