Role: issue manager
Commit: 97f15852880142394f34007acb145228e9ec5620
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| 1 (another build names the field: CS0122 reference; bracket-only-in-excluded-branch, conditional `global using` alias, conditional base class: CS0617) | created | #2585 | agent-filed, bug, analyzer | none |
| 2 (excluded braces: closes the type and reads the field; opens a nested type around it; closes the type and active code reads it: CS0122) | created | #2586 | agent-filed, bug, analyzer | none |

Both pass the follow-up filter (the fix result does not compile) and are reached by the RH2005 code fix. Searched open and closed issues: no duplicate (#967, closed, concerns references outside the type in the analyzed build). #2582 has no parent, so neither is attached. In #2585, form 3, the second file is reconstructed from the audit's description and was not run as written; the issue says so. No code was run for this step.
