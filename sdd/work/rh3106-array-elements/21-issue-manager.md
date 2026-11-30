Role: issue manager
Commit: 1009c92
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| RH3106 misses an empty list returned by an anonymous function whose delegate target comes from a conditional's other branch or a switch's other arm, when the whole expression converts to a non-delegate type (from `15-auditor.md`) | created (searches for RH3106 probe, conditional, lambda, TakesNaturalType found no match; reachable by repository callers: plain `object x = b ? () => delegate () { } : fs;` on main) | #2049 | agent-filed, bug, analyzer | none (#1602 has no parent) |

Title corrected after creation on the coordinator's request: #2049 now reads "... is not reported", the defect; the body already states that nothing is reported today.
