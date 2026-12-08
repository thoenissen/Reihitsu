Role: spec checker
Commit: 739f253
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

## Checked
1. ok. The change doc `sdd/changes/2026-12/blank-line-after-directives.md` is required (visible fix output changes) and is `Accepted`. It has `Visible output changes`, and `Decisions` records the maintainer's answers 1A, 2A, 3A, 4A and 5B. It has no task list.
2. ok. SHARED-STMT-006 and the amended SHARED-STMT-004 bullet match the diff. The base provider passes `IsFollowedByDirective(firstToken.LeadingTrivia)`, which tests the first non-whitespace, non-line-break trivia. That is exactly the condition. The requirement follows the format: normative sentence, `Why:`, and examples with `{|RH####:…|}` markup.
3. ok. SHARED-STMT-006 is inserted in sorted position in `requirement-ids.txt` and is the only change there.
4. ok. The code owners are unchanged and exist. `sdd/specs/README.md` needs no update.
5. ok. No rule page changes. RH5002 and RH5008 mention directives only in the reported-when list, which is unchanged. There is no `### Correction` impact.
6. ok. No output question is open. Batch 1 is answered. The RH5011 and RH5030 candidates are under `Follow-up candidates` in `00-lead.md`.
7. ok. `scripts/test.sh --project architecture` gives `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. SHARED-STMT-006 is covered by `[Requirement]` tests.
8. ok. Every added test the `Tests` table lists against SHARED-STMT-006 or -004 carries the tag. The two FC-013 parity tests carry none, because they verify no spec requirement. The spec author's examples are tagged: examples 1 and 2 in `SpecExample…` tests, and example 3 (RH5008) in the RH5008 `SpecExample…` test.
9. ok. `sdd/work/` holds only this run's directory, which the lead deletes before publishing.
