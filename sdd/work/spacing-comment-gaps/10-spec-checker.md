Role: spec checker
Commit: db76f41
Verdict: findings

The diff checked is `origin/main...HEAD`. No intended fix, cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 (requirement format) | `sdd/specs/shared/spacing-next-to-comments.md`, SHARED-SPACING-001 | The normative sentence does not come first (`sdd/README.md`, *Spec format*). The requirement opens with two descriptive sentences that define the run, without MUST, MUST NOT, or SHOULD; the MUST NOT is the third sentence. The behavior it states matches the diff. | spec author |
| 2 | 8 | SHARED-WS-002, SHARED-GAP-001 | 02-spec-author.md names both under *Examples for the tests* (04 says that list is complete), but no test the diff adds or newly tags carries either tag. The only change to a SHARED-WS-002 tag is its removal from RH6003 `VerifyFixIsOfferedWhenACommentFollowsTheSemicolon`. Existing, unchanged tests already pin the changed examples: RH6006 `Method({\|#0: \|}a /* note */)` (SHARED-WS-002), RH6016 `VerifyCommentOnUnreportedSideKeepsFix` and the RH5402 tests (SHARED-GAP-001). No behavior is uncovered. | test implementer |

## Checked
1. ok — the change doc is required and present, `Accepted`, has `Visible output changes`, no task list; its changes are covered by the answers 1A, 2A, 4A, and 5A recorded under `Decisions`.
2. finding 1. Apart from it, the specs match the diff: every changed analyzer, the two-sided fixes, and the shared decision have a requirement, and no spec example or statement found contradicts the diff.
3. ok — SHARED-SPACING-001 and -002 are new, sit at their sorted position in `requirement-ids.txt`; no line removed, no requirement deleted.
4. ok — `AdjacentTokenSpacingUtilities` and `SameLinePrecedingWhitespaceAnalysis` exist in production projects; `sdd/specs/README.md` has the matching row; the architecture run includes `SpecConsistencyTests`.
5. ok — no rule page changes and none is needed: no RH60xx page describes behavior next to a comment beyond the footer, and `general-notes.md` covers it; no diagnostic ID or `helpLinkUri` changed.
6. ok — the RH6002 output question is answered (answers 4 and 5); the one follow-up is under `Follow-up candidates`. The formatter observation in 04-spec-author.md (`M(/* c */ a, b)`) is in the maintainer's answer 3 and in the lead's note on thoenissen/Reihitsu#2445 under `State`; it is written into no spec.
7. ok — `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 367, Skipped: 0, Total: 367`. SHARED-SPACING-001 and -002 are tagged on tests in the diff.
8. finding 2. Apart from it, the tags match the test implementer's tables (05, 07).
9. ok — only `sdd/work/spacing-comment-gaps/`.

Pending with the lead, not a finding: decision 5 of `00-lead.md` (delete `squad/deferred/rh6003-semicolon-behind-line-starting-comment.md` in the note commit).
