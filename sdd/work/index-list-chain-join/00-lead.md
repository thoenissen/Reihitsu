# Run index-list-chain-join

- Issue: thoenissen/Reihitsu#2142 — `agent-filed` (goals are proposals), labels `bug`, `formatter`; milestone 1.7.0.
- Slug: `index-list-chain-join`
- Branch: `claude/upbeat-hawking-khy678` (session-designated); draft PR thoenissen/Reihitsu#2151.
- Lane: **bug-fix**. Reason: the issue reports an observed-versus-expected difference against unchanged requirements (FMT-BREAK-014 one-line join of an index list, FMT-PIPE-004 one-pass idempotency); the expected output is the one those requirements already demand.
- Roles: spec author (clarification only: the issue's "Done when" asks that FMT-BREAK-014's wording state the one-pass judgment of when an element spans lines), skeptic (premise and reachability), test implementer (reproduction), implementer, cleaner, spec checker, auditor, validator. None skipped.
- Maintainer clarifications: the triage comment on the issue is agent text (it carries the agent footer). In summary: milestone 1.7.0, an own run because the defect is in a join 1.7.0 ships; the shared judgment behind it (list joins predicting later in-phase rewriters) gets one owner later in thoenissen/Reihitsu#2149. So the structural single-owner change is out of scope here.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Last step: claim, prepare.sh green (SDK 11.0.100 installed).
- Next: spec author (01).
