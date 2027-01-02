Role: issue manager
Commit: fc659923
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| 1 — judge every code fix only by the analyzed build | created | thoenissen/Reihitsu#2589, "SHARED-FIX: code fixes are judged only by the defines of the analyzed build" | agent-filed, enhancement, analyzer | none (#2585 and #2586 have no parent) |

No milestone set. thoenissen/Reihitsu#2585 and #2586 are named as superseded and were not changed, commented on, or closed.

## Search

Searched open and closed issues; no duplicate. Closed issues that built withholding for another build (for example #1073, #1595, #1600, #2553, #2582) are the opposite concern and were left alone.

## Open issues whose goal rests on the reversed principle

All eight open issues (before filing) were read or text-matched.

- #2585: superseded; asks to withhold the RH2005 fix for another build.
- #2586: superseded; same reason.
- No others.
- Not affected: #1637 and #1638 name SHARED-FIX-003 only to withhold where a fix would move a comment, directive, or disabled text, which the rule keeps.

## Observed

`scripts/apply-fix.sh` at the commit above: (c) and (e) fixtures `no-fix-offered` for RH2005, (d) `no-fix-offered` for RH4106, LF and CRLF.
