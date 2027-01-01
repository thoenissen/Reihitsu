# Run rh2005-named-attribute-argument

- Issue: thoenissen/Reihitsu#2582, labeled `agent-filed`; its goals are proposals. Its one comment is agent text (milestone placement) and carries no clarification of behavior.
- Branch: `claude/issue-2582-rh2005-named-attribute-argument`; pull request: thoenissen/Reihitsu#2584 (draft claim)
- Lane: bug-fix. An observed-versus-expected difference against SHARED-FIX-003: the fix result does not compile.
- Roles: spec author (clarification of RH2005-004), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager only when a candidate is marked `issue`.

## Intake check (`main` at 909710e)

`scripts/apply-fix.sh RH2005`, LF and CRLF alike:

| `[My(Value = 1)]` stands | Result |
|---|---|
| on a member of the attribute class | `invalid-result` |
| on a nested type | `invalid-result` |
| in another part of a `partial` class | `invalid-result` |
| `[Derived(Value = 1)]` inside the base attribute class | `invalid-result` |
| on a member, inside `#if NEVER` | `fixed` (the script compiles without `NEVER`) |
| `[Obsolete(nameof(Value))]` inside the class | `fixed` |

The goal does not hold yet; the run goes on.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Is a change doc required, since RH2005-004 changes its text? | No; bug-fix lane with a clarification | SHARED-FIX-003, unchanged, forbids the result; RH2005-004 states a reason that is false for this case | An unchanged requirement demands the withheld fix | - |
| 2 | Order | Does the skeptic run before the spec author? | Yes | In a bug fix the skeptic checks the premise, and the clarification then starts from the class it enumerates | Order of roles only | - |
| 3 | Skeptic | Which excluded code inside the type's body withholds the fix (internal choice 1)? | Option A: a field's name whose next token is `=`, or which ends its piece of excluded text | It follows the cause and closes every failing cell of group 2; the excluded assignment it also refuses is rare (no corpus hit) | SHARED-FIX-003 demands the withheld fix; refusing the rare class next to it is `sdd/policy.md`, *Code-fix coverage* | - |
| 4 | Skeptic | Is an active named argument that names the field only in another build part of the run (internal choice 2)? | Yes: in a file with a conditional directive, an active named attribute argument inside the body counts by its name; without one, by what it binds to | Same position, same CS0617, a cheap check | As row 3 | - |
| 5 | Skeptic | Where does the requirement live (internal choice 3)? | A requirement of its own, RH2005-007, stated by its cause; RH2005-004 points to it | RH2005-004 is about references outside the type | Spec structure only | - |
| 6 | Spec author | Does an active name in an attribute's argument list also count when a conditional directive hides the token behind it (internal choice 1)? | Yes, as written in RH2005-007 | Same CS0617 in the other build, same cheap test as row 3 | As row 3 | - |
| 7 | Spec author | Which file decides whether there is a conditional directive (internal choice 2)? | The file that holds the name | The field's file would miss another part of a `partial` type | As row 3 | - |
| 8 | Implementer | The change touches the shared `ExcludedCodeUtilities` | Keep it | Only RH2005 uses the changed overload; the RH2001 and casing-rename tests pass | Structure only | 286d6ba |
| 9 | Validator | Does the validator wait for the auditor, and run the default set in one go? | No: it runs next to the auditor, and runs the test projects in two lanes at the same time over one Release build; every project still runs. Any compiled change after the audit runs it again | The session was told to keep slow commands short by running independent parts at the same time | Order and duration of checks only | - |
| 10 | Auditor, finding 1 | How is a field that only another build declares in the same declaration handled? | Repair round 1: withhold the fix for the class by its cause, a conditional directive inside the declaration behind its first modifier, up to the trivia in front of its `;`; never reconstruct the other build's names | A rare class (no corpus hit); `sdd/policy.md`, *Special cases do not grow the source*. It also refuses a field with a conditional initializer | SHARED-FIX-003 demands the withheld fix; the harmless neighbours are a rare class | - |
| 11 | Auditor, finding 1 | The validator's run next to the audit | Stopped; it runs again on the repaired tree | The compiled code changes | Order of checks only | - |
| 12 | Spec author, repair 1 | Does the refusal of row 10 stand in RH2005-007 or in a requirement of its own? | Its own, RH2005-008 | The same cause also breaks references from outside the type (RH2005-004) | Spec structure only | 9a62e29 |
| 13 | Auditor, finding 2 | A test-only finding: no test pins the lower boundary of RH2005-008 | Repair round 2: test implementer, then the lane's checks again; the validator's run is stopped and repeated on the final tree | The production code is right; the tree changes | Tests only | - |

## Follow-up candidates

| # | Candidate | Handover | Decided |
|---|---|---|---|
| 1 | RH2005: active code outside the type names the field only in another build; the fix result reports CS0122 there. The same issue holds the named argument whose attribute brackets only an excluded branch writes (CS0617) | 01-skeptic.md, follow-up candidate 1; 02-spec-author.md, follow-up candidate 1; 07-auditor.md, follow-up candidate 1 (two more forms, both decided by a directive in another file: a conditional `global using` alias and a conditional base class) | issue (damages user code: the result does not compile) |
| 2 | RH2005: excluded code that starts inside the type's body and closes it, then reads the field; the fix result reports CS0122 there | 01-skeptic.md, follow-up candidate 2; 15-auditor.md, follow-up candidate (two more forms: an excluded branch that opens a nested type around the field, and one that closes the type while active code reads the field) | issue (damages user code: the result does not compile) |

## State

Audited a1a0a1d (07-auditor.md): one high finding, closed by repair round 1 (RH2005-008, a0cb2e9). Audited cbf0fc3 (15-auditor.md): one medium finding, test only. Repair round 2 worklist: finding 2 -> test implementer; then cleaner, spec checker, auditor on the repair, validator. Done: test implementer (3ce4b57), issue manager (issues 2585 and 2586). Cleaner: clean. Running side by side: spec checker, auditor (repair round 2), validator. Then publish.
