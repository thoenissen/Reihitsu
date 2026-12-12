# Lead — split-line-breaks-spec

- Issue: thoenissen/Reihitsu#2275 — `agent-filed` (goals are proposals). Milestone 1.8.0. No maintainer clarifications (no comments).
- Branch: `claude/loving-heisenberg-xj1mrr` (session-designated). Draft PR: thoenissen/Reihitsu#2276.
- Slug: `split-line-breaks-spec`.
- Intake check: text goal, read on `main` (50b7ae2): `sdd/specs/formatter/line-breaks.md` is still one file of 9348 lines; no `line-breaks-*.md` exists. The goal does not hold yet; the run goes on.
- Lane: **docs**. The change is a verbatim split of a spec file plus index and link updates under `sdd/`; all paths are text by the lane-check table. No behavior change, no change doc (record reorganization of a spec, not a behavior change).
- Roles run: spec author (writes every path), spec checker. Skipped: skeptic, test implementer, implementer, cleaner, auditor (docs lane); validator (no compiled file changes — rerun the decision if one does). Issue manager only if follow-up candidates appear.
- Output questions: none expected — no visible surface (`squad/maintainer.md`) is touched.

## Maintainer answers

(none)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Placement where the issue's table and the implementing type disagree (039, 040, 059 → joins; 060, 020, 042, 045 → lists-expressions; 063 stays in core) | Place by implementing type; 063 stays in core | The issue asks that each code owner sit in exactly one file and allows moves where the text shows it belongs elsewhere | Spec placement is internal; no requirement wording changes | b5977a1 |
| 2 | spec author | `ArrayInitializerBraceLineBreakRewriter` implements 046 but was missing from the old header | List it as a code owner of the lists-expressions spec | Adjacent record fix in the file the run rewrites; owner checks pass | Spec header only | b5977a1 |
| 3 | spec author | Shared non-goal bullet spans three areas | Split it by area, each area file pointing to the core non-goals | Removes the shared-bullet collision the issue names | Non-goal text only, meaning unchanged | b5977a1 |
| 4 | spec author | How IDs work when several files share a prefix | New bullet in `sdd/README.md`, *Requirement IDs* | The rulebook must state the shared-prefix case the split creates | Rulebook text only | b5977a1 |

## Follow-up candidates

(none)

## Worklist / next step

- Claim done (empty commit pushed, draft PR #2276, `scripts/prepare.sh` green).
- Spec author: text written (b5977a1, handover c1590ec); lane check docs confirmed; architecture tests 295/295.
- Next: spec checker (`02-spec-checker.md`).
