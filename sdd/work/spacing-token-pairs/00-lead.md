# Lead record — spacing-token-pairs

- Issue: thoenissen/Reihitsu#2359 (`agent-filed`: its goals are proposals)
- Branch: `claude/issue-2359-spacing-token-pairs`; PR: #2570 (draft claim); base `f3add54`
- Lane: behavior-change — the issue asks for new diagnostics and names output questions. All eight roles run.
- Last step finished: claim, intake check, lane. Spec author's first pass ended in `shape question` (`01-spec-author.md`, 9 questions).
- First batch answered (*Maintainer answers*). Spec draft: `02-spec-author.md`, commit `982cd3b`. Skeptic: `03-skeptic.md`, commit `334ef68`, verdict output question.
- Second batch answered. Amended draft: `04-spec-author.md`, commit `7199b2b`; change doc accepted; lane check confirmed. Rule IDs RH6026 and RH6027 are final, assigned by the coordinator (an unused one is reported back). Tests: `05-test-implementer.md`, commits `59b16bb`, `1c71966`. Implementation: `06-implementer.md`, commits `0354101`, `d7144ad`; verdict test disputed (row 11). Corrected tests: `07-test-implementer.md`, commit `b10067b`; change doc moved: `08-spec-author.md`, commit `70d92c2`. `origin/main` (`d50842a`) merged in `a338ec4` without a conflict; architecture tests 375 passed on it. Cleaner: `09-cleaner.md`, clean, Release build without warnings. Spec checker: `10-spec-checker.md`, commit `d0b2b5f`, 3 findings.
- Third batch answered (*Maintainer answers*).
- Repair round 1 done: `11-spec-author.md`, commit `3cec18a`, Markdown only. Spec checker on it: `12-spec-checker.md`, consistent. Full audit of `6178926a`: `13-auditor.md`, 1 medium and 3 low findings, no defect in an output.
- Repair round 2 written: finding 3 in `dfaca26` (`14-implementer.md`), findings 1 and 4 in `0c9c1d5` (`15-test-implementer.md`); finding 2 accepted (row 18). Cleaner `16-cleaner.md` clean; spec checker `17-spec-checker.md` consistent; auditor `18-auditor.md` **pass**. **Audited SHA: `f2a35b7d5a27e595a864f7989ad80541d6cb70ea`.** Validator `19-validator.md`: default set green (26,946 analyzer, 653 tooling, 15,493 formatter, 1,292 core, 934 CLI, 332 playground, 375 architecture); self-hosting RH2010 reports 13 test methods of the run with more than 10 data rows.
- Repair round 3 written: `20-test-implementer.md`, commit `6527e7f`, tests only, no case lost; all 368 analyzer rows of the self-hosting scan pass. Running at the same time: auditor on the repair (`21-auditor.md`, head `504b08c`) and validator (`22-validator.md`). Then lane check, note, register, delete `sdd/work/`, publish. No issue for the issue manager.
- Asked in the chat, not blocking: delete the three settled entries of the deferred register? Without an answer before publishing they stay, with a sighting and the corrected `Output today`; the register's README leaves a deletion to the maintainer.

## For the spec author's amendment (done in `7199b2b`)

- `03-skeptic.md`, *Internal choices*: restate RH6006-006 and RH6007-005 by their cause.
- `sdd/specs/analyzer/RH6010.md`, non-goal "whitespace after a closing brace - no analyzer rule checks it", is wrong with RH6026.

## Intake check

`scripts/apply-fix.sh --diagnostics-only` on one fixture holding `M (x)`, `arr [0]`, `typeof (C)`, `default (int)`, `sizeof (int)`, `global ::System`, `s[1 .. 2]`, `s[1 ..]`, `new[] {1, 2}`, `new List<int> {1, 2}`, `M(x)switch`, `case 1 when(b):`.

- Rules run: RH6001, RH6005 to RH6010, RH6013, RH6016, RH6021, RH6022, RH6024.
- Only RH6010 reports, and only the `}` of the two initializers. Every other pair is unreported.
- Result: the goal does not hold yet; the run goes on.

Predecessors named in the triage comment, #2357 and #2358, are closed.

## Maintainer answers

First batch, the 9 questions of `01-spec-author.md`: the maintainer answered "as recommended", which is option A of every question:

1. RH6006 also reports the whitespace in front of the `(` of question 1's complete list, declarations and attributes included.
2. RH6006 reports it for `typeof`, `default`, `sizeof`, `checked`, `unchecked`.
3. RH6007 also reports the whitespace in front of the `[` of question 3's complete list.
4. RH6001 reports `when` in front of a `(`; nothing else is added.
5. New rule (provisional RH6026) for a missing space in front of `switch`, `with`, and `when`.
6. That rule reports anything but exactly one space.
7. RH6016 also reports a `::` with whitespace on either side.
8. New rule (provisional RH6027) for a range's `..`; spread and slice are not reported.
9. RH6009 also reports a missing space behind every `{` except an interpolation's.

Every reported pair gets the code fix its question shows. The two new rules are approved with answers 5 and 8 (escalation 5).

Second batch, the 5 questions of `03-skeptic.md`: the maintainer answered "as recommended", which is option A of every question:

1. RH6006 also reports the `new()` constraint and the parentheses of a local function, an anonymous method, an extension block, and a union; with the first batch the list is complete.
2. RH6027 reports only a side of a range that has a bound.
3. RH6009 does not report a `{` directly followed by a `;`; RH6003 stays as it is.
4. The formatter writes the space behind every brace except an interpolation's, also inside a one-line interpolation before C# 11, and RH6009 reports a brace without it. This settles the deferred entry `one-line-interpolation-block-brace-spacing.md`.
5. RH6026: title and message `Keywords must be preceded by exactly one space`; code fix `Fix space in front of keyword`.

Third batch, 2 questions asked in the chat after the spec check: the maintainer answered "as recommended", which is option A of both:

1. The code-fix title of RH6027 is `Fix range operator spacing`.
2. The rule pages of RH6001, RH6006, RH6007, RH6009, RH6016, RH6026, and RH6027 read as drafted, with their "How to fix it" texts and examples, except that two sentences are removed: that RH6009 does not cover the braces of an interpolated string, and that RH6027 does not cover the `..` of a spread element or a slice pattern. The pages leave out rare cases, which the specs list.

Working rule for every role: make slow commands finish sooner — run independent parts (test projects, filters, rule sweeps) at the same time in one call where `scripts/README.md`, *Scripts that run at the same time*, allows it, and keep a self-written check to about a minute — without dropping or thinning any required check, and without overloading the machine (4 cores, 15 GB) or making a result less reliable. The cost tests stay serial.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape questions | Ask separately whether a pair is reported without a fix? | No; each question shows the fix result | A fix that only inserts or deletes whitespace in one gap can be delivered comprehensively | The questions show the fix, so the answers cover it | - |
| 2 | Shape questions | Add `public(int, int)` and `J:M(x);` to the batch? | No | Neither is in the issue nor on a boundary a question draws; the label colon stays in the deferred register | Their output does not change | - |
| 3 | Spec draft | Are a local function's parameters and a range side without a bound covered by answers 1 and 8, as the spec author reads them? | No; asked in the second batch | Question 1's list was called complete and does not name the local function; question 8 said "either side" | It is in question, so it is asked | - |
| 4 | Spec draft | RH6009 on two adjacent braces and inside a one-line interpolation before C# 11 | Adjacent braces: both reported. The interpolation: **reopened**, question 4 of the second batch, because the formatter itself writes the shape and SHARED-DIAG-010 stands against the report | Answer 9 names every brace except an interpolation's | Adjacent braces: answer 9 decides them | 982cd3b |
| 5 | Spec draft | A range side next to another dot (`1 .. .5`) is not reported | Accept | Three dots in a row do not parse, so no fix could remove the space (answer 8) | The other output does not compile | 982cd3b |
| 6 | Architecture finding | Which tokens are tight, stated in `TightTokenUtilities` and about to be copied by RH6006, RH6007, RH6016 | Changed in this run: the rules use the one owner in `Reihitsu.Core`; no private lists | The narrow way would add a copy of the decision; no new type is needed | Structure only | - |
| 7 | Architecture finding | "The neighbour touches the `..` with a dot" is private to the formatter's `RangeOperatorSpacingRule`, and RH6027 needs it | Changed in this run: one owner in `Reihitsu.Core`, used by both | As row 6 | Structure only | - |
| 8 | Spec amendment | C# 10, one-line interpolation: `{ /** d */   i++; }` becomes `{ /** d */ i++; }` | Accept; list it in the PR as before/after | Answer 4 of the second batch makes the pair a decided one, and FMT-BREAK-044, unchanged in this, gives a decided pair one space | Follows the answered pattern | 7199b2b |
| 9 | Spec amendment | Formatter output changes, which the issue did not ask for | Stays in the run; the PR says so | Answer 4 of the second batch | Decided by the maintainer | 7199b2b |
| 10 | Tests | The date passed into January 2027 | Move the change doc to `sdd/changes/2027-01/` before the spec checker | The folder names the month of the merge | Document location only | - |
| 11 | Implementation | Three cost tests measure no analyzer: their helper asks for syntax-tree diagnostics only, and RH6026 and RH6027 register syntax-node actions | The dispute is right; the test implementer corrects the tests | Confirmed in the code; `ChainedKeywordsAreAnalyzedInLinearTime` passed without measuring anything | Cost of the analysis only | - |
| 12 | Implementation | Four new public members in `Reihitsu.Core`, one helper in the code-fix base class | Accept | They carry out rows 6 and 7 | Structure only | 0354101 |
| 13 | Tests | The nesting cost tests of RH6006, RH6007, RH6009 hold their wrong gap behind the nesting, not at its innermost level | Accept | Reported at the innermost level, the time grows with Roslyn's own work, shown with an analyzer without repository code | Cost of the analysis only | b10067b |
| 14 | Merge | Merge `main` before the cleaner instead of before the auditor | Accept | The cleaner, the spec checker, and the auditor see the same tree | No output | a338ec4 |
| 15 | Spec check | Finding 3: no test the diff adds or newly tags carries RH6009-002 or FMT-BREAK-044 | No new test | Both are pinned by tests that already carry the tags (`coverage-first.md`); only wording and examples changed | No output changes | - |
| 16 | Spec check | Finding 2: notes on what RH6009 and RH6027 do not cover stand on the rule pages | Remove them | `create-rule-doc` keeps exceptions off the pages; the specs state both | An unchanged repository rule decides it; shown in the third batch | - |
| 17 | Audit | Run the spec checker on the repair next to the auditor instead of before it | Accept | The repair is Markdown only and both roles only read the tree; a finding in the documents is proven text-only afterwards | No output | - |
| 18 | Audit | Finding 2: Fix All of RH6009 takes about 20 s instead of 3.4 s for 1,000 diagnostics in one document | Accept; sighting in `fix-all-cost-many-constructs-per-document.md`; named in the PR | Two adjacent braces share one gap, and the batch fixer writes it wrongly (4 tests); RH6016 costs the same on `main` | The result of the fix is the decided one | - |
| 19 | Validation | Run the default set split into its seven projects, three groups at the same time, instead of in one `test.sh` call | Accept | The maintainer's working rule for slow commands; every project of the `all` selection runs, with the same filter, after one Release build | No output | - |
| 20 | Repair round 3 | Skip the cleaner and the spec checker, and run the validator next to the auditor | Accept | `20-test-implementer.md` shows what both would: no file to format, a Release build without warnings, unchanged requirement tags, architecture tests green; the auditor checks the tags too. Auditor and validator do not change the tree | Tests only | 6527e7f |

## Follow-up candidates

- `13-auditor.md`: the formatter needs a second pass for a `/** */` comment behind the last `}` in front of `#endregion`; on `main` too, no damage, no corpus hit - `register`, new entry.
- `13-auditor.md`, hint: for `o is ({A: 1})` the fixes of RH6009 and RH6006 undo each other, as on `main` - `register`, sighting in `rh6009-brace-behind-parenthesis-in-pattern.md`.
- Deferred register: `space-in-front-of-declaration-bracket-not-reported.md`, `tight-spread-operator-not-reported.md`, and `one-line-interpolation-block-brace-spacing.md` are settled by the answers; their deletion is the maintainer's (asked in the chat).
