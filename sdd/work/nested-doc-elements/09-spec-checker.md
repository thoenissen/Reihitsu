Role: spec checker
Commit: 21481d7
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 6 | `sdd/changes/2026-12/nested-documentation-elements.md`, *Decisions* | Decision 5 of `00-lead.md` decides an output as covered by answer 2A: a nested `<para>&#32;` with its end tag on the next line is reported, and fixed to `<para>&#32;</para>`. It is recorded only in `00-lead.md`, which is deleted before publishing, with "list it in the PR". The change doc's `Decisions`, where answer 2A is recorded, does not name the case; neither does a requirement of RH8310 (RH8310-002 speaks of content that is "only white space"), and no test pins it. `squad/maintainer.md` (*What reaches the maintainer*) requires a case decided by an answered pattern to be recorded where that answer is recorded, never only in the PR; `sdd/README.md` (*Open questions*): "recorded next to it". | spec author |

The behavior itself is as decision 5 states it: `scripts/apply-fix.sh RH8310` gives `<para>&#32;</para>`, and `scripts/apply-fix.sh RH8307` gives `<remarks>&#32;</remarks>` for the top-level shape (LF and CRLF).

## Checked
1. Change doc exactly when required: ok. New rule, change doc `Accepted`, `Visible output changes` present, no task list; sections 1 to 4 and 7 have maintainer answers 1A to 4A and B under `Decisions`, sections 5 and 6 are decided by unchanged requirements named there.
2. Specs match the diff: ok. RH8310-001 to -006 state the analyzer and fix; `IsContentHalfWrapped` is equivalent to the removed RH8307 check; the moved walk stays in an owner of `formatter/documentation-comments.md`; the range and non-goal edits name RH8310. Change doc blocks run with `scripts/apply-fix.sh RH8310` (LF and CRLF): fixed results, unreported blocks, and the withheld fix match the text.
3. IDs: ok. RH8310-001 to -006, new prefix, sorted in the ledger, none removed.
4. Code owners exist: ok (architecture run below); the `specs/README.md` row is present.
5. User documentation: ok. The rule page follows `create-rule-doc`, names no formatter or exception, has the footer, matches the spec; its correction is verified by `RuleDocumentationExampleTests` (run below); `.sln` entry, package README row, title, message, and fix title match section 7.
6. Open questions: 1. The questions of the spec author are answered (1A to 4A, B), the skeptic raised none; its two follow-ups are under `Follow-up candidates`.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368". RH8310-001 to -006 are each tagged.
8. Requirement tags: ok. The tags of the added test methods equal the test implementer's table; the examples the spec author named (RH8310-001 to -006, the FMT-PIPE-032 example) are tagged. The two cost tests, the title test, and `GetFixAllScenario` carry none, as the table states.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder.

Also run: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8310|FullyQualifiedName~RuleDocumentation"`: 91 passed, 0 failed.
