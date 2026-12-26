# Lead record — directive-behind-moved-comment

- Issue: thoenissen/Reihitsu#2502 (`agent-filed`: its goals are proposals)
- Branch: `claude/vibrant-bohr-s4c5mc`; draft PR 2503
- Lane: bug-fix. A fix result that does not compile violates the unchanged SHARED-FIX-003; no intended behavior changes, so no change doc is expected.
- Roles: spec author (records the withheld fix in `sdd/specs/analyzer/RH5104.md`, a clarification), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.
- Intake check on `de3226e`: the issue's goal does not hold yet. `scripts/apply-fix.sh RH5104` gives `invalid-result` under LF and CRLF for `a++; /** x */ #pragma warning disable CS0618` and for the same line with `/** */`. With an ordinary `/* x */` in that place the fixture is `parse-error`: the input itself does not compile.
- Maintainer clarifications: none. The one comment on the issue carries the agent footer and is agent text; it names thoenissen/Reihitsu#2447 (RH8302) and thoenissen/Reihitsu#2492 (RH3201) as the same shape in other fixes.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Extend RH5104-007 or a requirement of its own? | RH5104-011 on its own, stated by its cause | The reason differs from RH5104-007 | Same outputs either way | 9301278 |
| 2 | spec author | Withhold the fix, or also move the directive to its own line? | Withhold | Rare shape, no corpus hit; `sdd/policy.md`, *Code-fix coverage* | Withholding for a rare class is no output question | 9301278 |

## Follow-up candidates

None.

## State

- Done: spec author (01). Next step: skeptic (02).
