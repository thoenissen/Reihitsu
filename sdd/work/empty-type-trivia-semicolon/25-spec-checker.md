Role: spec checker
Commit: e374440
Verdict: consistent

Re-check after the architecture refusal (decisions 22-25: `21-spec-author.md`, `22-test-implementer.md`, `23-implementer.md`, `24-cleaner.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict, and I would have ignored one.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked

1. Change doc: ok. Accepted; lists SHARED-EMPTY-012 under `Affected requirements`, in the "stay without a fix" paragraph, and in a decision that says it is not a maintainer answer and replaces decision 18 for cells O and P. No new visible output change needs an answer: -012 withholds for a rare class and equals `main`.
2. Specs match the diff: ok. SHARED-EMPTY-012 follows the format (normative sentence, `Why:`, examples with `{|RH5412:…|}`). -005, -006, -009 name -007 to -012 and hand a documentation comment behind the semicolon to -012. The guard (`HasDocumentationCommentBehindSemicolon`, by text, every mode, gap condition) matches. RH5412-RH5416, RH5418 and `formatter/structural-transforms.md` carry -012 in `Uses` and the intro or `Why:`.
3. IDs: ok. SHARED-EMPTY-006 to -012 are in `requirement-ids.txt` in sorted order after -005; none reused or renumbered.
4. Code owners: ok. The architecture run below includes `SpecConsistencyTests`.
5. Rule pages: ok, none changed and none affected (rare withheld class).
6. Open questions: ok, none open; 21-23 report none and decisions 22-25 are recorded in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. SHARED-EMPTY-012 is covered.
8. Test tags: ok. The tests in the `22-test-implementer.md` table carry `[Requirement("SHARED-EMPTY-012")]` (13 tags in the diff, including retagged cells N, O, P). Every example named under `Examples for the tests` (O, P, R, K, L, e1, e2, H, e3) has a test.
9. Leftovers: ok. Only `sdd/work/empty-type-trivia-semicolon/` exists.
