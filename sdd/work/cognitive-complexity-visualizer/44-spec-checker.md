Role: spec checker
Commit: f9aeb966986835e81ea02cd63f77c620e3a9405e
Verdict: findings

Check of repair round 3 (`git diff def49dc..f9aeb96`). No intended fix, suspected cause, or hoped-for verdict was handed to me.

The three findings of `37` are closed: PLAY-024 states the explicit interface implementation and a test pins it (1); PLAY-022 states that a name without a compiler error is not unknown, with an example and tests (2); the guide's sentence now says "usually" and names the cases only as examples (3).

The outputs below were measured with `PlaygroundComplexityCounter.CountAsync` of the Release build, through a console program outside the repository, removed afterwards. Both findings only concern a line that is shown and, by PLAY-022 as written, should not be; no total is affected.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | PLAY-022, last two sentences of the paragraph on unknown names; change doc, first of the "Three limits"; `PlaygroundUnknownNames.IsAboutUnknownName` (default branch) | PLAY-022 says that a member of a value whose type the compiler cannot infer "has no error of its own" and is not unknown. The compiler does report an error on it in other forms, and the code then takes it as unknown: with `var value = null;`, the statement `value.Refresh;` (CS0201) or `lock (value.Foo) { }` (CS0185) before `return value & strict;` shows the line, and so does `case item.Foo:` on a `dynamic item` (CS9135) beside an unresolved `&`. `41` names these and decision 30 keeps `lock (value.Foo)`; the spec says the opposite, and no test pins them | spec author |
| 2 | 2 | PLAY-022, definition of *unknown*; `IsAboutUnknownName` (CS0115, CS0539, CS8517, default branch for CS0411); decision 30 | The definition is no declaration, or more than one to choose between. The code also takes names as unknown that are declared and do not fit, each with the line beside an unresolved `&`: `public override string Text(int i)` over a virtual `Text()` (decided and tested, not in the spec; the change doc is silent too); right names in the wrong places, `p is (Right: 1, Left: 2)` (read by `41`, not decided, not tested); and `v.Ext()` on an `int v` where the only `Ext<T>` takes `this string` (CS0411), against decision 30's "none for an extension method of another receiver" (`v.Ext<bool>()`, CS1929, shows none) | spec author (then test implementer) |

## Checked
1. Change doc: ok apart from finding 1. PLAY-022 and PLAY-024 are clarified, the doc is `Accepted`, section 5 has the new rows; no new visible output change needs an answer beyond the fifth batch.
2. Specs match the diff: findings 1, 2. The explicit implementation, the name rule of the undeclared type (`ToDisplayString` against the written receiver), and finding 5 of `38` (names behind `?.` and behind a namespace) match the spec and the code.
3. IDs: ok. `requirement-ids.txt` is unchanged since def49dc.
4. Code owners: ok. No spec header changed and no type was added, renamed, or removed.
5. User documentation: ok. The guide promises no more than PLAY-024. No rule page is affected.
6. Open questions: ok. `39` to `43` raise none; decisions 27 to 30 are recorded. Decisions 25 to 30 are lead decisions under the standing answer and belong in the PR's review notes and the final report.
7. Coverage: ok. No new requirement. Quoted from `43-cleaner.md`, not repeated: architecture "368 passed, 0 failed".
8. Requirement tags: ok. Every test method of `ComplexityUnknownTypeTests` carries `PLAY-024`, and those `40` and `42` list with `PLAY-022` carry it too.
9. Nothing left behind: ok. `sdd/work/` holds only this run's directory.
