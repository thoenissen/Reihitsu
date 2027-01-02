# Run rh5403-shared-lines

- Issue: thoenissen/Reihitsu#2613 · branch `claude/issue-2613-rh5403-shared-lines` · draft PR #2633
- Lane: behavior-change. The issue names an output question (which output the RH5403 fix gives inside one-line code), and withholding a fix today's RH5403-003 offers changes a requirement.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue`. Skipped: none.

## Intake check

`scripts/apply-fix.sh` on `main` (fdd8624), LF and CRLF, one fixture per member of the issue: the goal does not hold yet.

- RH5403 on `F`, `G`, `H`: fixed, with exactly the outputs the issue quotes.
- RH5417 on `F`, `G` and RH5405 on `H`: reported and fixed when they run first.
- RH5405, RH5406, RH5402 on the original input otherwise as the issue states; the diagnostics on the output of the RH5403 fix were not run separately.

## Maintainer clarifications

None in this session's chat. The issue's sentence about a maintainer decision is a proposal (`sdd/policy.md`, *Issue intake*).

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- RH3208 fix takes away the RH5417 report in one-line code (01-spec-author): no damage, no corpus hit -> `register`.

## State

Last step: claim and intake check. Next: spec author (done: shape question, 01) -> skeptic's table check (02) -> first output batch.
