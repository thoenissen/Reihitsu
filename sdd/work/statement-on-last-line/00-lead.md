# Lead — statement-on-last-line

- Issue: thoenissen/Reihitsu#1156 (`agent-filed`: goals are proposals)
- Branch: `claude/zen-thompson-ybbpjc` (designated by the session)
- Lane: behavior change — RH5103 gains diagnostics; change doc first
- Roles run: all of the lane. Skipped: none
- Intake check: the goal does not hold on `main` (c2cfb76). `scripts/apply-fix.sh --diagnostics-only RH5103`: `M(1,⏎ 2); M(3, 4);` and `} M(3, 4);` behind an `if` block not reported; two top-level statements on one line not reported. `scripts/format.sh` splits all of them.
- Maintainer clarifications: the issue records a decision of question round 5c (thoenissen/Reihitsu#1116): Q1, RH5103 reports a statement that starts on the line on which its predecessor ends; Q3, RH5103 checks top-level statements and FMT-BREAK-006 names them.
- The issue's one comment carries the agent footer, so it is a proposal, not a clarification: it proposes to report also a statement that starts on the line on which the last statement of the previous switch section ends (`case 4: break; case 5: M();`). RH5103-001 decides "not reported" today. A visible output of the issue's rule that no maintainer answer covers.

## State

- Last step: full audit passed without findings. Audited SHA: 4fb2094208de026e7ec0d4cc255dfc753093dd00, against `origin/main` 2c9067f. Next: validator, then publish (lead.md section 8: register entries, note, delete this folder).

## Maintainer answers

- Batch 1, question 1 (statement behind the last statement of the previous switch section; options A, B, C in `01-spec-author.md`): answered as recommended, option A. A statement is compared only with the statements of its own section; the first statement of a section is not reported behind the previous section's last statement.
- Batch 2, question 1 (empty statement between the two statements; `01-spec-author.md` and the additions in `02-skeptic.md`): answered as recommended, option A. The later statement is reported without a fix, in blocks, switch sections, and top-level statements (complete list).
- Batch 2, question 2 (rule-page description): answered as recommended, option A, the text as drafted.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | When are the skeptic's spec corrections written? | With the answers of batch 2, as one spec-author follow-up | Correction 1 depends on question 1, and one role gets one worklist | The corrections change only `Why:` texts, a spec's list of exceptions, and one claim of the change doc | 25aace1 |
| 2 | Skeptic | Are the skeptic's corrections 2 and 3 taken? | Yes: `Why:` of RH5103-005 and of SHARED-STMT-007 | The stated reasons are false for named inputs | Spec wording only | 25aace1 |
| 3 | Skeptic | Correction 1: does SHARED-DIAG-010 name RH5103 as an exception? | Yes, with RH3102 as the reason, referred to from RH5103-001 | The answer to batch 2, question 1 reports a shape the formatter keeps | The maintainer's answer decides the output | 25aace1 |
| 4 | Spec author | Is the change doc accepted? | Yes, once the follow-up is written | Every visible change is covered by thoenissen/Reihitsu#1116 or by the answers of batches 1 and 2 | As stated | 25aace1 |
| 5 | Implementer | Analyzer and code fix each find the predecessor with their own code: change the structure now? | No; cleanup for the deferred register | It predates the run and causes no defect; RH5019, RH5021, and RH5029 hold copies too, so a shared owner reaches beyond the run's components | Structure only, no output differs | none |
| 6 | Spec checker | Does the cleaner run again after repair round 1? | No | The repair changes only Markdown, so there is nothing to format or build | Wording only | none |

## Follow-up candidates

- The formatter keeps a type behind an empty top-level statement on its line (`Console.WriteLine("a"); ; class C { }`), against FMT-BREAK-007 and FMT-BLANK-021 (`02-skeptic.md`): `register`; damages no code, no corpus hit in `src/` (Scruffy not searched). Extended by the auditor (`10-auditor.md`, hint 1): an empty first top-level statement stays on the line of a using or extern alias directive (`using System; ;` becomes `using System;;`); behind a file attribute list it does not.
- The search for the preceding statement of a list stands in the RH5103 analyzer, the RH5103 code fix, RH5019, RH5021, and RH5029 (`05-implementer.md`): `register`, cleanup.
