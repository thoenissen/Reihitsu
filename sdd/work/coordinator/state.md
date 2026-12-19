# Coordinator state

Active milestone: none. Branch: `coordinator`.

Milestone numbers: Backlog = 20, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.7.0; 1.8.0 (16) finished, release pending.

## Decisions

## Plan

## Status

Status 2026-12-19 (f): bump PR #2339 open (adds the compiler toolset reference); its follow-up #2340 is on 1.9.0, recorded in roadmap 1.9.0 (runs once a stable SDK ships Roslyn 5.13).
Status 2026-12-19 (e): notes amended on the maintainer's request: heads-up and Upgrading name the `Microsoft.Net.Compilers.Toolset` 5.13.0 package reference, because the current SDK ships Roslyn 5.12.
Status 2026-12-19 (d): finished 1.8.0, notes given, TRIVIA-FREE: 10 / 1868 passed (0.5 %) (src 5/983, Scruffy 5/885; v1.7.0: 10 / 1858).

## Next

`/bump-version 1.8.0`, merge it, publish the GitHub release with the new tag `v1.8.0` on the bump commit, close the milestones 1.8.0 (16) and 1.7.0 (15) on GitHub, then `/coordinator start 1.9.0`.
