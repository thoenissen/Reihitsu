Role: spec checker
Commit: 7c737b0
Verdict: consistent

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

## Checked
1. ok - no change doc; no output changes for a caller's input, no requirement added or retired (00-lead.md, Decision 3).
2. ok - the diff was read clause by clause; the removed clauses decided or qualified only `None`. `rg -i` for documentation mode, `None`, and "not parsed" leaves no formatter spec, squad part, or role file treating `None` as a formatter input beyond the new bullet and the retired FC-040. The bullet's claims about this repository's parse options agree with `FormatCommandHandler`, `PipelineTraceCommand`, `PlaygroundFormatter`, `FixtureRunner`, and `TriviaFreeCommand`; the claims about outside hosts were not re-run.
3. ok - no ID added, removed, or moved.
4. ok - no spec header changed; architecture run below.
5. ok - no rule page is affected.
6. ok - no output questions and no follow-up candidates.
7. ok - `scripts/test.sh --project architecture`: Passed!  - Failed: 0, Passed: 331, Skipped: 0, Total: 331. No new requirement.
8. ok - the diff adds no test.
9. ok - only this run's folder is under `sdd/work/`.

`scripts/lane-check.sh tooling`: confirmed.

## Notes, not findings
- `RH7101-006` (kept) says the fix splits a documented declaration in mode `None` and names FMT-STRUCT-030 and FMT-PIPE-031, which no longer mention that mode. It agrees with them when "documentation comment" is read as `RH7101-006` reads it, an ordinary comment in that mode. SHARED-DOC-004's first paragraph names no mode; its second calls the comment behind code ordinary in `None`.
- Kept tests still call a removed `None` example a spec example in their documentation comments and stay tagged: `FieldDeclarationSplitTests.SpecExampleDocumentationStyleCommentsAreOrdinaryCommentsInDocumentationModeNone` (FMT-STRUCT-030) and `ReihitsuFormatterSplitsFieldDeclarationTests.ReturnsTrueForADeclarationWithADocumentationStyleCommentInDocumentationModeNone` (FMT-PIPE-031). The issue keeps such tests as characterization tests.
