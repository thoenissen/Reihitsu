Role: spec checker
Commit: 7252c77
Verdict: consistent

The prompt carried no intended fix, suspected cause, or verdict. Second pass, narrow scope as the prompt names it: the nine findings of 21-spec-checker.md against the tests of fd50a49 (22-test-implementer.md). The rest of the first pass was not repeated. Nothing was built or run; the pass and fail results are those of 22-test-implementer.md and 23-cleaner.md. Since fd50a49, the only change under `tests/` is `AnalysisCostVerifier.cs`, so the tests read are the tests of the tree.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._ All nine findings of 21-spec-checker.md are closed:

| Finding of 21 | Test holds the missing statement | Tags | Expected value against the requirement |
|---|---|---|---|
| 1 | `{a,  /** d */5}`, C# 10 and 11 | FMT-BREAK-044, FMT-SPACE-008: right | C# 10 is the BREAK-044 *A missing space* shape; C# 11 one space behind the comma (SPACE-008) |
| 2 | RH7201 fix on `using Microsoft.Win32;/** a */// b` | FMT-USING-006, FMT-PIPE-030: right | `// b` stays touching, comment on its own line with the new group's blank line (USING-006) |
| 3 | `typeof(int[,    /** d */])` in an interpolation | FMT-BREAK-044, FMT-SPACE-008: right | C# 10 stays; C# 11 `int[, /** d */]` |
| 4 | `L:    /** d */    ;` in an interpolation, C# 10 | FMT-BREAK-044, FMT-SPACE-042: right | `L: /** d */ ;` |
| 5 | `int[,/** c */]` and several spaces | FMT-SPACE-008, FMT-SPACE-014, FMT-SPACE-046: right | `int[, /** c */]` in both |
| 6 | `H:/// c` | FMT-SPACE-042, FMT-SPACE-046: right | `H: /// c`, statement stays on the next line |
| 7 | Comment behind a field, detached by `#pragma`, `///` and `/** */` | FMT-DOC-001, FMT-DOC-003: right | Unchanged |
| 8 | Comment without end tag behind a sorted directive in front of a type | FMT-DOC-013, FMT-USING-006: right | Own line above its directive, one blank line, text as written |
| 9 | Indexer with `/** s */` in front of its accessor list's closing brace | FMT-DOC-014, FMT-DOC-015, FMT-STRUCT-015: right | List kept, getter `get => i; /** s */` |

## Checked
1 to 6. Not repeated (scope).
7. Findings 1 to 9 of 21 closed. Architecture tests not run here; 23-cleaner.md: 367 passed, 0 failed.
8. ok. Each added test method carries the tags the `Tests` table lists for it, and the table names every tag the added methods carry.
9. ok for this run. `sdd/work/rh7303-header-regions/00-lead.md` is in the tree but comes from `origin/main` and is not part of this branch's diff.
