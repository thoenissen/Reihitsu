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

## Follow-up candidates

(none)

## Worklist / next step

- Claim done (empty commit pushed, draft PR #2276, `scripts/prepare.sh` green).
- Next: spec author writes the split (`01-spec-author.md`).
