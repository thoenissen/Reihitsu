Role: spec checker
Commit: 8ef1fbd
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. `588a110`, committed by another agent while this check ran, lies outside the checked commit.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/every-returns-value-reported.md`, `Visible output changes` | RH8107 Fix All changes and no listed change shows it. On `main`, a `void` member with two `<returns>` elements has one diagnostic, so one Fix All application removes the first and leaves the second (also when they share a line). On this commit one application removes both, as RH8107-006, SHARED-DOC-018 and `VerifySpecificationExampleFixAllRemovesElementsSharingALineOrNested` state. Change 1 says only "The fix of each diagnostic removes its element, as before"; changes 2 (last sentence) and 5 state Fix All for RH8202 alone, and the `What` bullet that names Fix All is the RH8202 one. The output itself is decided (answer 1A and SHARED-FIX-002), so it is not an open question: the doc has to list it, with input, before and after. | spec author |

## Checked
1. Change doc: required and present, `Accepted`, no task list, has `Visible output changes`; the five listed changes are covered by answers 1A-4A in `Decisions`. Finding 1.
2. Specs match the diff: ok. RH8107, RH8202 and SHARED-DOC-018 state the new reporting, single-fix and Fix All behavior; no requirement found that contradicts the diff.
3. IDs: ok. No requirement added or retired; `requirement-ids.txt` unchanged.
4. Code owners: ok. No type added, renamed or removed (`GetFirstDocumentingTag` was a method); `sdd/specs/README.md` rows for RH8107 and RH8202 match; `SpecConsistencyTests` passed within the architecture run.
5. User documentation: ok. The RH8107 and RH8202 pages state no count and need no change; their corrections match a single-element fix; no `.resx` change.
6. Open questions: ok. Spec author and skeptic list none open; the second-documentation-comment case and the provider cleanup are under `Follow-up candidates` in `00-lead.md`, neither written into a spec.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368`. No new requirement.
8. Test tags: ok. The added and rewritten test methods carry the tags of the `Tests` table; the four cost tests carry none, as the table states; every requirement under `Examples for the tests` is tagged on an added test.
9. Nothing left behind: ok. `sdd/work/` holds this run only.

`scripts/lane-check.sh behavior-change`: confirmed.
