# Run: label-colon-space-before

- Issue: thoenissen/Reihitsu#2615
- Branch: `claude/issue-2615-label-colon-space-before`; draft PR: #2629
- Lane: behavior-change — the run requests new formatter output for a gap FMT-SPACE-042 leaves undecided, so it needs a change doc
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager when there are candidates. Skipped: none
- Done: spec author's shape question (`01-spec-author.md`), skeptic's table check (`02-skeptic.md`)
- Waiting: the first batch of output questions is posted in the chat (question 1, options A, B, C, plus the standing offer)
- Next step: record the answer, then continue or respawn the spec author for the full draft, then a fresh skeptic for the full check

## Intake check

The goal does not hold on `main` (fdd8624). `scripts/format.sh` on a file with `K :M(x);`, `case 3 :`, `case 4 : break;`, `case > 5 when x < 9 :`, and `default :` keeps the space in front of every colon: `K : M(x);`, `case 3 :`, `case 4 :`, `case > 5 when x < 9 :`, `default :`.

## Maintainer answers

None yet. The issue reports a maintainer decision; it is a proposal until the maintainer says so in this session's chat.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape question | Which of the skeptic's table changes to take | All: option C (keep `main`), the missing rows with RH6025's two rows merged, `case int? [] :` dropped, `case Z > 0 ? 2 : 3 :` added | They complete the question | The output itself is asked | - |

## Follow-up candidates

None yet.
