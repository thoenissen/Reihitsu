Role: issue manager
Commit: f1c2115
Verdict: filed (two candidates)

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| 1. Nested conditional chain formatting grows faster than its length | not filed: the lead dropped it (rare input class, no defect at realistic sizes); #2270 was created in error and closed as not_planned with a comment | #2270 (closed) | agent-filed, bug, formatter | none |
| 2. Six analyzer cost-test classes each carry a copy of the cost measurement | extended: open `agent-filed` #2206 named three of the six; body now names all six and the drifted bounds (20 vs 16) and rounds (7 vs 9) | #2206 | agent-filed, analyzer, maintenance, tests (unchanged) | none |
| 3. `scripts/test.sh` default run stops at the first failing project | created (internal, Lane: tooling); no duplicate found | #2271 | agent-filed, maintenance | none |

Reachability: all three are reached by the repository's own paths (CLI whole-document formatting, the test suite, the default `scripts/test.sh` run). The run's issue #2221 has no parent.
