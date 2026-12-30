Role: spec checker
Commit: d52254b
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH2009.md`, *Non-goals*, the bullet on recursion through more than one member | "only a member that calls itself scores for recursion (RH2009-003)" is the old rule. RH2009-003 as changed scores a call by the own name with no receiver or `this`, so a member that only calls another overload, or a delegate or local function of the same name, scores, and a member that calls itself through `Left.Depth()` does not. | spec author |
| 2 | 2 | `sdd/specs/playground/playground.md`, PLAY-022, *Which code is generated* | "Of the types of .NET it knows only the attribute and those that have a C# keyword". `KnownTypes` in `PlaygroundComplexityCounter` also declares `System.Attribute` and `System.ValueType`, which have none (the base types the others need). Wording only; the MUST sentence that follows, on parts the page cannot match, holds. | spec author |

## Checked
1. Change doc: ok. Required, `Accepted`, has `Visible output changes`, no task list; the maintainer's answers 1 to 6 of `00-lead.md` are in its `Decisions`; the rows they do not name follow answered patterns (decisions 2 and 8) or are the defect fix (decision 5).
2. Specs match the diff: findings 1 and 2.
3. IDs: ok. `RH2009-008` is the next number at its sorted position; `PLAY-023` and `PLAY-024` are retired in place and keep their ledger lines.
4. Code owners: ok. Header and `sdd/specs/README.md` row agree; the two deleted types are removed; `SpecConsistencyTests` passes within the architecture run.
5. User documentation: ok. `documentation/rules/RH2009.md` and `documentation/cognitive-complexity.md` state the new operator and recursion rules; no code fix, so no correction to compare.
6. Open questions: ok. Both output questions are answered; no other one is open; the follow-up candidates are in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Tags: ok. Every test in the test implementer's table that the diff adds carries its requirements. `PLAY-018`, `PLAY-020`, and `PLAY-025` are carried by existing tagged tests whose inputs or samples the diff changes, not by added or newly tagged ones.
9. Nothing left behind: ok. Only `sdd/work/rh2009-syntax-only/`.
