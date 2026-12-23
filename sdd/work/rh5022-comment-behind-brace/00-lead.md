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

- Output question 1 (batch 1): the maintainer picked neither option as drafted: all of the shown blank lines should be reported (the one in front of `#region` and the one below the comment on its own line included), and the comment should not stand behind the brace at all. This states a rule of its own, so it is confirmed with concrete outputs before anything is built (batch 2: region line, own-line comment, comment behind a brace as such). Facts: `format.sh` keeps both of these blank lines today. (Corrected: RH5104 does report an ordinary comment behind a brace; the question behind 3B said that no such rule was found, which was wrong.)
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
| 7 | Skeptic 2 | The formatter keeps the blank line below `{ /** a */ // b` and its relatives (documentation comment followed by an ordinary one on the brace's line) | Answered pattern of question 1: removed; formatter change in this run, listed in the PR | FMT-BLANK-007 on `main` demands the removal, and answer 1 covers "several on the line" | Unchanged requirement and answer decide it | pending |
| 8 | Skeptic 2 | Extends decision 2 to the formatter: removal behind the brace and insertion in front of a region directive both follow SHARED-BLANK-010 | Same shared decision, read by the formatter's blank-line phase | One statement of the rule; common shapes (`{ // note`) are affected | Decided by answers 1 and 1A | pending |
| 9 | Skeptic 2 | The change doc says the comment behind the brace gets a new rule | Correct it: RH5104 exists | Fact check | No output changes | pending |
| 10 | Implementer | Direct Core tests for the new shared member? | No | Every reader is tested on each surface; `squad/coverage-first.md` | Tests are internal | 2d09472 |
| 11 | Audit 1, finding 1 | The blank line below a brace whose line ends with a `///` comment behind an ordinary `/* */` comment (`{ /** a */ /* b */ /// c`): without it, a directive on the next line is a compiler error (CS1040) | Refuse the rare class by its cause, whatever follows the blank line: the RH5022 fix is withheld, the formatter leaves the blank line as written, and the region-removing fixes leave it too. RH5022 still **reports** it, and the auditor's suggestion to stop counting the brace as ending its line is not taken. One cheap check, stated and made once, read by all three | Safety rail (`sdd/policy.md`, *Special cases do not grow the source*). Not reporting would depart from answers 1 and 1A, which name every comment kind | Withholding a fix and leaving a construct as written for a rare class put nothing in question; the diagnostic follows the answers | pending |
| 12 | Audit 1, finding 1 | Declare that shape unsupported (escalation 10)? | No option, not asked | The check stays needed for the RH5022 fix's own text edit, so declaring would delete nothing, and a shape that deletes nothing is not declared | – | – |
| 13 | Audit 1, findings 2 and 3 | Quadratic `FindToken` per brace; a missing brace treated as one | Repair both, with a `Cost` test and a test for the missing brace | PR-introduced | RH5022-001 never asked for a report below a missing brace; `main` gives one only without a comment, in code that does not compile | pending |
| 14 | Audit 1, candidate | On `main`, the formatter also removes the blank line between `/* b */ /// c` and a non-region directive | Adjacent fix with the same check, plus a test | Same class, same rewriter, damages user code, small | Leaves the construct as written for a rare class | pending |
| 15 | Repair 1 | Decision 11's "whatever follows" also keeps the blank line in front of code or a closing brace, which `main` removes safely | Narrow the class: refused only where a directive, a comment, or disabled text follows the run in the same token's leading trivia; directly in front of the token itself, the line goes as answered | Equally cheap; the guard gives away no safe ground, and `main`'s output and answer 1 stay for the safe side. Replaces that part of decision 11 | It keeps the outputs of `main` and of the answers | pending |
| 16 | Repair 1 | SHARED-DIAG-010 gains an exception for the kept line | Accept | RH5022 reports it by answers 1 and 1A | Follows the answers | f2f651b |
| 17 | Repair 1 | Does a removed `#region` line count as "follows the run" (SHARED-BLANK-011)? | No, the result is read | Only what stays can become invalid | Keeps what SHARED-FIX-007 demands | 846422b |
| 18 | Repair 1 | FMT-BLANK-018 still removes the blank line in front of a comment glued to the token (`/** a */ /* b */ /// c`, blank line, `/* d */ }`) | Leave it | It does nothing when a directive or disabled text is in the gap, so it cannot invalidate a directive; SHARED-BLANK-011 names only the two removals | `main`'s output, unchanged | 202e5f0 |
| 19 | Repair 1 | Direct Core tests for the two new members | No, as decision 10 | Every reader is tested | Tests are internal | 202e5f0 |
| 20 | Spec checker 2 | The specs say a following comment keeps the line; the formatter still removes it above a comment glued to the token (FMT-BLANK-018) | State the exception in the specs and the change doc; no code change. The RH5022 fix stays withheld there | The gap then holds no directive or disabled text, so the removal is safe. Corrects the reason of decision 18, not its outcome | `main`'s formatter output stays; withholding a fix for a rare class | 9cfdd1f |
| 21 | Repair 1 | Test for the new SHARED-BLANK-011 example (glued comment)? | Yes, formatter and RH5022 | A spec example that marks a boundary is pinned | Pins today's output | pending |

## Follow-up candidates

- F1 — **dropped as an issue**: RH5104 (*Comments must be on their own line*) already reports `{ // note` and `{ /* a */`, and its fix moves the comment above the brace (`04-skeptic.md`; confirmed by the lead). The maintainer is told of the correction.
- F2 (`04-skeptic.md`) — `register` (not closed by the change, `07-implementer.md`): `a++; /** d */ // b` followed by a blank line and `}` keeps the blank line that RH5024 reports. No user code damaged, no hit in `src/`.
- F3 — `register`: a `///` or `/** */` comment behind an opening brace is not reported by RH5104. No user code damaged, no hit in `src/`.

- F4 (`05-spec-author.md`) — `register`: the RH3004 fix moves a `/** a */` behind the brace onto its own line and misaligns it. No user code damaged, no hit in `src/`.

- F5 (`11-spec-author.md`) — `issue`, damages user code: the RH8302 fix deletes the blank line behind `/* b */ /// c`, `/// d` in front of `#pragma`, and the result does not compile (CS1040). Same cause as SHARED-BLANK-011; SHARED-FIX-003 already forbids it. Its fix is not a component this run changes, so it does not join the run. Exists on `main`, so it is a safety-rail defect: `bug`, named first under the PR's `Review notes`. No hit in `src/`.

## Repair round 1 (audited SHA 413e0bc8, `10-auditor.md`)

Worklist: finding 1 as decision 11 (spec author, test implementer, implementer), findings 2 and 3 as decision 13 (test implementer, implementer), decision 14 (test implementer, implementer). Then cleaner, spec checker, auditor on the repair.

Second audit: pass, text cleanup (`21-auditor.md`), audited SHA `0db2e379`. Open: finding 4 (two documentation comments), cleaner (`22-cleaner.md`), proven with `scripts/verify-text-only.sh --base 0db2e379`.

## Next step

Cleaner and issue manager (F5; `23-issue-manager.md`), then the validator (`24-validator.md`), then publish.
