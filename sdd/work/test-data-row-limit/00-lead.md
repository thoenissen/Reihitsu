# Lead — test-data-row-limit

- Issue: thoenissen/Reihitsu#2446 (`agent-filed`; goals are proposals)
- Pull request: thoenissen/Reihitsu#2555
- Branch: `claude/funny-mayer-33dyia`
- Slug: `test-data-row-limit`
- Lane: behavior change / new rule — the issue requests a new analyzer rule. Runs every role of the lane; none skipped.
- Intake check: none by script; the rule does not exist on `main` (no source or spec names `DataRow`, `TestCase`, or `InlineData`), so no script runs its input. The skeptic keeps the premise check.
- Clarifications: the issue's comments carry the agent footer and are proposals. They state that the default limit and the setting's name are output questions of this run, that the prerequisite issue #2541 is done (closed), and that the rule is tried on this repository's own tests before the release.

## Maintainer answers

- Question 1 (default limit): A, default 10. The maintainer wants a list within the limit to be easy to survey, and this repository need not follow the default right away. They chose it after seeing real tests with 10, 15, and 20 rows.
- Question 2 (setting name): A, `maximumTestMethodDataRows`.
- Question 3 (message): A, the data source attribute of the method's framework; with several frameworks, the first data row decides.
- Question 4 (what counts): A, for every row 4a to 4g of the chat message (derived attribute counts; ignored row counts; a method without a test attribute is judged; the parts of a partial method are added up; judged in every kind of project; rows of an overridden method do not count for the override, in xUnit either; TUnit's `[Arguments]` does not count). The reading `every row` was stated back and not objected to. Shown as fixed next to it: data sources never count, NUnit's generic `TestCase<T>` counts, rows on anything but a method declaration are ignored.
- Partial method with rows of two frameworks on its two parts: A. The first data row is the first one of the part without a body, wherever the parts stand; the message names that row's data source.
- The rule's basics: A. Title "Test methods should not exceed the data row limit", Warning, enabled by default, no code fix, one report per method on its name, a rule page, and a package README row, like RH2008 and RH2009.
- Shown to the maintainer as a consequence of the setting, without objection: `reihitsu-format` accepts the setting, where it stops today with "Unknown configuration setting".
- Escalation 6 (this repository's own tests): B, exempt RH2010 in the self-hosting scan and `.editorconfig`, with a follow-up issue.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | RH2010-004 states its boundary as a list | State the cause: only a method declaration is judged | The list misses the finalizer and the field-like event | Same output for every listed member; the outputs are shown to the maintainer in question 4 | 6eb3ad7 |
| 2 | Skeptic | RH2010-002 "written on its own declaration" | "that apply to the method", so `[return: ...]` is excluded | Literal reading counts an attribute of the return value | No framework attribute compiles there | 6eb3ad7 |
| 3 | Skeptic | Quoted RH0001 texts leave out the message prefix | The change doc quotes the full text | It is what the user sees | Text of a change doc | 6eb3ad7 |
| 4 | Implementer | `ResourceTextLiteralTests` fails on the message literal in the RH2010 test class | The test implementer replaces the literal as that architecture test asks; the asserted text stays | The architecture test is a standing convention; the RH2010 test breaks it | Test source only; the asserted message is unchanged | 1cc640e |
| 5 | Cleaner | `AnalyzerRowsMatchTheAnalyzersTheCompilerLoadsFromTheAnalyzerAssembly` fails because the exemption of escalation 6 removes the RH2010 row | The test implementer makes the test account for the exempted analyzers, still failing for any other analyzer without a row | It follows from the maintainer's answer to escalation 6 | Test of the repository's own scan only | 991ee74 |
| 6 | Cleaner | A second cleaner pass after that correction and after the test of repair round 1 | None; the test implementer formats its file and the lead runs the Release build before the auditor | Only test files change, and the first pass left nothing to clean | No output involved | - |

## Follow-up candidates

- `issue` (repository work, the maintainer's answer to escalation 6): bring this repository's test methods within the limit of RH2010 and remove the exemption from the self-hosting scan and `.editorconfig`, with the test `EditorConfigSwitchesOffRH2010` and the entry in `_exemptedAnalyzerNames` of `AnalyzerSelfHostingTests` (04).
  - Facts for the issue: default limit 10; a parser count at the start of the run found 287 of 5,348 methods over it, in 165 files under `tests/`, the largest with 51 rows (01, 02). The scan fails for each once the exemption goes. The maintainer was told the work should land before 1.12.0, so that the default is tried on this repository before the release. The lead's pull request is #2555.
- `register` (cleanup, 13): `IsWrittenOn` in the RH2010 analyzer repeats the private `IsWrittenOnPart` in `src/Reihitsu.Analyzer/Core/PartialTypeDocumentation.cs`; both agree today.

## State

- Done: 01 spec author, 02 skeptic, 03 spec author (change doc accepted).
- Open output question, for the batch before the auditor: the partial method with data rows of different frameworks on its two parts whose implementing part stands first (full form in 03). No test pins it until it is answered.
- Done: 04 test implementer.
- Done: 05 implementer (test disputed, decision 4). The code gives option A for the open output question.
- Done: 06 test implementer correction.
- Done: 07 cleaner (one self-hosting test failure, decision 5; `WorkingDocumentsDirectoryContainsNoFiles` fails only while `sdd/work/` exists).
- Done: 08 test implementer correction.
- Done: 09 spec checker, three findings, for one spec-author follow-up after the answers (repair round 1): RH2010-006 states which row is first for the partial method; the change doc names the CLI change of CLI-027 (run on the branch: the setting is accepted, an unknown one stops with exit and an error); the answer about the rule's basics is recorded under `Decisions`.
- Answered (batch before the auditor): the partial method with rows of two frameworks (options A and B of 03), and the rule's basics (title, Warning, enabled, no code fix, one report per method on its name, rule page).
- Done: 10 spec author (findings repaired; `origin/main` at 1c61822 merged before it).
- Done: 11 test implementer.
- Done: 12 spec checker, consistent.
- Done: 13 auditor, pass with text cleanup. Audited SHA: dc8f58bf8d22a074b21bba6496d260fe9d65ea82. The untested hint about a data-row class defined by two assemblies is not taken up: the code handles it and it blocks nothing.
- Next: spec author fixes `scripts/README.md` lines 102 and 200 (14), proven with `verify-text-only.sh --base <audited SHA>`; issue manager (15); validator (16); publish.
