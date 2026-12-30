Role: spec checker
Commit: ea3dfd9d8fc9d093a88b2e87a8300e8d50231ec4
Verdict: findings

The branch's own commits since 2667306, the change doc as a whole, and what `origin/main` (a28f32e) brought in.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 7, 4 | `sdd/specs/formatter/line-breaks-statements.md`, `Uses` row | `FMT-SWITCH-001` is referenced (the FMT-BREAK-006 example `main` added: "The braces of the switch are FMT-SWITCH-001's") and is missing from `Uses`. The row of a28f32e lists it, the row of ea3dfd9 does not: the branch had dropped it with the only reference it knew, and the merge combined both without a conflict. `SpecStructureTests.UsesListsExactlyTheReferencedRequirements` fails. | spec author |
| 2 | 2 | change doc, item 8 | "A body that formatting leaves unbraced, by items 4, 7, 9, and 10, the fixes leave unbraced too." Items 4 and 9 cover `if` and `else` bodies, and the RH5405 to RH5407 fixes brace such bodies: the RH5406 example of SHARED-BRACE-003 with a group wholly inside the body shows braces, where FMT-STRUCT-003 and item 4 leave the body unbraced. `00-lead.md` records the same under *Follow-up candidates*, as existing on `main`. | spec author |
| 3 | 2 | change doc, items 4 and 10 | Two summary sentences are wider than the rule. Item 4: "A body with a directive behind it ... get[s] braces", but item 9 keeps a body that ends in an `if` or `try` unbraced in front of an `#if`. Item 10: "behind the header of any other statement, the `;` gets braces", but a conditional directive in that header keeps it unbraced (item 4; the `Log` call of FMT-STRUCT-003). The last sentence of item 2 names item 10 as the one exception for the offered RH3102 fix, while item 4 leaves a `;` unbraced too. | spec author |

## Checked
1. Change doc: findings 2 and 3. Otherwise at the end state: *What*, *Why*, *Decisions*, *Alternatives considered*, and `Status: Accepted` reflect batches 6 and 7 and decisions 14 to 18. A per-requirement comparison of `sdd/specs` between a28f32e and ea3dfd9 gives 16 changed requirements, those of `Affected requirements`.
2. Specs against the diff: ok for FMT-STRUCT-003 and FMT-PIPE-024 against `CanWrap`, `CanBeFooterOfDo`, `StartsConditionalGroup`, and the two entry points; FMT-BREAK-073 names the same conditions. Findings 2 and 3 are in the change doc.
3. IDs: ok, the branch's commits since 2667306 add, retire, and renumber none.
4. Code owners and index: finding 1; no header or owner changed otherwise.
5. User documentation: ok, the branch changes no rule page.
6. Open questions: ok. The two of `21-spec-author.md` are answered (batch 7, decision 14); `21a` and `22a` raise none; the undecided output of `22` is decision 18.
7. Finding 1. `scripts/test.sh --project architecture` in a detached worktree of ea3dfd9 under `/tmp` (removed afterwards): `Failed!  - Failed:     1, Passed:   367, Skipped:     0, Total:   368`. No new requirement.
8. ok. The test methods added or rewritten since 2667306 carry the listed tags; finding 1 of `19-spec-checker.md` is closed.
9. ok, only `sdd/work/brace-embedded-statements/`.

Specs from `main`: apart from finding 1, nothing stale. The added loop with an empty body (RH5513 example in `shared/attribute-targets.md`) is a diagnostic input only, and no added formatter output shows a body the branch braces.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
