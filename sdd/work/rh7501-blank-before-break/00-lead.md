# Lead — rh7501-blank-before-break

- Issue: thoenissen/Reihitsu#1437 — RH7501 fix drops the blank line before the moved `break` (behavior change). Label `agent-filed`: its goals are proposals. Milestone 1.8.0.
- Branch: `claude/pensive-galileo-z1c4a6` (session-designated). Draft PR: thoenissen/Reihitsu#2201.
- Slug: `rh7501-blank-before-break`.
- Lane: `behavior-change`. Reason: the issue asks for a changed code-fix result of RH7501 (a visible output) and a change of RH7501-004, which today states it does not decide the fix for a `break` with a blank line in front of it; that needs a change doc and a production change.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH7501` on `main` (1cff47b) with a switch section `case 1: { A(); <blank> break; }`: the fix is offered and gives `{ A(); }`, a blank line, then `break;` — under LF and CRLF. The goal (no blank line between `}` and `break`) does not hold yet; the run goes on.

## Issue context (summarized)

- The issue says the maintainer chose, in a round of open-question decisions tracked on thoenissen/Reihitsu#912 and thoenissen/Reihitsu#1305 (Q10, option B), that the RH7501 fix drops the blank line in front of the `break`, as a stated exception to principle P14a. The comments recording this on #912 and #1305 carry the agent footer, so they are agent text, not a verified maintainer clarification; the visible output change is asked as an output question before the test implementer.
- The related bug part, thoenissen/Reihitsu#1332, is closed.

## Maintainer answers

- Batch 1 (shape questions of 01-spec-author.md), answered `1a 2a`:
  - Q1 = A: the RH7501 fix removes the blank lines in front of the moved `break` (all of them, also a blank line behind `{` when the `break` is the block's only statement); `break;` stands directly under `}`.
  - Q2 = A: a comment moves with the `break` only when no blank line separates it from the `break`; a comment above a blank line stays in the block, and the blank lines between it and the `break` are removed. For `A();`, blank, `// first`, blank, `// second`, `break;`: `// first` stays in the block, `// second` and `break;` move directly under `}`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Re-ask the maintainer because the Q2-A result (comment directly under `}`) leaves an RH5020 diagnostic on input that RH5020 did not report? | No re-ask; spec follows the answer as given | The maintainer was shown exactly that output for Q2 `case 1`, identical under every option, so the answer covers it; SHARED-FIX-004 holds and no spec requires a fix to leave no other rule's diagnostic | The output was shown and answered | 8e0099b |
| 2 | skeptic | Architecture finding: the RH7501 fix's `UpdateLeadingTriviaIndentation` counts only `EndOfLineTrivia` as a line end (a structured `///` comment keeps its line end inside its trivia), so after `A();`, `/// note`, `break;` the moved `break` does not line up with `}`; a new private scanner for the blank-line split would repeat the gap | Change the structure in this run, within the RH7501 code fix: read line ends and blank lines through the shared Core helpers (`SyntaxTriviaUtilities.EndsLine`, `TokenGapAnalysis.IsBlankLine`) in the existing indentation update and in the new split, instead of a private scan; the misaligned `break` is an adjacent fix with a test | The narrow fix would otherwise add a second private copy of the line-end rule (`findings.md`, *Architecture findings*); a few lines in the component the run changes | The aligned `break` is what the unchanged RH7501-004 already requires | |
| 3 | skeptic | Rule page sentence "directly below it, with no blank line in between" is inexact when a comment moves with the `break` | Keep it | An acceptable simplification of the rule page; the spec states the exact behavior | Rule page text reviewed as a simplification of an answered output | 8e0099b |
| 4 | skeptic | Pre-existing: a multi-line `/* */` comment that moves with the `break` has only its first line re-indented | Adjacent fix: the RH7501 fix is withheld when a comment that would move with the `break` spans several lines; RH7501-004 records the gap | Rare input class (a multi-line block comment directly in front of a `break`); refusal is a cheap trivia-kind check, SHARED-FIX-007 already withholds such moves for the fixes it lists; the run changes outputs that would keep the defect, so it is not deferred | Withholding a fix for a rare input class (`maintainer.md`) | |
| 5 | skeptic | RH5020 reports the comment the fix moves directly under `}` (input was RH5020-clean); `scripts/format.sh` puts the blank line back | Keep decision 1; one sentence under the PR's `Review notes` | The maintainer's answer shows that output | Answered output | |
| 6 | skeptic | Spec wording: RH7501-004's blank-line definition should exclude lines inside a comment (as SHARED-FIX-007); RH7501-004 `Why:` and the change doc's *Why* wrongly cite SHARED-FIX-003 for a comment above a blank line | Route both to the spec author | Spec correctness | Spec wording is internal | |
| 7 | spec author (amendment) | Consecutive `///` lines that would move count as one multi-line comment (fix withheld); a multi-line comment inside `break /* */;` withholds the fix; a multi-line comment behind the token in front of the `break` stays with that token and does not withhold | Accept all three | Rare input classes, refused by a cheap trivia check (`sdd/policy.md`, *Code-fix coverage*); the third keeps today's behavior | Withholding a fix for a rare input class, or unchanged output | e3948fd |
| 8 | test implementer | Do two consecutive `///` lines withhold the fix also under `DocumentationMode.None` (plain comment trivia)? | Yes, the requirement reads the lines as text whatever the documentation mode | One behavior regardless of parse options (FC-040); rare input class | Withholding a fix for a rare input class | 0896ce1 |
| 9 | implementer | Private `SplitIntoLines` repeats the loop of the formatter's `BlankLineCollapser`; move it to Core? | Keep it private in the RH7501 fix | Both read line ends through the shared Core rule (`SyntaxTriviaUtilities.EndsLine`); only an iteration loop repeats, no decision is stated twice, so it is no architecture finding | Internal structure | 43dc7ff |
| 10 | implementer | Pre-existing: a `break` on the last line of a multi-line comment that starts behind the token in front of it (`A(); /* about` / `A */ break;`) gets `}` placed on the comment's line | Drop, no follow-up | Rare input class (`sdd/policy.md`, *Code-fix coverage*; lead.md *Follow-ups*): the result compiles, alters no user code, and the run does not change this output | Not changed by the run; rare class | |
| 11 | auditor (round 1 audit) | Findings #1 and #3 of `10-auditor.md`: `///` comments around the moved `break` (behind the keyword, behind `;`, consecutive lines in mode None) escape the withholding or are split; the mode-None `///` grouping imitates the parser | Refuse the class by its cause: the fix is withheld whenever a `///` comment would move with the `break` or stands inside or behind the `break` statement, in every documentation mode. Replaces the single-`///` move of decision 2 and the consecutive-line rule of decisions 7/8; the three single-`///` fix tests become no-fix tests | Rare input class (RH8401 reports `///` without XML behind code); a cheap trivia-kind check instead of modelling the parser (FC-044); covers the pre-existing member (c) too | Withholding a fix for a rare input class | |
| 12 | auditor (round 1 audit) | Architecture finding #2: private `SpansSeveralLines` copies the Core decision `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` | Change the structure in this run: decide multi-line `/* */` and `/** */` through the Core helper | Removes a second statement of one rule; within the component the run changes; not a repair round | Internal structure; same outputs | |
| 13 | auditor (round 1 audit) | Change doc says the maintainer answers were given on #1437 | Correct it: they were given in the session chat | Text accuracy | Internal text | |
| 14 | spec author (round 2) | The `///` refusal also covers a `///` behind the token in front of the `break` (`A(); /// note` / `break;`) | Accept | Same cause as auditor finding #1 (a `///` behind code at the `break` is misplaced by the fix in Parse mode); refusing by cause; rare (RH8401) | Withholding a fix for a rare input class | e017af0 |
| 15 | auditor (round 2 audit) | Finding #4 repeats the class of #1: `/** */` documentation comments behind code are attached by the parser to the next token like `///`, so the text-based `///` refusal lets them through (members a-e of `17-auditor.md`) | Architecture finding, not a repair round: refuse the whole class by its cause — the fix is withheld when a documentation comment of either kind (`///` or `/** */`, as the shared `CommentPositionUtilities.IsDocumentationComment` recognises in every mode) stands in any of the four places of RH7501-004's fourth condition; the RH7501-private narrower check is replaced by the shared one. No escalation 10: no role named declaring a shape, and declaring would delete nothing beyond this one guard | `findings.md`, *A repeated class is an architecture signal* / *Refuse by the cause*; rare input class | Withholding a fix for a rare input class | |

## Follow-up candidates

(none yet)

## State

- Audited head b5d1349: findings (10). Repair round 2 audited at e831446: #1-#3 closed, new #4 repeats #1 (17-auditor.md, bcce24c).
- Repair rounds used: 2 of 3. Architecture refusal (decision 15, not a round): spec author (18) -> test implementer (19) -> implementer (20) -> cleaner (21) -> spec checker (22) -> auditor on the refusal (23) -> validator.
