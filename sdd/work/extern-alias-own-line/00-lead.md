# Lead state — extern-alias-own-line

- Issue: thoenissen/Reihitsu#2541, `agent-filed` (goals are proposals). Milestone 1.12.0.
- Branch `claude/keen-feynman-0ks27s`, PR #2551 (draft claim).
- Intake check: a new rule; no script can run a rule that does not exist, so no script check. No rule under `src/` reports an extern alias directive's line start, and `sdd/specs/analyzer/RH5114.md` lists it as a non-goal. The goal does not hold yet.
- Lane: `behavior-change` — a new rule. Roles: all (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); skipped: none.
- Clarifications: the only issue comment is agent text (order of runs: before #2543, which decides the blank line behind the extern alias block). The runs it waits for are merged.
- The issue itself names two output questions (behind a namespace's opening brace; a comment on the line). Both are open.

## Maintainer answers

Batch 1 (questions of `01-spec-author.md`): the maintainer took the recommended option for all three.

- 1A: a directive behind another extern alias directive or behind `namespace N;` is reported; one behind a namespace's opening brace is not. The fix writes the line break and no blank line, as the RH5114 fix does for using directives. The posted question did not name the source of the indentation; where the split line and the block's first line are indented differently, the output is still open (batch 2).
- 2A: with a comment between the directives on one line, reported without a fix; with a line break inside the comment, not reported.
- 3A: code behind the directive, such as a class, does not make the directive reported.

Batch 2 (questions of `03-skeptic.md` and `02-spec-author.md`): the maintainer took the recommended option for both.

- 1A: the moved directive gets the indentation of the line on which the block's first extern alias directive starts, as the RH5114 fix writes it for using directives. This decides the point batch 1 left open.
- 2A: title and message `Extern alias directives must be placed on separate lines`, code fix `Move extern alias directive to a new line`; a warning, enabled by default.

Batch 3 (incomplete directives inside a namespace, raised by `09-auditor.md`): the maintainer took the recommended option for both.

- 1A: `extern alias X extern alias Y;` — a directive behind a directive without its semicolon is not reported.
- 2B: `namespace N; extern class C` — an `extern` without the `alias` keyword is not reported, because there is no extern alias directive; `namespace N; extern alias X;` still is.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Where the indentation of the moved directive is stated | Extend SHARED-USING-010 to the RH5119 fix and reference it from RH5119-003; one statement, one helper | Avoids stating one decision twice | Output decided by batch 2, 1A | spec author's amendment |
| 2 | skeptic | Wording of RH5119-004 (skipped text, or any syntax error at the gap) | Keep skipped text | It states the cause; where the two differ (`namespace ; extern alias X;`), the offered fix is correct (`09-auditor.md`) | No output differs | none |
| 3 | spec author, skeptic | Change doc accepted | Accepted once the amendment is in | All visible output changes are answered | Answered in batches 1 and 2 | spec author's amendment |
| 4 | implementer | `GetLineIndentation` takes a `SyntaxNode` instead of a using directive | Accepted | Keeps SHARED-USING-010 with one owner (decision 1); its other consumers are unchanged | Internal API | 085cde9 |
| 5 | implementer | The fix's guard refuses a gap that holds anything but whitespace | Accepted | A cheap check on the cause; SHARED-FIX-017 withholds for comments anyway | No output differs | 085cde9 |
| 6 | after the audit | Whether the skeptic runs again on the amendment for batch 3 | No | The auditor enumerated the shape, and the maintainer answered both sides of it | Answered | none |
| 7 | spec author | Three cases batch 3 did not show: `namespace N; extern X; extern alias Y;` (Y not reported); a leading `extern X;` does not set the fix's indentation; `namespace N; extern alias ;` stays reported | As the spec author wrote them (RH5119-005) | Answered pattern of batch 3, 2B: its reason, that an `extern` without `alias` is no extern alias directive, gives one output for each. To be listed in the PR | Covered by the answer | e198bb1 |
| 8 | test implementer | Where the span of a reported directive without a semicolon ends | Stays the whole directive as parsed | RH5119-002 places the diagnostic on the whole directive | The requirement names the span | none |
| 9 | test implementer | `EndsHeaderElement` is shared with RH5114, RH5501/RH5503, and the formatter | Their outputs stay as on `main` | The answers of batch 3 are about RH5119 only | Nothing else changes | none |

## Follow-up candidates

- `register` (cleanup): `ApplyCodeFixAsync` is nearly identical in the RH5114 and RH5119 fixes (`06-implementer.md`).
- `register`: the RH5114 fix reads all diagnostics of the tree for every fix it registers; damages no user code, no corpus hit named (`06-implementer.md`, `05-test-implementer.md`).

## Audit

Full audit passed on `3ceef1ce8fba660cf4dfab9ec934ad27760e1d2a` (`09-auditor.md`), no findings, two hints.

The change since then passed on `f355aa56e0fb56428751baa168258e1877e1004e` (`15-auditor.md`) with two low wording findings in RH5119-005. **Audited SHA: f355aa5.**

## Next step

Spec author (`16-spec-author.md`) for the two wording findings, proven text-only against f355aa5; then the validator and publishing. If the merge falls into January, the change doc moves to `sdd/changes/2027-01/`.
