# Run: rh5022-comment-behind-brace

- Issue: thoenissen/Reihitsu#1080 (`agent-filed`; goals are proposals)
- Branch: `claude/determined-cray-vtko34` (designated by the session); pull request thoenissen/Reihitsu#2442
- Lane: **behavior-change**. RH5022-001 on `main` covers only a line that *ends with* the brace, so reporting `{ // note` changes a requirement and needs a change doc, although the issue calls it a bug fix.
- Roles: all of the lane; none skipped.
- Intake check (`scripts/apply-fix.sh --diagnostics-only RH5022`, `scripts/format.sh`, on `main` at 1787428): the goal does not hold yet. `{ // note` and `{ /* note */` followed by a blank line and a statement: not reported, LF and CRLF; the formatter removes the blank line in both and keeps the comment on the brace's line.
- Maintainer's clarifications: none on the issue itself. The issue text says the maintainer decided the case in question round 2 of thoenissen/Reihitsu#1064 (Q1).

## Environment

.NET SDK 11.0.101 is installed in `$HOME/.dotnet`. The proxy refuses `applicationinsights.azure.com` (telemetry); that message is harmless.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Bug fix (issue) or behavior change? | Behavior change | RH5022-001 states "a line that ends with an opening brace" | The lane is internal; the output change is asked as an output question | claim |

## Follow-up candidates

_None yet._

## Next step

Spec author.
