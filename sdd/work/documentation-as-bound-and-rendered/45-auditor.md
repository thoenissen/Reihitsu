Role: auditor
Commit: 50ed5ae6a81caadc426a1a39842d309c7b428e27
Verdict: pass, text cleanup

No new finding. Findings 4 and 5 are closed. Finding 6 is still in the tree and is the reason for `text cleanup`: it is one Markdown file of the deferred register, which no build, rule, or test reads, and row 23 of `00-lead.md` gives its deletion to the lead at publishing. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Repair delta against fb3e8e4 (repair round 2). The checkout is the head 50ed5ae; `git ls-remote origin refs/heads/main` gives fd2a029, which is the merge base. `git diff --stat fb3e8e4..HEAD -- src` is empty. The delta is `MarkedPartDocumentationTests.cs` (+377 lines), the change doc (+10/-1), and handovers. Everything the audit of fb3e8e4 says about production code is reused, since that code is byte-identical.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1, 2, 3 | closed | As in `40-auditor.md`; no code or spec changed since |
| 4 | closed | Both changes of the finding, made again one at a time in a clone (removed), with `MarkedPartDocumentationTests` run after each: 210 passed without a change. (a) `IsInMarkedPart` asked in `DocumentationText.GetIncludesOfSummaryWithoutText`: 1 failed, `VerifyExtensionMergedWithSummaryWithoutTextInMarkedPartIsNotReported`. (b) `IsInMarkedPart` asking only whether the innermost type with attributes carries the mark itself: 14 failed, the 7 rules of `VerifyNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart` and of `VerifyPartOfNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart` |
| 5 | closed | The bullet under *What* names only the prefix declared outside the element. Entry 2 says that the output for a kept `*` is not specified and can change, and both outputs it names were run by the spec checker on `main` and the head (`44-spec-checker.md`). It agrees with SHARED-DOC-010 and with the bullet on `<include>` under *What counts as text* |
| 6 | open | `squad/deferred/param-name-matching-copies.md` is still there. Planned: the lead deletes it at publishing (row 23) |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None new._

## Guard scope
_N/A — the delta changes no predicate, guard, or exemption._

## Policy ownership
_N/A — the delta changes no policy; finding 6 is the entry about one that now has a single owner._

## Assertion adequacy
All through `VerifyRule`: exact diagnostics of one rule, LF and CRLF, and compile errors fail the test.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyExtensionMergedWithSummaryWithoutTextInMarkedPartIsNotReported` | A summary without text in a marked part documents a merged hand-written block; without one the block is reported (`char`) | RH8031 on a hand-written `string`, `int`, or `long` block, or anywhere in the marked part, or none on `char` | `VerifyRule` with an included file | adequate; it fails under (a) |
| `VerifyNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart` | Another attribute on a nested type does not hide the mark around it | a report in the marked part, or a missing one in the same code of a hand-written part | the same | adequate; it fails under (b) |
| `VerifyPartOfNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart` | The same for nested partial types, one and two levels deep | the same | the same | adequate; it fails under (b) |
| `VerifyMarkNextToOtherAttributeCountsOnlyForItsPart` | The mark counts in every position among other attributes, and only for its part | the same | the same | adequate; static, and the mutations of `41-test-implementer.md` |
| `VerifyMarkIsRecognizedByItsTypeAndNotByItsName` | The symbol of the attribute decides, not its name | a report below the alias, or none below the other type of the same name | the same | adequate; as above |
| `VerifyPartAtPlaceOfMarkedPartInOtherFileIsReported` | A part is told apart by its file and span | a hand-written part that is not reported | the same; the equal length is asserted, so the test cannot lose its case unnoticed | adequate; as above |

*Visible output is decided* (check 10): the delta changes no existing expected value. The new ones follow SHARED-DIAG-001, SHARED-DOC-013, SHARED-DOC-026, and RH8031-001, and row 21. No rule page changes. The output of entry 2 that no test pins is under *Output questions*.

Scope (check 9): no edit outside it. Comments (check 8): the summaries of the new tests and helpers describe what they do; no `TODO` and no tracker number.

## Output questions
- **A `*` that the compiler keeps in an `<include>` element it leaves in place** (entry 2 of the change doc). `main` does not report the summary of the example, the branch reports it with RH8030, and SHARED-DOC-010 leaves the output open. Recommended: keep the new output, since a line start is no text. The maintainer's answer to batch 5 covers it, but that answer asks the lead to record each such option as taken under it, and `00-lead.md` has the case only in a note for the PR under *State*. The lead records it under *Maintainer answers* or *Decisions taken* and lists it in the PR. No file of the change has to change for it.

## Failure classes dismissed
- FC-017, FC-003 — the table above; each side of the condition has a test.
- FC-033 to FC-035 — both line endings are run, the example of entry 7 is the test's source with one block added, and the expected values come from the specs and the change doc, not from the output.
- FC-031, FC-044 — the change doc's text was checked against the spec and the runs; no code or comment in `src` changes.
- FC-032 — the cleaner's build and its 210 and 368 tests postdate the last compiled change (7c7b8ee).
- FC-037 — no text-only claim.
- Every other class — no compiled code of a shipped assembly changes since fb3e8e4, so none can reach the delta; `40-auditor.md` covers the code.

## Architecture findings
_None._

## Hints
_None new._ Hint 1 of `40-auditor.md` stands.

## Follow-up candidates
_None._
