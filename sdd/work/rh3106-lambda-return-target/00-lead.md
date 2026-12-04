# Lead — rh3106-lambda-return-target

- Issue: thoenissen/Reihitsu#2049 — RH3106: an empty list returned by an anonymous function with a delegate target from a conditional or switch is not reported. Labels: `bug`, `analyzer`, `agent-filed` (goals are proposals).
- Slug: `rh3106-lambda-return-target`
- Branch: `claude/magical-johnson-whv072` (session-designated). Draft PR: thoenissen/Reihitsu#2080.
- Lane: **bug fix** — the issue reports an observed-versus-expected difference against an existing requirement (RH3106-003); no change doc expected.
- Roles: skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. Spec author skipped (bug-fix lane: only for a clarification; none needed so far).
- Maintainer clarifications: none (the issue has no comments).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Architecture finding (FC-044): the analyzer's "takes its natural type" decision rests on a stand-in probe whose rebinding also retypes enclosing conditional/switch/array expressions; second instance of the cause after the implicitly typed array case. | Change the structure in this run: the decision reads the computed binding outcome where the API returns it (by the cause), never a guard per enclosing-expression kind (by the cells). Escalation 9 only if it adds > ~100 production lines or a new type. | `findings.md` *Refuse by the cause* and FC-044; refusing is not available because RH3106-003 requires these reports and the class is the issue's own. | RH3106-003 is unchanged and already demands the reports; no output is newly decided. | 0322792 |
| 2 | Skeptic | Issue goals: "same under `var` / one-element `new[]`" claim, the 54/42 fixture counts, and "Fix All per family". | Drop the stale `var`/`new[]` claim and the counts; one Fix All test for the class instead of one per family; a test per family (conditional, switch arm, lambda return, array element, non-array consumer) stays. | Skeptic evidence: both already reported today; counts are unverifiable and replaced by the enumeration. | Test structure only; outputs follow RH3106-003. | — |
| 3 | Implementer | The analyzer and its code fix (`KeepsMeaningAsync`) now each state the same check — binds as before without the list and keeps the same converted type (`findings.md`: an analyzer and its code fix owning one decision; the narrow fix added the copy). | Change the structure in this run: one shared owner for that check, used by both the analyzer and the code fix, in the component that already holds `BindsAsBefore` or in RH3106's own code, whichever keeps it smallest. | `findings.md` *Architecture findings*: the narrow fix itself added a second statement of the rule; the change stays within the run's components and is a few lines. | Internal structure only; outputs unchanged. | 0a62917 |

## Follow-up candidates

None yet.

## Audited SHA

bd94ea862e149ce20fe462ee9e8e90abb5d43e53 (pass, no findings)

## Open worklist / next step

- Skeptic (01): proceed, no output questions, no follow-ups.
- Test implementer (02): reproduced; 38 failing tests in RH3106...LambdaReturnTests (970ed65). 
- Implementer (03): tests pass, +18/-6 in the analyzer (0322792). Decision 3 done (0a62917, shared Core member `BindsAsBeforeWithSameConvertedType`). Cleaner (04) clean; spec checker (05) consistent; auditor (06) pass at bd94ea8. Next: validator, then publish.
