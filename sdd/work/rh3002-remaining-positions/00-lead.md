# Lead — rh3002-remaining-positions

- Issue: thoenissen/Reihitsu#2076 — RH3002: decide and report redundant parentheses in the remaining delimited and operator positions. Label `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/adoring-noether-vqbvsv` (session-designated). Draft PR: #2249.
- Comments: two triage comments carry the agent footer (agent text, not maintainer clarifications); they only order this run after #2075, #2077, #2092, #2093 — all four are closed.
- Claim check: no open linked PR or branch for #2076 (PR #2069 is a closed, unrelated earlier RH3002 change).

## Intake check

Ran `scripts/apply-fix.sh --diagnostics-only RH3002` on `main` (268afcf) over one fixture holding every position the issue lists: `using ((d))`, `checked((a))`, query clauses `from x in (xs) where (c) select (x)`, `[(a), b]`, `new int[(a)]`, `new { V = (a) }`, `(c) ? a : b`, `^(a)`, `arr[(a)..(b)]`, `(a) switch {...}`, `(r!) with { }`, and in an unsafe method `&(a)`, `*(p)`. Result: 0 diagnostics. The goal does not hold yet; the run goes on.

Observation for the run (fact, not a fix): `(r) with { }` with `r` a simple identifier does not compile — the parser reads `(r)` as a cast (CS0118/CS1002), so that shape was tested as `(r!) with { }`.

## Lane

behavior-change — the issue requests new behavior of an analyzer and its code fix (new reported positions), which needs a change doc. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. No role skipped.

## Maintainer answers

- Batch 1 (shape questions 1-6 of 01-spec-author.md): the maintainer answered "as recommended", i.e. 1A (delimited positions incl. siblings spread operand, stackalloc size, multi-dim sizes, goto case: report around any content; `[(..a)]` and initializer elements `{ (a) }` stay unreported; list complete), 2A (`?:` condition: primary content only), 3A (prefix `&`, `*`, `^`: primary content), 4A (range operands: primary content), 5A (in front of `switch`/`with`: primary content), 6B (postfix `++`, `--`, `!` operand: primary content — departs from the issue's proposal).

- Batch 2 (skeptic 03, question 1, range variable alone in `select`/`group`): the maintainer answered "as recommended", i.e. 1B — a pair around a bare name as the expression of `select`, or around the grouped element of `group`, stays unreported (also with no clause in front and for any other bare name); `select (x.Name)`, `select (x + 1)`, `group (x.Name) by` are reported. List complete.
- Escalation 9 (new type `RH3002ReadingChangeUtilities`, 86 lines, only for the stack-depth fallback): the maintainer sees no problem with a new type for the analysis; the rule against growing the source for rare cases was meant mainly for the formatter, not for analysis. Answer = option A (keep the type).
- Batch 3 (spec author 24, question 1: t1–t3, element whose content starts with a pair that itself starts with `(..a)` or `(with(…))`, e.g. `[((..a).ToString()).Length]`): the maintainer answered "as recommended", i.e. A — the outer pairs are kept (not reported), although `main` reports them; `[((a).ToString()).Length]` stays reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author 02 | `select (from b in ys select b) into g select g`: is the pair in front of `into` kept although 1A reports query-clause pairs around any content? | Kept (RH3002-014); decided as a case covered by the answered pattern of batch 1 | The reason behind keeping `[(..a)]` under 1A — a pair whose removal makes the code mean something else is not redundant — gives exactly one output here; removing it would also change executable meaning (safety rail) | Output equals `main` (not reported there); covered by the answer's pattern; listed in PR Review notes as Before/After | a174e51 |
| 2 | Spec author 02 | Rule page unchanged, two new requirements (013, 014) rather than extending RH3002-004 | Accepted | Spec structure is internal; rule page wording already covers the positions | Spec wording only | a174e51 |
| 3 | Skeptic 03 | Class 2: pair whose removal makes a collection element start with `with (` | Extend RH3002-013 by its cause (element would start with `..` or `with (`); decided as answered-pattern case of batch 1 (pair whose removal changes meaning is not redundant) | One output by the pattern's reason; closes the pre-existing spec/code gap in RH3002-002 the skeptic found | Output equals `main` (parse check already keeps these) | ec9f55a |
| 4 | Skeptic 03 | Class 3: RH3002-014 wording contradicts its example q3 | Reword the follow to include conditional false branch, assignment right side, lambda expression body | Wording; example and Why already give this output | Output equals `main` | ec9f55a |
| 5 | Skeptic 03 | Class 4: receiver-chain cases `((_t)._v) with {…}`, `((_t)._s)!.Length` | List in change doc *Visible output changes* with two-pass result | Follows from answers 5A/6B and unchanged RH3002-004, so resolved, not asked | Decided by answers 5A/6B + RH3002-004 | ec9f55a |
| 6 | Skeptic 03 | Issue goals "same parse-safety check per position" and "fix inside directive condition out of scope" | Dropped (agent-filed) | Parse check already runs for every pair; no new position occurs in a directive condition | Neither changes output | — |
| 7 | Skeptic 03 | FC-046 analysis-time growth with many reported pairs in one statement | Follow-up, not adjacent fix | Pre-existing on `main`, not a few-line fix | Performance only | — |
| 8 | Spec author 04 | Extra nested-pair visible changes (`((this._s))!.Length`, `from x in ((_seq)) select x`, `((_i)) switch`) whose existing test values change | Accepted as resolved, not asked | Follow from answers 1A/5A/6B with unchanged RH3002-006 nesting rules | Decided by answers + unchanged requirement | ec9f55a |
| 9 | Implementer 06 | Disputed cost test `KeptPairInFrontOfIntoAroundAQueryBehindNestedRightOperandsIsAnalyzedInLinearTime` expects 0 diagnostics for `select (s + (s + … from b in ys select b)) into g` | The test is wrong; RH3002-014 decides it: a content whose last token closes a pair after the query is reported (1 diagnostic). Route to a fresh test implementer to correct the test | Accepted spec text states it explicitly; removing the outer pair keeps parse and meaning | RH3002-014 (accepted) decides it | f3556a9 |
| 10 | Implementer 06 | `[((..a) + b)]`: does RH3002-013 keep the outer pair? | Reported: the content's first token is `(`, not `..`; removal leaves `[(..a) + b]` with the same parse and meaning. Test implementer adds a test pinning it | RH3002-013's text ("first token is `..`") and the 1A pattern's reason give one output | Decided by RH3002-013 text and answer 1A | f3556a9 |
| 11 | Implementer 06 | No separate guard for RH3002-013/014; re-parse check owns them | Accepted | Avoids a second owner of the parse-safety decision (skeptic's note) | Internal structure | 1256364 |
| 12 | Auditor 10, finding 1 (PR-introduced) | When the re-parse is refused for stack depth, the catch returns "parses as written" and pairs RH3002-013/014 keep are reported (`[(with(5))]`, `[(..a)]`, `[(with(5)).ToString()]`, pair before `into`) at ~20 000-term statements | Repair round 1, refuse the class by its cause: when the re-parse cannot run, a pair whose `(` is the first token of a collection-expression element or whose `)` is directly followed by `into` is kept (cheap syntactic check). Not the auditor's wider suggestion (keep every pair on refusal), which would change the existing deep-chain outputs (`ParenthesesAtDeepEndOfBinaryChainAreReported` and siblings) | Rare input class (sdd/policy.md, Code-fix coverage); brings code back to RH3002-013/014; narrower than the suggestion so no existing output changes | Restores the accepted requirements; refusal for a rare class; existing deep-chain outputs unchanged | a22e307 (spec); 0c42dea (code) |
| 13 | Auditor 10, finding 2 (same requirement) | `using ((a * b))`, `await using ((a * b))`, `using ((a.b * b))`, `using ((a * b.b))` not reported although RH3002-001 + RH3002-004 require it | Refuse the class in the spec text (the declaration-shape guard keeps it); no code change | Rare input (user-defined `*` returning a disposable); output equals `main` | Output equals `main`; refusal for a rare class | a22e307 |
| 14 | Auditor 10, follow-up candidate | RH3002 code-fix run aborts with "Insufficient stack" at ~20 000-term depth (unconfirmed, maybe on `main`) | Dropped, not filed | Only serves a rare input class (sdd/policy.md, Code-fix coverage; lead.md Follow-ups) | — | — |
| 15 | Spec author 11 | Spec text for decision 12's stack-depth refusal (RH3002-013/014 paragraphs, keep any pair starting an element or before `into` when the re-parse cannot run) | Kept as written | Decision 12 is drawn by position (cheap check), so the spec must state it or a refusal test would contradict the spec; keeps the parse-safety decision with one owner | Rare input class; output for normal-depth code unchanged | a22e307 |
| 16 | Implementer 13 | Three deep-statement tests fail in full runs: 20 000 operands do not always exhaust the stack with optimized JIT frames, so the refusal is not reached | The tests' input depth is wrong (internal); fresh test implementer makes the deep-statement tests reach the refusal under tiered and fully optimized JIT alike | Asserted outputs follow the spec; only the harness depth is unreliable | No asserted output changes | 4b61c77 |
| 17 | Auditor 17, finding 3 (architecture finding: repeats finding 1's class) and finding 4 | The stack-depth fallback (decisions 12/15) keeps pairs by position alone, so at ~100 000 terms it hides receiver/operand pairs `main` reports (`[(a).ToString()]`, `[(a) + b]`, `select a + (p) into`, `-(p) into`, `a * ((p)) into`, `equals b + (q) into`); spec RH3002-002 and the stack-depth paragraphs contradict, change doc overstates "equals main" | Refuse by the cause the two requirements state, not by position: when the re-parse cannot run, keep a pair only when RH3002-013's or RH3002-014's own condition holds for it (content, through pairs, starts with `..` or `with (`; a query ends at the content's last token along the spine RH3002-014 names), as cheap syntactic checks; otherwise keep today's guard decision. Revert decisions 12/15's "whatever its content" paragraphs; fix the change doc and RH3002-002 wording. Not the wider refusal (keep every pair when the re-parse fails): it would change outputs `main` reports at depth, putting visible output in question for an input nobody writes. Routed like a repair (architecture finding, not a repair round): spec author 18 → test implementer 19 → implementer 20 → cleaner → spec checker → auditor (repair only) → validator | Decided by the accepted RH3002-013/014 text; output equals `main` everywhere except the members whose removal changes meaning (a safety rail `main` violates) | Brings the code to the accepted requirements' own conditions; every other output equals `main` | d6096ba (spec), 3dbb8c3 (tests), f2b476f (code) |
| 18 | Auditor 23, finding 5 (architecture finding, third repeat of the re-parse vs fallback class) and finding 6 | The fallback of decision 17 restates RH3002-013/014 by enumerated arms and a spelling (`ValueText`), so depth and ordinary output still differ: (A) query behind prefix `-`/`!` or a range's right operand before `into`; (B) `[(@with(5))]`; (C) `[((with(5)).ToString())]`, `[((with(5)) + 1)]` | One owner by cause at every depth: RH3002-013 and RH3002-014 become cheap syntactic guards that apply at ordinary depth and at depth alike (the re-parse stays the general backstop), stated by cause — 013: the pair's `(` is the first token of a collection element and the content's first token after skipping every leading `(` is `..`, or the identifier spelled exactly `with` (token text, not value text) followed by `(`; 014: the pair's `)` is followed by `into` and the content's last token is the last token of a query expression inside the content, whatever holds it. Then depth and ordinary depth agree by construction. Revises decision 10: `[((..a) + b)]` is now kept (over-keep of a rare shape; equals `main`, where the element position is not reported). Routed like a repair (architecture finding, no repair round): spec author 24 → test implementer 25 → implementer 26 → cleaner → spec checker → auditor → validator | Refuse by the cause, not the cells (findings.md); removes the second owner the audits keep finding; the maintainer's escalation-9 answer allows the type | Every changed output is a pair kept that `main` does not report (new positions) or whose removal changes meaning, except t1–t3 which the maintainer answered (batch 3, A) | 5e9f51f (spec), ea68f6e (tests), 3f2c7db (code) |
| 19 | Spec author 24 | Departures from decision 18's wording: `with` matched as the parser reads it (unescaped `with`, also Unicode-escaped; `@with` does not count); RH3002-014 reads past every pair the content ends with (mirrors 013) | Accepted; revises decision 9 (`select (a + (from …)) into g`, `select (c ? xs : (from …)) into g` and the nested-right-operand cost test shape are now kept, 0 diagnostics) | `[with(5)]` is CS9355 so the parser takes it as the keyword; reading past only the outer pair would let Fix All produce CS0411 (`select (e = (from …)) into g`) | Kept pairs are new positions `main` does not report, or pairs whose removal changes meaning | 5e9f51f |
| 20 | Implementer 26 | RH3002-014's "read past every trailing pair, then compare with a query's last token" contradicts its own "content is a query" clause when the query itself ends with a pair: `select (from b in ys select (b + 1)) into g` | Spec wording follows the implemented check-at-every-step reading (outer pair kept, only `(b + 1)` reported); spec author 27 rewords, test implementer 28 adds the cell at 2 and 100 000 terms | Literal reading would let Fix All make the query take in `into` (meaning change); the code already gives the safe output | Pair whose removal changes meaning; output equals `main` (new position) | 9d00178 (spec), 7847e27 (tests) |
| 21 | Auditor 33, finding 7 (architecture finding, repeats finding 5) | RH3002-013's guard treats a Unicode-escaped `\u0077ith` (ValueText "with", not `@`) as the `with` keyword, but the parser reads it as a method call (`int[] a = [\u0077ith(5)];` compiles; plain `[with(5)]` is CS9355). So `[(\u0077ith(5)).ToString()]` and `[(\u0077ith(5)) + 1]`, which `main` reports and whose removal keeps meaning, are now kept; the spec, change doc, guard comment and tests state the wrong fact (decision 19's departure was wrong) | Refuse by the parser's own reading: the identifier counts only when its written text is exactly `with` (decision 18's original wording); `@with` and escaped spellings are not the keyword. Routed like a repair (architecture finding): spec author 34 → test implementer 35 (fixtures byte-exact) → implementer 36 → cleaner → spec checker → auditor → validator | The compiler's reading decides it; deletes the `@` special case | Escaped/`@` pairs: reported as on `main`; batch-1 pattern gives one output | 24eddcc (spec), 5390d57 (tests), 9a0c060 (code) |
| 22 | Validator 40 | `Reihitsu.Formatter.Test…LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly` failed on a wall-clock growth bound (16.12 vs 16); the run stopped before Core, CLI, architecture, tooling, playground | The run changes no formatter path, so the failure is not caused by the change; re-run the full validator fresh to get every project's result. If the formatter cost test fails again, classify it against `main` | Timing bound under machine contention; the diff touches only the analyzer, its specs and tests | No output changes | — |

## Follow-up candidates

- Process/policy clarification from the maintainer's escalation-9 answer: `sdd/policy.md` *Special cases do not grow the source* and `squad/maintainer.md` escalation 9 read as if they limit analyzer analysis code too; the maintainer states the rule targets mainly the formatter (and code fixes), not analysis. Candidate: state that scope in the policy and escalation 9. Source: 00-lead.md Maintainer answers.
- FC-046 on `main`: RH3002 analysis time grows superlinearly with the number of reported pairs in one statement (`M((a), (a), …)`: 1 001 pairs 10.4 s, 8 001 pairs 471.8 s, diag LF+CRLF); the run's new positions make the same shape reachable in collection expressions, anonymous objects, and queries. Source: 03-skeptic.md.

- Issue manager 41 (7da10a2): policy scope → created #2269; FC-046 → extended #2209 (comment).

## State

- Audited SHA: d50e2c6b49debd5b34d5331726d04f5581a0af32 (audit 10: block, 2 findings)
- Repair rounds: 2 (round 1: audit 10 findings 1, 2; round 2: spec checker 30 finding 1, change doc batch-3 Decisions entry); audit 17 finding 3/4 handled as architecture finding (decision 17), no round used
- Last audited SHA (passing): 1b229b54a6abc7056e3b096ce854ffd212c47a6b (audit 39)
- Last step finished: skeptic 03 (7d44621): output question (shape) 1 — range variable alone in `select`/`group`, asked as batch 2 before the test implementer.
- Batch 2 answered (1B). Spec author 04 done (ec9f55a), change doc Accepted.
- Test implementer 05 done (01573a1): 34 RH3002 tests fail on unchanged code, as expected.
- Implementer 06 done (1256364, handover 568e2eb): verdict test disputed; 1 cost test fails.
- Test implementer 07 done (f3556a9): 517 RH3002 tests pass.
- Cleaner 08 done (e3273fb): clean, Release 0 warnings.
- Spec checker 09 done (1a2797d): consistent. main not ahead; build green.
- Auditor 10 done (08c61fd): block, findings 1 (high) and 2 (medium).
- Spec author 11 done (a22e307).
- Test implementer 12 done (a896d3c): 11 tests, 7 failing as expected.
- Implementer 13 done (0c42dea, d7c4d31): test disputed (deep-test depth).
- Test implementer 14 done (4b61c77): depth 100 000; full analyzer runs green (tiered and TC=0).
- Cleaner 15 done (40abc9c): clean.
- Spec checker 16 done (99b4908): consistent. main not ahead; build green.
- Auditor 17 done (4352a11): findings 3 (architecture), 4.
- Spec author 18 done (d6096ba).
- Test implementer 19 done (3dbb8c3): 5 deep rows fail as expected.
- Implementer 20 done (f2b476f, e7990ee): all tests pass; added new type `RH3002ReadingChangeUtilities` (86 lines) serving only the stack-depth case.
- Escalation 9 answered: A (keep the type).
- Cleaner 21 done (0cb6f6b): clean.
- Spec checker 22 done (f02414d): consistent; build green.
- Auditor 23 done (8fcef2a): findings 5 (architecture, repeat) and 6.
- Spec author 24 done (5e9f51f): spec by cause; output question (batch 3) on t1–t3 answered: A.
- Test implementer 25 done (ea68f6e): 17 failing as expected.
- Implementer 26 done (3f2c7db, 743d262): all tests pass; one guard per requirement at every depth; catch back to `main`'s behaviour.
- Spec author 27 done (9d00178).
- Test implementer 28 done (7847e27): 576 pass.
- Cleaner 29 done (b079427): clean.
- Merged origin/main c20d397 (4 commits; only shared file requirement-ids.txt, merged cleanly, sorted); Release build green.
- Spec checker 30 done (c86c111): finding 1 (change doc lacks batch-3 Decisions subsection).
- Spec author 31 done (dee96db).
- Spec checker 32 done (a6ba699): consistent.
- Auditor 33 done (59b4e0c): finding 7 (architecture, repeats 5). Audited SHA f7b683a.
- Spec author 34 done (24eddcc).
- Test implementer 35 done (5390d57): 4 cases fail as expected.
- Implementer 36 done (9a0c060): 576 RH3002, 15509 analyzer pass.
- Cleaner 37 done (66c1a15): clean.
- Spec checker 38 done (c32732c): consistent.
- Merged origin/main dbf08c7 (2 commits, no overlap); Release build green.
- Auditor 39 done (fcb3bfe): pass, no findings. Audited SHA 1b229b54a6abc7056e3b096ce854ffd212c47a6b.
- Next step: validator 40, then publish (section 8).
