# Lead — directive-line-end-whitespace

- Issues: thoenissen/Reihitsu#960 (`agent-filed`), thoenissen/Reihitsu#1579 (`agent-filed`)
- Branch: `claude/nifty-allen-0vo5a4`; draft PR thoenissen/Reihitsu#2444
- Lane: **behavior-change**
  - #960: `cleanup.md` lists the case as a non-goal, so an intended behavior is added (a requirement and a change doc), although an earlier answer calls it a bug; the triage reclassified it as an extension.
  - #1579: asks for new behavior behind directive message text.
- Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator). Skipped: none.

## Intake check (`scripts/format.sh` on `main` at 1787428)

- #960: goal does not hold. `#if DEBUG<tab>` becomes `#if DEBUG` plus four spaces; trailing spaces stay on `#endif`, `#else`, `#define`, `#pragma ... // c`, `#nullable enable`, `#line 5 "a.cs"`, `#line default`, `#if X // why`.
- #1579: goal does not hold. `#warning Revisit   this<3 spaces>` keeps the trailing spaces. A file with an active `#error` is skipped by the CLI as a file with syntax errors; `#error` inside an inactive `#if` was only seen in a file the CLI also skipped, because that file held an unknown directive too.
- `#region a<3 spaces>` / `#endregion a<3 spaces>` already lose the whitespace (FMT-REGION).

## Maintainer clarifications

- https://github.com/thoenissen/Reihitsu/issues/923#issuecomment-6232535812 (posted with the agent footer, headed as decisions on `cleanup.md` Q1-Q3, and cited by #960): whitespace at the end of a line is not comment content and is removed from comments (tracked in thoenissen/Reihitsu#959, not part of this run); whitespace at the end of a directive line without message text is removed; message text of `#region`, `#endregion`, `#error`, `#warning` stays as written. #1579 is newer and proposes to remove the whitespace behind that text too, so the last point conflicts with #1579 and the change is a visible output change the maintainer answers.
- By `sdd/policy.md`, *Issue intake*, a comment with the agent footer is agent text, not a maintainer clarification.

## Maintainer answers

- Output questions of 01-spec-author: question 1 (whitespace behind every directive, message text included) is resolved by maintainer answer 7 in `sdd/changes/2026-11/region-directive-separator.md` (trailing whitespace is always removed; other directives are the follow-up): option A. It is not asked, only stated in the batch.
- First batch, answered:
  - 01-spec-author question 2 (whitespace behind a `//` comment on a directive line; chat number 1): option **A**, it is removed; a comment behind code keeps it.
  - 01-spec-author question 3 (directive lines inside a construct a code fix formats; chat number 2): option **A**, they lose the whitespace; `#region` / `#endregion` lines and directive lines above the construct stay as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane of #960 | behavior-change, shared with #1579 | It replaces a non-goal by a requirement; both issues share the mechanism | Lane is internal | claim |
| 2 | Spec author | Internal choices of 01-spec-author (requirement by cause, region lines stay with the region phase, `#!`/`#:`/active `#error` undecided, FMT-CLEAN-007 worded as the formatter behaves, one change doc, no rule page) | As recommended | FMT-PIPE-028 is unchanged; refusal by cause | No output changes beyond the asked ones | spec draft |

## Follow-up candidates

- 01-spec-author: RH5602's spec does not say that directive lines are reported. No damage, `src/` has no hit, Scruffy not checked: spec clarification — undecided.

## State

Last step: first batch answered. Next: the spec author writes the full draft, then the skeptic.
