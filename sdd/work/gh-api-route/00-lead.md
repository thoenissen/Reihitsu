# Lead — gh-api-route

- Issue: thoenissen/Reihitsu#2156 — `agent-filed` (goals are proposals). Labels: maintenance, agent-filed. Milestone 1.8.0.
- Slug: `gh-api-route`
- Branch: `claude/squad-2156-40sjx1` (designated by the session)
- Draft PR: #2161
- Lane: **tooling** — the issue changes only `CLAUDE.md`, `squad/**`, `.claude/**` (and possibly `sdd/policy.md`-style agent instructions), which the lane-check table classifies as tooling.
- Roles run: implementer → spec checker → auditor → validator; issue manager only if follow-up candidates exist.
- Roles skipped: spec author and skeptic (not in the tooling lane); test implementer (no test covers these Markdown files — `rg` over `tests/` and `src/` finds no reference to the wrappers' `tools:` lists or to `mcp__github`); cleaner (the diff changes no C# file and no file the build reads).

## Maintainer clarifications

- Coordinator comment of 2026-12-07 (agent text under the maintainer's account, carrying the agent footer, so a proposal, not a clarification): milestone 1.8.0; the squad tooling issues run one at a time, this one first, because they all edit `squad/lead.md` and the role files.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Change doc for this process change? | None. The reason for the route (cloud sessions expose `gh api` REST through the proxy and no `mcp__github__*` tools; GraphQL and porcelain are refused) is stated where the route is documented. | The tooling lane runs no spec author; the change adapts the access route to the environment rather than changing a squad rule's substance; the lane admits a tooling diff with or without a change doc. | Process files only; no end-user surface. | — |
| 2 | Implementer | Marking the PR ready for review has no plain REST call | In cloud sessions the proxy serves `POST repos/<owner>/<repo>/pulls/<n>/ccr/ready_for_review` (also `convert_to_draft`, `review_threads`, `auto_merge`); document that call in `squad/README.md` *Reaching GitHub* and `lead.md` section 8 step 7, and ask the maintainer to mark the PR ready only where that endpoint is unavailable (a local session). | The harness of cloud sessions documents these endpoints; keeps the step working in the common case. | Process files only. | 8875043 |
| 3 | Implementer | Milestone writes in the coordinator | Keep them with the maintainer, as the implementer proposed. | Matches `triage.md` and coordinator `start`; the issue asks only for the route, not for new delegation. | Process files only. | add266f |

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Last step finished: claim, lane claimed.
- Last handover: 01-implementer.md (tests pass, lane confirmed).
- Implementer correction done (8875043).
- Next step: spec checker.
