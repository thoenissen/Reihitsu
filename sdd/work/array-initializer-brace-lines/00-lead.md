# Run: array-initializer-brace-lines

- Issue: thoenissen/Reihitsu#2001 — label `agent-filed` (its goals are proposals).
- Branch: `claude/issue-2001-array-initializer-brace-lines`; PR: thoenissen/Reihitsu#2571 (draft claim).
- Lane: `behavior-change` — the issue asks for a new analyzer rule with a code fix.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates. Skipped: none.
- Intake check: none. The requested rule does not exist on `main`, so no script runs its input; the skeptic keeps the premise check.
- Started by another session's request, not by a message the maintainer typed in this session.

## Clarifications

The only comment on the issue (2026-11-28) carries the agent footer. By `sdd/policy.md`, *Issue intake*, it is a proposal, not a maintainer clarification, although it describes itself as a triage decision of the maintainer. It proposes: a new rule with a new ID, not a widening of RH5303; it reports each brace of a multi-line array initializer that shares its line with an element or another brace; a single-line initializer is not reported; a code fix that gives the formatter's layout, withheld where a comment or directive stands next to a brace it would move. The new rule and its outputs are therefore still confirmed by the maintainer in the first batch of output questions (escalation 5).

## Maintainer answers

First batch (questions as `03-spec-author.md` words them), answered 2027-01-01 by the maintainer in the chat: every question as recommended, option A.

- 1A: the new rule is wanted, as a warning enabled by default, with one diagnostic per misplaced brace and a fix for the whole array with its rows (settles escalation 5).
- 2A: an opening brace at the end of the line of `new` or `stackalloc` is reported; one behind the `=` of a declaration is not.
- 3A: the fix joins a declaration's reported brace below the `=` to the `=`.
- 4A: an array the formatter puts on one line is reported, and the fix writes it on one line.
- 5A: a comment or directive on a line of its own next to a brace does not withhold the fix.
- 6A: of two closing braces on one line, only the last is reported when the first one starts its line; in `2 } }` both are out of place and both are reported (RH5310-002, example `e` of question 1).
- 7A: the fix leaves the code of a row on one line as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Amend RH5310-005/-006 as the skeptic's five amendments state? | Yes, all five, before the first batch | Each states an output that unchanged requirements already give, or a missing example | The outputs follow from SHARED-FIX-010, FMT-PIPE-035, FMT-BREAK-046 | spec author's amendment |
| 2 | Skeptic | Name SHARED-FIX-019 for the RH5310 fix? | Yes, against the draft | RH5305 does the same; the comment violates another rule, and an existing check finds it | Withholding a fix for a rare class (`sdd/policy.md`, *Code-fix coverage*) | spec author's amendment |
| 3 | Skeptic | Take in the adjacent fix of `HoldsLineBreak` in `ArrayInitializerBraceLineBreakRewriter`, which misses U+0085, U+2028, U+2029? | Yes, with its own test, through `LineEndingUtilities` | The formatter and RH5310 would disagree for good; a few lines in the rule's counterpart; removes a private copy | The unchanged FMT-BREAK-046 already demands the output ("no line break inside one of its tokens") | implementer's |
| 4 | Skeptic | Are the report on `} }` and the spacing of a one-line row internal choices, as the spec author listed them? | No, output questions 6 and 7 of the first batch | Both change a diagnostic or a fix result | They are asked | - |
| 5 | Spec author, amendment | Accept the new option B of question 3 and the narrower options B of questions 5 and 6? | Yes | The old 3B showed an output the layout-only mode does not write; the narrower ones avoid a fix that changes nothing and follow the issue's wording | They are asked | - |
| 6 | Implementer | Extract `CommentPositionUtilities.StartsLine` from `StartsLineInColumn`, used by RH5207, RH5305, RH5306, RH5309? | Yes | Avoids a second copy of the line-start rule; a few lines | No output of those rules changes; their tests pass | ed68058 |

## Open output questions for the second batch, before the auditor

- Is an array initializer with a missing brace (unfinished code) reported? The implementer reports neither it nor its rows; `02-skeptic.md` expected no exception; the spec decides nothing. Show real outputs, and what RH5303 and RH5305 do for the same shape.

## Follow-up candidates

- `register` — no rule reports a comma that starts a line in an array initializer, although the formatter moves it (FMT-BREAK-038); damages no code, no corpus hit (`02-skeptic.md`).
- `register` (cleanup) — `PrecheckPhase.VisitGapTrivia` tests only `\r` and `\n` for a line break, a private copy of `LineEndingUtilities.ContainsLineTerminator` (`06-implementer.md`); a sighting in `line-start-and-line-terminator-copies.md` if that entry fits.

## Numbers

RH5310 is assigned to the run by the coordinator (2027-01-01). No other run holds a lower free RH53xx number; no merge to wait for. Tell the coordinator if the number ends up unused.

## State

Done: spec author (`01`), skeptic (`02`), amended draft (`03`), first batch answered (1A to 7A), number settled, change doc accepted (`04`), tests (`05`), implementer (`06`, tests pass). Next: cleaner (`07`), spec checker (`08`), the second batch of output questions, then `origin/main` check, Release build, full audit (`09`), validator.
