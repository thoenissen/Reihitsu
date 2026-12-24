Role: spec checker
Commit: bab680f4e751cb401db15acf136879f17f983df0
Verdict: consistent

Check of the final narrowing round (`git diff f9aeb96..bab680f`) and of the two findings of `44`, under decisions 30 to 33. No intended fix, suspected cause, or hoped-for verdict was handed to me.

Both findings of `44` are closed. PLAY-022 now states the unknown name by its cause (an error marks it and the compiler gives no declaration, whoever's mistake it is), which covers `value.Refresh;`, `lock (value.Foo)`, `case item.Foo:`, the override with other parameters, the swapped names in a positional pattern on a record, and CS0411 on an extension method of another receiver (1, 2). The limit of decision 31 is stated in PLAY-022, PLAY-024, and the change doc.

Measured with `PlaygroundComplexityCounter.CountAsync` of the Release build through a console program outside the repository, removed afterwards: the line and totals for `value.Refresh;`, `value.Refresh();`, `lock (value.Foo)`, `case item.Foo:`, the `??=` example with and without `Settings` and with `=`, the override, the positional pattern on a record and on a tuple, and `v.Ext()`. All agree with PLAY-022, PLAY-024, and the change doc's rows.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| | | | _None._ | |

## Checked
1. Change doc: ok. `Accepted`; the first of the three limits and the two new rows of section 5 match the spec and the code. No new visible output change beyond decisions 31 and 32 (standing answer).
2. Specs match the diff: ok. The deleted arms of `GetMarkedName` change no stated behavior.
3. IDs: ok. No ID added, retired, or moved.
4. Code owners: ok. No spec header changed and no type added, renamed, or removed.
5. User documentation: ok. The guide says "usually" and stays true with the limit. No rule page is affected.
6. Open questions: ok. `45` to `49` raise none.
7. Coverage: ok. No new requirement. Quoted from `49-cleaner.md`, not repeated: architecture "368 passed, 0 failed".
8. Requirement tags: ok. The four new rows are on a method that carries `PLAY-022` and `PLAY-024`.
9. Nothing left behind: ok. `sdd/work/` holds only this run's directory.

## Notes, not findings
- The sentence of PLAY-024 that `value.Refresh;` shows the line has no test of its own (`SpecExampleMemberOfAValueWithoutAType` has `value.Refresh()` and `"a".Refresh()`). No check requires one for a clarification. The `??=` limit is unpinned on purpose (decision 31).
- `46` records that `unmanaged[Unknown]` (CS8890) shows no line although an error marks the name, and leaves it out of the spec because only the core library can declare such a name. Not measured by me.

## Follow-up candidates
_None._
