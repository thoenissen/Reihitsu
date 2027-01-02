# Run: label-colon-space-before

- Issue: thoenissen/Reihitsu#2615
- Branch: `claude/issue-2615-label-colon-space-before`; draft PR: #2629
- Lane: behavior-change — the run requests new formatter output for a gap FMT-SPACE-042 leaves undecided, so it needs a change doc
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager when there are candidates. Skipped: none
- Next step: spec author

## Intake check

The goal does not hold on `main` (fdd8624). `scripts/format.sh` on a file with `K :M(x);`, `case 3 :`, `case 4 : break;`, `case > 5 when x < 9 :`, and `default :` keeps the space in front of every colon: `K : M(x);`, `case 3 :`, `case 4 :`, `case > 5 when x < 9 :`, `default :`.

## Maintainer answers

None yet. The issue reports a maintainer decision; it is a proposal until the maintainer says so in this session's chat.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.
