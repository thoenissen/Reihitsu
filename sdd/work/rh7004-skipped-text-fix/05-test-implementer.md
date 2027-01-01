Role: test implementer
Commit: 3e117a3 (production change 332784f)
Verdict: tests written

Scope: decision 5 of `00-lead.md` only. One test method changed; its source and expected text are byte for byte those of `03-test-implementer.md`, and no shared helper changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7004UsingDeclarationsShouldNotBeUsedSkippedTextTests.FixAllCorrectsOnlyTheDeclarationBehindTheSkippedText` (LF, CRLF) | RH7004-009, SHARED-FIX-003, FC-008 | `Verify`, `TryApplyCodeFixAsync`, `TryApplyCodeFixAtAsync`, `VerifyNoCodeFixIsOffered` | green |

What `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` checks, and where the test checks it now:

| Check of the helper | In the test |
|---|---|
| Marked diagnostics of source and result; one single fix and one Fix All (document, project, solution) give the expected text | the same `Verify` call with the same settings |
| The single fix on the raw text gives the expected text, line endings included | `TryApplyCodeFixAtAsync` at the `using` of the last declaration, compared exactly |
| No fix is offered on the result | `VerifyNoCodeFixIsOffered`, which also checks the marked diagnostic again |

Added: `TryApplyCodeFixAsync` on the raw source gives `null`, so no fix is offered for the first declaration.

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| The changed test on 332784f's production code | LF, CRLF | single fix, Fix All | passes | as expected |
| The changed test on the production code of 332784f^ (temporary worktree, removed) | LF, CRLF | single fixes in turn | fails | The first declaration is rewritten too; expected: kept. The steps behind the `Verify` call are not reached there |

The whole class: 33 passed. Architecture tests: 375 passed.

## Not covered, and why
- Everything else of the matrix: unchanged, see `03-test-implementer.md`.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7004UsingDeclarationsShouldNotBeUsedSkippedTextTests"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._
