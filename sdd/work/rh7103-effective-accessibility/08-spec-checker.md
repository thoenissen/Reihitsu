Role: spec checker
Commit: ded8704
Verdict: findings

My prompt carried no intended fix, cause, or verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 4 | `sdd/specs/shared/ordering-accessibility.md` header, `sdd/specs/README.md` row | Code owners is `—`, but the diff adds the production owner of the requirements: `OrderingDeclarationUtilities` (`GetOrderingAccessibilityGroup`, `TryGetStaticOrderingAccessibilityGroup`) and the `OrderingAccessibilityGroup` enumeration in Reihitsu.Core. The spec header and the README row should name the owner (the type names exist, so SpecConsistencyTests passes either way). Minor. | spec author |

## Checked
1. Change doc: ok. One exists, Status Accepted, has Visible output changes; Decisions records every maintainer answer (1A-3A, 1A-5A).
2. Specs match the diff: ok. Requirements SHARED-ORDACC-001..006, RH7103-009, RH7110-005 match the production helper's behavior (static ctor/extension block/partial untyped -> None; explicit implementation own group; default private/public).
3. IDs: ok. New IDs are sorted in requirement-ids.txt; none reused or removed.
4. Code owners: finding 1. `scripts/test.sh --project architecture`: Passed 281, Failed 0. README lists the new spec.
5. User docs: ok. RH7102/7103/7109/7110 pages state the default accessibility in one sentence, no formatter mention; the RH7110 "ignored" sentence is removed; Correction sections unaffected; pages exist.
6. Open questions: ok. All output questions have answers in 00-lead.md; follow-ups are under Follow-up candidates; none in specs.
7. Coverage: ok. Architecture 281/281, including EveryRequirementOfAnEnforcedSpecIsCovered.
8. Tags: ok. Every requirement under "Examples for the tests" (SHARED-ORDACC-004..006, RH7103-006) and RH7103-009, RH7110-005, SHARED-ORDACC-001..006 is tagged on added tests (117 tags on 82 added tests); the table lists the same IDs.
9. Nothing left behind: ok. Only sdd/work/rh7103-effective-accessibility exists.
