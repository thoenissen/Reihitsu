Role: test implementer
Commit: 5f40fc1
Verdict: tests written

30 new test cases are red, 21 new ones and the 37 existing ones of the class are green.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Documentation/RH8204DoNotUsePlaceholderElementsAnalyzerTests.cs`. "NoFix" is `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` (LF and CRLF, documentation modes `Parse` and `Diagnose`).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleNoCodeFixForSlashInLineOfSingleLineComment` | RH8204-004 | NoFix | red |
| `VerifySpecificationExampleNoCodeFixInDelimitedComment` | RH8204-004 | NoFix | red |
| `VerifySpecificationExampleNoCodeFixForPairsThatWouldBeHarmless` | RH8204-004 | NoFix | red |
| `VerifySpecificationExampleCodeFixForSlashOrAsteriskOnOneSideOfTagAlone` (LF, CRLF) | RH8204-004 | `VerifyFixAllInOneIterationWithEndOfLine` | green (2) |
| `VerifyNoCodeFixWhenStartTagKeepsSlashOrAsteriskApart` (four pairs) | RH8204-004; FC-001, FC-003 | NoFix | red (4) |
| `VerifyNoCodeFixWhenEndTagKeepsSlashOrAsteriskApart` (four pairs) | RH8204-004; FC-001, FC-003 | NoFix | red (4) |
| `VerifyNoCodeFixWhenEmptyElementKeepsSlashOrAsteriskApart` (four pairs) | RH8204-004; FC-001, FC-003 | NoFix | red (4) |
| `VerifyNoCodeFixWhenElementWithoutContentKeepsSlashOrAsteriskApart` (four pairs) | RH8204-004; FC-001, FC-003 | NoFix | red (4) |
| `VerifyNoCodeFixForWrappedOrPrefixedTagThatKeepsCharactersApart` | RH8204-004; FC-027 | NoFix | red (4) |
| `VerifyNoCodeFixInCommentThatSharesItsLineWithCode` | RH8204-004 | NoFix | red |
| `VerifyCodeFixForSlashOrAsteriskOnOneSideOfTagAlone` | RH8204-004; FC-003 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | green (13) |
| `VerifyCodeFixForSlashesOrAsterisksThatWouldNotMeet` | RH8204-004; FC-002 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | green (6) |
| `VerifyFixAllStopsAtElementThatKeepsCharactersApartAfterEarlierFix` | RH8204-004, SHARED-FIX-002; FC-007, FC-008 | `VerifyEachFixAllApplicationWithEndOfLine`, LF and CRLF, then NoFix on the result | red (4) |
| `VerifyFixAllLeavesElementThatKeepsCharactersApartUnchanged` (LF, CRLF) | RH8204-004; FC-008 | `Verify` with markup allowed in the fixed state | red (2) |

The red cases fail on the missing refusal: 24 with "No code fix may be offered for the diagnostic at ...", four because Fix All also fixes the last element (`//// text` for `///<placeholder/>/ text`), two because the single fixes give `a b// c d` for `a b/<placeholder>/ c</placeholder> d`.

A NoFix test with several elements stops at the first one offered a fix, so today only the first element of each specification example, and of `VerifyNoCodeFixInCommentThatSharesItsLineWithCode`, was seen failing here. That a fix is offered today for each other one is taken from 02 and 03, which ran them one by one; the tests assert every element.

The green cases hold on the unchanged code and pin the side of the boundary that must stay.

## Scenarios (bug fix)

Not a bug-fix run; both inputs of the issue are in the first two specification examples.

## Not covered, and why

- Existing tests with a changed output: none. A `git grep` over `tests/` and `src/` for a `/` or `*` directly next to a `<placeholder>` tag, diagnostic markup and a prefix included, had no hit before this commit. No existing test was changed.
- The three elements 02 lists as harmless (*Refuse option*) are asserted as withheld, as RH8204-004 now says.
- Letters or spaces on both sides of a tag, white-space content, nested elements, one Fix All pass over a nested element: pinned by the existing tests of the class, such as `VerifySpecificationExampleReplacesPlaceholderWithItsContent`, `VerifySpecificationExampleKeepsContentAsWritten`, and `FixAllRemovesNestedPlaceholdersInOnePass`.
- An element without an end tag of its own: pinned by the `VerifyNoCodeFixForPlaceholderWithoutEndTag...` and `...ClosedByEndTag...` tests.
- Documentation mode `None`: nothing is reported, pinned by `VerifyNoDiagnosticsWhenDocumentationModeIsNone`.
- Malformed XML in the result: RH8204-004 excludes it, and it is a registered candidate in `00-lead.md`, so today's output is not pinned.
- Matrix *Both sides of a removed token*, FC-004, FC-005, FC-019 to FC-021: a documentation comment holds no comment or directive in the gap of a tag; its members reduce to the characters on each side, covered above.
- Formatter classes, *Cost on the analyzer path* (FC-046), and the remaining matrices: the change adds a check of the fix registration that is constant per element, and no layout, rename, move, or type is involved.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8204DoNotUsePlaceholderElementsAnalyzerTests"
scripts/test.sh --project architecture
```

Results: analyzer filter 30 failed, 58 passed; architecture 368 passed, so RH8204-004 now counts as covered.

## Follow-up candidates

_None._
