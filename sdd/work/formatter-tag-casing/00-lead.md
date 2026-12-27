# Run formatter-tag-casing

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1355 — `agent-filed`; no comments |
| Slug | `formatter-tag-casing` |
| Branch | `claude/magical-faraday-jey7i6` (designated by the session) |
| Lane | behavior change: the issue asks for a changed formatter output, decided before the run |
| Roles | all; none skipped |

## Intake check

Run through `scripts/format.sh` on `main` (`09564af0`); each input is a member's whole comment. The goal does not hold yet.

| Input | Output on `main` |
|---|---|
| `/// <Summary>Text</Summary>` | three lines |
| `/// <summary>Text</summary>` | three lines |
| `/// <x:summary xmlns:x="urn:x">Text</x:summary>` | three lines |
| `/// <summary xmlns="urn:x">Text</summary>` | three lines |

FMT-DOC-008, FMT-DOC-017, and FMT-DOC-018 each state a case-insensitive comparison. thoenissen/Reihitsu#1356 is implemented on `main` as RH8205 (`sdd/changes/2026-12/documentation-tag-casing.md`).

## Maintainer answers

The issue records an earlier decision: the formatter treats documentation tag names case-sensitively, as the compiler does.

The maintainer answered the first batch (the questions as `01-spec-author.md` states them) with "as recommended":

| Question | Answer |
|---|---|
| 1 — inline tag in another casing | A: laid out like every other unknown element; RH8307 reports it at the top level |
| 2 — elements inside `<Code>` in another casing | B: a `code` element in any casing keeps its sample |
| 3 — wrongly cased summary on several lines | A: laid out like every other element |
| 4 — inline and `<code>` elements in a default XML namespace | A: unknown elements |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does RH8305 join the change? | Yes, as an adjacent fix: `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">` are no longer reported | Otherwise its fix would change nothing once the formatter keeps both | The maintainer decided "not reported" on thoenissen/Reihitsu#1310 Q1 | `c6a9c7d`, `c72c138` |
| 2 | Spec author | One or several change docs? | One, for the formatter, RH8305, and RH8307 | One decision | Text only | `c6a9c7d` |
| 3 | Spec author | Accept the change doc? | Yes, once the skeptic's text findings are written | Skeptic: proceed | Its outputs follow the answers, see the rows below | `f12a1d9` |
| 4 | Spec author | `<x:summary …>` and `<summary xmlns="urn:x">` on several lines | Laid out like every other element | Answered pattern: the reason of answer 3 | Covered by answer 3 | `c6a9c7d`, `c72c138` |
| 5 | Spec author | `<Code xmlns="urn:x">` | An unknown element, its content is laid out | Answered pattern: the reason of answer 4 (one rule for every tag, the one of a prefix) | Covered by answers 2 and 4 | `c6a9c7d`, `c72c138` |
| 6 | Spec author | An empty `<Summary>`, and elements beside `<Summary>` or `<B>` | As FMT-DOC-010 and FMT-DOC-020 state for every element | Unchanged requirements | Demanded by unchanged requirements | `c6a9c7d`, `c72c138` |
| 7 | Skeptic | Architecture finding: the namespace test is private to RH8205 | One owner in `Reihitsu.Core`, used by RH8205, RH8305, and the formatter, in this run | A second copy would state one rule twice | Internal structure | `c72c138` |
| 8 | Skeptic | Architecture finding: RH8305 and the formatter each decide what a `<summary>` is | One shared decision for RH8305 and the formatter, in this run | The two disagree today, and the change touches both | The outputs are the specs' | `c72c138` |
| 9 | Implementer | Is the shared owner and the formatter's single walk escalation 9? | No | It implements the issue's own change and rows 7 and 8: 181 lines added, 91 removed, no new type; the per-element ancestor read fails the cost test | Internal structure | `c72c138` |
| 10 | Implementer | Direct Core tests for the new public members of `DocumentationCommentUtilities`? | Yes, before the cleaner | Core tests cover the shared assembly directly, and the null check of `IsSummaryElement` is covered nowhere | Tests only | `769b9f6` |
| 11 | Auditor | Finding 1: the new cost test overflows a small test-thread stack | Repair round 1, test implementer | PR-introduced | Tests only | `485c6f7` |
| 12 | Auditor | The same weakness in the existing `RH8205XmlDocumentationTagsMustBeLowerCaseAnalysisCostTests.NestedElementsAreAnalyzedInLinearTime` | Adjacent fix in the same round | A few lines, same mechanism, a rule the run changes | Tests only | `485c6f7` |
| 13 | Test implementer | Two more `Cost` classes fail at a 1.5 MB stack | Follow-up issue, no part of this run | Pre-existing, outside the default run, and the workspace parses there, so no few-line fix | Tests only | – |
| 14 | Repair round 1 | Run the spec checker and the auditor of the repair one after the other? | At the same time | The repair changes only tests, neither changes the tree, and the maintainer's session asks for independent work in parallel | Order only | – |

## Follow-up candidates

- `register` — the documentation-comment phase is quadratic in nesting depth for nested `<summary>`, and for every element whose tags stand on lines of their own (`10-auditor.md`; 0.13 s for 4000 nested summaries, as on `main`).
- `register`, cleanup — `GetLaidOutElements` in the formatter and `GetNamesToReport` in RH8205 repeat the same stack-based walk (`10-auditor.md`; they agree today).
- `issue` (tests, not filtered) — under `ulimit -s 1536`, `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests` ends the test host with a parser stack overflow at depth 4000, and 4 of 39 tests of `LongExpressionCostTests` fail with `InsufficientExecutionStackException` (`11-test-implementer.md`). The summary of `FixBaseDepth` in the first class claims that the parser does not exhaust the stack (`14-auditor.md`). Both classes are in the `Cost` category; the shared helper `DeepSourceParser` of this run parses on a thread with a 64 MB stack, but the first class parses through a workspace.
- `register`, cleanup — the analysis cost tests of RH3002, RH5022, RH5104, and RH5308 each hold a private copy of the 64 MB parse thread that `DeepSourceParser` offers (`11-test-implementer.md`).

## State

Audited SHA `c6d20489` (repair audit passed; full audit on `11b231a1`). Next step: spec checker's verdict, validator, issue manager (follow-up of row 13), publishing.

To carry out at publishing: name the RH8305 part in the PR, since thoenissen/Reihitsu#1091 also tracks it; say that `<code>` in any casing keeps its sample, which departs from the issue; list the outputs of rows 4 and 5 as input and output.
