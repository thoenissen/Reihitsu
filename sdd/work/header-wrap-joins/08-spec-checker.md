Role: spec checker
Commit: e9543cb
Verdict: #955: consistent; #1639: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Checked against `git diff 1251eb0...HEAD`; I changed no file but this handover.

## thoenissen/Reihitsu#955

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| | | | none | |

### Checked
1. ok: `sdd/changes/2026-12/header-wrap-joins.md` is required (FMT-BREAK-055 added, FMT-BREAK-010 clarified), has no task list, has `Visible output changes`, Status `Accepted`; the maintainer's answer (Q1 A) is under `Decisions`.
2. ok: FMT-BREAK-055 has the normative sentence first, `Why:`, examples; the FMT-BREAK-010 edit is a clarification and the diff in `DeclarationBraceLineBreakRewriter` matches it; the comment-blocks-the-join case matches FMT-BREAK-001.
3. ok: FMT-BREAK-055 is the next free number, inserted after -054 in `sdd/specs/requirement-ids.txt`; no line removed or renumbered.
4. ok: the changed rewriters are owners already named in the spec header and in `sdd/specs/README.md`; no owner added or removed.
5. ok: no rule page changes. RH5417's page holds no wrapped-initializer example.
6. ok: Q1-Q3 answered under `Maintainer answers`; the sibling-gap question sits under `Follow-up candidates`; nothing is written into the spec as open.
7. ok: `scripts/test.sh --project architecture` -> `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282` (`EveryRequirementOfAnEnforcedSpecIsCovered` included).
8. ok: every test in `ConstructorInitializerColonJoinTests` (19 methods, 20 tags) and the RH5417 tests carry `[Requirement("FMT-BREAK-055")]`; the `04` table lists them; `Examples for the tests` of FMT-BREAK-055 is tagged.
9. ok: `sdd/work/` holds only `header-wrap-joins` (to be deleted by the lead before publishing).

## thoenissen/Reihitsu#1639

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| | | | none | |

### Checked
1. ok: same change doc; the `where` gap is in FMT-BREAK-037 (changed, listed under Affected requirements); Q2 answer recorded.
2. ok: FMT-BREAK-037 step 1 now names the `where`-to-type-parameter join, the judging paragraph says such a line break does not wrap the clause, and the MUST NOT cross paragraph names the kept type parameter; `GenericConstraintLineBreakRewriter` does exactly this.
3. ok: no new ID.
4. ok: `GenericConstraintLineBreakRewriter` is a named owner.
5. ok: no rule page affected. RH5110's page holds no wrapped-`where` example; the change doc's RH5110 correction equals the fix output by the tests.
6. ok: as for #955.
7. ok: see the architecture result above; FMT-BREAK-037 is not new, so no new coverage is owed.
8. ok: `ConstraintClauseWhereJoinTests` (20 methods, 22 tags: the verbatim test also carries FMT-BREAK-031 and FMT-SPACE-002, listed in `06`) and the RH5110/RH3202 tests carry their tags. Noted, not a finding: the change doc says the fixes of RH3208, RH5412, RH5511, RH5513 leave the header as written, and `04` states they are represented by the RH3202/RH3203 tests.
9. ok.

## Whole run
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.
- Production diff touches only `DeclarationBraceLineBreakRewriter` and `GenericConstraintLineBreakRewriter`, both owners of `sdd/specs/formatter/line-breaks.md`.
- Lane check was not part of this role's checks.
