# Lead: excluded-string-region-lines

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2521 (`agent-filed`, no maintainer clarification; its one comment is agent text and only orders the runs, its condition is met) |
| Branch | `claude/magical-ramanujan-bxmsy0` |
| Pull request | thoenissen/Reihitsu#2528 (draft claim) |
| Lane | behavior-change: the issue names an output question about formatter output |
| Roles | spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped |

## Intake check

Run with `scripts/format.sh` on `main` at 3f38825; the goal does not hold yet.

- The issue's input: `#region   Na me` becomes `#region Na me`, `#endregion` becomes `#endregion // Na me`. Reproduced.
- The same file with `#define NEVER`: the lines stay as written.
- A tab in the region name in the same string: replaced with four spaces, and repeated behind `#endregion`.
- The issue's *Also check*: in the same kind of string, `#pragma warning disable X···`, `#if FOO···`, and `#endif···` lose the three spaces at the end of the line, while the disabled text line `x··` keeps its spaces.

## Maintainer answers

Earlier decision, recorded in the issue and in FMT-TAB-002: tabs in region names are replaced also on lines that are string text in another build; the maintainer called the rewriting of such lines a bug of its own, which is this issue.

First batch (questions 1 to 3 of handover 01), answered and confirmed: **1A, 2A, 3A**. The maintainer's reason: whatever cannot be evaluated should not be touched either.

- 1A: in a file with an opening (`@"`, `@$"`, `"""` in uncompiled code), every region line in uncompiled code stays as written.
- 2A: so does every other directive line in uncompiled code of such a file, from the start of the line through its line break, also when a code fix formats the code around it. The `#if`, `#elif`, `#else`, and `#endif` that open, divide, and close the uncompiled branch itself are formatted as today.
- 3A: on the lines the formatter then keeps, RH5601, RH5602, and RH5604 do not report; RH7301 reports and offers no fix.
- Boundary, asked back and confirmed: the rule stops at files with an opening. In a file without one, directive lines in uncompiled code are formatted as today.

Second batch (question of handover 03), answered: **A**. The directive lines the formatter keeps do not count for the file's line ending, for the formatter, RH5604, and the code fixes. The complete list of line breaks that do not count: those inside string literals, those of disabled text in a file with an opening, and those of the kept directive lines there. In a file without an opening, directive lines count as before.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author (01) | Is declaring the shape unsupported an option (escalation 10)? | No, not asked | It would delete no special case: FMT-PIPE-043's check stays needed for strings without directive lines, and a shape that deletes nothing is not declared (`sdd/policy.md`) | Nothing changes | - |
| 2 | Spec author (01) | Internal choices of handover 01: the condition by cause, the document-wide search for a code fix, `/*` is no opening | As recommended | Same condition as FMT-PIPE-043 | The outputs they lead to are in questions 1 and 2 | - |
| 3 | Spec author (02) | RH7004 (and RH7107, RH7108 by finding 2 of 03) moves code without formatting it: does a kept `#region` line keep its column? | Yes, option A of handover 02; SHARED-FIX-007 and SHARED-FIX-003 gain it with the next spec amendment | Answered pattern: the reason of the first batch, what cannot be evaluated is not touched, gives this one output | Covered by the answers 1A and 2A; the PR lists it with before and after | 936af24 |
| 4 | Skeptic (03) | Change doc section 8: a tab on a kept line withholds no fix | Accepted, except for the fixes of decision 5 | Unchanged SHARED-FIX-015 decides it | An unchanged requirement demands it | - |
| 5 | Skeptic (03), finding 1, architecture finding | The fixes of RH7301, RH7302, RH7303, RH7306, RH7310, and RH3201 rewrite or delete a kept line | All withheld in this run, stated once by the cause in `shared/code-fixes.md`; section 8 excepts them; the diagnostics stay | Section 8 would newly offer five of them on such lines; a copy per rule would drift | Unchanged SHARED-FIX-003 forbids these rewrites; rare class | 936af24 |
| 6 | Skeptic (03), finding 2 | Where decision 3 is stated | In SHARED-FIX-007 by its cause, for every fix that moves code; the change doc gets an output section and a `Decisions` entry | Three fixes share one helper | See decision 3 | 936af24 |
| 7 | Skeptic (03) | Its other internal choices (`FormatNode` searches its node only; `general-notes.md` and SHARED-FIX-008 left as they are) | As recommended | Rare cases, nothing written wrongly | No output changes | - |
| 8 | Spec author (04) | The change doc is accepted; a fix that moves whole lines can now be offered where the detected line ending changes | Accepted | Follows from the second batch's answer and unchanged SHARED-FIX-008 | Decided by the answer; change doc section 4 shows it | 936af24 |
| 9 | Implementer (06) | FMT-PIPE-024's table of the facts the entry points give the phases lacks the one FMT-PIPE-044 needs | Add the row (spec author, 07) | The requirement calls its list complete | Internal; no output changes | 368db87 |
| 10 | Implementer (06) | Four shared `Reihitsu.Core` members gained a parameter, one public member is new | Accepted | The surfaces the skeptic named; no new type | Internal API | 39364cf |
| 11 | Auditor (10) | Findings 1 (renaming fixes), 2 (layout-only mode), and 3 (cost of the RH5601 fix) | Repair round 1, all three; a renaming fix is withheld only where its result changes a kept line | 1 and 2 are the same requirement, 3 is PR-introduced; none repeats a class | SHARED-FIX-018 and SHARED-FIX-003 demand 1, FMT-PIPE-044 demands 2; 3 changes no output | 5a0d78d |
| 12 | Test implementer (12) | Without an opening, an inactive `#endregion` line inside a part does not move with its part in the layout-only mode | Taken in with finding 2, as an adjacent fix; the PR names it | Same cause in the same helper; it has tests | FMT-PIPE-035, unchanged, decides the output | 5a0d78d |
| 13 | Implementer (13) | Scope growth: `GetReportedTabs` gained a parameter; the casing Fix All reads every document once and applies a rename twice where a document keeps directive lines; the casing fix returns the rename computed at registration | Accepted, no new type; the unmeasured cost goes to the audit | SHARED-FIX-018 covers a line in another document | Internal | 5a0d78d |
| 14 | Auditor (16) | Finding 4, no test pins the `#elif`, `#else`, and `#endif` arms of the layout-only repair; hint, the change doc says nothing changes in a file without an opening | Repair round 2: the test, and the change doc names the output of decision 12 | PR-introduced, repeats no class | FMT-PIPE-035 and FMT-CLEAN-011, unchanged, decide the output; no code changes | repair round 2 |
| 15 | Auditor (16) | The casing Fix All takes up to about 2.7 times as long where a document keeps directive lines | Accepted | No faster growth than before, no difference in other documents | No output changes | - |
| 16 | Lead | Spec checker (20) and auditor (21) of repair round 2 run side by side instead of one after the other | Yes | Both change nothing, and the delta is one test file and the change doc | Order only | - |

## Follow-up candidates

- Formatting many regions in one uncompiled branch takes more than linear time (handover 05; 1600 regions about 1.1 s, 8 times the regions cost 51 times the time): `register`; no user code damaged, no corpus file, not asked for.
- The formatter needs two passes for a documentation comment with an empty source line inside and `</summary>` behind text (handover 10; `main` too): `register`; no user code damaged, no hit in `src/`.
- A rename that qualifies a reference below an indented directive writes one LF into a CRLF document (handovers 10 and 12; RH4002, also without an opening): `register`; no code damaged, no corpus file known.
- A rename that qualifies a reference in another document could rewrite a tab on a directive line in front of it, which SHARED-FIX-015 says stays, also without an opening (handover 11, not run): `register`; whitespace only, no corpus file known.
- The RH5307 fix is offered but leaves its diagnostic for a two-line index list that holds an attributed local function on one line (handover 16): `register`; no code damaged, no corpus file known.
- The RH5304 fix is offered but leaves its diagnostic for a nested initializer with an `#if` group between the member name and its `=` (handover 16): `register`; no code damaged, no corpus file known.

The candidate about the RH7302, RH7303, RH7306, and RH7310 fixes joined the run (decision 5).

## Audited SHA, open worklist, next step

Audited SHA: 92dc676b2427873bf06347e5bd094d062677879d (handover 16; findings 1 to 3 closed, finding 4 open). Repair round 2 of 3.

Open worklist:

- Finding 4: test implementer (17, done, b1808b4 and ddad9c9).
- Hint on the change doc: spec author (18, done, 844a0b9). The lead ran the *before* of its section 12 on `main` with `scripts/apply-fix.sh RH5404` (the input with `int _b;` behind `class C {`, so that RH5404 reports it), LF and CRLF: it matches.

Cleaner (19) done, clean. Running: spec checker (20) and auditor on the repair (21). Then validator (22) and section 8 of the playbook. The PR names the output of decision 12.
