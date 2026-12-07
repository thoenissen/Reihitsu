# Lead — case-literal-spacing

- Issue: thoenissen/Reihitsu#2134 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: case-literal-spacing
- Branch: claude/friendly-gates-3k8mt7 (designated by the session). Draft PR: thoenissen/Reihitsu#2152.
- Lane: behavior-change — the issue requests changed formatter output (a space between `case` and a directly following string or character literal); no spec requirement demands it today, so a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.
- Clarifications: the only comment is an agent-written triage note (agent footer) — not a maintainer clarification. It says the run is separate from the line-break work and that the gap shipped with the keyword-spacing change of thoenissen/Reihitsu#2131. The issue itself limits the question to the `case` keyword; other keywords before a literal are not part of it.
- Process note: the GitHub MCP server is not available in this session; GitHub is reached through `gh api` (REST) instead.

## Maintainer answers

- Q1 (shape, first batch) — gap behind `case` when no space is written: maintainer chose **A** ("as recommended"): one space behind every `case` keyword, in a `case` label and in `goto case`, whatever token follows (literals of every form, `(`, `-`, `>`, `~`, `[`, ...).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | after skeptic | Are the change doc's comment rows (`case/*a*/"x":` → `case/*a*/ "x":`) and RH5205 row covered? | Yes; no output question | They follow from answer 1A plus unchanged FMT-SPACE-013/014 and the RH5205 fix formatting its node through the formatter | Unchanged requirements plus answer 1A decide them | (change doc) |
| 2 | after skeptic | Existing tests pinning `case@"y":` (FMT-SPACE-031 boundary) and `case(1) or (2):` (FMT-SPACE-010) | Test implementer updates them; move the FMT-SPACE-031 boundary to a keyword no rule spaces | Answer 1A changes those outputs | Answer 1A covers the new values | (tests) |
| 3 | after skeptic | Lines aligned to the token behind `case` shift one column | Not an output question; change doc amendment states it and that it reverses continuation-join's "gap behind `case` keeps what it has" | Follows from unchanged FMT-INDENT-019 / FMT-RAW plus answer 1A | Unchanged requirements decide it | (change doc) |
| 4 | after skeptic | Owner of FMT-SPACE-033: new rule type vs. one line in an existing keyword rule | The requirement stays its own (FMT-SPACE-033); which code carries it is the implementer's choice, smallest correct owner; the implementer updates `Code owners` in the spec header and `sdd/specs/README.md` | Spec ownership is internal; avoids prescribing a type | Identical output either way | (impl) |
| 5 | after skeptic | Analyzer for a tight `case` (P11 new-rule candidate) | Dropped, not filed | Rare shape; the formatter covers it | Nothing changes | – |
| 7 | after audit | Auditor's text hint on the change doc's FMT-SPACE-012 sentence | Route to the spec author as a text-only clarification; proven by verify-text-only, no second audit | lead.md section 7 | Text only | (10) |
| 6 | after skeptic | Change doc acceptance | Accepted with the skeptic's amendment (decision 3); no output questions open, so no stop before the test implementer | – | – | (change doc) |

## Follow-up candidates

- (dropped) `case>9:` → `case> 9:` — covered by answer 1A; no follow-up.
- Extend thoenissen/Reihitsu#1077 with `case/** d */"x":` → `case⏎⏎/** d */"x":` (the `/* */` form stays on one line) — 03-skeptic.md.
- The same gap behind `when` (`when!b`, `when-i > 0`, `when(b)` stay tight): agent-filed output-question follow-up, low priority — 03-skeptic.md.

## State

- Last step: spec author 01 — shape question (1: gap behind `case`, options A–D, A recommended). Asked as the first batch.
- 02-spec-author: change doc `sdd/changes/2026-12/case-keyword-spacing.md` (Draft) + FMT-SPACE-033; commit 2f3ca54; lane check confirmed. Architecture test fails only on the uncovered FMT-SPACE-033 (expected until tests).
- 03-skeptic: proceed (aa4aa22). Decisions 1–6 taken.
- 04-spec-author: amendment + Status Accepted (9a718df). No open output questions.
- 05-test-implementer: tests written (0afe786); 12 formatter + 2 RH5205 fail as intended; architecture tests green.
- 06-implementer: tests pass (31259bd); one line in KeywordSpacingRule (owner per decision 4: existing rule).
- 07-cleaner: clean (c84cabf).
- 08-spec-checker: consistent, no findings (c54705c). main merged: already up to date; build green.
- Merged origin/main 95c9303 at e3ec93f (no overlap: line-breaks spec and tests only); build green.
- 09-auditor: pass, no findings (34af714). **Audited SHA: e3ec93f.** One text hint: change doc's Decisions sentence about rejecting a widening of FMT-SPACE-012 reads as a statement about code.
- 10-spec-author: text written (2df8046); TEXT-ONLY PROOF: PASS against e3ec93f.
- 12-issue-manager: extended #1077, created #2153 (e55928f).
- Validator (11) running. Next: note, delete sdd/work, trigger, publish.
