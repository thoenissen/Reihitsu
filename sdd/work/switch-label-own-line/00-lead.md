# Run: switch-label-own-line

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1560 (`agent-filed`: goals are proposals), no comments |
| Branch | `claude/issue-1560-switch-label-own-line` from `origin/main` 92b97ee |
| Pull request | thoenissen/Reihitsu#2572 (draft, claim) |
| Lane | behavior-change — the issue asks for a new analyzer rule |
| Roles run | all: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when a candidate is marked `issue` |
| Roles skipped | none |
| Intake check | none possible: the requested rule does not exist, so no script runs its input; the skeptic keeps the premise check |
| Started by | the coordinator session (`@parent`); rule IDs and new FMT-*/SHARED-* numbers are requested from it after the first output-question batch, before the test implementer |
| Timing log prefix | `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/switch-label-own-line/timing.log` |

## Maintainer clarifications

None.

## State

- Done: claim. Next: spec author.
- Audited SHA: dc097ad (passed; bdc69b5 had findings).
- Claimed and `scripts/prepare.sh` done (SDK 11.0.101 in `/root/.dotnet`); spec author done with verdict `shape question`, handover `01-spec-author.md`.
- First batch answered (below). Draft (`02-spec-author.md`) and skeptic (`03-skeptic.md`, verdict output question) done and pushed.
- Second batch answered (below). Amendment done (`04-spec-author.md`, change doc `Status: Accepted`), no question open. Tests written (`05-test-implementer.md`, d0eb6c1). Implementation done (`06-implementer.md`, 5289295), cost tests green on the real analyzers. Cleaner done (`07-cleaner.md`, a04e928), Release build green. Spec checker: two findings (`08-spec-checker.md`) — repair round 1 of 3. Finding 1 repaired and `main` at 0b87500 merged (`09-spec-author.md`). Finding 2 repaired (`10-implementer.md`, 3762bcb). Cleaner clean (`11-cleaner.md`, bd61200). Spec checker consistent (`12-spec-checker.md`). First full audit at bdc69b5: three findings (`13-auditor.md`) — repair round 2 of 3.
- Open worklist, round 2: specs and finding 3 done (`14-spec-author.md`, 4876205). Tests written (`15-test-implementer.md`, 18 cases red). Implemented (`16-implementer.md`, 54c2b97). Cleaner clean (`17-cleaner.md`). Spec checker consistent (`18-spec-checker.md`). Audit passed at dc097ad (`19-auditor.md`). Running: the validator (`20-validator.md`). Next: publishing, no candidate is marked `issue`, so no issue manager; the PR names the closing brace that Fix All of RH5405 to RH5407 no longer drops, and the class SHARED-BRACE-003 withholds.
- Carry forward: the register entry `rh5011-label-behind-break-on-one-line.md` is deleted with the run's note; the spec checker compares the two code-fix titles with item 9 of the change doc, because no test quotes them.
- Numbers (coordinator): RH5122 and RH5123 are assigned, as drafted; no open run holds a lower RH51## ID and no merge has to come first. No FMT-*/SHARED-* number. Tell the coordinator when one is not used.
- `main` at 0b87500 (PR #2574, SHARED-FIX-021) is taken over in df053f2, and 448730e (PR #2575, RH2112) and 695fa7a (PR #2573, RH3108) after it without a conflict, Release build green; the auditor covers the merged tree.

## Running commands

Applies to every role; each spawn prompt points here. No test or check is dropped or run less often for speed.

- Build once, then run independent parts of a slow suite (the test projects) at the same time in one tool call, as far as `scripts/README.md` supports running without a rebuild; never two builds of one tree at once (`MSB3030`), and no more parallel runs than the machine's cores and memory carry.
- A script written to check or measure something finishes in about a minute, unless a reliable answer needs longer.

## Maintainer answers

First batch: the maintainer chose the recommended option of every question, as `01-spec-author.md` shows them (inputs and outputs there are the answer).

| # | Question | Answer |
|---|---|---|
| 1 | How many rules, and their texts | 1A: two Layout rules, warning, on by default, with the texts shown |
| 2 | Which labels are reported | 2A: every `case` and `default` label on the line of the code in front of it: behind the switch's `{`, a label, or a statement |
| 3 | Blocks, and a statement behind a stray `;` | 3A: both reported, the second without a fix while the `;` stands there; a `;` that is itself the first statement is not reported |
| 4 | What the first-statement fix writes | 4A: only the line on which the statement starts moves; the later lines stay as written |
| 5 | The column of a moved label | 5A: under the closest label above that starts its line, otherwise one level below the line of the switch's `{` |

The questions also stated that in every option both fixes are withheld, and the diagnostic stays, when a comment, directive, disabled code, or stray `;` stands in the gap.

Second batch: the maintainer again chose the recommended option of both questions.

| # | Question | Answer |
|---|---|---|
| 1 | Question 1 of `03-skeptic.md`: the column the fixes of RH5011, RH5405, RH5406, and RH5407 (a complete list) give a label behind the code they correct | A: where the RH5122 fix puts it; inputs and outputs as shown there |
| 2 | Question 2 of `02-spec-author.md`: a statement behind a stray `;` below the label | A: not reported; only a statement on the label's line is |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | The `Why:` of RH5122-004 says the order of the fixes does not matter; false for nested switches on one line | Limit the sentence to the labels of one `switch`; Fix All applies in document order, covered by a test on the nested input of `03-skeptic.md` | SHARED-FIX-002 gives the output | The output follows from unchanged SHARED-FIX-002 and answer 5A | amendment |
| 2 | Spec author | RH5122 fix inside code another rule reports for standing on one line | Withheld (RH5122-007) | Same reason as RH5120-008 | Withheld for a rare class | d6a0d68 |
| 3 | Spec author | RH5123 fix while the section's first label stands behind other code | Withheld (RH5123-006) | The column would come from foreign code; RH5122 reports that label | Withheld for a rare class | d6a0d68 |
| 4 | Skeptic | Summaries of `ReportedSingleLineCodeUtilities` name two consumers only | The implementer updates them with the third consumer | The change touches the helper's use | Comment only | implementer |
| 5 | Skeptic | Architecture finding: three components decide the column of a moved label | Answer 1A of the second batch: one statement of the column (RH5122-004) serves the RH5122 fix, the RH5011 fix, and the fixes of RH5405 to RH5407; no component keeps a column of its own for a label | The column is visible output | It is asked | amendment |
| 6 | Spec author | Fix All of RH5405 to RH5407 uses the batch fixer, while a label's column now depends on earlier fixes in nested switches | In scope: their Fix All gives the document-order result of SHARED-FIX-002; tested on the input of `04-spec-author.md` | The change causes the dependency | The output follows from unchanged SHARED-FIX-002 and answer 1A of the second batch | implementer |
| 7 | Spec checker | Question 1 of the second batch told the maintainer that every fix but the four named leaves such a label where it is; the fixes of RH5301, RH5205, and RH3208 move it too, in the formatter's layout | Narrow the texts to fixes that move only the label; correct the statement to the maintainer in the chat | A fix that formats its construct follows the shared requirements on formatter results | The run changes none of these three outputs, and unchanged requirements decide them | repair round 1 |
| 8 | Auditor | Fix All of RH5405 to RH5407 in document order costs quadratic time on ordinary code (RH5405, 1,600 bodies: 39 s instead of 3.7 s); only a label of a nested `switch` needs that order | Replaces decision 6: the three rules and RH5123 use the batch fixer; the fix of RH5405 to RH5407 is withheld for a label behind the body whose column depends on a line another fix can change — the line of its `switch`'s `{` starts with code outside that `switch` | Ordinary code must not pay for a rare class, and the check is cheap | A fix withheld for a rare class: RH5122 reports every such label, and its fix frees the other one; answer 1A holds for every other label | repair round 2 |
| 9 | Spec author | Roslyn's batch fixer, which decision 8 names, drops a closing brace when two reported bodies end at the same token (`if (a)` above `if (b) return 1;`), so its result does not compile; `main` does this today, this branch does not | Corrects decision 8 for RH5405 to RH5407: not the plain batch fixer, but a Fix All whose cost stays linear in the reported bodies of ordinary code and which gives the result of SHARED-FIX-002, also for bodies that end at one token. The withheld class is the one of SHARED-BRACE-003 as `14-spec-author.md` words it. RH5123 keeps the batch fixer of decision 8 | The run must not bring back a safety-rail defect it has removed, and nested `if` statements are common code. A change of more than about 100 production lines or a new type is reported before it is built | Unchanged SHARED-FIX-002 and SHARED-FIX-003 decide the output | repair round 2 |
| 10 | Test implementer | The batch fixer is itself quadratic, and the two RH5405 cost tests hold the brace rules to linear cost literally | RH5123 keeps the batch fixer without a time test; the cost tests of RH5405 stay as written | RH5123 is a new rule whose cost is that of Roslyn's own Fix All, and no code it replaces was faster; for the brace rules, linear cost only needs facts of the whole document to be read once | Cost only | repair round 2 |

## Follow-up candidates

- Sighting for the register entry `rh3102-fix-drops-indentation-of-next-statement.md` (`02-spec-author.md`) — `register`.
- Register entry `rh5011-label-behind-break-on-one-line.md`: the second batch's answer 1 specifies it, so the entry is deleted once the fix is in — `register`.
- The RH5011 fix splits a one-line block that RH5403 reports and so ends that report (`03-skeptic.md`): no damage, no corpus hit — `register`.
- Sighting for the register entry `fix-all-cost-many-constructs-per-document.md`: Fix All of RH5122, 800 and 1,600 labels behind another label take 4.1 s and 15.2 s, 1.1 s and 2.4 s with the batch fixer (`13-auditor.md`) — `register`.
- In a document with mixed line endings, a fix of RH5405 to RH5407 can change the line ending the next fix detects, so Fix All corrects a body that fixing one by one would leave (`19-auditor.md`): no damage, no corpus hit in `src/`, Scruffy not searched, so rare — `register`.
