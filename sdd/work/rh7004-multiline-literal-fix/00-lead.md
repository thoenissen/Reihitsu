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

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 01 | The handover's question 3: extend the shared line rule to the member and accessor ordering fixes (RH7102, RH7103, RH7107, RH7108, RH7109)? | Not in this run. Scope is RH7004 and RH3004 (the issue and its comment); the ordering fixes keep withholding. The spec author states the rule so SHARED-ORDER-010 is unchanged. The question goes to a follow-up issue that carries it | Those rules are outside the run's issues; under maintainer.md a case outside the run's issues is not asked but filed as a follow-up carrying the question, and as an adjacent fix it would put a visible output in question (findings.md, Scope) | Ordering fixes keep today's output | (spec author 02) |

## Follow-up candidates

- Ordering fixes RH7102, RH7103, RH7107, RH7108, RH7109: offer the fix for a moved member that holds a string or comment spanning lines, by the line rule this run answers for RH7004 (question 3 of `01-spec-author.md`, with its RH7109 example). Source: 01-spec-author.md.

## Worklist / next step

- 01 spec author: shape question; batch 1 answered 1B, 2A.
- Next: spec author full draft (02), then skeptic.
