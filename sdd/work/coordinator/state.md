# Coordinator state

Active milestone: none. Branch: `coordinator`.

Milestone numbers: 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, vNext = 2. Released: v1.6.0. Milestone 1.7.0 (15) has no open issue: the maintainer closes it after the release.

## Decisions

- 2026-12-07 · coordinator command changes: 1A — pull request #2154 opened with the five collected changes.
## Plan

## Status

Status 2026-12-07 (g): PR #2154 opened (coordinator command changes, branch `claude/focused-dirac-k6ut9n`).
Status 2026-12-07 (f): finished 1.7.0, notes given (release check on 3cb9f17b6: no findings; notes in the branch history, commit "1.7.0 release check and notes"). Asked: open the pull request to `main` with the collected coordinator command changes (A open now, B later).

## Next

`/bump-version 1.7.0`, merge it, publish the GitHub release with the new tag `v1.7.0` on the bump commit, close milestone 1.7.0 on GitHub, then `/coordinator start 1.8.0`. Merge PR #2154 (coordinator command changes) before `start 1.8.0`.
