# Run: lang-version-parser-owner

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2015 (`agent-filed`: its goals are proposals) |
| Branch | `claude/nifty-fermi-ug8dbd` |
| Pull request | #2413 (draft) |
| Lane | behavior-change |
| Audited SHA | dd0957212bf400a86be34294b3e31a8d0f01141c (pass, no findings: 08) |
| Next step | validator and issue manager, then publish |

## Lane

The change touches `src/Reihitsu.Cli/` (production) and `src/Reihitsu.Tooling/` (tooling). The lane check admits production next to tooling only with a change doc, which is the behavior-change lane. Every role of the lane runs; none is skipped.

## Intake check

Goal read on `main` (c4d9a26): it does not hold. The value is parsed and its error sentence is written in `src/Reihitsu.Cli/Program.cs` (`ApplyOptionValue`), `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs` (`TryParseLanguageVersion`), and `src/Reihitsu.Tooling/CodeFixRunCommand.cs` (`TryParseLanguageVersion`, also called by `CompileFixtureCommand`). thoenissen/Reihitsu#2398, which the issue's comment names as a prerequisite, is merged.

## Clarifications

The issue has one comment, of 2026-12-21. It carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is a proposal, although it reports a maintainer decision. It says: every command keeps today's text for an invalid value, and the sentence is written in one place.

- `reihitsu-format`: `Invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.`
- `trace`, `apply-fix`, `compile-fixture`: `<tool>: invalid value for --lang-version: '99'. Expected a C# language version such as 12, 12.0, latest, or preview.`

Usage text and exit code 2 stay unchanged. The missing-value message and the handling of a repeated option are out of scope.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | The issue wants one error text for all commands; the later comment keeps each command's text | Follow the comment: no output changes | The CLI spec already states the text of `reihitsu-format`, and one owner of the sentence meets the issue's purpose | Every output stays as it is on `main` | – |
| 2 | Spec author | What the one parser decides | Validity, the resolved version, whether the value exceeds the newest version, and the error sentence; the missing-value message, the repeated option, and the too-new warning stay with each command | Those are out of the issue's scope | Every output stays as on `main` | 39bc618 |
| 3 | Spec author | Where the parser lives | `Reihitsu.Cli`, not `Reihitsu.Core` | `Reihitsu.Core` cannot reach the formatter's version resolution and ships in the analyzer package; `Reihitsu.Tooling` already references `Reihitsu.Cli` | Structure only | 39bc618 |
| 4 | Skeptic | Architecture finding: the option handling of `trace` and of `apply-fix`/`compile-fixture` (repeated option, missing value, their two messages) is a second identical pair of copies | Share it in this run: the tools use one owner of their option handling in `Reihitsu.Cli`; `reihitsu-format` uses only the value parser. It replaces the part of decision 2 that kept both checks with each tool; the too-new warning stays with each command | Same method, same files, small; leaving it would keep a copy the run rewrites anyway | Both messages stay as on `main` and existing tests pin them | – |
| 5 | Skeptic | Goals of the issue: one text, exactly one method, `Reihitsu.Core`, a changed CLI requirement | Dropped; one owner of the rule, each command's text kept | Unifying needs none of them | Every output stays as on `main` | – |
| 6 | Skeptic | Test gaps for the `reihitsu-format` message (02, finding 3) | Handed to the test implementer, as characterization tests | CLI-002 states the message verbatim and no test pins it whole | Tests of unchanged output | – |
| 7 | Spec author | Code owners of the CLI spec | A type added for the value is one; a type added for the tools' option handling is not | No spec covers the tools | Structure only | 4cd712f |

## Follow-up candidates

| # | Candidate | Source | Decided |
|---|---|---|---|
| 1 | Process: `sdd/README.md`, *When a change doc is required*, excludes a refactoring that keeps every output, while the lane check admits production next to tooling only with a change doc, so such a refactoring has to write a change doc the rulebook does not call for | 07-spec-checker.md | `issue` (process follow-ups are not filtered) |
| 2 | Cleanup: the warning for a version newer than the newest supported one is written four times (`Program.Main` and the `ExecuteAsync` of `PipelineTraceCommand`, `CodeFixRunCommand`, `CompileFixtureCommand`) | 08-auditor.md | `register` (cleanup, `squad/findings.md`) |
