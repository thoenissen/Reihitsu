# Run: doc-element-end-tag

- Issue: thoenissen/Reihitsu#961 (`agent-filed`: goals are proposals).
- Branch: `claude/festive-rubin-r2wi7g` (designated by the session).
- Lane: behavior-change. Triage reclassified the issue as an extension; FMT-DOC-010 today keeps case 1 and FMT-DOC-009 leaves inline elements undecided, so requirements change and a change doc is due.
- Roles: all eight, plus the issue manager when there are candidates marked `issue`. None skipped.

## Intake check

`scripts/format.sh` on `main` (c0c1e29) with the issue's inputs: neither goal holds yet.

- Case 1 (summary whose second content line carries `</summary>`): left unchanged. A `<param>` and a `<returns>` of the same shape are left unchanged as well.
- Case 2 (`<b>` wrapping inside `<remarks>`): `<b>` is rebuilt, its start tag at the end of a prose line and its end tag on a line of its own. `<c>` behaves the same.

## Maintainer clarifications

The comments on thoenissen/Reihitsu#961 and thoenissen/Reihitsu#915 carry the agent footer, so they are proposals and not maintainer answers.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next: spec author.
