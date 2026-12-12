# Lead — enum-members-per-line

- Issue: thoenissen/Reihitsu#2178 — formatter: enum members one per line. Label `agent-filed` (goals are proposals). Milestone 1.9.0.
- Slug: `enum-members-per-line`
- Branch: `claude/exciting-noether-l12eth` (session-designated). Draft PR: #2281.
- Lane: **behavior change** — requested changed formatter output; `sdd/specs/formatter/line-breaks.md` (now split into a core spec and area specs) names the enum member list as a non-goal, so a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist.

## Intake check

`scripts/format.sh` on `enum E{A,B,C}` (fixture in /tmp) on `main` gives:

```csharp
enum E
{
    A, B, C
}
```

The goal (every member on its own line) does not hold yet; the run goes on.

## Clarifications

- The issue offers three options (A: every member on its own line always; B: one per line only past the line-length limit; C: as today).
- An issue comment under the maintainer's account records "1.9.0 question round, question 5, answer A": every enum member on its own line, always, whatever the line length; no blank line inserted between enum members. The comment carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text — a proposal, not a confirmed maintainer clarification. The layout is still confirmed with the maintainer in the output-question batch before the test implementer.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn the spec author.
