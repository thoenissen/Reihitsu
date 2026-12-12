# Run rh3004-brace-comment — lead record

- Issue: thoenissen/Reihitsu#2208 (`agent-filed`; goals are proposals) — RH3004: a comment behind the closing brace of a single-return anonymous method gives the same result in every position.
- Branch: `claude/wizardly-davinci-e9rlmd` (session-designated). Draft PR: #2280.
- Slug: `rh3004-brace-comment`.
- Base at claim: `dc12bb4`.

## Intake check

Ran `scripts/apply-fix.sh RH3004` on `main` (`dc12bb4`) with the issue's input (argument and assignment-value positions, comment `/* c */` / `/* d */` behind the closing `}`): the fix rewrites to a lambda but keeps the block body, with the comment behind `}` — the issue's "Today's output" reproduces under LF and CRLF. The issue's comparison case, a cast operand followed by a binary operator (`(Func<int>)delegate () { return 1; } /* c */ + h`), already gives `(Func<int>)(() => 1) /* c */ + h`. Result: the goal does not hold yet; the run goes on.

## Lane

Behavior change: the issue asks for a changed visible output of the RH3004 code fix (an output question the maintainer decides), and RH3004-003 must state the choice. Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator — none skipped.

## Maintainer clarifications

None on the issue. The only comment is a triage note (agent text): milestone 1.8.0, own run after the change that fixed RH3004 for cast and binary operand positions.

## Maintainer answers

- **Output question 1** (shape question, 01-spec-author.md): **A** — a comment behind the anonymous method's closing brace stands behind the lambda, and the body becomes an expression body, in every position where the fix adds no parentheses; the neighbours as shown under A (a `//` comment behind `}` gives `N(() => 1 // c` with the `);` line unchanged; a comment in front of `}` keeps the block body; operand positions unchanged). Summary of the answer (given in German): the recommendations suit the maintainer; take them as proposed.
- **Standing instruction** (same message): ask the maintainer no further questions in this run. Every later output question or escalation is decided by the lead on the role's or its own recommendation, recorded under *Decisions taken* naming this instruction, and listed in the PR's `Review notes` with its input and output so the maintainer can overrule it. Safety rails still hold: a defect that drops or alters user code is never shipped; it is refused (fix withheld) instead.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Inputs withheld today only by a block-body-path gate (tab in front of a moving line, RH3004-006; multi-line comment in the parameter list, RH3004-008 second condition; multi-line block in an interpolation hole, RH3004-008 third condition) become fixable with a comment behind `}` under A | Accept as an answered-pattern case of answer A; the change doc lists it with one before/after pair; tests pin it | Answer A's reason: the comment behind `}` is not part of the block, so the expression-body path applies; exactly one output | Covered by answer A (answered pattern), listed in the PR's Review notes | (spec amendment) |
| 2 | skeptic | Wording: RH3004-003 states the trailing trivia is written as written, with the whitespace in front of the comment; the non-goal's list of following tokens becomes an open "such as" list | Take both | Matches today's output of both carriers; a closed list misses `:` and `}` | Spec wording only; output unchanged | (spec amendment) |
| 3 | skeptic | `02-spec-author.md` claimed `format.sh` leaves the positive output unchanged; the CLI refuses it (FMT-UNSUP-017) | Spec author corrects the claim in its handover | Evidence must be accurate; spec content is unaffected (non-goal covers the `)`) | No output change | (spec amendment) |
| 4 | skeptic | Spec author continued once more for the amendment and the `Accepted` status | Continue (once in this stage for a correction) | Small correction in the area it just worked on | Internal | — |
| 5 | auditor (09) | Outputs for `/** c */` and `/// c` behind `}` in DocumentationMode.None (`p = () => 1 /** c */;`; `N(() => 1 /// c` with `);` unchanged) | Answered-pattern case of answer A; pinned by tests in repair round 1 | Answer A's reason: the comment behind `}` stands behind the lambda; exactly one output | Covered by answer A, listed in the PR's Review notes | (repair round 1) |

## Follow-up candidates

_None yet._

## Worklist / next step

- Done: spec author (01) — verdict `shape question`; output question 1 (six positions, A recommended, neighbours: `//` comment, comment in front of `}`, operand positions) asked as the run's first batch.
- Maintainer answered A.
- Done: spec author (02) — spec written (`721c0ef`): RH3004-003 changed, RH3004-012 clarified, change doc `sdd/changes/2026-12/rh3004-brace-comment-behind-lambda.md` (Draft); rule page unchanged. Lane check: confirmed behavior-change.
- Done: skeptic (03) — proceed; no output question, no escalation.
- Done: spec author (04) — amendment written, change doc `Status: Accepted` (`2d9c887`).
- Done: test implementer (05) — tests written (`61499d8`), 52 cases, 44 fail on unchanged code for the expected cause; all asserted outputs follow answer A (its position list was complete: every position where the fix adds no parentheses).
- Done: implementer (06) — tests pass (`9363a88`), one method in the RH3004 code fix.
- Done: cleaner (07) — clean, Release build 0 warnings.
- Done: spec checker (08) — consistent, no findings. `origin/main` not ahead; Release build green.
- Done: auditor (09) on audited SHA `e6af4d4` (base `dc12bb4`) — findings: #1 medium, same requirement, tests only (`/** */` test does not exercise the change; add DocumentationMode.None rows for `/** c */` and `/// c`, correct the Parse-mode test's summary).
- Repair round 1 (of 3): worklist #1 → test implementer (fresh, 10) — done, `ba43324`, tests only. Cleaner (11): clean. Spec checker (12): consistent. Auditor (13): pass, audited SHA `c03c640`.
- Next: validator (14) on the final tree, then publish. Then cleaner (11), spec checker (12), auditor on the repair (13), validator (14).
