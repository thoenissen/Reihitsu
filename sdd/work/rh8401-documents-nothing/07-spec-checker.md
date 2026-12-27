Role: spec checker
Commit: 8405930ff72dcb7a9823219be854c8ecc46a5b68
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/changes/2026-12/rh8401-documents-nothing.md`, header row `Affected requirements` | It files RH8401-008 under "clarified" ("a new requirement that applies SHARED-FIX-003"). RH8401-008 also adds behavior that no earlier requirement demands: the doc's entry 5 (a safe fix offered on `main` is withheld), and the second part of entry 4 (the fix behind a detached `///` comment with XML is withheld, although the SHARED-FIX-003 documentation condition exempts a comment the fix's own rule reports). The row should list RH8401-008 as added. | spec author |

## Checked
1. Change doc: required (RH8401-002 changed, RH8401-007 added), `Accepted`, has `Visible output changes`. Entries 1, 2, and 6 follow maintainer answers 1 and 2; entries 3 to 5 withhold a fix (SHARED-FIX-003 or a rare class), which `squad/maintainer.md` does not put in question. Finding 1 for the header row.
2. Specs match the diff (analyzer condition, `HoldsXml`, code-fix guard); requirement format ok. Finding 1.
3. IDs: ok (RH8401-007 and -008 are the next free numbers, at their sorted positions; none removed).
4. Code owners and index: ok (no type added that needs an owner, none renamed).
5. User documentation: ok (`documentation/rules/RH8401.md` matches the spec, footer present, no withheld-fix note, no formatter mention; `--filter FullyQualifiedName~RuleDocumentationExampleTests`: 2 passed, 0 failed).
6. Open questions: ok (no output questions from the spec author or skeptic, no follow-up candidates).
7. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368". RH8401-007 and -008 are covered. `--project analyzer --filter FullyQualifiedName~RH8401`: 56 passed, 0 failed.
8. Test tags: ok (tags agree with the `Tests` table; RH8401-002, -004, -006, -007, -008 are each tagged on added or changed tests).
9. Nothing left behind: ok (only this run's `sdd/work/` folder).

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
