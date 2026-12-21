Role: spec checker
Commit: 6fd0d83
Verdict: consistent

My prompt carried no intended fix, suspected cause, or verdict; none was used.

## thoenissen/Reihitsu#2250

### Findings
_None._

### Checked
Change doc `sdd/changes/2026-12/embedded-statement-lines.md` is Accepted, has `Visible output changes` and `Decisions`, no task list; every listed change has a recorded answer (Q3A, Q5C, Q6, Q10A, Q11', Q12'C, Q13). FMT-BREAK-070/071 added with `Why:` and examples; FMT-INDENT-004 and FMT-SWITCH-003 changed as the change doc lists; `sdd/formatter-architecture.md` updated. New tests tag FMT-BREAK-070 (22), FMT-BREAK-071 (10), FMT-INDENT-004, FMT-SWITCH-003; the 05 table names them.

## thoenissen/Reihitsu#2232

### Findings
_None._

### Checked
FMT-PIPE-041 added; FMT-PIPE-017/018/024/036, RH3208-003, RH5403-003 changed as the change doc lists; RH5204 unchanged (Q13). Tests tag FMT-PIPE-041 (29), FMT-PIPE-036, RH3208-003, RH5403-003, SHARED-FIX-007. Rule pages RH3208/RH5403 have no label content and need no edit.

## Whole run

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | None | – |

## Checked
1. ok — change doc required (new requirements), Accepted, decisions recorded.
2. ok — each diff behavior has a requirement; format followed.
3. ok — FMT-BREAK-070, -071, FMT-PIPE-041 are the next free numbers, sorted in `requirement-ids.txt`, none reused.
4. ok — owners exist: `scripts/test.sh --no-install --project architecture` passed: `Passed!  - Failed: 0, Passed: 331, Skipped: 0, Total: 331`.
5. ok — no rule page affected.
6. ok — no output question open; follow-ups F1, F5 (`issue`) and F2, F4 (`register`) sit under `Follow-up candidates` in `00-lead.md`.
7. ok — every new requirement has covering `[Requirement]` tests; the architecture result is quoted above.
8. ok — tags match the 05/07 tables and the spec authors' `Examples for the tests`.
9. ok — `sdd/work/` holds only this run's directory (the lead deletes it before publishing).
