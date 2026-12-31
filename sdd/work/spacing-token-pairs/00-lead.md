# Lead record — spacing-token-pairs

- Issue: thoenissen/Reihitsu#2359 (`agent-filed`: its goals are proposals)
- Branch: `claude/issue-2359-spacing-token-pairs`; PR: #2570 (draft claim); base `f3add54`
- Lane: behavior-change — the issue asks for new diagnostics and names output questions. All eight roles run.
- Last step finished: claim, intake check, lane. Spec author's first pass ended in `shape question` (`01-spec-author.md`, 9 questions).
- First batch answered (*Maintainer answers*). Next step: spec author writes the full draft (`02-spec-author.md`), then the skeptic. After the second batch, request the rule IDs from the coordinator (2 new rules).

## Intake check

`scripts/apply-fix.sh --diagnostics-only` on one fixture holding `M (x)`, `arr [0]`, `typeof (C)`, `default (int)`, `sizeof (int)`, `global ::System`, `s[1 .. 2]`, `s[1 ..]`, `new[] {1, 2}`, `new List<int> {1, 2}`, `M(x)switch`, `case 1 when(b):`.

- Rules run: RH6001, RH6005 to RH6010, RH6013, RH6016, RH6021, RH6022, RH6024.
- Only RH6010 reports, and only the `}` of the two initializers. Every other pair is unreported.
- Result: the goal does not hold yet; the run goes on.

Predecessors named in the triage comment, #2357 and #2358, are closed.

## Maintainer answers

First batch, the 9 questions of `01-spec-author.md`: the maintainer answered "as recommended", which is option A of every question:

1. RH6006 also reports the whitespace in front of the `(` of question 1's complete list, declarations and attributes included.
2. RH6006 reports it for `typeof`, `default`, `sizeof`, `checked`, `unchecked`.
3. RH6007 also reports the whitespace in front of the `[` of question 3's complete list.
4. RH6001 reports `when` in front of a `(`; nothing else is added.
5. New rule (provisional RH6026) for a missing space in front of `switch`, `with`, and `when`.
6. That rule reports anything but exactly one space.
7. RH6016 also reports a `::` with whitespace on either side.
8. New rule (provisional RH6027) for a range's `..`; spread and slice are not reported.
9. RH6009 also reports a missing space behind every `{` except an interpolation's.

Every reported pair gets the code fix its question shows. The two new rules are approved with answers 5 and 8 (escalation 5).

Working rule for every role: make slow commands finish sooner — run independent parts (test projects, filters, rule sweeps) at the same time in one call where `scripts/README.md`, *Scripts that run at the same time*, allows it, and keep a self-written check to about a minute — without dropping or thinning any required check, and without overloading the machine (4 cores, 15 GB) or making a result less reliable. The cost tests stay serial.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape questions | Ask separately whether a pair is reported without a fix? | No; each question shows the fix result | A fix that only inserts or deletes whitespace in one gap can be delivered comprehensively | The questions show the fix, so the answers cover it | - |
| 2 | Shape questions | Add `public(int, int)` and `J:M(x);` to the batch? | No | Neither is in the issue nor on a boundary a question draws; the label colon stays in the deferred register | Their output does not change | - |

## Follow-up candidates

None.
