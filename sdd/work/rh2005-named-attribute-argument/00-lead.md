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

## Follow-up candidates

None.

## State

Next: skeptic.
