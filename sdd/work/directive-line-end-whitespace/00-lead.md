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

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane of #960 | behavior-change, shared with #1579 | It replaces a non-goal by a requirement; both issues share the mechanism | Lane is internal | claim |

## Follow-up candidates

_None yet._

## State

Last step: claim and intake check. Next: spec author.
