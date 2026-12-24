Role: spec checker
Commit: 035b25edbdc0f39f28cd168f6c1c543b07535101
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was handed to me.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 6, 2 | `00-lead.md` decision 15; PLAY-017; `PlaygroundComplexityMargin` | Which line of notes is current after a tap and after a return without new notes is visible behavior that no requirement states. As built, a tapped or clicked line becomes the current one (the arrow keys go on from it) and a return keeps it. The lead decided this as "the simplest behavior that agrees with 2A". `07-spec-author.md` names "always the first" as the other reading of the return, so the answer's reason does not give exactly one output, and `squad/maintainer.md` (*Ask unless an example decides it*) asks it. "Pointing and tapping stay as built" (third batch) covers how a tapped line is shown, not what the return does. Ask in the batch before the auditor, then state it in PLAY-017. Decision 15's third part (a new tick starts at the first line) also belongs in that sentence: PLAY-017 speaks only of "new notes", and unticking and ticking shows the same notes. | spec author |
| 2 | 2 | `PlaygroundComplexityMargin.razor`, `aria-label="Cognitive complexity"`; PLAY-017, PLAY-025 | The margin is a group with the accessible name "Cognitive complexity", which a screen reader says when the margin takes the focus. No requirement or change-doc line states this text. Low. | spec author |

## Checked
1. Change doc exactly when required: ok. `Accepted`, has `Visible output changes`, no task list; the `Argument` row and the `Settings.Enabled & Settings.Visible` row rest on answered patterns (decisions 13 and 11).
2. Specs match the diff: findings 1 and 2. RH2009 gains code owners only.
3. IDs: ok. PLAY-016 to PLAY-025 are the next free numbers, sorted in the ledger.
4. Code owners: ok. The six new Playground types and three new analyzer types are in the spec headers and in `sdd/specs/README.md`.
5. User documentation: ok. No rule page is affected; the paragraph in `documentation/cognitive-complexity.md` agrees with PLAY-018, PLAY-019, and PLAY-024.
6. Open questions: finding 1. The others are answered or follow an answered pattern; the one follow-up candidate is in `00-lead.md`.
7. Requirements covered and consistent: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 1 m 11 s - Reihitsu.ArchitectureTests.dll (net11.0)". Each of PLAY-016 to PLAY-025 is tagged by new tests.
8. Test tags: ok. The tags of the `Complexity*Tests` methods match the tables of `05`, `08`, and `11`.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder.
