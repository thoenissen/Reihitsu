Role: spec checker
Commit: 1e9ad1578c0eb56dc2a61e0a38be02f1e3bd4b51
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/formatter/line-breaks-statements.md`, FMT-BREAK-074, condition *Left without braces* | The condition names two causes only (a directive in front of the body, a conditional group not wholly inside it, FMT-STRUCT-003). The body of a `do` is also left unbraced by FMT-BREAK-044 (interpolation with a documentation comment before C# 11; the diff tests it in `DoBodyInInterpolationWithDocumentationCommentStaysUnbracedInCSharp10`). FMT-BREAK-073's condition of the same name names both requirements. No output differs: FMT-BREAK-044 takes precedence. | spec author |
| 2 | 1 | `sdd/changes/2026-12/brace-embedded-statements.md`, header row *Affected requirements* | FMT-DOC-014 is missing: the diff changes a sentence under its heading and its example in `sdd/specs/formatter/documentation-comments.md`. The row lists the other example-only changes. | spec author |

## Checked
1. Change doc: required, present, `Accepted`, has `Visible output changes`, no task list; items 1 to 4 and 7 have answers in `Decisions`, items 5, 6, and 8 follow unchanged requirements with those answers. Finding 2.
2. Specs against the diff (`ControlFlowBraceTransform`, `DefaultFileSystem.cs`): finding 1; otherwise ok. A heuristic scan of the C# blocks under `sdd/specs` and `documentation` for unbraced loop and resource bodies found none that states a formatter output the diff contradicts in the blocks inspected.
3. IDs: ok, none added or retired; ledger unchanged.
4. Code owners and index: ok, no owner changed; architecture tests pass.
5. User documentation: ok, no rule page affected (no diagnostic or fix description changes).
6. Open questions: ok; the two batches are answered in `00-lead.md`, and its one follow-up candidate is listed.
7. ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`. No new requirement.
8. Test tags: ok. FMT-PIPE-026 and FMT-DOC-014 are tagged on existing tests whose inputs or expected values the diff changes, not on added methods; those tests pin the changed examples.
9. ok, only `sdd/work/brace-embedded-statements/`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
