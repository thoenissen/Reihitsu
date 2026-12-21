# Lead — core-dead-public-members

- Issue: thoenissen/Reihitsu#2220 — `agent-filed` (goals are proposals). Labels: maintenance, agent-filed. Milestone: Backlog.
- Branch: `claude/quirky-goldberg-vjfgav` (session-designated). Draft PR: thoenissen/Reihitsu#2393.
- Slug: `core-dead-public-members`
- Base: `origin/main` 9d2887a4c4f863071ac494aba78564f4571a0fbb

## Intake check

The issue's input is code removal; no repository script runs it, so no script-based intake check applies. A name search on `main` (9d2887a) finds all six members still declared, four referenced nowhere else and two referenced only by their own Core tests — the goal does not hold yet.

## Lane

**Bug fix.** The change removes production members of `src/Reihitsu.Core` (production paths) and tests, with no change doc and no visible output in question (`Reihitsu.Core` is internal per `sdd/policy.md`, *Supported inputs*). The issue's `Lane: bug-fix` line agrees.

Roles: skeptic (premise: are the members really unused, does any assertion only live in the removed tests, is the optional architecture test worthwhile) → test implementer (removes tests that exist only for the removed members; writes any test the skeptic shows is needed; no reproduction applies since there is no failing behavior) → implementer → cleaner → spec checker → auditor → validator. Spec author skipped: no spec clarification needed unless a spec names these members (none does: no Markdown hit on `main`).

## Maintainer clarifications

Only an agent triage comment (parked in Backlog); no maintainer clarification.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

- Last step: claim, prepare, 00-lead.
- Next: skeptic.
