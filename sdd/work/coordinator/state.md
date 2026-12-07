# Coordinator state

Active milestone: none. Branch: `coordinator`.

Milestone numbers: 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, vNext = 2. Released: v1.6.0. Milestone 1.7.0 (15) has no open issue: the maintainer closes it after the release.

## Decisions

## Plan

## Coordinator command changes (collected; applied in one pull request to `main` at `finish`)

- Section 4 step 5 and section 2 step 4: the answer shows only the start-now set; drop the after-merge list from the answer (it stays in `Plan`).
- Section 4 step 3 and section 3 step 2: the coordinator does no premise or reachability checks of its own and decides no closes; it plans order and file conflicts only. Premise checks, pinning tests, and closes belong to the squad runs.
- Section 3 (`triage`): ask only the placement question; do not pose the output questions issues carry — the squad run asks them. Inventories for triage report placement and file sets only.
- Section 6 (runs): a run passes `squad/several-issues.md` as written — one lane per issue as `squad/lead.md` section 3 picks it, one shared mechanism (component, decision, or helper; not just an area), at most 3 issues and 2–3 rules or fixes; when in doubt, singletons. The planning agent reads `squad/several-issues.md` and the latest `squad/notes/` before grouping.
- Delegation (section 1): planning agents report file sets and dependencies, not verdicts on issues.

## Status

Status 2026-12-07 (f): finished 1.7.0, notes given (release check on 3cb9f17b6: no findings; notes in the branch history, commit "1.7.0 release check and notes"). Asked: open the pull request to `main` with the collected coordinator command changes (A open now, B later).

## Next

`/bump-version 1.7.0`, merge it, publish the GitHub release with the new tag `v1.7.0` on the bump commit, close milestone 1.7.0 on GitHub, then `/coordinator start 1.8.0`. Pending: the maintainer's answer on the coordinator command-change pull request.
