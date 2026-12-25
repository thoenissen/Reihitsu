Role: spec checker
Commit: db6c270
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/changes/2026-12/section-block-brace-behind-comment.md`, *Visible output changes*, entry 1 | A second visible difference from `main` is not listed. In the gap of entry 1, spaces or tabs in front of the comment are now kept: `case 1:     /* a⏎b */     { A(); break; }` gives `case 1: /* a⏎b */ {` (one space) on `main` and `case 1:     /* a⏎b */` (five spaces) with the change; `case 1:<tab>/* a⏎b */<tab>{` gives one space on `main` and four now. Run with `scripts/format.sh` on both, LF. It follows FMT-SPACE-001 and FMT-TAB-001 (decision 7, `08-implementer.md`), and a test row pins the tab form, but the change doc shows only one-space inputs. The lead decides whether maintainer answer 2A covers it; it is to be listed either way | spec author |
| 2 | 2 | `sdd/specs/formatter/line-breaks-statements.md`, FMT-BREAK-002 | It says the opening brace of every statement block MUST start its own line; the only exceptions it names are behind a multi-line comment's `*/`, through FMT-BREAK-006 and FMT-BREAK-033. FMT-BREAK-103 requires a section's block to stay behind a comment on the brace's line below the label (`case 1:⏎/* c */ {`). FMT-BREAK-008 got a pointer to FMT-BREAK-103; FMT-BREAK-002 did not, so the two requirements contradict each other for this brace | spec author |

## Checked
1. Change doc exactly when required: required and present, `Accepted`, answers recorded, no plan; finding 1.
2. Specs match the diff: findings 1 and 2. The two production changes are otherwise stated by FMT-BREAK-103; a node-level target that is the block itself has no parent after detaching, so the skipped placement in `VisitBlock` does not reach it.
3. IDs: ok. FMT-BREAK-103 is the next free number, sorted in the ledger.
4. Code owners: ok. No owner added, renamed, or removed; `SpecConsistencyTests` is part of the architecture run below.
5. User documentation: ok. No rule, message, or rule page changes.
6. Open questions: ok. The three output questions are answered; the candidates of `01`, `03`, `05`, `06`, and `07` are in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Tags: ok. `05` and `07` match the attributes in the diff; FMT-BREAK-103 is tagged.
9. Nothing left behind: ok. Only `sdd/work/section-block-comment/`.

The change doc's *before* and *after* of entry 1 were reproduced with `main` (c0c1e29) and the branch; the temporary worktree and fixtures were removed. The task prompt carried no intended fix, suspected cause, or hoped-for verdict.
