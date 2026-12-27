Role: issue manager
Commit: 9e5bd41
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| The RH8204 fix turns a documentation comment into an ordinary one (31-auditor.md) | created | thoenissen/Reihitsu#2520 | agent-filed, bug, analyzer | none (#1091 has no parent) |

## Notes

- Filter: passes "damages user code". Reached by the RH8204 code fix.
- Both inputs of the candidate were run with `scripts/apply-fix.sh RH8204` on 9e5bd41, LF and CRLF; the fix provider is the same as on `origin/main`.
- Search for RH8204, placeholder, `////`, and SHARED-FIX-003 found no duplicate.
- Format: the analyzer feature-request form with `Lane: behavior-change`, because RH8204-003 requires the replacement the issue asks to withhold.
