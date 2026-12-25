# Lead: section-block-comment

- Issue: thoenissen/Reihitsu#1563, `agent-filed` (its goals are proposals), no comments, no maintainer clarifications.
- Branch: `claude/lucid-hawking-jpqygj`. PR: thoenissen/Reihitsu#2491 (draft claim).
- FMT-BREAK-008 and FMT-BREAK-033 to FMT-BREAK-035 are in `sdd/specs/formatter/line-breaks-statements.md`, not in `line-breaks.md` as the issue says.

## Intake check

`scripts/format.sh`, LF, two runs, on `main` at c0c1e29. Method body only; the second run changed nothing.

| Input | `{` after formatting |
|---|---|
| `case 1: /** d */ /* c */ { A(); } break;` | own line; both comments stay on the label's line |
| `case 1: /** d */ {`, `case 1: /* c */ {`, `case 1: // c` + line break + `{` | own line; the comment stays on the label's line |
| `case 1:` + line break + `/** d */ {` or `/* c */ {` | stays behind the comment: `/** d */ {` |
| `case 1: /* a */` + line break + `/* c */ {` | stays behind `/* c */`; `/* a */` stays on the label's line |
| `case 1: /* a` + line break + `b */ {` | stays behind the `*/` |
| `case 1:` + line break + `/* a` + line break + `b */ {` | stays behind the `*/` |
| `A();` + line break + `/* c */ {` (block statement) | stays behind the comment |
| `if (x == 1)` + line break + `/* c */ {` | stays behind the comment |
| `switch (x)` + line break + `/* c */ {` | stays behind the comment |

The outputs the issue reports are today's, except that the block is indented one level below the label. FMT-BREAK-008 does not state them. The text goal does not hold yet, so the run goes on.

## Lane

`behavior-change`, provisional: the issue would be a tests run, but it names an output question. If the run ends without a change doc, the claim changes to the lane `scripts/lane-check.sh` names.

Roles: spec author, skeptic, test implementer, implementer (only when production code changes), cleaner, spec checker, auditor, validator.

## Maintainer answers

Batch 1 (questions 1 and 2 of `01-spec-author.md`; question 3 is the comment on the label's line in front of the block). The maintainer chose the recommended option of each:

- 1A: behind a comment on a line of its own, the `{` of a section's block stays behind the comment, as today. All three comment forms, and several comments on that line.
- 2A: behind the `*/` of a comment that starts on the label's line and ends on the line of the `{`, the `{` starts the line below the comment. `/* */` and `/** */`. A visible change.
- 3A: comments that stand on the label's line stay there and the `{` starts its own line, as today.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Is the one-line comment on the label's line decided without a question? | No: asked as question 3 of batch 1 | The issue names it as an output question | It is asked | - |
| 2 | Spec author | One rule for every brace, or a section's block only? | A section's block only | thoenissen/Reihitsu#1572 and #1864 hold the wider rule | The other braces keep their output | - |
| 3 | Spec author | `case 1: /* a` + line break + `b */ /* c */ {`: does the `{` move? | Yes | Follows 2A as an answered pattern: any other first statement moves below such a comment, and `A();` there does on `main`. List it in the PR with before and after | Answered pattern 2A | aef087a0 |
| 4 | Spec author | Extend FMT-BREAK-008 or add a requirement; change doc or bug fix | FMT-BREAK-103 of its own, with a change doc | A different reason and one brace only; 2A changes output that a spec did not state clearly | The outputs are those of 1A, 2A, 3A | aef087a0 |
| 5 | Skeptic | Its four findings on the draft | Take all four; the change doc is accepted once they are written | Checked against FMT-BREAK-103, FMT-BREAK-002, and SHARED-COMMENT-012; finding 3 is about RH5104's unchanged rule on changed text | No output changes | cfb68fe |
| 6 | Test implementer | Keep the two rows in which only the line-break phase, run alone, differs (a blank line above `/** a */ {`)? | Keep them | FMT-BREAK-103 and FMT-PIPE-027 ask for it on the construct this run places | The final text is the same on `main` | 64ceb47 |
| 7 | Implementer | Disputed row `Tabs around the comment`: one space or four between the colon and the comment? | Four; the row is corrected | FMT-TAB-001 and FMT-SPACE-001 give four, and `case 1:<tab>/* a */ {` has four on `main` | Unchanged requirements decide it | 845f655 |
| 8 | Implementer | `; { switch (y) { case 1: { A(); } break; } }`: 159cbbc moves the outer `{`, in some inputs only in the second run | Not shipped. For every input outside the gap of FMT-BREAK-103, the first and the second run give what `main` gives; a test holds the shape stable | A new idempotency break in an output the run changes is a safety rail, and the output change is not one the maintainer decided | `main`'s output is kept | 5126ee1 |
| 9 | Implementer | Architecture finding: a block's opening brace has two owners, and the block's visit depends on whether its content changed | Narrow: only a section's block is touched in this run. The rest goes to the register as a cleanup | The shape behind `;` is rare, and a wider change alters constructs outside the issue | No other brace changes | 5126ee1 |
| 10 | Spec checker | Finding 1: several spaces, or a tab, in front of the comment are kept in the gap where the brace now moves, while `main` writes one space. Ask it? | No question; the change doc lists it | FMT-SPACE-001 leaves a gap that holds a line break unchanged and FMT-TAB-001 turns the tab into four spaces, so they give exactly this output, as they do for `A();` in the brace's place. The same holds for two comments without a space between them (`11-spec-author.md`), which stay as written. Tests pin the new example | Unchanged requirements decide it | 5da5238 |
| 11 | Spec checker | Finding 2: FMT-BREAK-002 contradicts FMT-BREAK-103 | FMT-BREAK-002 points to FMT-BREAK-103 for a section's block | The two must not disagree on one brace | Wording only | 5da5238 |
| 12 | Repair round 1 | Run the cleaner after this repair? | Yes, because the round adds test rows for the change doc's new example | A C# file changes | No production code changes | 83269ce |
| 13 | Auditor | Finding 1: ten cases assert that the `{` of a block behind `;` stays there, which no spec or answer decides. Ask it, or assert stability only? | Stability only: the tests assert that the second run changes nothing, and a case that then guards nothing is removed. Amends decision 8 | A block behind `;` is outside the issue and the run does not change its output, so the question is not asked in the run; the register entry carries it with the auditor's table | No test states the undecided output any more | 06b9b6f |
| 14 | Auditor | Hint: `VisitSwitchSection` relies on `NormalizeContainedBlock` rebuilding the section | A code comment says so, written by the cleaner | A later reader would otherwise remove it | Comment only | 882360a |

## Follow-up candidates

- `01-spec-author.md`: other braces behind the `*/` of a comment that starts on the previous token's line. `register`: a sighting in `line-start-token-behind-multi-line-comment-tail.md` (no damage, no corpus hit). Its sighting of a section's block is settled by 2A. Also seen in `03-skeptic.md`: a later block statement's `{`, and the `}` of a section's block.
- `doc-comment-between-case-label-and-section-block.md` holds question 3. Once answered, state so there; deleting the entry needs the maintainer.
- `05-test-implementer.md`: a one-line `/** a */` on the line of the `{` of an `if`, `while`, or `switch` statement gets a blank line above it, against FMT-BREAK-030. `register`: no damage, no corpus file named; a sighting in `rh5403-doc-comment-between-header-and-brace.md` if that entry holds the shape.
- `06-implementer.md`, `register`: `; { if (x == 1) { A(); } }` needs two runs on `main`, and FMT-BREAK-002 and FMT-BREAK-006 disagree on a block behind `;` (no damage, no corpus hit in `src/`); also `; { switch (y) { case 1: A(); break; } }` (`07-test-implementer.md`); with it the cleanup of decision 9, which has to keep the new `; {` tests passing (`08-implementer.md`). The entry carries the question where the `{` of `; { … }` goes, with the table of `15-auditor.md`.
- `06-implementer.md`: cause of the blank line above `/** a */ {` behind a header, `TokenLocator.TryGetPreviousToken`; add it to that sighting.

## State

Spec author done (`shape question`). Full draft: `02-spec-author.md`, change doc still `Draft`. Skeptic: proceed (`03-skeptic.md`), no output question, so batch 2 is empty. Amended and accepted: `04-spec-author.md`. Tests: `05-test-implementer.md` (64ceb47). Implementer: `06-implementer.md` (159cbbc), `test disputed`. Tests for decisions 7 and 8: `07-test-implementer.md` (845f655). Implementer: `08-implementer.md` (5126ee1), all tests pass, only the gap of FMT-BREAK-103 differs from `main`. Cleaner: clean, `09-cleaner.md`; the Release build is green. Spec checker: two findings, `10-spec-checker.md`. Repair round 1 of 3: spec author done (`11-spec-author.md`, 5da5238). Tests done (`12-test-implementer.md`, 83269ce). Cleaner: clean (`13-cleaner.md`). Spec checker: consistent (`14-spec-checker.md`). No output question is open and `main` has not moved. Audit of 614cedd: one finding, in the tests (`15-auditor.md`); production and FMT-BREAK-103 hold. Repair round 2 of 3: tests done (`16-test-implementer.md`, 06b9b6f). Cleaner: clean (`17-cleaner.md`, 882360a). Spec checker: consistent (`18-spec-checker.md`). Audit of 8ccf847: pass (`19-auditor.md`). Audited SHA: 8ccf8470cc723aa7dac2283d188fb2e4b0959712. Next: the validator, then publish (section 8). No escalation 10 is open and no candidate is marked `issue`.
