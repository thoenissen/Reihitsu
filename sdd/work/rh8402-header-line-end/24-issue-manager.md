Role: issue manager
Commit: 77b0743
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| RH8402 fix writes the header in front of `#!` | created | #2515 RH8402: the code fix keeps `#!` at the start of the file | agent-filed, bug, analyzer | none |
| RH0001 accepts a header that is not a comment once filled in | created | #2516 RH0001: a copyright header that is not a comment once filled in is rejected | agent-filed, bug, analyzer | none |

Both pass the follow-up filter on "a fix result does not compile"; no corpus hit. No open or closed issue with the same concern was found. #1450 has no parent.

Not run, and said so in the issues: the RH8402 fix on a file that starts with `#!`, and the output text of the second and third header configuration (only `invalid-result` was observed).
