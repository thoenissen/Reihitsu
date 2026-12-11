# Run: rh7004-multiline-literal-fix

- Issue: thoenissen/Reihitsu#1689 — RH7004: the fix is offered for moved statements that hold a multi-line string literal or a multi-line `/* */` comment. Label `agent-filed`: goals, "Done when", target behavior and prescribed solution are proposals.
- Branch: `claude/awesome-cannon-2hncly` (session-designated). Draft PR: thoenissen/Reihitsu#2223.
- Lane: **behavior-change** — the issue asks for a code fix to be offered where RH7004-007 withholds it today, a change of a visible output that an accepted requirement decides; it needs a change doc. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.

## Issue content (summarized)

- RH7004 fix wraps the statements after a using declaration into a new block, one level right. Today withheld (RH7004-007, SHARED-FIX-003, SHARED-ORDER-010) when moved statements hold a string literal (regular, verbatim, raw, interpolated) or a `/* */` comment spanning lines.
- Proposed: offer the fix; verbatim/regular strings keep continuation lines as written, multi-line `/* */` comments keep later lines, raw strings' content lines and closing quotes move with the string. Kinds needing more than a cheap check (interpolated strings with holes spanning lines named as the hard case) stay withheld and are named in RH7004-007.
- Done when: inputs rewritten as shown, each literal kind with a test reading the result, withheld kinds named in RH7004-007.
- Issue comment (agent text, carries the agent footer — a proposal, not a maintainer clarification): folds in closed #1601 — the RH3004 code fix (anonymous method to lambda) block-body path withholds for a multi-line raw string (RH3004-007/008); proposes offering it for raw strings there by shifting content lines with the block, while verbatim, regular, interpolated strings and `/* */` comments spanning lines stay withheld. States it is a behavior change needing an output question.
- No maintainer clarification exists.

## Intake check (on `main` at 962b685)

- RH7004, `scripts/apply-fix.sh RH7004` on the issue's raw-string input: `no-fix-offered` (LF and CRLF). Goal does not hold yet — run goes on.
- RH3004, the comment's input (`delegate()` with a single `return` of a raw string): `fixed` — already offered via the expression-body path (RH3004-007). With `delegate` without a parameter list: `no-diagnostic`. A block-body input (a raw-string local plus `return`): `no-fix-offered`. The comment's block-body goal does not hold yet.

## Maintainer answers

- Batch 1 (questions 1 and 2 of `01-spec-author.md`; question 3 not asked, see decision 1): maintainer answered "as recommended" = **1B, 2A**. RH7004: raw strings (also `$"""`, `u8`) move every line with the statements; the later lines of verbatim and interpolated strings and of `/* */` comments keep their columns. RH3004 block body: the same rule.
- Batch 2 (output question 1 of `03-skeptic.md` and the two escalation-10 shapes of its *Refuse option*): maintainer answered "as recommended" = **1B, 2B, 3B**. 1B: every line of a raw string moves exactly as the line of its opening quotes moves (kept line → literal stays as written; moved line → literal moves with it). 2B: code behind the `*/` of a multi-line comment is not declared unsupported. 3B: a spanning string/comment in a parameter list is not declared unsupported.

- Escalation 10 (pre-auditor batch, decision 13 shape: raw string over several lines opened on the line of a block's opening brace): maintainer answered "b" = **B**, not declared unsupported; the RH3004 local refusal stays.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 01 | The handover's question 3: extend the shared line rule to the member and accessor ordering fixes (RH7102, RH7103, RH7107, RH7108, RH7109)? | Not in this run. Scope is RH7004 and RH3004 (the issue and its comment); the ordering fixes keep withholding. The spec author states the rule so SHARED-ORDER-010 is unchanged. The question goes to a follow-up issue that carries it | Those rules are outside the run's issues; under maintainer.md a case outside the run's issues is not asked but filed as a follow-up carrying the question, and as an adjacent fix it would put a visible output in question (findings.md, Scope) | Ordering fixes keep today's output | 0a2f495 |
| 2 | spec author 02 | Internal choices of 02-spec-author.md: rule stated once in SHARED-FIX-007; RH3004 block body still withholds for a spanning string/comment in the parameter list and for a first statement behind a spanning comment's `*/`; whitespace-only/empty raw content line handling; tab in front of a moving raw-string line withholds both fixes; no RH7004 `#`-line condition (SHARED-FIX-012 covers it) | Accepted as recommended | Each is a rare class (policy, Code-fix coverage) or keeps the literal's value; one statement of the rule avoids drift | Withholding for a rare class puts nothing in question; the raw handling keeps the value | 0a2f495 |
| 3 | spec author 02 | A line inside a hole of a non-raw interpolated string (RH7004-008 hole example) keeps its column | Covered by answer 1B itself: "the later lines of a verbatim or interpolated string keep their columns" names every later line of an interpolated string | Answer text gives exactly one output | Decided by the maintainer's answer 1B | 0a2f495 |
| 4 | spec author 02 | RH3004-008 example b: kept comment line ends left of the comment's first line | Covered by answers 1B + 2A: 1B's comment example applied to RH3004 by 2A | Answer gives exactly one output | Decided by the maintainer's answers | 0a2f495 |
| 5 | spec author 02 | Accept change doc `sdd/changes/2026-12/moved-strings-and-comments.md`? | Accept once the skeptic has run and any amendment is written | lead.md section 4 | Internal | — |
| 6 | skeptic 03 | Internal choices of 03-skeptic.md: one owner of the moved-line classification (share the formatter's existing classification instead of a third copy); the new behavior reaches only RH7004 and RH3004 (other consumers of the shared helpers — ordering fixes, SHARED-FIX-013 layout fixes, formatter — unchanged, incl. the RH5102 tab-in-verbatim cell); a whitespace-only line inside a raw literal's hole is a line of code written empty; spec wording tidied once batch 2 is answered | Accepted. If sharing the classification needs a new type or >100 production lines, it comes back as escalation 9 | Avoids a second statement of one rule (findings.md); keeps other fixes' outputs as they are | Other consumers keep today's output; the hole whitespace line differs only in trailing whitespace the formatter removes | — |
| 7 | skeptic 03 | Issue goals: comment's RH3004 input stale; "regular" string kind cannot span lines; "kinds that stay withheld named in RH7004-007" met by disabled text and tab classes | Adjust the goals as the skeptic states; PR says how the result differs | agent-filed goals are proposals | No visible output changes beyond answered ones | — |
| 8 | spec author 04 | Internal choices of 04-spec-author.md: (a) column-0 comment line in a raw literal's hole keeps its column; (b) whitespace-only hole line written empty only where the literal moves; (c) FMT-PIPE-035 difference stated in SHARED-FIX-007 | (a) overruled: the line follows the literal like every other line, per answer 1B (batch 2) "every line of the raw string moves exactly as the line of its opening quotes moves"; (b), (c) accepted | (a) answered pattern gives exactly one output; (b) keeps the literal as written; (c) formatter unchanged per decision 6 | (a) decided by answer 1B; (b) trailing whitespace only, value unchanged | c95ed78 |
| 9 | test implementer 05 | Two expected values the test implementer read itself: (1) a whitespace-only raw content line holding a tab moves +4 with the literal, fix offered; (2) a kept interpolated-verbatim line that also holds the block's closing brace: `}` goes on its own line in the anchor column | Accept both; the spec checker verifies them against the spec | (1) tab in a whitespace-only raw line is a rare class and the literal keeps its value; (2) the closing brace is code the fix lays out, laid out as the formatter lays it out (SHARED-FIX-007) | (1) rare class, value unchanged; (2) follows an unchanged requirement | d601a5b |
| 10 | test implementer 05 | `$$"""` not tested (test markup reads `$$`) | Accept: `$"""` is the same token kind on the same path | Same mechanism; no new member of the class | Internal (test choice) | d601a5b |
| 11 | test implementer 05 | Guard the RH5102 tab-in-verbatim must-stay cell (decision 6)? | Yes: a fresh test-implementer pass adds one no-fix test before the implementer | Decision 6 keeps the shared helpers' other consumers unchanged; nothing pins that cell | Pins today's output | 1354097 |
| 12 | implementer 06 | Disputed tests 1–3 (RH3004 `FixWithheldForAStringWhoseLineHoldsHashBehindOtherText` LF+CRLF; `FixWithheldForADelimitedCommentThatSpansLinesWithCarriageReturnLineFeed`; `SpecExampleStringsAndCommentsThatSpanLinesWithoutAHashLineKeepTheFix` uses the one-fix helper for two diagnostics) | Tests are wrong; route to a fresh test implementer to assert the outputs RH3004-008/-006 and answers 1B/2A give, and to use the each-fix helper | Accepted RH3004-008 (no `#` line, comment after the first statement) offers the fix; outputs follow answers 1B/2A | Decided by the maintainer's answers and the accepted spec | e234937 |
| 13 | implementer 06 | Item 4: SHARED-FIX-007 and RH3004-006 disagree for a raw string opened by a first statement on the RH3004 opening-brace line whose later lines lie further left | Withhold the RH3004 block-body fix when a raw string literal that spans lines starts on the opening brace's line (rare class: a statement behind the block's `{`); spec author states it, test implementer pins it, implementer guards it. Escalation 10 for the shape asked in the pre-auditor batch | Rare class → refuse locally (policy, Code-fix coverage); no machinery | Withholding a fix for a rare class puts nothing in question | 210af28 (spec), e234937 (tests), 9cb6c6c (code) |
| 14 | implementer 06 | Escalation 9 / architecture: +246 net production lines, no new type; "innermost raw literal decides" walked in `KeptPartLayout` (token-based) and `MovesWithWrappedCode` (line-based) | No escalation 9: the code is the issue's own fix, no new type, ~half documentation. The duplicated walk is filed as a follow-up candidate (fix narrowly): merging would restructure a formatter phase the run does not change in behavior, and both agree on every tested case | lead.md / maintainer.md escalation 9: an issue's own fix is not a structural change; findings.md: otherwise fix narrowly and file | Internal | — |
| 15 | spec author 12 | The clause for a tab in a whitespace-only raw content line now lives in RH7004-007 and RH3004-006; the RH7004 test is tagged only RH7004-008, and no RH3004 test covers the clause | A small test-implementer pass (14): add the RH7004-007 tag to that test and one RH3004 block-body test (left and right shift) seeded from the spec author's fixtures | Every changed requirement clause gets a covering test (sdd/README.md) | Outputs follow decision 9 and the spec | c7e85de |
| 16 | repair round 1 | Cleaner after test implementer 14? | Skipped: only two test files changed, `scripts/format.sh` changed nothing, both classes under RH2111; `scripts/build.sh` (Release) runs before the auditor | Nothing to format or warn on | Internal | — |

## Follow-up candidates

- Ordering fixes RH7102, RH7103, RH7107, RH7108, RH7109: offer the fix for a moved member that holds a string or comment spanning lines, by the line rule this run answers for RH7004 (question 3 of `01-spec-author.md`, with its RH7109 example). Source: 01-spec-author.md.
- SHARED-FIX-013 layout fixes (e.g. RH5102) withhold for a tab in front of a later line of a verbatim string or delimited comment inside a part, although that line keeps its column; output question in 03-skeptic.md, Follow-up candidates. Source: 03-skeptic.md.
- RH3004 withholds on both paths for any string/comment spanning lines with a `#` line (RH3004-008 condition 1), while RH7004 now relies on SHARED-FIX-012 alone; question in 03-skeptic.md. Source: 03-skeptic.md.
- The "innermost raw literal decides" sub-rule is walked twice: `KeptPartLayout` (formatter, token-based) and `SyntaxIndentationUtilities.MovesWithWrappedCode` (code fixes, line-based); unify into one owner. Source: 06-implementer.md, scope item 5.
- Per-line `SyntaxNode.FindTrivia` callers are quadratic and could use the new `SyntaxTriviaUtilities.FindTrivia`: `RawStringLineShifts`, `ContinuationLineContributor`, `UsingDirectiveOrderingUtilities`, `SyntaxTriviaUtilities.IsInsideCommentOrDisabledText`, the RH5104 fix. Source: 06-implementer.md.

## Open for the pre-auditor batch

- (answered: B)

## Worklist / next step

- 01 spec author: shape question; batch 1 answered 1B, 2A.
- 02 spec author: spec written (0a2f495). Lane check: confirmed behavior-change.
- 03 skeptic: output question (1, raw string opened on a kept line) + two escalation-10 shapes (code behind `*/` of a multi-line comment; spanning string/comment in a parameter list). Batch 2 answered 1B, 2B, 3B.
- 04 spec author: spec written (9664c7a), change doc Accepted; amendment for decision 8(a) done (c95ed78).
- 05 test implementer: tests written (d601a5b); 158 of 526 RH7004/RH3004 cases fail on the missing fix; architecture tests pass.
- 05b test implementer: RH5102 guard test added (1354097), passes.
- 06 implementer: test disputed (86826ca). All 05/05b tests pass; 5 older RH3004 cases disputed. RH2009 warning on `TryAppendShiftedLine` for the cleaner.
- 15 spec checker: consistent (57f3690); repair round 1 closed. main has not moved. Escalation 10 answered B. Next: Release build, then auditor 16.
- 11 spec checker: findings (1): RH7004-007 does not state that a tab in a whitespace-only raw content line of a moving literal does not withhold (test of decision 9 item 1). Repair round 1: spec author 12 done (d7e501a) → test implementer 14 done (c7e85de) → spec checker 15.
- 10 cleaner: clean (dca2861); RH2009 split, RH2111 test class split.
- 09 implementer: tests pass (9cb6c6c). Next:, then spec checker (11), then pre-auditor batch (escalation 10), auditor, validator.
- 08 test implementer: tests written (e234937); 8 withholding cases fail as expected.
- 07 spec author: spec written (210af28). Repair worklist (decisions 12, 13): spec author 07 done (state the item-4 withholding) → test implementer 08 (items 1–3 + item-4 test) → implementer 09 → cleaner.
