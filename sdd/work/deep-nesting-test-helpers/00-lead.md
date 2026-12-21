# Run: deep-nesting-test-helpers

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2398 — `agent-filed`: its goals are proposals |
| Branch | `claude/happy-albattani-x5tpm0` |
| Pull request | thoenissen/Reihitsu#2401 (draft) |
| Lane | tests |
| Intake check | none: the goal is the structure of test code, an input no repository script runs. The skeptic keeps the premise check |
| Maintainer clarifications | none; the issue has no comments |

**Lane reason.** The issue names only paths under `tests/`; no spec, production, or tooling path changes.

**Roles run:** skeptic, test implementer, cleaner, spec checker, validator (issue manager only when a candidate is marked `issue`).
**Roles skipped:** spec author (the run adds no spec); implementer and auditor (not in the lane).

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Return type of the shared line splitter | `string[]` | two classes already return it; the other three need no list | internal test code only | test implementer's |
| 2 | skeptic | Do `CodeFixRunCommandDiagnosticsOnlyTests` and `CodeFixRunCommandLanguageVersionTests` use the shared splitter | yes | same expression; the issue asks to check it. The splits in `TriviaFreeCommandAcceptedGapTests` and `CompileFixtureCommandTests` stay; the production `FixtureLineEndings.SplitLines` is not reused, because it splits differently | internal test code only | test implementer's |
| 3 | skeptic | Does the shared launcher get a test of its own | yes: one small test that a script run through it sees the requested stack limit | the skeptic removed the limit and all 7 tests still passed, so nothing pins it; one owner makes that loss affect three classes | internal test code only | test implementer's |
| 4 | skeptic | `$0` label of the launcher | one fixed label, no parameter | no test reads it | internal test code only | test implementer's |
| 5 | skeptic | `ExtractListing` and `ExtractReport` have the same body | share them too | adjacent cleanup in the same files, a few lines | internal test code only | test implementer's |

## Follow-up candidates

_None._

## State

Skeptic done (`01-skeptic.md`, proceed). Next step: test implementer.
