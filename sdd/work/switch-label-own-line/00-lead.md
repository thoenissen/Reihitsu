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
- Audited SHA: none.
- Open worklist: none.
- Claimed and `scripts/prepare.sh` done (SDK 11.0.101 in `/root/.dotnet`); spec author done with verdict `shape question`, handover `01-spec-author.md`.
- First batch answered (below). Draft (`02-spec-author.md`) and skeptic (`03-skeptic.md`, verdict output question) done and pushed.
- Second batch answered (below). Amendment done (`04-spec-author.md`, change doc `Status: Accepted`), no question open. Tests written (`05-test-implementer.md`, d0eb6c1). Implementation done (`06-implementer.md`, 5289295), cost tests green on the real analyzers. Cleaner done (`07-cleaner.md`, a04e928), Release build green. Spec checker: two findings (`08-spec-checker.md`) — repair round 1 of 3. Running: a spec author takes finding 1 and merges `main` (`09-spec-author.md`). Next: an implementer for finding 2 (`10-implementer.md`), the cleaner, the spec checker, then the full audit.
- Carry forward: the register entry `rh5011-label-behind-break-on-one-line.md` is deleted with the run's note; the spec checker compares the two code-fix titles with item 9 of the change doc, because no test quotes them.
- Numbers (coordinator): RH5122 and RH5123 are assigned, as drafted; no open run holds a lower RH51## ID and no merge has to come first. No FMT-*/SHARED-* number. Tell the coordinator when one is not used.
- Take over `main` after the spec checker and before the audit: PR #2574 has merged (0b87500) and conflicts in the `Uses` line of `sdd/specs/shared/code-fixes.md`; the spec author resolves it, keeping both sets of entries. `main` now holds SHARED-FIX-021 (no code fix next to text the parser skips), which applies to the fixes of RH5122 and RH5123 and to the changed Fix All of RH5405 to RH5407.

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

## Follow-up candidates

- Sighting for the register entry `rh3102-fix-drops-indentation-of-next-statement.md` (`02-spec-author.md`) — `register`.
- Register entry `rh5011-label-behind-break-on-one-line.md`: the second batch's answer 1 specifies it, so the entry is deleted once the fix is in — `register`.
- The RH5011 fix splits a one-line block that RH5403 reports and so ends that report (`03-skeptic.md`): no damage, no corpus hit — `register`.
