Role: spec checker
Commit: b81a4f0
Verdict: findings

The prompt carried no intended fix, suspected cause, or verdict. Third pass, narrow scope: what repair round 1 and the merges of origin/main (up to 62a9563) changed in the run's own diff since 7252c77. No spec, change doc, or documentation text disagrees with another or with the output; both findings are missing tests. Nothing was built or tested. Outputs named below were read from the already built `Reihitsu.Cli` on fixtures outside the repository.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 7 | `KeptDocumentationComments.Restore` (27-implementer.md, *Same mechanisms*, last bullet of *Documentation trivia put together*); FMT-PIPE-021 | The repair "a blank line removed between `{ /// x` and `/// y` joins the two in the tree as in the text" has no test. It is not among the three uncovered changes 27-implementer.md names, so 30-test-implementer.md did not write it, and a search of the formatter tests finds no input with that shape. Shape: `{ /// x`, blank line, `/// y`, `M();` in a method body; this tree gives `{ /// x`, `/// y`, `M();`. Whether it fails on 7252c77 was not checked | test implementer |
| 2 | 7 | FMT-USING-007 (exception, *the other side*), FMT-USING-010 (*Both are `///` comments*), change doc entry 19 | Low. Only the `//` side is tested: no test has a `/* */` or `/** */` comment where the second `///` comment would stand (no blank line from the using phase, visible through a code fix), and none has an attribute list behind the block, which entry 19 names as a visible output (checked by hand only, 28-spec-author.md). Formatter output for the attribute list on this tree matches the entry; the fixes were not run here | test implementer |

## Checked
1. ok. Entry 19 matches the tests' inputs and outputs, has its decision, FMT-USING-007 is in `Affected requirements` with the other added rows, and entry 12 names it. Decision 24 rests on two unchanged requirements.
2. ok. The FMT-USING-010 and FMT-USING-007 exception agrees with `SeparateDocumentationComments`; a fixture with a documented type behind the block shows FMT-USING-006 taking the comment away first, as the text says. FMT-USING-002 and RH7201-004 to RH7207-004 now point at FMT-USING-010 and contradict it nowhere. FMT-DOC-015 agrees with FMT-STRUCT-031 as main left it. The repairs of findings 1, 2, 4, and 5 of 25-auditor.md restore unchanged requirements and need no spec text.
3. ok. The ledger adds FMT-DOC-014 and FMT-DOC-015 only, as before.
4. ok by reading (28-spec-author.md on main's renamed types); the architecture tests are green (32-cleaner.md).
5. ok. The run's diff changes no page under `documentation/`; the pages of RH7201 to RH7207 and `general-notes.md` do not contradict the added blank line.
6. ok. No new output question; the follow-ups of 27- and 29-implementer.md are under `Follow-up candidates`.
7. Findings 1 and 2. Architecture tests not run here; 32-cleaner.md: 368 passed, 0 failed.
8. ok. The methods of 26- and 30-test-implementer.md carry the tags their `Tests` tables list (`FC-` and the untagged cost test are no requirement), and the expected values read agree with the tagged requirements.
9. ok. The diff holds only `sdd/work/doc-comments-behind-code/`.
