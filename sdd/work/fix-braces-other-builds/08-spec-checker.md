Role: spec checker
Commit: 9493a28d4ee20d5052dcc24b42ac1a9d3f08e50d
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 8 | `03-spec-author.md`, *Examples for the tests*, SHARED-FIX-008; `tests/Reihitsu.Analyzer.Test/` | The spec author names SHARED-FIX-008 for its new RH7107 example, and the diff adds or newly tags no SHARED-FIX-008 test (it retags one away and removes one). Minor, a formal mismatch only: the example's inputs and result equal the sources of `FixMovesTheGetAccessorInFrontOfASetAccessorWithDisabledTextInItsBody` and `NoCodeFixWhenDisabledTextOfTheCrossedAccessorHoldsAnotherLineBreak` in `RH7107PropertyAccessorsMustFollowOrderAnalyzerTests`, both already tagged SHARED-FIX-008 and green, as the spec author and the test implementer state. A further test would duplicate them; recommend that the lead closes this without a change. | test implementer |

## Checked
1. ok: change doc required and present, `Accepted`, `Visible output changes` with five inputs, no task list; `Decisions` cites the recorded answer in `brace-embedded-statements.md`, which says what the doc says it says.
2. ok: SHARED-BRACE-002 to -004 match `CouldBracesChangeAnotherBuild` and `StatementBracesCodeFixProviderBase`; the formatter change is a move, FMT-STRUCT-003 is unchanged; no other spec shows a brace fix offered where it is now withheld.
3. ok: SHARED-BRACE-004 is the next free number, at its sorted position in the ledger; no ID removed.
4. ok: header `Uses` gains FMT-STRUCT-003 and SHARED-FIX-009; code owners unchanged; `SyntaxTriviaUtilities` stays a general-purpose utility without a spec; architecture tests pass.
5. ok: rule pages RH5405 to RH5407 unchanged and still true; a withheld fix is covered by `general-notes.md`.
6. ok: no output question in the spec author's or skeptic's handovers, no follow-up candidate.
7. ok: `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 1 m 16 s - Reihitsu.ArchitectureTests.dll (net11.0)".
8. finding 1; otherwise ok: the `[Requirement]` tags of every added or retagged test equal the tables of `04-test-implementer.md` and `06-test-implementer.md` (compared by script).
9. ok: the only folder under `sdd/work/` is this run's.

Also run: analyzer tests of RH5405, RH5406, RH5407, and RH7107, 397 passed, 0 failed. Every C# block of SHARED-BRACE-004, of the new blocks of SHARED-BRACE-003, and of the new SHARED-FIX-008 example equals a test source (compared by script, one of them without its diagnostic markers).

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
