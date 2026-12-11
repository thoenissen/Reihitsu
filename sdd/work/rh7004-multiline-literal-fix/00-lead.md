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

## Follow-up candidates

- Ordering fixes RH7102, RH7103, RH7107, RH7108, RH7109: offer the fix for a moved member that holds a string or comment spanning lines, by the line rule this run answers for RH7004 (question 3 of `01-spec-author.md`, with its RH7109 example). Source: 01-spec-author.md.
- SHARED-FIX-013 layout fixes (e.g. RH5102) withhold for a tab in front of a later line of a verbatim string or delimited comment inside a part, although that line keeps its column; output question in 03-skeptic.md, Follow-up candidates. Source: 03-skeptic.md.
- RH3004 withholds on both paths for any string/comment spanning lines with a `#` line (RH3004-008 condition 1), while RH7004 now relies on SHARED-FIX-012 alone; question in 03-skeptic.md. Source: 03-skeptic.md.

## Worklist / next step

- 01 spec author: shape question; batch 1 answered 1B, 2A.
- 02 spec author: spec written (0a2f495). Lane check: confirmed behavior-change.
- 03 skeptic: output question (1, raw string opened on a kept line) + two escalation-10 shapes (code behind `*/` of a multi-line comment; spanning string/comment in a parameter list). Batch 2 answered 1B, 2B, 3B.
- 04 spec author: spec written (9664c7a), change doc Accepted; amendment for decision 8(a) done (c95ed78).
- 05 test implementer: tests written (d601a5b); 158 of 526 RH7004/RH3004 cases fail on the missing fix; architecture tests pass.
- 05b test implementer: RH5102 guard test added (1354097), passes.
- Next: implementer (06).
