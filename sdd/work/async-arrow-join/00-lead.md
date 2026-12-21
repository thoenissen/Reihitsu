# Run: async-arrow-join

- Issue: thoenissen/Reihitsu#2098 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.9.0.
- Branch: `claude/inspiring-mendel-5lwvta` (session-designated). Draft PR: #2376.
- Slug: `async-arrow-join`.
- Lane: behavior change — the issue requests changed formatter output (a wrap on either side of the `=>` of an async expression body that FMT-STRUCT-025 keeps, for a return type that is an alias or custom task type) and names an output question.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager only if candidates are marked `issue`.

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (fbb4eb8): every wrap at the `=>` stays as written (only the missing final newline was added). The goal does not hold yet; the run goes on.

## Clarifications

The issue's only comment, under the maintainer's account, records "answer A (join)" from a 1.9.0 question round, but carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text, not a maintainer clarification. The output question is therefore still asked in this run (before the test implementer); the comment is mentioned to the maintainer.

## Maintainer answers

- Shape batch, question 1 (01-spec-author.md): **1A** — a wrap directly in front of or behind the `=>` of an async method or local function whose expression body is kept because its return type is an alias or custom task type is joined; a wrap inside the expression stays.
- Shape batch, question 2: **2A** — the join applies to every member arrow the formatter keeps, whatever kept it (conditional group crossing the body, unsafe rewrite), for methods, local functions, constructors, finalizers, operators, conversion operators; disabled branches stay as written.
- Batch 2 (asked in chat; questions 3-5): **3A** (arrow follows the head's last line); **4**: no option picked — the maintainer stated a rule: no `=>` on the `where` line, so it must stand below it; **5A** (declare neither shape unsupported; escalation 10 settled). The answer to 4 contradicts the `where` row of 3A (`where U : class => await ...`); asked back as question 6 (confirm the rule, scope: formatter and fix, constructor initializer, wrapped parameter list).
- Question 6 (a table over head kinds, asked in chat): the maintainer answered per row — after a `where` clause, a `: this(...)` or a `: base(...)` initializer the `=>` goes on a new line (at the clause's indentation, expression joined behind the `=>`), in the formatter and in the RH5110 fix result alike; after a parameter list that spans lines there is no new line (`int b) => await T.Delay(a + b);`, as 3A). A header on one line keeps 2A (`int M() => 0`). This supersedes the `where` and `: this` rows of 3A, and replaces question 4: RH5110 gives `where T : class⏎        => 1+2;` for both the `=> 1+2;` and the `=>⏎ 1+2;` inputs. Checked on `main`: the formatter already puts `where` and a constructor initializer written on the declaration's line onto their own line, so the rule has no one-line edge.

- Question 7 (pre-auditor, RH5110 fix, expression spanning lines behind a `=>` that moves below the clause): **7A** — later lines keep their offset to the expression's first token (`2);` stays under `1`, column 15), also when the `=>` was written alone on its line. Spec and tests already state this; recorded in the change doc's `Decisions`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author (shape) | Which spec carries the join | Widen FMT-BREAK-026 to every expression-bodied member whose arrow reaches the line-break phase, as the spec author recommended; no separate requirement keyed on FMT-STRUCT-025/007 | One rule in one place, matching answers 1A and 2A | Spec ownership is internal; the output is the maintainer's answers | (spec author's draft) |
| 3 | Spec author (draft) | Are the multi-line-head join and the RH5110 fix's joined arrow covered by answer 2A's pattern | No: kept open as output questions for the batch before the test implementer | 2A's reason ("on the declaration's line") does not give one output for a head over several lines, and the RH5110 fix result is another surface the answer did not show | They are asked, not decided | — |
| 4 | Skeptic | Blank line behind the arrow; conditional-group local function | Covered: the FMT-BREAK-026 text gives one output for a blank line, and answer 2A names local functions; the test implementer covers both from the requirement text | Skeptic's recommendation, checked against the draft | Decided by the requirement and answer 2A | — |
| 5 | Spec author (amendment) | Blank line between a `where` and a `=>` that starts a line | Removed — answered pattern of 1A (the `GoAsync` row: a blank line in front of the arrow is joined) together with answer 6 (arrow on the next line) | 1A's reason makes the gap in front of the arrow the formatter's; 6 fixes the line; one output | Covered by answers 1A and 6; listed in the PR as a pattern case | f8e0634 |
| 6 | Spec author (amendment) | RH5110 fix: more multi-line expression bodies fall back to a block body | Accept | Unchanged requirement FMT-PIPE-035 demands the fallback once answer 6 places the arrow | Decided by an unchanged requirement; listed in the PR | f8e0634 |
| 7 | Spec author (amendment) | Change doc acceptance | Accepted (skeptic ran; amendment written) | lead.md section 4 | Process | f8e0634 |
| 8 | Test implementer | RH5110: `int M<U>() where U : class =>⏎1+2;` gives an expression body `where U : class⏎        => 1+2;` (main: block body) | Covered — answered pattern of answers 4/6 (no `=>` on the `where` line, arrow below, expression behind it) | The answer's reason gives exactly one output for an arrow at the end of the clause's line | Covered by the answer; listed in the PR | 2a30d12 |
| 9 | Implementer | Rename `PropertyLayoutLineBreakRewriter` now that it lays out every member arrow | Not in this run; register as cleanup | It is the spec's named code owner and a reflection test names it; a rename is a cleanup, not a defect | Internal naming | — |
| 10 | Implementer | `ExpressionBodiedTransformUtilities.RequiresExpressionBodyPreservation` widened (shared helper) | Accept; spec checker to confirm FMT-PIPE-035 / FMT-STRUCT-004/005 cover it | Needed so the RH5110 fix keeps the expression body; only the RH5110 fix keeps an expression without its arrow today | Outputs are those the spec and tests fix | 5f8a90f |
| 11 | Auditor (round 1) | #1 tab in front of the line of a kept part's first token (r10 new, r11 on main) | Refuse by cause: withhold the RH5110 fix when a tab stands in front of the line on which the first token of a kept part that spans lines stands, also where a declaration token or the `=>` starts that line; covers r10 and r11 (same cause, cheap check, taken in) | Rare input class (RH5601 reports the tab), code-fix code within *Special cases do not grow the source*: refuse, never model the tab column | Withholding a fix for a rare class is not an output question; PR names the class | (round 1) |
| 12 | Auditor (round 1) | r2 `=>⏎<tab>1+2;` now offered with a correct result (withheld on main) | Keep offered; change doc lists it, a test pins it | Single-line part, output is correct; no reason to refuse | The output follows answer 6 and RH5110-003 | (round 1) |
| 13 | Auditor (round 1) | #2 FMT-PIPE-014 drops indexer `]`; #3 LineBreakPhase summary | Repair: spec author (#2), cleaner (#3) | Text only | Text | (round 1) |
| 14 | Spec author (round 1) | Refusal wider than decision 11's wording: also a tab between tokens on the first token's line (`=>→Foo(1,⏎2);`, `int R<T>()→where ...`), and a tab inside a comment/literal before the token | Accept | Refuse by the cause, not the cells (`findings.md`); both get a tab-dependent column on head; plain text scan stays a cheap check | Withholding a fix for a rare class is not an output question; PR names the class | 187aa30 |
| 15 | Auditor (round 2) | #4 the tab guard also withholds for header and body parts (`c`, `d`, `e`), offered on main | Keep: refusal by cause over every kept part that spans lines (decision 11 says "a kept part"); change doc lists the header and body cases; tests pin `c` and `d`/`e` | Refuse by cause, not by cells; rare input class (tab, RH5601) | Withholding a fix for a rare class is not an output question; PR names the class | (round 2) |
| 16 | Auditor (round 2) | #5 dead "later line that moves" loop; spec clause "or none of its later lines moves"; *Why* says the formatter replaces the tab with four spaces (not true for a tab in a comment/literal) | Repair: implementer simplifies the guard to "spans lines"; spec author drops the unreachable clause and corrects the *Why* wording | Dead code and an inaccurate statement | No output changes | (round 2) |
| 2 | Spec author (shape) | Continue or fresh spec author for the full draft | Fresh | Context growth 74k with cold cache (>50k) | Process only | — |

## Follow-up candidates

- Other layout-only code fixes may miscount a tab in front of a part that starts mid-line (`KeptParts.Mark` counts a tab as one column, tab replacement as four) (10-auditor.md). No code damage, no corpus hit → `register`.
- `int x; /*→*/ int G<T>(…) where …` gets no RH5110 diagnostic on main or head, not traced (16-auditor.md). No code damage, rare shape, no corpus hit → `register`.
- Cleanup: `PropertyLayoutLineBreakRewriter` name no longer matches its scope (every member arrow) (06-implementer.md) → `register` (cleanup).
- New-rule candidate (P11): no analyzer reports a wrapped arrow on a kept method/local function/constructor/finalizer/operator (03-skeptic.md). No code damage, no corpus hit → `register`.

## Audited SHA

- Audit 3 (repair 2): head ceb7f5c47b2894306613c81dfdaf58e4708d9d68 — PASS, no findings (22-auditor.md). **Audited SHA: ceb7f5c47b2894306613c81dfdaf58e4708d9d68.**
- Audit 2 (repair 1): head e0156976 — findings #4 (medium), #5 (low), 16-auditor.md.
- Audit 1: head 99517201, base 82ad10a — findings (1 high, 2 low), 10-auditor.md.

## Next step

Repair round 2 done; audit 3 passed at ceb7f5c4. Next: validator (full default test run) → lane check → issue manager (only if candidates marked `issue`: none) → note + register + delete sdd/work → trigger commit → PR → ready → watch CI.
