Role: issue manager
Commit: 671c3dcfabfacd2719f750a1596b7db2f0f1333a
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| Should the analyzers look at files with a syntax error at all? | created, as an open question that asks for the decision before any implementation | #2578 | agent-filed, enhancement, analyzer | none (#2001 has no parent) |

## Checks

- Reachability and filter: analyzers run on files being typed; the maintainer asked for the issue.
- Facts checked in the specs: SHARED-JOIN-002 and its users (RH5310 per its spec on this branch), SHARED-HEADER-006, SHARED-FIX-011 and its RH5308 example, FMT-PIPE-005. The RH5303 and RH5305 outputs are the ones `00-lead.md` records as run. The RH5308 output is the spec's example, not run; the issue says so, and that the naming-rule difference between options A and B was not run.
- The recommendation (A) is mine; the candidate gave none. The issue marks it as a proposal.
- Duplicates searched (open and closed): syntax error, parse error, unparsable, incomplete code, broken code, does not parse, missing token, and open issues with "syntax". None asks this. Nearest: #1150 (closed, fix offering in such files), #2576 (open, one fix next to skipped text).
