Role: issue manager
Commit: 44a6f480c7ceef596edba51b7a40bf0fd530607d
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| RH8204 and RH8202 fixes delete comment text behind a reported tag that has no `>` (08) | created | thoenissen/Reihitsu#2529 | agent-filed, bug, analyzer | none (thoenissen/Reihitsu#2520 has no parent) |

## Checks

- Reachability: the RH8204 and RH8202 code fixes reach the case (observed in 08). Filter: passes on damage to user code; no corpus hit.
- Duplicate search over open and closed issues (RH8204, RH8202, RH8107, SHARED-DOC-017, and the symptom): no match. The nearest, thoenissen/Reihitsu#1241 (closed), covers elements without an end tag of their own, not an empty-element tag without its `>`.
- The issue states that the RH8107 member is read from the code, not run, and that the RH8202 output is not recorded.
