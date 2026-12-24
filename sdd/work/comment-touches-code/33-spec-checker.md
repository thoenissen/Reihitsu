Role: spec checker
Commit: cba7611
Verdict: findings

Check of the added requirement RH5111-007: `git diff f6f9595..HEAD` without `sdd/work/`. The lead's prompt carried no intended fix, suspected cause, or hoped-for verdict. It stated that the architecture tests passed on `4f2af96` and asked for no build.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/formatter/pipeline.md`, FMT-PIPE-017; same shorthand in `sdd/specs/analyzer/RH5111.md`, RH5111-006, and in `sdd/changes/2026-12/comment-touches-code.md`, *What* | They say the fix is withheld for every tab inside a line "in front of the assignment" (FMT-PIPE-017: "for every such tab"). RH5111-007, the guard (span from the chain's first token), and the rows of `TabElsewhereKeepsTheFix` keep the fix for a tab inside a line in front of the chain's first token, as in `var→v = a?.B`. The summaries need the lower bound, or must leave the boundary to RH5111-007 | spec author |

## Checked
1. Change doc: ok. RH5111-007 is under *Affected requirements*, *What* states the refusal, status is Accepted; *Visible output changes* is unchanged, as row 17 of `00-lead.md` decides. Finding 1 touches its wording.
2. 1. RH5111-007 itself matches the guard. The statement about RH5601's fix agrees with RH5601-004.
3. ok. RH5111-007 is the next number, at its sorted position in the ledger.
4. ok. No owner changed.
5. ok. No rule page changed; a withheld fix takes no page note.
6. ok. No output question in `26` or `29`.
7. ok by the lead's report on `4f2af96` (`31-implementer.md`: architecture 367 passed, 0 failed); not run here.
8. ok. The added tests carry `RH5111-007`, the Fix All one also `SHARED-FIX-002`, as the tables of `27` and `30` say. Both examples are named for the tests and covered.
9. ok. `sdd/work/` in the diff holds only this run's folder.
