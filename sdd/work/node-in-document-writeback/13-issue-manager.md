Role: issue manager
Commit: e373be0
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| 2A whole-document braces of an `if` that does not start its line (`while (b) if`, `L: if`) | created (one issue with its amendments) | #2232 | agent-filed, enhancement, formatter | none |
| 2A amended by batch-3 layout (embedded `if` of `while` on its own line) | created, merged into #2232 | #2232 | as above | none |
| RH5204 for the same shape (skeptic) and `else while` / `else /* a⏎ b */ if` (spec author) | created, merged into #2232 | #2232 | as above | none |
| Three places state the `else if` brace column (auditor hint) | created, merged into #2232 | #2232 | as above | none |
| Analyzer gap: no rule reports embedded `if` on `while` line, block on `if` line, `else if` on the `if` block's line | created | #2233 | agent-filed, enhancement, analyzer | none |

Searches (open and closed) for RH5204 braces, embedded statement on the header line, else-if brace column, RH5403 else if, FormatNodeInDocumentAsync, braces under `if`: no duplicate. Related, not duplicates: #1156 (RH5103, statement list siblings), #1140 (open, P9 line-break fixes), #1521 (this run's issue).

Notes: the "before" columns in #2232 come from the skeptic's run of the formatter and `apply-fix.sh --diagnostics-only RH5204`; the layout in #2233 is the maintainer's. #2233 leaves new rule vs widening per item open for the maintainer.
