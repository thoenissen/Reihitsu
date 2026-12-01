# Lead — type-semicolon-removal

- Issue: thoenissen/Reihitsu#1960 — `agent-filed` (goals are proposals). Milestone 1.7.0.
- Slug: `type-semicolon-removal`
- Branch: `claude/gracious-cerf-xbupo7` (session-designated). Draft PR: thoenissen/Reihitsu#2056.
- Base at claim: `origin/main` e660290.
- Lane: **behavior change** — the issue asks for a changed formatter output (a semicolon behind a type's closing brace), which needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Issue summary and clarifications

The issue body asks how the formatter lays out a `;` that stands behind a type declaration's closing brace: today the formatter indents it one level when it is on its own line, and with a comment/directive/disabled text between `}` and `;` it also inserts a blank line and indents comment and `;`. Its body offers output questions (1: join `};` vs. own line unindented; 2: comment case keeps type column vs. `main`).

Issue comment 7202306285 (under the maintainer account, **carries the agent footer** — by `sdd/policy.md`, *Issue intake*, it is agent text, a proposal, not a binding maintainer clarification). It states as decided:
1. The semicolon behind a type's closing brace is **removed** (an "option C"), whether on the brace's line (`};`) or on a line of its own; a new structural transform in the spirit of FMT-STRUCT-019/-020 and FMT-STRUCT-017. A comment behind the semicolon on its line stays behind the closing brace. No analyzer rule follows it (P11).
2. A comment, directive, or disabled text between `}` and `;` keeps the semicolon (the cheap guard of FMT-STRUCT-018); comment and semicolon are no longer indented; the blank line in front of the comment stays (FMT-BLANK-011).
It also notes #1959 (RH5404) is related but separate.

Lead's handling: the spec author drafts on the comment's proposal; since the comment is agent text, every visible output change goes to the maintainer in the output-question batch before the test implementer for confirmation.

## Maintainer answers

Batch 1 (questions 1–8, see worklist for numbering), answers summarized:
1. A — remove the `;` behind the closing brace (own line and `};`), incl. empty types kept braced, nested types, RH5110/RH5404 results.
2. A — extension blocks and block-scoped namespaces included.
3. A for this change (no blank line inserted between types); the maintainer says types should really be separated by a blank line — file a follow-up for inserting a blank line between types (lead decided: follow-up, per maintainer's "you decide").
4. Same as 3 (A; blank line between types is the follow-up).
5. B — `} // c⏎;` and `} /* note */;`: remove the `;`, comment stays.
6. Remove the `;`, keep the blank line before the comment.
7. A (brace column) but asks whether the `;` can be removed too.
8. Asks whether the `;` can be removed here too (i.e., no declaration needed).
Reading: maintainer states a new rule — the `;` is always removed, whatever trivia stands between brace and `;`. Per asking-the-maintainer *A new rule is confirmed*, sent a confirmation question with concrete inputs (incl. empty-type cases that change FMT-STRUCT-018). WAITING.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | One owner for the brace–semicolon gap check (FMT-STRUCT-018/-032) | Use one Core predicate over brace and semicolon tokens, generalized from `HasMeaningfulBodyTrivia`'s last clause | FC-015, avoids a copy | internal structure | (implementer) |
| 2 | skeptic | PR citing FMT-BREAK-009 | Do not cite it | the change does not apply it | PR text only | — |

## Follow-up candidates

- New rule reporting the `;` behind a type/enum/extension/namespace closing brace — only if maintainer confirms removal (question 1 A). Source: `02-skeptic.md`.
- Formatter: insert a blank line between two adjacent type declarations (maintainer's answer to questions 3/4). Source: maintainer answer, batch 1.
- #1959 expected output `};` becomes `}` — existing issue, no new issue (issue manager may comment/extend). Source: `01-spec-author.md`, `02-skeptic.md`.

## Worklist / next step

- Claim pushed; PR #2056 draft; prepare.sh OK.
- Spec author done (c108330, `01-spec-author.md`): FMT-STRUCT-031/-032 new, FMT-STRUCT-018 changed, FMT-INDENT-039 new; change doc `sdd/changes/2026-12/type-semicolon-removal.md` (Draft). Lane check confirmed behavior-change. Output questions Q1–Q4 in the handover + confirm proposal. No follow-up candidates (RH5404 gap is #1959).
- Skeptic done (e37d7ee, `02-skeptic.md`): premise reproduced, callers CLI/RH5110/RH5404; change doc misses RH5404-on-enum and RH5110-kept-case outputs (route to spec author with the answers); new questions S1–S3; escalation 10 recommended not to declare.
- Output-question batch sent to maintainer (questions 1–8: 1=S1 remove/join/unindent, 2=Q1 ext blocks+namespaces, 3=Q2 blank line between types, 4=Q3 blank line before own-line `;`, 5=Q4 trailing brace comment, 6=S2 blank line above comment, 7=S3 `/* c */ ;`, 8=esc.10 declare unsupported). WAITING for answers.
- Next after answers: continue/spawn spec author with answers + change-doc gaps + Status Accepted; then test implementer.
