Role: spec checker
Commit: 320dc340
Verdict: findings

Check after repair round 2 (decisions 16 to 20): the diff since 59d5656c, and `git diff origin/main...HEAD` (origin/main a957f4a0, merged) for what the repair could make untrue. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | The last `Why:` sentence of RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, RH5531-006; the second paragraph of `Why` in the change doc | They say that on a line that begins inside another list with several attributes, the split of that list removes the line. SHARED-ATTR-030 withholds the fix also where no split removes it, and says so in its `Why:`: a line that begins inside the last attribute, and a line inside a list that no fix splits (a parameter's list, a list with a comment). Its second example shows these cases. The change doc's "so Fix All and the single fixes ... gave different results" does not hold for them either. | spec author |
| 2 | 2 | `TargetAttributeListShapeCodeFixProviderBase.cs`, summary of `StartsOnALineBegunInsideAListWithSeveralAttributes` | The same overstatement: "The split of that list moves the attribute list to another line, so the whitespace at the start of its line is not the indentation of a further list". Where the line begins inside the last attribute, the line survives the split; a parameter's list is not split at all. | implementer |

## Checked
1. Change doc: ok. Present, `Accepted`, no task list. Section 7 has no maintainer answer; it withholds a fix for a rare class, which `maintainer.md` puts outside the output questions (decisions 18 and 19), and its `Decisions` entry names the policy as its basis. Its header names every requirement whose text the diff against origin/main changes.
2. Specs match the diff: findings 1 and 2. Otherwise ok: the statement of SHARED-ATTR-030 matches the guard (split branch only, so the RH5524 and RH5529 merges stay offered); every split rule names it under `Uses` and in its withholding requirement; SHARED-ATTR-017 points to it. The repaired split of statement lists and the five Fix All scopes bring back output of `main` and need no new requirement. No other spec example places a reported list on a line that begins inside a list with several attributes (scan of the code blocks in `sdd/`). Expected outputs and the Fix All comparisons were not run again here; they rest on the tests and on `15-implementer.md`.
3. IDs: ok. SHARED-ATTR-030 is the next free number, at its sorted position in the ledger.
4. Code owners: ok. No type added, renamed, or removed by the repair; architecture tests pass.
5. User documentation: ok. No rule page changed since 59d5656c; no page note about the withheld fix.
6. Output questions: ok. None open; no follow-up candidate.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 1 m 1 s - Reihitsu.ArchitectureTests.dll (net11.0)`. SHARED-ATTR-030 is tagged in the RH5506, RH5514, RH5524, and RH5531 classes. `scripts/lane-check.sh behavior-change`: confirmed.
8. Tags: ok. The tests added since 59d5656c carry the requirements that `11-test-implementer.md` and `14-test-implementer.md` list; the scope test has none (decision 17). SHARED-ATTR-030's examples are covered by tagged tests.
9. Left behind: ok. Only this run's `sdd/work/`. The deferred entries of decision 13 are still to be updated with the note.
