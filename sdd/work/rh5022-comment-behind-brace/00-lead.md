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

- Output question 1 (batch 1): the maintainer picked neither option as drafted: all of the shown blank lines should be reported (the one in front of `#region` and the one below the comment on its own line included), and the comment should not stand behind the brace at all. This states a rule of its own, so it is confirmed with concrete outputs before anything is built (batch 2: region line, own-line comment, comment behind a brace as such). Facts: `format.sh` keeps both of these blank lines today; no rule reports a comment behind a brace.
- Confirmation (batch 2), answered `1A, 2C, 3B`, all as recommended; it replaces the literal reading of the first answer:
  - Question 1 as asked first: the blank lines below `{ // note` (`M`) and `{ /* a⏎b */` (`N`) are reported and deleted by the fix, for every comment kind behind the brace.
  - 1A: the blank line between `{ // note` and `#region` is reported as well. The RH5022 fix and the formatter both delete it, and RH5031 no longer asks for it behind `{ // note`. The same applies in front of `#endregion`. Reason given with the option: `{ // note` then behaves exactly like `{`.
  - 2C: a blank line below a comment on a line of its own is not reported and stays, with or without a comment behind the brace (`O`, `P`).
  - 3B: this run handles only the blank lines; a new rule that reports the comment behind an opening brace becomes its own issue.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Bug fix (issue) or behavior change? | Behavior change | RH5022-001 states "a line that ends with an opening brace" | The lane is internal; the output change is asked as an output question | claim |
| 2 | Skeptic | Architecture finding: which line lies directly below an opening brace is decided by RH5022 and, differently, by `RegionDirectiveBlankLineUtilities.IsLastTokenOfLine` (RH7303, RH7310 fixes) | Change the structure in this run: one shared decision in `Reihitsu.Core`, read by both, once question 1 is answered with A. Since answer 1A, the SHARED-BLANK-005 decision (RH5031, formatter) is the same decision and reads it too | The change exposes the difference: the fixes would leave a line RH5022 reports. A narrow fix would add a second statement of the rule; no new reasoning, only one cheap check in one place | SHARED-FIX-007, *Removed directive line*, already demands that the line behind an opening brace goes | pending |
| 3 | Skeptic | RH5022-001 is ambiguous for `{ /// a` followed by `/// b` and a blank line | Restate: only a line break inside a delimited comment does not end the line; a `///` line below the brace's line is a line of its own. Add the shape to the not-reported example | Makes the rule independent of the documentation mode | Shown in question 1 (method `O`; `///` named) | pending |
| 4 | Skeptic | RH5022-005 | Superseded by answer 1A: the exception goes, and its ID with it, since it never reached `main` | Answer 1A | Decided by the maintainer | pending |
| 5 | Spec rework | `{ /** Doc */` (and `{ /// doc`) in front of a region directive, not named by answer 1A | Answered pattern of 1A: like `{ // note`, no blank line; listed in the PR with its input and output | 1A's reason, "`{ // note` then behaves exactly like `{`", and question 1's complete list of comment kinds give exactly one output | Covered by the answer's reason | b8e5c1f |
| 6 | Spec rework | The RH5404 fix's result below the reported type's brace changes with 1A | Follows 1A: the fix lays out as the formatter does | SHARED-FIX-007 | Unchanged requirement demands it | b8e5c1f |

## Follow-up candidates

- F1 (maintainer's answer 3B; passes "the maintainer asked for it") — `issue`: a new analyzer rule that reports a comment standing behind an opening brace on its line. Open in that issue: where the comment goes, whether there is a code fix, which comment kinds and braces count. Today no rule reports the comment.

## Next step

Second skeptic on the reworked part (`04-skeptic.md`), then the test implementer.
