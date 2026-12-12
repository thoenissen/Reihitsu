Role: spec checker
Commit: 8c670bf
Verdict: consistent

After the merge of `origin/main` 851157a and the repair rounds 17-25. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | none | - |

## Checked
1. ok. The change doc stays `Accepted`. Rows 20-22 restore `main`'s output (RH3005, RH5308 tab case; row-17 class now gets the fix as FMT-PIPE-037 and SHARED-FIX-013 already decide), so no new visible output change and no new maintainer answer is needed.
2. ok. RH3005-009 and SHARED-FIX-013 (*Withholding*) state the first-token exclusion and the tab clause "where the lines above the parts stay with them"; the row-22 class follows from FMT-PIPE-037's refusal. `LinesAboveStayWithPart` is the one predicate both the formatter and the guard use, as the spec states it.
3. ok. The diff adds only FMT-PIPE-037 to `requirement-ids.txt`; nothing renumbered or deleted.
4. ok. `LinesAboveStayWithPart` lives in `SyntaxIndentationUtilities`, already an owner in FMT-INDENT and `sdd/specs/README.md`; `KeptLinesAbove` is already an FMT-PIPE owner. No type added or removed since the last check.
5. ok. No rule page touched or affected.
6. ok. Rounds 17 and 20 state no output questions; `00-lead.md` has no open one; follow-up candidates none.
7. ok. `scripts/test.sh --project architecture`: Passed! - Failed: 0, Passed: 295, Skipped: 0, Total: 295. FMT-PIPE-037, RH3005-009, SHARED-FIX-013 are covered.
8. ok. The new RH3005 (`RH3005UseReadableConditionsLinesAboveComparisonTests`), RH5308 and RH5404 `MarkersDoNotLineUp` / `MarkersLineUp` tests carry `[Requirement]` tags for the IDs in the 21 and 24 tables (RH3005-009, RH3005-006, SHARED-FIX-013, FMT-PIPE-037). Each example named under `Examples for the tests` in 20 is tagged on at least one new test.
9. ok. `sdd/work/` holds only `kept-part-leading-comments/` (the lead deletes it before publishing).
