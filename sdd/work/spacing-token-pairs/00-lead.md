# Lead record — spacing-token-pairs

- Issue: thoenissen/Reihitsu#2359 (`agent-filed`: its goals are proposals)
- Branch: `claude/issue-2359-spacing-token-pairs`; PR: #2570 (draft claim); base `f3add54`
- Lane: behavior-change — the issue asks for new diagnostics and names output questions. All eight roles run.
- Last step finished: claim, intake check, lane. Next step: spec author (first pass, shape questions).

## Intake check

`scripts/apply-fix.sh --diagnostics-only` on one fixture holding `M (x)`, `arr [0]`, `typeof (C)`, `default (int)`, `sizeof (int)`, `global ::System`, `s[1 .. 2]`, `s[1 ..]`, `new[] {1, 2}`, `new List<int> {1, 2}`, `M(x)switch`, `case 1 when(b):`.

- Rules run: RH6001, RH6005 to RH6010, RH6013, RH6016, RH6021, RH6022, RH6024.
- Only RH6010 reports, and only the `}` of the two initializers. Every other pair is unreported.
- Result: the goal does not hold yet; the run goes on.

Predecessors named in the triage comment, #2357 and #2358, are closed.

## Maintainer answers

None on the behavior. Working rule for every role: make slow commands finish sooner — run independent parts (test projects, filters, rule sweeps) at the same time in one call where `scripts/README.md`, *Scripts that run at the same time*, allows it, and keep a self-written check to about a minute — without dropping or thinning any required check, and without overloading the machine (4 cores, 15 GB) or making a result less reliable. The cost tests stay serial.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.
