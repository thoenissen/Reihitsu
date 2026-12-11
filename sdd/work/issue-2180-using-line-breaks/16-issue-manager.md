Role: issue manager
Commit: fd91e47ec715554bbf93f421634feced5ca7367e
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| 1. Unbraced embedded statements, output questions (a)-(c) | created. #2232 was not extended: it decides the braces of an `if` that does not start its line and the embedded `if` of a `while`, a narrower case. The new issue names that decision as the one shape already decided and generalizes it. | #2250 | agent-filed, enhancement, formatter | none |
| 2. RH5501/RH5503 skip a list sharing a line with the directive in front | created (no duplicate in open or closed issues) | #2251 | agent-filed, enhancement, analyzer, formatter | none |
| 3. RH5114 silent behind an extern alias or file-scoped namespace head; extern alias line start | created as one issue, the extern alias line start named in it as a new-rule candidate (no duplicate found) | #2252 | agent-filed, enhancement, analyzer, formatter | none |

All three: Lane behavior-change, no milestone. Overlap noted for the lead: #2233 (analyzer for an embedded `if` on its `while` line) and #2232 touch candidate 1 only for the `if` shape.
