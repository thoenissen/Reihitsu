# Lead state

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2504 (`agent-filed`: goals are proposals) |
| Slug | comment-removal-joins-tokens |
| Branch | claude/bold-hawking-d27gyh |
| Pull request | #2505 (draft claim) |
| Lane | bug-fix |

**Lane reason.** Reported observed-versus-expected difference against the unchanged SHARED-FIX-003; no change doc. RH5104-004 as written demands the wrong result, so the spec author writes a clarification.

**Roles.** Spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped.

**Intake check.** `scripts/apply-fix.sh RH5104` on 12 fixtures (LF and CRLF) on `main`: the goal does not hold. `return/* c */ a;` → `returna;`, `int/* c */ x` → `intx`, `goto/* c */ x` → `gotox`, `a -/* c */ -b` → `a --b` (invalid results); `a +/* c */ ++b` → `a +++b`, `a -/* c */--b` → `a ---b` (`fixed`, changed meaning). The forms the issue lists as fixable are fixed correctly today.

**Maintainer clarifications.** None. The two issue comments carry the agent footer; the later one says #2502 is merged (#2503) and this issue runs alone.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Is a change doc required? | No | The fix brings the code back to SHARED-FIX-003; the spec gains a clarification | SHARED-FIX-003 is unchanged and demands that the fix is withheld | – |
| 2 | Spec author | Requirement of its own or exception in RH5104-004? | Own requirement RH5104-012 | Matches the other withholding requirements | Spec structure | 95b56ab |
| 3 | Spec author | Judge the removal of the reported comment alone, or of every comment between the tokens (as RH3201-006)? | The reported comment alone | The wider check would withhold the safe fix for the first of two adjacent comments, which is offered today | Keeps today's safe output | 95b56ab |
| 4 | Spec author | Withhold the fix or keep a space? | Withhold | The issue and SHARED-FIX-003 ask for it; a space contradicts RH5104-004 | SHARED-FIX-003 demands it | 95b56ab |
| 5 | Skeptic | RH5104-012: third bullet and `Why:` | Correct both as skeptic findings 1 and 2 say | The bullet contradicts the second bullet and safe pairs; RH6025 supplies the space except behind a prefix operator | Today's correct outputs stay | 3e5d1f9 |
| 6 | Skeptic | Which owner decides whether two tokens join? | The existing shared owner in `Reihitsu.Core`, `TokenSeparationUtilities`; no copy of RH3201's private check, and RH3201 is not changed | Agreed with a full reparse on every compiling gap, needs no second copy and no reparse per diagnostic | Component choice | – |
| 7 | Skeptic | Issue goals | The exception is recorded in RH5104-012, referenced from RH5104-004; the whole class is covered, not only the listed inputs | Same purpose, stated by its cause | SHARED-FIX-003 demands it | – |
| 8 | Validator | Run the default test projects one after the other? | Side by side after one Release build, at most three at a time | Same tests in less waiting time; departs from the validator's role file | Test procedure | – |

**Audited SHA:** 87bdf65 (pass, no findings). Next: validator, then publish.

## Follow-up candidates

- `register` — deciding the RH5104 fix for every comment of one long argument list grows faster than linearly (`04-test-implementer.md`): about 0.47 s for 2000 comments, 0.01 s for 250, on unchanged code. No damage, no corpus hit.
