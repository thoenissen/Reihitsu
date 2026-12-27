Role: test implementer
Commit: ae53ff88de2126329176f0060a5c44cd5b8722e9
Verdict: tests written

Repair round 1, finding 1 of `09-spec-checker.md`, for thoenissen/Reihitsu#1083. Two existing tests are tagged with the two missing requirements. No test is new, and no fixture or assertion changed.

## Tests

Both are in `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5601UseTabsCorrectlyFormatterTests.cs`. The table names all their tags; FMT-TAB-003 and FMT-CLEAN-011 are the new ones.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnActiveDirective (19 rows) | RH5601-001, RH5601-002, FMT-TAB-002, FMT-TAB-003, FMT-CLEAN-011 | Verify and ObservedPipeline.RunTabReplacementPhase, LF and CRLF | green |
| VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnInactiveDirective (16 rows) | the same | the same | green |

Why each new tag is right:

| Requirement | What it states | What the tests assert |
|---|---|---|
| FMT-TAB-003 | The replacement keeps a tab in a comment, a literal, and disabled text, and at the end of a comment or of the text of a directive that is no region | Active: tabs inside comments and quoted strings, and the rows "End of a comment", "End of a message", "End of skipped text". Inactive: the disabled line of every row, tabs inside comments and quoted strings, and the ends of the "Error", "Warning", "Shebang", and "File-based program directive" rows |
| FMT-CLEAN-011 | The preparation phase turns a tab behind a directive's last token into four spaces and keeps one at the end of the directive's text | Active: the row "End of a line behind a token" for the first half, the three "End of" text rows for the second. Inactive: the ends of the same four rows for the second half |

The other half of row 12, the removal in the output of the whole pipeline, is asserted by `DirectiveLineEndWhitespaceTests` (`tests/Reihitsu.Formatter.Test/Regression/Cleanup/`), which was already tagged FMT-CLEAN-011 and which this run does not change:

| Text that ends in a tab | Test |
|---|---|
| comment, message, skipped text | WhitespaceAtTheEndOfEveryActiveDirectiveIsRemoved |
| `#:` and `#!` | WhitespaceAtTheEndOfEveryInactiveDirectiveIsRemoved |
| tab kept by every phase before the cleanup phase, then removed (message, string that is not closed) | EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace, also tagged FMT-TAB-002 and FMT-TAB-003 |

## Scenarios (bug fix)

_N/A._ The lane is a behavior change.

## Not covered, and why

- **A new test for row 12:** not written; the tests above pin both halves (`squad/coverage-first.md`).
- **The other tests of this run that keep a tab in a directive's text:** not tagged with the two IDs. They are derived from the examples of FMT-TAB-002 and RH5601, not from row 12, and the finding does not name them.
- Everything else as in `05-test-implementer.md` and `07-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5601UseTabsCorrectlyFormatterTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEndWhitespaceTests"
scripts/test.sh --project architecture
```

Results on this commit: 46, 88, and 368 passed, 0 failed. The format command changed nothing.

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
