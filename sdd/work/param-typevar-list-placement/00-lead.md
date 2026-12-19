# Lead — param-typevar-list-placement

- Issues: thoenissen/Reihitsu#1557, thoenissen/Reihitsu#1131 — both `agent-filed` (goals are proposals).
- Branch: `claude/affectionate-dirac-ip8nd4` (session-designated). Draft PR: thoenissen/Reihitsu#2329.
- Slug: `param-typevar-list-placement`
- Lane: **tests** (claimed).

## Issues and intake check

### thoenissen/Reihitsu#1557
Goal: write down where a `param:` or `typevar:` attribute list stands on an owner other than a parameter or type parameter (e.g. an accessor), with a covering full-pipeline test. Intake (text goal + `scripts/format.sh` on `main` 2aedcbb): `sdd/specs/formatter/line-breaks-attributes-accessors.md` FMT-BREAK-027 still says the placement of such a list on an owner other than a parameter, type parameter, or parenthesized lambda is unspecified; FMT-STRUCT-029 (structural-transforms.md) says the same for where the merged list ends up. **Goal does not hold yet.** The issue says: if the confirmed output looks wrong, it becomes an open output question instead of a clarification. Lane reason: specs and tests for existing behavior (the issue's own `Lane: tests`).

### thoenissen/Reihitsu#1131
Goal: list under `Uses` the SHARED-ATTR requirements the line-break attribute placement relies on, let FMT-BREAK-027 reference them instead of restating shared behavior; maintainer-era comment (agent text under maintainer account, carries agent footer → proposal) adds two clarifications: FMT-BREAK-012 join of a list wrapped only at its boundary (Q1) and FMT-BREAK-027 covering lambda attribute lists (Q2). Later comments: split/merge moved to FMT-STRUCT-028/-029; Q1 already done. Intake (text, on `main`): the attribute line breaks now live in `sdd/specs/formatter/line-breaks-attributes-accessors.md`, whose `Uses` row lists SHARED-ATTR-014, -018, -027; FMT-BREAK-027 now covers the lambda's lists (they stay on the lambda's line, after the change merged in 2aedcbb). Whether the `Uses` row is complete and whether FMT-BREAK-027 still restates shared behavior is not settled by a read: **goal partly open**. Lane reason: spec text; shares the tests lane with #1557 (same spec, same requirement FMT-BREAK-027, same mechanism `AttributeTargetFormattingRewriter`/`AttributeTargetUtilities`).

Both issues share one mechanism and one spec; no split needed.

## Roles
Tests lane: spec author → skeptic → test implementer → cleaner → spec checker → validator. Skipped: implementer, auditor (lane does not run them).

## Maintainer answers
(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane for the batch | tests | #1557 writes down existing behavior with a covering test; #1131 is spec text in the same spec | lane choice is internal | claim |
| 2 | Spec author | Output question Q1 (01-spec-author.md): `[param: A] [B] void R()` — does the list of another target behind a `param:`/`typevar:` list start its own line? | Reading A, today's output: `[param: A] [B]⏎void R()`; to be written into FMT-BREAK-027 with the sentence 01-spec-author.md gives | Rare shape: no corpus hit (no `param:`/`typevar:` list in `src/` or Scruffy), damages nothing; formatter and RH5523/RH5513 agree on it today (`maintainer.md`, *Rare shapes are the lead's*) | rare shape, decided by the lead; listed in the PR's Review notes | 5e6637f |
| 3 | Spec author | #1131: add SHARED-ATTR-001/-002/-018/-020 to `Uses` as the issue proposes? | No; cite only the shared requirements the placement relies on (SHARED-ATTR-003/-004/-006/-015), as the spec author recommends | the issue is agent-filed; placement depends only on owner kind and specifier, the merge's own targets and guards are FMT-STRUCT-029's | spec references are internal | 51c402a |
| 4 | Skeptic | Output question (02-skeptic.md): a line break between two attributes of a `param:`/`typevar:` list on a non-parameter owner, e.g. `[param: A,⏎    B]⏎set => …` | Reading A, today's output: the line break inside the list is kept, as on a parameter (`[param: A,⏎        B] set => …`); to be written into the spec | Rare shape: no corpus hit, no damage, no rule reports either form (`maintainer.md`, *Rare shapes are the lead's*); reading B would need a production change | rare shape, decided by the lead; listed in the PR's Review notes | 5e6637f |
| 5 | Skeptic | Spec wording suggestions of 02-skeptic.md (state the rule per gap; the owner-token list misses a finalizer's `~`) | Route to the spec author for the amendment, as internal wording | wording only, no output change | spec wording is internal | 5e6637f |
| 6 | Skeptic | Test reuse: tag `AttributedAccessorListInsideJoinTests` with FMT-BREAK-027, fix `ParamAndTypevarListsOnOtherOwnersKeepTheirOutput` summary | Test implementer decides under coverage-first, per 02-skeptic.md | coverage-first | tests are internal | 408e475 |

## Follow-up candidates
- RH5523/RH5524 analyzers report `param:` lists on methods and setters, but their specs name only a parameter's lists — spec gap, consistent behavior, no damage, no corpus hit (01-spec-author.md) → **register** (passes no filter condition); sightings added by 02-skeptic.md: `[param: A]⏎~C()`, `[param: A]⏎event Action E1;`

## Worklist / next step
- 01 spec author done (51c402a), lane check confirmed tests.
- 02 skeptic done (de90691): both issues proceed; no escalation 10 (declaring unsupported deletes nothing).
- 03 spec author amendment done (5e6637f): decisions 2, 4, 5 written into FMT-BREAK-027/-068. No open output questions before the test implementer.
- 04 test implementer done (408e475): new ParamAndTypevarListOnOtherOwnerPlacementTests, RH5523/RH5513 parity tests, tags added; all pass on unchanged code.
- 05 cleaner done (302e54c): clean, no changes, Release build 0 warnings.
- 06 spec checker done (dbe3aa8): consistent, no findings.
- Next: validator (07) on final tree; then note, register entry, delete sdd/work, trigger commit, PR.
