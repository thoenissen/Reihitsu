Role: issue manager
Commit: c022a5c
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| Rule for an extern alias directive that shares its line | created | #2541 New layout rule: an extern alias directive is on a line of its own | agent-filed, enhancement, analyzer | none |
| Other own-line attribute rules ignore the code in front of the list | created | #2542 RH5505–RH5530: report an own-line attribute list that shares its line with the code in front of it (output question) | agent-filed, enhancement, analyzer | none |
| Blank lines between using directives, file attribute lists, and the first declaration | created | #2543 FMT-BLANK and layout rules: using directives, file attribute lists, and the first declaration are separated by blank lines | agent-filed, enhancement, analyzer, formatter | none |

The `register` candidate is not handled here.

No duplicate found. Related closed issues: #726 (quoted in #2543), #2177 (formatter blank lines, other gaps). #2251 and #2252 have no parent, so nothing is attached.

The formatter outputs quoted in the issues were run with the Release build of `Reihitsu.Cli` on temporary files outside the repository; the analyzer silence is what the intake check and the skeptic observed. The "after" outputs are proposals.

For the lead: nothing to decide.
