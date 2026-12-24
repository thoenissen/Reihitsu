Role: spec checker
Commit: 458cc0e
Verdict: findings

No prompt carried an intended fix, a suspected cause, or a hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2, 6 | `sdd/changes/2026-12/documentation-tag-casing.md`: *An element inside an element of the same name* and the decision *An unclosed element of the same name leaves the inner one unreported* | Both say without limit that the inner element is not reported when the outer one is unclosed. RH8205-004 and the code report an inner empty element: `<remarks>One <see cref="C"> and <See cref="C"/></remarks>` reports `See`. That case follows answer 2 (decision 4 of 00-lead.md) but is recorded only in 00-lead.md, which is deleted before publishing; `squad/maintainer.md` wants it recorded next to the answer it follows, here the change doc's decision. | spec author |
| 2 | 2 | `sdd/specs/analyzer/RH8205.md`, RH8205-005 | The qualifier "An outer element that RH8205-003 leaves out does not count as `<code>` or `<c>`" has no example, although its output is visible: in `<x:code xmlns:x="u"><Para>t</Para></x:code>`, `Para` is reported (`sdd/README.md`: each qualifier has an example). The case is in no batch question. It follows the reason of answer 6 (a tag in a namespace is not a documentation tag), but neither the change doc's decisions nor 00-lead.md records that. | spec author (record: lead) |

## Checked
1. Change doc: required and present, `Accepted`, has `Visible output changes`, no task list; each listed change has an answer of batch 1 in `Decisions`.
2. Specs match the diff: analyzer, code fix, resources, severity, and README row agree with RH8205-001 to RH8205-008; findings 1 and 2. `scripts/apply-fix.sh` over all 26 C# blocks of spec, change doc, and rule page: the reported positions equal the marks (LF and CRLF), and the seven before/after pairs give the *after* block.
3. IDs: ok; RH8205-001 to RH8205-008 new, inserted at their sorted position.
4. Code owners: ok; both types exist, and the index row matches.
5. User documentation: ok; the rule page matches the spec, its correction equals the fix output, footer present, no exception or formatter note, help page exists, ID range fits.
6. Output questions: all of 01 and 02 are answered by batch 1; no follow-up candidate is open; findings 1 and 2 concern only where covered cases are recorded.
7. Coverage: ok; `scripts/test.sh --project architecture`: "Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368"; every requirement has a tagged test.
8. Tags: ok; the attributes in the three new test files match the tables of 04 and 06, and RH8205-001 to RH8205-008 are all tagged. The cost tests carry none and verify no requirement.
9. Left behind: ok; only this run's `sdd/work/` folder.
