# Lead: space-behind-comment

Role: lead
Commit: 1787428759e21d75d77a30710c2475bdc3072d56 (origin/main at the claim)
Verdict: running

Issues: thoenissen/Reihitsu#2040 (agent-filed), thoenissen/Reihitsu#1556 (agent-filed)
Slug: space-behind-comment
Branch: claude/dreamy-bell-thbvyh

## Lane

`behavior-change`, for both issues.

- #2040 names an output question (keep today's output, or keep one space behind the comment).
- #1556 asks for the space behind a comment in front of a parameter's attribute list; the issue itself calls it a behavior question when no requirement decides against it. The example of FMT-SPACE-013 (`M( /* four */ a)` gives `M( /* four */a)`) shows the output the issue calls a loss, so it is no bug against the spec.

Roles: all eight of the lane; the issue manager only when there are candidates marked `issue`. None skipped.

## Intake check

Run with `scripts/format.sh` on `origin/main`, LF; a second pass changed nothing (idempotent).

- #2040: the goal does not hold yet. `N(/* lead */ static (int x) => x + 1);` gives `N(/* lead */static (int x) => x + 1);`; the same with `async`, `(int x) =>`, `static delegate`, `a`, and `-a`. A space the author wrote is removed also in `(/* lead */ a, 2)` (tuple) and `b[/* lead */ a]` (element access). `N(/* lead */ );` gives `N(/* lead */);`.
- #1556: the goal does not hold yet. `void M(/* c */ [A] int a)` gives `void M(/* c */[A] int a)`; `void O(/* c */ int a)` gives `void O(/* c */int a)`.

## Clarifications from the maintainer

- Triage decision: both issues are one run, because they are the same missing space behind a delimited comment after `(`. The comment carries the agent footer, so it is a proposal, not a clarification; the maintainer named both issues in the prompt.
- Slow commands: the maintainer asked that slow commands finish sooner. Every check still runs; independent slow parts (test projects, for example) run at the same time in one call, without overloading the machine (4 cores, 15 GB). Measuring scripts stay around a minute.

## Environment

The .NET 11 SDK (11.0.101) is installed in `/root/.dotnet`; the scripts find it.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Claimed. Next: spec author (shape question first).
