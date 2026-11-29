# Lead — modorder-declaration-kinds

- Issue: thoenissen/Reihitsu#1338 — `agent-filed` (goals are proposals). Milestone 1.7.0. No comments.
- Slug: `modorder-declaration-kinds`
- Branch: `claude/brave-hamilton-8aq2eb` (session-designated). Draft PR: #2034.
- Lane: **behavior change**. Reason: the issue asks RH7105 and RH7106 to report modifier lists of declaration kinds they do not report today (enum, destructor, local function, accessor) — new diagnostics on existing rules, with code fixes, and a widened SHARED-MODORDER-001; a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.
- Maintainer clarifications: none (no comments on the issue).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Spec author's internal choices (every accessor kind, qualifier inside SHARED-MODORDER-001, examples under RH7105-004/RH7106-004, parameter and anonymous-function non-goals, rule-page sentence) | Taken as proposed, pending the skeptic | Consistent with the issue and P11; no new requirement IDs | Spec structure only; visible changes are the change doc's list, asked as output questions | 8360462 |

## Follow-up candidates

- Modifier order on lambdas / anonymous methods (`async static () => ...`): a different construct, would need a new rule; formatter does not reorder them either. Source: 01-spec-author.md (it recommends filing nothing; kept as a candidate since neither unreachable nor rare).

## State

- Audited SHA: —
- Repair rounds: 0
- Last step: spec author done (8360462, change doc Draft), lane check confirmed.
- Next: skeptic (02).
