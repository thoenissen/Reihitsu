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
- Second batch (from 10-auditor), answered "as recommended":
  - Chat number 1 (finding 1): option **A**. In a file that holds only directives, the blank lines behind the last directive are removed, as today; the spec says so. Whitespace at the end of the directive lines is removed.
  - Chat number 2 (finding 2): option **A**. The formatter also removes the whitespace the compiler counts as part of a directive token's own text (`#pragma foo "a   `, inactive `#:package x   `); RH5602 reports these lines as today.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane of #960 | behavior-change, shared with #1579 | It replaces a non-goal by a requirement; both issues share the mechanism | Lane is internal | claim |
| 2 | Spec author | Internal choices of 01-spec-author (requirement by cause, region lines stay with the region phase, `#!`/`#:`/active `#error` undecided, FMT-CLEAN-007 worded as the formatter behaves, one change doc, no rule page) | As recommended | FMT-PIPE-028 is unchanged; refusal by cause | No output changes beyond the asked ones | spec draft |
| 3 | Skeptic | Item 1: whitespace on inactive `#!` / `#:` lines and in an unclosed string of a pragma | The main statement covers an inactive `#!` line; whitespace inside a token's own text (`#:package x`, `#pragma foo "a`) stays as written, stated by that cause | The CLI does format such files, so "undecided because skipped" was wrong | Answer 7 decides `#!`; the rest is a rare class left as written (`sdd/policy.md`, *Code-fix coverage*); named under the PR's `Review notes` | amendment |
| 4 | Skeptic | Item 2: incomplete list of affected fixes in the change doc | State the cause, drop the list of rules | A list misses members | Answer to chat question 2 covers every such fix | amendment |
| 5 | Skeptic | Items 3 and 4: wrong reference; region lines at node level are not exactly "as written" | Corrected as the skeptic states | Facts verified by the skeptic | Text only | amendment |
| 6 | Skeptic | Item 5: RH5602-001 does not say that directive lines are reported | Taken into the run as an adjacent clarification | RH5602 is the analyzer counterpart, and the change doc argues with its behavior | The behavior exists and is pinned by a test | amendment |
| 7 | Skeptic | #960's "message text stays" and its list of nine directives; #1579's surface | Replaced by the cause; code fixes included | `agent-filed` goals | Answers 7 and chat question 2 | amendment |
| 8 | Spec author (03) | A seed example in RH5602-001; the token-text condition also in FMT-PIPE-037 | Both accepted | One rule, stated without contradiction | Existing RH5602 behavior; FMT-PIPE-037 follows decision 3 | amendment |
| 9 | Audit repair | Decision 3's token-text part | Superseded by the answer to chat number 2 of the second batch: no exception for a token's own text | Maintainer answer | Decided by the maintainer | repair 2 |
| 10 | Spec author (11) | SHARED-DIAG-003's exception covers an unclosed literal on a directive line too; an example pair in FMT-CLEAN-007 | Accepted | RH5602 reports both | Existing RH5602 output, decided by the second batch | repair 2 |
| 11 | Audit repair (16) | A directive line that ends in an identifier whose text the compiler ends with U+FEFF (`#pragma warning disable CS0169<U+FEFF>`): the formatter throws | The identifier stays as written, stated by that cause: a character that is part of an identifier's text belongs to the identifier. Whitespace behind it is still removed | Rare input class, refused with a cheap check on the token kind; the second batch's reason (formatter and RH5602 agree) gives the same, since RH5602 does not report the line | Leaving a construct as written for a rare class (`sdd/policy.md`, *Code-fix coverage*); it is `main`'s output. Named under the PR's `Review notes` | repair 3 |

## Follow-up candidates

- 01-spec-author: RH5602's spec does not say that directive lines are reported. No damage, `src/` has no hit, Scruffy not checked: spec clarification — taken into the run (decision 6), no follow-up.

## State

Audited SHA: dc91cfe (verdict: findings, 16-auditor); findings 1-4 of round 2 are closed. Repair round 3, the run's last one, worklist:

- Finding 5 (high, PR-introduced), implementer: decision 11. Spec author states the class in FMT-CLEAN-011 and where the amended draft claims that no exception for a token's own text exists.
- Finding 6 (medium, PR-introduced), test implementer: whitespace characters directly behind the directive, rows that end in an identifier, and a node-level or code-fix case; expected texts follow decision 11.

Spec author done (17). Test implementer done (18). Implementer done (19). Cleaner done (20, clean). Spec checker done (21, consistent). Next: auditor on the repair (22), validator (23). A block after this round is resolved by narrowing.
