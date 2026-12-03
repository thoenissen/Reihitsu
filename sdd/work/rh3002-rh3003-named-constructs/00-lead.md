# Run: rh3002-rh3003-named-constructs

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1278 (`agent-filed`: goals are proposals) |
| Slug | rh3002-rh3003-named-constructs |
| Branch | claude/bold-wright-xcsgef (session-designated) |
| PR | thoenissen/Reihitsu#2069 (draft claim) |
| Lane | behavior-change |
| Base at claim | 2cd52bd111ced78fabfc5234bf0b2b921bbd4d7c |

## Lane and reason

Behavior change: the issue asks RH3002 (redundant parentheses) and RH3003 (empty-string literal) to report constructs they do not report today — new diagnostics, so a change doc is required. Decided under principle P11 (formatter may do more than analyzers; a gap inside the rule's own construct is that rule's gap). Blocker #1161 is closed.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Issue summary

- RH3002 reports none of: `[Obsolete(("x"))]`, `if ((c))`, `while ((c))`, `x => (x)`, `a switch { _ => (a) }`, `a + (a)`, `(typeof(int)).Name`. Proposed: reported.
- RH3003 does not report `""` in a `case var x when x == "":` clause guard, while the same `""` in a switch-arm `when` is reported. Proposed: exempt only the pattern itself, not the `when` guard.
- Requirements named by the issue: RH3002-001, RH3002-002, RH3003-001, RH3003-002. Done when: each input behaves as stated, has a regression test; specs and rule pages updated.
- No issue comments.

## Maintainer answers

Batch 1 (shape questions, from 01-spec-author.md plus RH3003 Q4): maintainer answered "as recommended" = 1A, 2A, 3A, 4A.
- 1A: RH3002 reports whole-expression positions: attribute argument; condition of if/while/do-while/for; switch statement expression, lock, foreach `in`; yield return; lambda expression body; switch-expression arm; `when` of switch arm, case label, catch. Complete list. Interpolation hole, conditional branches, initializer elements stay unreported.
- 2A: operands of binary operators and of prefix unary operators (! - + ~ ++ --) reported when content is the already-accepted primary kinds; `a + (a * b)` and `(int)(a)` stay unreported.
- 3A: receiver contents additionally typeof, default, sizeof, checked, unchecked, interpolated string, anonymous object creation. Complete. `s!`, `a++`, array creations unreported; `(s?.Length)` must stay.
- 4A (batch 1): RH3003 reports `""` in a case label's `when` clause; label value/pattern stays exempt.

Batch 2 (from 02-spec-author.md Q1-Q3 and 03-skeptic.md Q2): maintainer answered "as recommended" = all A.
- B2-1A: operands (and `await` operand) reported around the same forms as receivers, including the batch-1 additions (sizeof, typeof, default, checked, unchecked, interpolated string, anonymous object creation).
- B2-2A: left operand of `as` and `is` reported, whatever follows `is`.
- B2-3A: receiver of `?.` and `?[]` reported around the same forms as `.`/`[]`; `(s?.Length)?.ToString()` stays.
- B2-4A: operand pairs inside a `#if` condition reported as in code, no fix offered; the directive's own outer `#if (DEBUG)` pair stays unreported.
- B2-4A follow-up (asked separately): `#elif` conditions treated exactly like `#if` - Yes. 04-spec-author.md's RH3002-011 already covers `#elif`; no spec change needed.

Batch 3 (from 05-test-implementer.md, blocked tests): maintainer answered A - `(7)` in `M((G < A), (B > (7)))` and `M((G < A), B > (7))` is reported like any operand; after removal, `(G < A)` becomes reportable on the next pass; end result `M(G < A, (B > 7))` / `M(G < A, B > 7)`. RH3002-004 example markup to be updated; the skeptic's cell `F(a < (b), c > (d))` follows the same answer.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 2 | Spec author | Continue or spawn fresh for the full draft | Fresh agent (81k-token first spawn, cache cold while waiting) | Lead playbook table: large agent | Process only | – |
| 3 | Spec author | Issue goal "rule pages updated" | Dropped: rule pages unchanged, their wording already covers the new cases | agent-filed goal; recorded in change doc Decisions | Rule page text unchanged | 931c010 |
| 4 | Skeptic | `-(2147483648)` / `-(0x80000000)`: report or not | Not reported (skeptic option A); spec excludes a unary-minus operand whose content is the literal 2147483648 | The parentheses change the literal's type, so they are not unnecessary; RH3002's own definition (parentheses that do not change meaning) decides; rare input class | Decided by the rule's unchanged definition | – |
| 5 | Skeptic | Spec corrections: restore deleted RH3002-001 `throw (c ? …)` negative example; coverage sentence for unspecified positions; explicit named attribute args, deconstruction/await foreach | Route to spec author | Skeptic recommendations, internal spec wording | Spec wording only | – |
| 6 | Spec author 04 | Directive condition and 2147483648 exception as separate requirements RH3002-011/-012; suffixed literals (`-(2147483648L)`) stay reported | Accepted | Each has its own reason; suffix keeps the type | Requirement structure internal; suffix case follows from rule definition | 8afad7f |
| 7 | Spec author 06 | Batch-3 question showed line-1 end result `M(G < A, (B > 7))`; unchanged RH3002-001/-004 already reduce it to `M(G < A, B > 7)` (as on main) | Spec and change doc use `M(G < A, B > 7)`; maintainer informed in chat | Follows from unchanged requirements; main already does this for that second-pass input | Decided by unchanged requirements | d9ac7cc |
| 8 | Implementer 08 | 3 test methods call `VerifyCodeFixWithEndOfLine` with several diagnostics; its single-fix assertion cannot pass | Test is wrong in structure, not in asserted output; route to test implementer to restructure (one diagnostic per call, or Fix All for line endings) keeping the asserted outputs | Helper applies only the first fix | Asserted visible outputs unchanged | – |
| 9 | Audit 1 | Architecture finding (12-auditor.md #1, FC-044): two operand/attribute-argument pairs, each safe alone, reported together; Fix All writes a generic invocation (`F(a < (b), (c) > (d + 1))`) | Refuse the class first, by its cause: a parenthesized operand of `<` or `>` is not reported when the same comma-separated list (argument list, attribute argument list, tuple, bracketed argument list) or `<`/`>` chain holds the opposite angle token that could join it into a generic name — stated as a cheap syntactic check, never by modelling the parser further. Spec author states it in RH3002 (RH3002-004 decides which pair stays; the refusal may leave both), test implementer covers the auditor's failing members incl. Fix All, implementer builds it. Not a repair round. Escalation 10 not applicable (no formatter shape; RH3002's fix does not format) | Rare input class; refusal by cause ends the FC-044 loop | Rare class refusal (policy, Code-fix coverage); RH3002-004 already demands a pair stays | – |
| 10 | Audit 1 | Finding #2 (low): rename `IsSafeChainExpression` | Route to implementer with decision 9 (repair round 1) | PR-introduced naming | Internal | – |
| 11 | Audit 1 | `-(2147483648)` not reported vs answer 2A wording | Keep decision 4: the spec's unchanged scope sentence (parentheses that change neither meaning nor parsing) demands it | Auditor concurs | Unchanged requirement decides | – |
| 12 | Spec author 13 | Refusal scope: receiver pairs at the operand start included; trigger = token after `>` is `(`, `[`, `&`, `^`; placed in RH3002-004; `F(a < (s).Length, (s).Length > (d + 1))` no longer reported (main reports both, Fix All breaks the build there) | Accepted | Refusal by cause covering the class; main's output there is a broken Fix All | Rare-class refusal under decision 9; RH3002-004 already demands one pair stays | 1651700 |
| 13 | Audit 2 | Finding #3 repeats #1's class (Fix All writes a generic invocation in a collection expression, `orderby`, array size; range stated by node kinds) | Architecture finding: refuse the whole class by its cause, stated by tokens instead of list node kinds - the `<` and the later `>` stand inside the same innermost pair of parentheses, brackets or braces, within the same statement, declaration, or attribute (auditor's suggestion); spec wording "outermost expression" corrected. Over-refusal of rare shapes such as `if (a < (b) && (c) > (d + 1))` accepted. Not a repair round. Escalation 10 not applicable (analyzer report, RH3002 fix does not format) | Enumerating list kinds missed cells; a token-based range covers the class | Rare-class refusal; RH3002-004 already keeps one pair | – |
| 14 | Audit 2 | Hint: the refusal leaves a diagnostic unreported, against the letter of answers 2A / B2-1A | Covered by decisions 9/12 (rare class; RH3002-004 already demands one pair stays); named in PR Review notes so the maintainer can overrule | Auditor counted it covered | Rare-class refusal | – |
| 15 | Spec author 19 | Span by tokens; parenthesized-expression parens excluded from span pairs; over-refusal also stops main's correct reports of receiver pairs in `if (a < (s).Length && (s).Length > ...)`, declarators, switch arms | Accepted; named in PR Review notes with decision 14 | Same rare class as decision 13's over-refusal | Rare-class refusal | 8934b1e |
| 1 | Claim | GitHub access: playbook says GitHub MCP server, but this session exposes no `mcp__github__*` tools to the lead | Lead uses `gh api` (REST) for reading issues and managing the PR, as the session's environment instructs | Only working route | Tooling only | – |

## Follow-up candidates

- SAFETY RAIL on main (bug): RH3002 Fix All writes non-compiling code for receiver pairs in middle arguments of a would-be generic name, e.g. `F(a < b, (x).Length, (z).Length, c > (d + 1))` (CS0246/CS0118); refusing them would change main's reported `(C)` in `M3((G < A), (C), (B > (7)))`, so a separate change (13-spec-author.md). Name first under PR Review notes.

- From 03-skeptic.md: RH3002's other delimited positions and the `?:` condition `(c) ? a : b` (merge with the next item).
- RH3002 does not report other operator positions: operand of prefix `&`, `*`, `^`; range operands; the expression before `switch` or `with` (02-spec-author.md).

## Progress

- Claim pushed, draft PR #2069 open, SDK prepared.
- Spec author 01: shape question (3 RH3002 scope questions); RH3003 case-label `when` change asked in the same batch as Q4.
- Batch 1 answered (all A). Spec author 02: change doc written (931c010), 3 open output questions (operand forms incl. await; as/is left operand; ?. / ?[] receivers) for batch 2.
- Skeptic 03 (fd84cf3): premise real; output questions (int edge literal -> decided #4; #if conditions -> batch 2).
- Batch 2 answered (all A).
- Spec author 04 (8afad7f): spec written, change doc Accepted. Architecture test EveryRequirementOfAnEnforcedSpecIsCovered fails until tests tag RH3002-011/-012 (expected).
- Test implementer 05 (c37d09d, 17387b3): tests written; 47 new tests fail as intended. Output question (escalation 1, blocks 11 AmbiguousShape tests): `(7)` in `M((G < A), (B > (7)))` - asked at once as batch 3. Answered A.
- Spec author 06 (d9ac7cc) and test implementer 07 (409a234) done: 11 tests updated, new class GenericReadingTests (RH2111 size split).
- Implementer 08 (eafcf28): code done, 406/412; 6 runs disputed (decision 8).
- Test implementer 09 (10da5b6): new helper VerifyEachCodeFixWithEndOfLine; 412/412 RH3002/RH3003 pass.
- Cleaner 10 (269e5e6): clean, 0 warnings.
- Spec checker 11 (2457252): consistent, no findings. main not moved.
- Audit 1 on b91b67d (12-auditor.md, a496ffc): findings - #1 high architecture (decision 9), #2 low rename (decision 10).
- Spec author 13 (1651700): refusal in RH3002-004.
- Test implementer 14 (324c5f4): 38 tests, 29 fail as intended.
- Implementer 15 (99129d4): tests pass; full analyzer 13277/13277; self-hosting rows 50/50.
- Cleaner 16 (627392a) clean; spec checker 17 (8e91ce9) consistent.
- Audit 2 on fa52f0f (18-auditor.md, 14b55c0): #1, #2 closed; #3 repeats #1's class -> decision 13.
- Spec author 19 (8934b1e): span by tokens.
- Test implementer 20 (5bf4bae): span tests; 15 fail as intended.
- Implementer 21 (1ca20d7): all pass (analyzer 13302, self-hosting rows 53).
- Cleaner 22 (ae5c6db) clean; spec checker 23 consistent.
- Audit 3 on 6c35694 (24-auditor.md, 448a520): PASS, no findings. Audited SHA 6c356948daa7ed8addd5c92bf33a38e623f64d45 (+ handover commit 448a520).
- Issue manager 26 (b7266c8): filed #2075 (bug, safety rail on main) and #2076 (remaining positions).
- Next: validator 25, then publish. Repair rounds used: 1 (decision 13 is not a round).
