Role: spec checker
Commit: 7654660
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, the change doc, the handovers 01 to 12, and `git diff origin/main`.

Architecture run: `scripts/test.sh --project architecture` gave `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.

All four issues share one change doc, one set of specs, and one diff, so the checks and findings below hold for each issue. Findings are listed once, with the issues they touch.

## thoenissen/Reihitsu#1927

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 4 | `sdd/specs/formatter/horizontal-spacing.md` (Code owners) and the FMT-SPACE row of `sdd/specs/README.md` | The diff adds `ForEachInSpacingRule` (`src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/ForEachInSpacingRule.cs`) and registers it in `SpacingPolicy`. FMT-SPACE-029 is its requirement. Neither owner list names it. The architecture test passes because it checks only that listed owners exist, not that new ones are listed. This is the open worklist item of `00-lead.md`. | spec author |
| 2 | 1 | `sdd/changes/2026-12/unowned-gap-joins.md`, `Affected requirements` | Specs the diff edits are missing from the list: FMT-UNSUP-011 (normative text changed: the sentence that a comment "in front of the `;` or behind it" refuses nothing now points to FMT-UNSUP-017, and an example changed), FMT-PIPE-013 (example), SHARED-BODY-003 (example), SHARED-USING-004 and SHARED-USING-009 (wording and example), FMT-SPACE-028 (spec file diff only, no substantive change found), and RH5419's requirement text (the `Uses` row and a clarified sentence). The list otherwise names even example-only edits (FMT-DOC-003, SHARED-GETONLY-003). Add the substantive ones, at least FMT-UNSUP-011, and mark the others "examples only". | spec author |

Observation, not a finding: decision 11 of `00-lead.md` withdraws the RH3209/RH3210 fix for `get { return _value /* d */; }`. This follows from unchanged SHARED-GETONLY-006 plus answer 9A. The change doc's *Code fixes* section states it, but the `Decisions` section has no entry that names it, and answer 13A' says a comment in a property body "stays supported". The lead may want one sentence in `Decisions` tying it to 9A and SHARED-GETONLY-006.

### Checked
1. Change doc: required (new joins, new refusals, new spacing rule), `Accepted`, has `Visible output changes`, no task list. Every output change maps to answers 1A to 9A, 10A to 14A, or 15B in `Decisions`. Finding 2 and the observation above.
2. Specs match the diff: FMT-BREAK-048 to 054 and FMT-SPACE-029 each have a normative first sentence, `Why:`, and examples. The edits to FMT-BREAK-015/031/037/040/041, FMT-INDENT-013/034/035, FMT-UNSUP-011/012/014 to 017, FMT-STRUCT-006/012, SHARED-BODY-001/003, SHARED-GETONLY-003 and FMT-SPACE-001/002 are consistent with the change doc. No stale claim found that `return /* c */;`, `throw /* c */;`, or a comment in front of a converted body's `;` is supported. The remaining `=> 1 /* c */;` examples are properties, indexers, or accessors (13A'). The other side of FMT-UNSUP-017's `;` row (directive or disabled text supported, 12B) agrees with the change doc.
3. IDs: FMT-BREAK-048 to 054 and FMT-SPACE-029 are the next free numbers, inserted at sorted positions in `requirement-ids.txt`. Nothing is reused, renumbered, or deleted.
4. Code owners: every listed owner exists (architecture run above). Finding 1.
5. User documentation: the diff touches no `documentation/` file. RH5113's page (declaration `;`) is unaffected. The change doc's *Code fixes* section says no rule page changes, and none contradicts the specs.
6. Open questions: questions 1 to 15 all have answers under `Maintainer answers` in `00-lead.md`. `09-spec-author.md`, `10`, `11`, and `12` list no open output question. The follow-up candidates are under `Follow-up candidates`. None is written into a spec.
7. Coverage: the architecture run covers `EveryRequirementOfAnEnforcedSpecIsCovered`, and every new active requirement (FMT-BREAK-048 to 054, FMT-SPACE-029) has at least one covering `[Requirement]` test in the diff.
8. Tags: the diff's new `[Requirement]` tags match the `Tests` tables (spot-checked: FMT-SPACE-029 on nine tests, SHARED-GETONLY-003/006 on the RH3209 and RH3210 no-fix tests, FMT-STRUCT-006/007 on `ExpressionBodyDirectiveGuardTests`, RH5403-003 on the new fix test). Every requirement the spec author named under `Examples for the tests` is tagged on a test the diff adds or changes: FMT-BREAK-041, 048 to 054, FMT-UNSUP-017, FMT-SPACE-029, SHARED-BODY-001, SHARED-GETONLY-003, and FMT-INDENT-013 through its changed `BaseListContinuationAlignmentTests`. No finding.
9. Nothing left behind: `sdd/work/` holds only `unowned-gap-joins`. The branch is clean.

## thoenissen/Reihitsu#1905

### Findings
Findings 1 and 2 above apply (FMT-BREAK-052 is covered by the shared change doc and the `Affected requirements` list; FMT-UNSUP-011 and SHARED-USING-004/009 name its consequences).

### Checked
Checks 1 to 9 as above. FMT-BREAK-052 is in order (normative sentence, `Why:`, two examples, tagged by six tests). FMT-INDENT-013, 034, and 016 no longer describe a line inside a qualified name. SHARED-USING-004 and 009 and RH5419 now point to the refusal.

## thoenissen/Reihitsu#1875

### Findings
None of its own. Findings 1 and 2 above apply only to the shared run.

### Checked
Checks 1 to 9 as above. FMT-BREAK-053 is in order (tagged by four tests) and its row in FMT-UNSUP-017 is present. The RH5102 fix example in the change doc covers the list laid out as one line.

## thoenissen/Reihitsu#1876

### Findings
None of its own. Findings 1 and 2 above apply only to the shared run.

### Checked
Checks 1 to 9 as above. FMT-BREAK-054 is in order (tagged by three tests). The `stackalloc` gaps are in FMT-BREAK-041 and tagged. The rank-specifier row and the `stackalloc` row of FMT-UNSUP-017 are present.
