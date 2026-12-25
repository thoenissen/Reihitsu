Role: test implementer
Commit: f7393ea
Verdict: tests written

Decision 29: finding 6 and the hint of `33-auditor.md`, and one more unpinned check that the mutation run found (RH5203). This adds to the earlier test implementer handovers. The prompt named the mutation for RH5402 (`guardSpan = default`), which `33` proposes too; it carried no intended fix and no hoped-for verdict. No production code and no spec was edited.

## Tests

Every test asserts that the diagnostic is reported and that no code fix is offered, under LF and CRLF. "Expected now" is the result on the unchanged production code.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5402 `NoFixIsOfferedForABraceBehindACommentInsideAnInterpolatedString` | RH5402-003, SHARED-GAP-001 | `VerifyNoCodeFixIsOffered`, once per line ending | passes |
| RH5407 `NoFixIsOfferedForABodyWhoseDocumentationCommentContinuesOntoALaterLineInsideAnInterpolatedString` (`/** */`) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | passes |
| RH5203 `NoFixIsOfferedForAnArgumentBehindACommentOnItsLineInsideAnInterpolatedString` | RH5203-003 | `VerifyNoCodeFixIsOfferedUnderBothLineEndings` | passes |

The RH5203 test is not on the worklist. RH5203 is named by none of `19`, `31`, `32`, and `33`, and it is the same class as finding 6, so I added the test instead of only reporting it.

### Isolation

One throwaway clone outside the repository, now deleted, held one switch per check and left SHARED-FIX-017 on. Each row is one run with that check alone removed, over the test classes of RH5203, RH5401, RH5402, RH5404, RH5407, RH5419, RH7004, RH7309, RH8305, RH8307, RH8309, and RH8402 (1691 tests; all pass with no check removed). The RH5203 test was written after these runs, and its row is a second run over the RH5203 class.

| Check removed | Result |
|---|---|
| RH5402, `guardSpan = default` | exactly the new RH5402 test fails, a fix was offered |
| `StatementBracesCodeFixProviderBase`, the `/** */` kind in `bodyEnd` | exactly the new RH5407 test fails, a fix was offered |
| RH5203, `StartsLine` in the registration | **no test failed before the new test**; with it, exactly that test fails (37 in the class) |
| RH5404, a comment in front of the declaration's own semicolon | 4 existing cases fail |
| `DocumentationCommentCodeFixUtilities.CanLayOutElement`, documentation behind code (RH8305, RH8307) | 4 existing cases fail |
| RH8309, documentation behind code | 6 existing cases fail |
| `AttributeListCodeFixUtilities`, a comment on its own line between the brackets (RH5401, RH5419) | 12 existing cases fail |
| RH7004, a comment in the semicolon's leading trivia | 2 existing cases fail |
| RH7309 `ChangesDocumentedDeclaration` | 4 existing cases fail |
| RH8402, a leading comment that is no copyright header | 2 existing cases fail |

The RH5203 test ran in the clone with the helper for every documentation mode. The committed test has the same input and uses the helper of its class, which runs `Parse` under both line endings.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **`IsWhitespaceOnly`** in `WhitespaceSpanRemovalCodeFixProviderBase` and `RemoveWhitespaceRunCodeFixProviderBase` was not mutated: it checks the reported span itself, not a gap for comments.
- **RH3001 `HasSafeOperandTrivia`** was not mutated: it refuses directives, disabled text, and skipped tokens, and keeps comments.
- **RH6016 and RH6021** were not mutated: `33` names them and holds them by reading.
- **How the checks were found:** by `rg` over `src/Reihitsu.Analyzer.CodeFixes` for comment and trivia checks and for the helpers that hide one, compared with the four handovers by rule and class name. A check behind a helper whose name does not show it could still be missing. RH5203 was such a case: `33` states that every check was compared, and its list does not hold it.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH5402|ClassName~RH5407|ClassName~RH5203"
scripts/test.sh --project architecture
```

Results: 89 of 89 and 368 of 368 pass. The Release build of the solution shows 0 warnings.

## Output questions

_None._

## Follow-up candidates

_None._
