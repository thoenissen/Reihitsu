# Lead

- Run: thoenissen/Reihitsu#2564 (`agent-filed`: its goals are proposals), one issue
- Slug: `issue-2564-skipped-text-fixes`; branch `claude/issue-2564-skipped-text-fixes`; PR #2574 (draft)
- Lane: bug-fix — an observed-versus-expected difference against the unchanged SHARED-FIX-003
- Roles run: skeptic, spec author (for the clarification, after the skeptic), test implementer, implementer, cleaner, spec checker, auditor, validator
- Roles skipped: none
- Intake check: none. `scripts/apply-fix.sh` reports `parse-error` for both inputs, because it parses with the documentation mode `Parse`, in which the error of the skipped text is visible. No script runs the input in the mode `Diagnose`, so the premise check is the skeptic's
- Maintainer clarifications: none. The one comment on the issue is agent text that records the milestone and the run order

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Fix the two rules the issue names, or the whole class of eleven fixes? | The whole class | Same mechanism; the list grew with every variation, so a guard per rule misses the next member. The issue's goal is `agent-filed` | The unchanged SHARED-FIX-003 demands the withholding | — |
| 2 | Skeptic, architecture finding | Who owns the decision? | Refuse the class by its cause, stated once for every fix: no fix is offered for a diagnostic whose reported position lies in a trivia list that holds text the parser skips. RH7303 also looks at the region directive that belongs to the reported one. `ReihitsuCodeFixProviderBase` already owns the common refusals and is the owner; the Fix All paths that register no fixes follow it too | `squad/findings.md`, *Refuse the class first*; no corpus file of 2162 holds the shape | What is withheld beyond the failing fixes is withholding for a rare input class (`sdd/policy.md`, *Code-fix coverage*); the PR names the class | — |
| 3 | Skeptic | Does the refusal also look for a syntax error or a malformed comment? | No | The verdict stays the same in the modes `Parse` and `Diagnose`, and the check stays cheap | As 2 | — |
| 4 | Skeptic | Where is it specified, and is a change doc required? | One new shared requirement next to SHARED-FIX-003, referenced where a rule's spec lists what withholds its fix; no change doc, the lane stays bug-fix | It brings the code back to SHARED-FIX-003 and records the gap the refusal leaves | As 2 | — |
| 5 | Spec author | Does the fix of RH5601 get an exception, as in SHARED-FIX-015? | No | One rule without exceptions for a rare class; the author removes the stray token | As 2 | — |
| 6 | Test implementer | The RH7303 exception also takes the fix from a region elsewhere in the document, which SHARED-FIX-021 does not withhold: in this run? | Yes, as an adjacent fix; the test that pins it is written | Same component, small, and the refusal is not complete for the document without it | The unchanged RH7303 spec demands the fix for that other region | — |
| 7 | Implementer, disputed test | `RH3201DirectiveBehindCommentTests.DirectiveThatIsAnErrorAlreadyDoesNotDecideAboutTheFix` expects a fix next to a directive behind code, which the parser skips | The input of the test changes so that the erroneous directive stands in the trivia of another token than the reported comment; its expected values and purpose stay | SHARED-FIX-021 withholds the fix for the old input | The input does not compile (CS1040) and is a rare class whose fix is withheld (`sdd/policy.md`, *Code-fix coverage*); the unchanged RH3201-010, second paragraph, permits withholding there | — |

## Follow-up candidates

All from `01-skeptic.md`, *Follow-up candidates*:

- 1, RH7004 next to skipped text does not compile — `issue` (damages user code)
- 2, RH5022 removes the blank line that keeps a directive valid — covered by SHARED-FIX-021, confirmed by a test; no follow-up
- 3, RH7303 throws next to skipped text — covered by SHARED-FIX-021 and decision 6; no follow-up
- 4, RH2005 makes a `required` field `private` — `issue` (damages user code)
- Cleanup: three private looks for skipped text (`HeaderElementGapUtilities`, `TargetAttributePlacementCodeFixProviderBase`, `UsingDirectiveOrderingSafety`) — `register`

## Numbers

SHARED-FIX-021 is assigned to this run by the coordinator, final. No other open run holds a SHARED-FIX number, and there is no merge to wait for. If the run ends up not using it, tell the coordinator.

## State

- Audited SHA: da3b2dd7958199edd110a15a767627c40aecb6e6 (`08-auditor.md`: pass, text cleanup; one comment in `ReihitsuCodeFixProviderBase.cs`)
- Comment corrected at ae4b6a3f (`09-cleaner.md`), text-only proof passed, no second audit
- Validator passed (`10-validator.md`); lane check confirmed bug-fix; no escalation is open
- Next step: issue manager (RH7004, RH2005), note and register, delete this folder, publish
