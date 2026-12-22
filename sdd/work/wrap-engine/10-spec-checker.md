Role: spec checker
Commit: 315a532
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. No finding asks for a change of visible formatter or code-fix output.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 | `src/Reihitsu.Cli/README.MD`, *Configuration*, last paragraph | It says a call inside "a collection, an initializer" is not wrapped. FMT-BREAK-086 holds back only an array initializer, a collection expression, and a complex element initializer. At 60, the formatter does wrap the call in `var a = new Module { Name = r.Load(names.FirstElement, names.SecondElement, names.Third) };` (object initializer). Name the initializers as the requirement does. | spec author |
| 2 | 2 | `ChainLineBreakRewriter`, class documentation comment | "The formatter never starts a wrap." The wrap by width now starts one (SHARED-CHAIN-002, FMT-BREAK-082). The statement holds for the phase only. | implementer |
| 3 | 2 | `TriviaFreeMeasurement.LineLimit`, documentation comment | "The formatter has no line-length setting, so this is the limit ..." The formatter has one and wraps at it. `scripts/README.md` was corrected in this diff, the comment was not. | implementer |
| 4 | 6 | `sdd/changes/2026-12/wrap-by-width.md`, `Decisions` | The maintainer's answer to question 12 (a code fix joins the orderings, also of a clause formatting wrapped) is recorded only in `00-lead.md`, which is deleted. `maintainer.md` wants it in the change doc or the spec; SHARED-FIX-014 and FMT-BREAK-075 give the output but record no answer for this case. | spec author |

## Checked
1. Change doc: ok. Required and present, `Accepted`, has `Visible output changes`, `Affected requirements` covers every requirement the spec diff changes, no task list.
2. Specs match the diff: findings 2 and 3. The requirements themselves match the code as read; probes at 60 and 80 of initializers, tuples, queries, lambdas, `??=`, and index arguments agreed with FMT-BREAK-086 and FMT-BREAK-083.
3. IDs: ok. FMT-BREAK-077 to -088 and FMT-PIPE-042 are new, next free, sorted; no ledger line removed or moved.
4. Code owners: ok. The new types are owners of one spec each and listed in `specs/README.md` (architecture tests).
5. User documentation: finding 1. No rule page changes and none is affected that I found.
6. Open questions: finding 4. Every question of 01 to 04 is answered or decided; the one follow-up candidate is in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331".
8. Test tags: ok. Every requirement named for the tests is tagged on a test the diff adds or newly tags, except FMT-INDENT-017, whose changed test already carried the tag.
9. Nothing left behind: ok. Only `sdd/work/wrap-engine/`.
