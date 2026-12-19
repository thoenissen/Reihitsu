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

## Follow-up candidates
(none yet)

## Worklist / next step
- Next: spawn spec author (01).
