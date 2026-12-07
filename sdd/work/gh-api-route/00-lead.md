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
| 1 | Lane | Change doc for this process change? | None (revised by decision 5). The reason for the route (cloud sessions expose `gh api` REST through the proxy and no `mcp__github__*` tools; GraphQL and porcelain are refused) is stated where the route is documented. | The tooling lane runs no spec author; the change adapts the access route to the environment rather than changing a squad rule's substance; the lane admits a tooling diff with or without a change doc. | Process files only; no end-user surface. | — |
| 2 | Implementer | Marking the PR ready for review has no plain REST call | In cloud sessions the proxy serves `POST repos/<owner>/<repo>/pulls/<n>/ccr/ready_for_review` (also `convert_to_draft`, `review_threads`, `auto_merge`); document that call in `squad/README.md` *Reaching GitHub* and `lead.md` section 8 step 7, and ask the maintainer to mark the PR ready only where that endpoint is unavailable (a local session). | The harness of cloud sessions documents these endpoints; keeps the step working in the common case. | Process files only. | 8875043 |
| 3 | Implementer | Milestone writes in the coordinator | Keep them with the maintainer, as the implementer proposed. | Matches `triage.md` and coordinator `start`; the issue asks only for the route, not for new delegation. | Process files only. | add266f |
| 4 | Auditor (pass, text cleanup) | Owner of the five Markdown findings in tooling-lane process files | Route all five, plus the auditor's "clearing a milestone" hint, to a fresh implementer as one worklist; findings 1–4 as suggested; finding 5: move the call table to a new part `squad/github.md`, keep a short route statement in `squad/README.md` and list the part under *Parts*. Prove with `verify-text-only` against the audited SHA; no second audit if it passes. | The implementer wrote these files; the tooling lane runs no spec author; findings are text-only. | Process files only. | a40a607 |
| 5 | Auditor hint | Change doc after all? | Yes: a process change doc under `sdd/changes/2026-12/` (`Affected requirements: none — process change`), written by a spec author spawned for that file only, after the implementer repair. | `squad/lead.md` *Notes* and `squad/notes/README.md` require a rule drawn from run notes to state its reason in a process change doc; precedent in `sdd/changes/2026-11/squad-*.md`. The lane admits a tooling diff with a change doc. | Process files only. | 35b701c |

## Follow-up candidates

(none yet)

## State

- Audited SHA: 1bd87cb97cbd916d35a39281beb2477a1e7da66d (auditor: pass, text cleanup, 03-auditor.md)
- Last step finished: claim, lane claimed.
- Last handover: 01-implementer.md (tests pass, lane confirmed).
- Implementer correction done (8875043).
- Spec checker: consistent (02). Auditor: pass, text cleanup (03).
- Implementer text repair done (a40a607, 04-implementer.md; verify-text-only PASS against the audited SHA; clearing an issue milestone kept with the maintainer, per decision 3).
- Change doc written (35b701c, 05-spec-author.md).
- Next step: validator, publish.
