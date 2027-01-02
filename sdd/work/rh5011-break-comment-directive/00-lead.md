# Lead — RH5011, `break` with a trailing comment above a directive

- Slug: `rh5011-break-comment-directive`
- Branch: `claude/issue-2626-break-comment-above-directive`; PR: thoenissen/Reihitsu#2636 (draft)
- Issue: thoenissen/Reihitsu#2626
- Intake check: `scripts/apply-fix.sh --diagnostics-only RH5011` on the issue's input, on `fdd8624`: the `break; // done` above `#if X` is reported in LF and CRLF, the same switch without the comment is not. The goal does not hold yet.
- Lane: behavior-change. The issue asks for a changed diagnostic, and RH5011-002 as written exempts a directive only when it is the first trivia behind the semicolon.
- Roles: all of the lane; none skipped.
- Started by the coordinator session (`@parent`).

## Maintainer answers

The issue states a maintainer decision of 2027-01-02; by `sdd/policy.md`, *Issue intake*, it counts as a proposal.

- **Standing offer: accepted** in this session's chat (`Rest: as recommended`), in answer to the first batch. It covers the questions of that batch left unanswered and the later ones of the run, with the exceptions the offer names.
- **Question 1** (which comments between a `break` and the directive below it leave the `break` unreported): not answered by name, so decided under the standing offer as recommended, **option A**, in the wording and with the rows of `02-skeptic.md`: every comment that belongs to the line of the `break` - whatever stands between the `break` and the first line break outside a comment, whatever its kind, also when a comment there runs over several lines, and the further lines of a `///` comment that starts there. A comment on a line of its own still counts as content, and the `break` is reported. A comment that documents a type below the directive belongs to that type, and the `break` is reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | First batch | Which comments between a `break` and the directive below it leave the `break` unreported? | Option A | A comment behind the `break` is part of its line, so the directive is still the next thing below it; formatted code is no longer reported | standing offer | spec draft |
| 2 | Skeptic, full pass | RH5011-001 names only a statement or a switch section as the code behind the `break`, while the code also reports a `break` in front of a declaration behind top-level statements; RH5011-002 and its class example rely on that | RH5011-001 names that third kind of following code, and RH5011-007's "a statement or a switch label" follows | The spec then states what the code does and what RH5011-002 refers to | No diagnostic, fix, or output changes; the code already behaves so on `main` | spec amendment |
| 3 | Skeptic, full pass | Accept the change doc | Accepted, with the amendment of row 2 | The skeptic's verdict is `proceed`; the one visible change is decided in row 1 | Row 1 decides the visible change | spec amendment |
| 4 | Spec amendment | RH5011-006 does not name a declaration on the line of the `break` (`break; class C`), which is reported without a fix today | Leave it unspecified in this run | The case is outside the issue, rare, and only a withheld fix | Nothing changes; the output stays as on `main` | none |

## Follow-up candidates

None yet.

## State

- Done: claim, intake check, lane, spec author (`01-spec-author.md`, shape question), skeptic's table check (`02-skeptic.md`, table checked with corrections).
- Done: the first batch; the standing offer is accepted and question 1 is decided as A.
- Done: spec author full draft (`03-spec-author.md`), change doc `Draft`.
- Done: skeptic full pass (`04-skeptic.md`, proceed). Change doc accepted by the lead.
- Done: spec amendment (`05-spec-author.md`), change doc `Status: Accepted`.
- Next: test implementer (`06-test-implementer.md`), then implementer, cleaner, spec checker, auditor, validator.
