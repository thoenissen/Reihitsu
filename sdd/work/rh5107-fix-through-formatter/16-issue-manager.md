Role: issue manager
Commit: (this commit)
Verdict: filed

Second pass, for the one candidate that arose after the first pass (decision 17). It is reachable: the line-break phase runs on every whole-document format, the CLI, and every formatter-delegating fix. #2267 (Fix All guard cost in `DocumentOrderFixAllProvider` fixes) concerns a different cause (an uncached per-construct guard in the analyzer code fixes), so it was not extended. Searching open and closed issues found no duplicate; the closed #1803 (long expressions and lists) and #1862 (whole-file token replacement) are related quadratic paths already fixed, and the new issue says so without relying on their numbers.

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| Four other batch `ReplaceTokens` calls in the line-break phase (`JoinGaps`, `LineBreakListRewriter`, `BinaryOperatorLineBreakRewriter`, `GenericConstraintLineBreakRewriter`) may be O(n·k); unmeasured, stated as such | created | #2272 | agent-filed, maintenance, formatter | none |
