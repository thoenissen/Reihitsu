Role: issue manager
Commit: 000844ef
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| RH3002 parse check (mechanism A of #2077), with the `IndexOf` per argument pair and nested reported receivers, stale `ParsesAsWritten` claim, removed cost cells | created (no duplicate; #877 and #1603 are closed and cover other aspects). Carries the open choice (size bound, whole-rewrite check, accept) as an issue-level choice; the options' diagnostics are derived from reading, no handover ran them, and the issue says so | #2209 | agent-filed, maintenance, analyzer | none; #2077 got a pointing comment |
| RH3002 cast pre-pass: `IsTypeShaped` per-pair rescan and other callers | created (no duplicate found) | #2210 | agent-filed, maintenance, analyzer | none; #2077 got a pointing comment |

Note: #2209 needs a maintainer output question before anything is built (options 1 and 2 change reported diagnostics).
