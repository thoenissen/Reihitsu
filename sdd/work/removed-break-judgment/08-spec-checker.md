Role: spec checker
Commit: 73690ea
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2149

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/` (no doc), `sdd/specs/formatter/line-breaks.md` FMT-BREAK-014 | Maintainer answer 1A changes the intended behavior of FMT-BREAK-014: the line breaks a lambda's attribute list causes in a nested call, a parameter, a chain, or a closing parenthesis no longer keep an index list wrapped (`m[[A] (int x) => N(⏎x),⏎1]` was wrapped on `main`, is joined now). `03-spec-author.md` itself lists the requirement as "changed (answer 1A)" and the implementer changed the output. Lead decision 2 ("no change doc", clarification) predates answer 1A and was not revisited. The rulebook requires a change doc when a requirement is changed; its `Visible output changes` section would list the before and after of these index lists, with the answer 1A recorded under `Decisions`, `Accepted` before the PR is ready. D1 (angle-bracket lists) is a bug fix against unchanged requirements and needs none. The lead decides: write the change doc for answer 1A, or record in `00-lead.md` why this is still a bug fix of an already-stated exemption. | lead / spec author |

### Checked
1. Finding 1 (no change doc exists; the rest of the check, no task list, is moot).
2. ok. FMT-BREAK-063 is one requirement with `Why:` and examples; FMT-BREAK-013, 014, 062 and the pointer paragraphs agree with the diff and with the passing tests. Two readings of the nested-collection example are decided (`00-lead.md` decision 9) and match the spec text.
3. ok. `FMT-BREAK-063` is the next free number, at its sorted position after `FMT-BREAK-062`, nothing reused or removed.
4. ok. No owner added or removed; `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
5. ok. No rule page affected; no `documentation/rules/` change in the diff.
6. ok. Output questions 1 and 2 of batch 1 are answered (1A + D later, 2A); the spec author's 03 question is decided (decision 9) and recorded; the collection-expression defect, option D, and the quadratic-cost note are under `Follow-up candidates` in `00-lead.md`; none is in a spec.
7. ok. FMT-BREAK-063 is covered by three `[Requirement("FMT-BREAK-063")]` tests in `RemovedLineBreakCountsByConstructTests.cs`; the architecture run above includes `RequirementCoverageTests`.
8. ok. Every new test the `Tests` table lists carries the tags it names (FMT-BREAK-014, FMT-BREAK-001, FMT-PIPE-004, FMT-BREAK-063); the cost tests (FC-046) verify no requirement and are untagged; every example named under `Examples for the tests` (014 lambda example, D1 example, FMT-BREAK-063 examples) is tagged on a test. The three collection-expression tests were removed with their file, so the table's rows for them are gone and no tag is left dangling.
9. ok. `sdd/work/` holds only `removed-break-judgment`.

## thoenissen/Reihitsu#2146

### Findings
_None._ The FMT-BREAK-063 requirement, its pointers from the other requirements, its ledger line, and its three tagged tests match.

### Checked
All checks ok (see above; 1 needs no change doc for a clarification that restates existing behavior).

## Whole run

Lane check was confirmed earlier by the spec author; this pass changed no file but this handover.
