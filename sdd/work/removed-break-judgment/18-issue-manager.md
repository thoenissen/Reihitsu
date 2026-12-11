Role: issue manager
Commit: 893b289
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| Indentation question: line behind a lambda attribute list in a conditional branch inside a list element (FMT-INDENT-013 vs FMT-INDENT-034), output question | created | #2236 | agent-filed, enhancement, formatter | none |
| Collection expression with an attributed lambda not idempotent (safety rail; inputs and expected outputs from 06-test-implementer.md, index output `], 1]` by decision 19) | created | #2234 | agent-filed, bug, formatter | none |
| Whole-document formatting cost grows quadratically for wrapped lists and nesting | created | #2235 | agent-filed, maintenance, formatter | none |
| Option D ("D later"): expression-bodied lambda keeps its attribute list on its line, output question | created | #2237 | agent-filed, enhancement, formatter, analyzer | none |

Searches for duplicates (FMT-INDENT-013, quadratic cost, collection-expression idempotency, lambda attribute list placement, RH5513) found none. No candidate was dropped.

Notes: the index question (#2236) shows the observed `main` output (auditor 16 Hint 1); its After A columns are marked in the issue as an illustration. #2237's "Before" for the declaration follows the same requirement as the observed argument-list case; the issue says so. Both questions carry no milestone.
