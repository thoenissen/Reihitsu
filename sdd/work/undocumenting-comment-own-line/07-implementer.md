# Handover — implementer

Role: implementer
Commit: 82445b73bd5118eba7c0eec6fbe4fb81d0465d77
Verdict: test disputed

Every requirement of the change is implemented. All tests pass except two whose fixture or expectation contradicts a spec (see *Disputed tests or scope*). The prompt carried no intended fix, suspected cause, or hoped verdict; the lead's decisions name classes only.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Core/CommentLineUtilities.cs` (new) | The one owner of which leading trivia of a token stands on the line of the code in front, in every documentation mode | SHARED-COMMENT-013 |
| `Reihitsu.Core/DocumentingCommentUtilities.cs` | `IsDocumentationOfNothing`; `IsReadAsDocumentation` moved here from `CommentTouchUtilities`; in the mode `None`, a `///` or `/** */` comment behind a member (trailing trivia there) counts as documentation of the next declaration, as it does when parsed | SHARED-COMMENT-001 |
| `Reihitsu.Core/DocumentationCommentUtilities.cs` | `IsLeftAsWritten` covers every `///` that documents nothing and needs no source text; `IsKeptBehindSource` removed; continuation markers are aligned in a detached comment too | FMT-DOC-003, FMT-DOC-013 |
| `Reihitsu.Core/SyntaxNodeUtilities.cs` | `ContainsNonDocumentationCommentOrDirective` removed with its last caller, and its two unit tests in `SyntaxNodeUtilitiesTests` with it | RH5306-001 |
| Formatter: `KeptDocumentationComments`, `IndentationRewriter`, `RawStringLineShifts`, `BlankLineTokenCleanupRewriter`, `CleanupPhase`, `DocumentationCommentFormattingPhase`, `UsingDirectiveOrderingPhase`/`Rewriter` | Comments that document nothing are settled on lines of their own too; their later lines are aligned and moved while settled; the using phase no longer normalizes text; blank lines are removed only below documentation of a declaration; the dead `///` branch of the cleanup phase is gone | FMT-DOC-003, FMT-DOC-014, FMT-BLANK-010, -011, -018, FMT-CLEAN-006, FMT-USING-006, -010, FMT-INDENT-008 |
| RH8301, RH8304, RH8305, RH8307, RH8302, RH8303, RH8308 analyzers | Report only comments that document a declaration; RH8303-002 names only `{` | the rules' specs, SHARED-COMMENT-001 |
| RH3201 analyzer, `CommentBlockLines`, fix | Every empty line of a `///` run and every empty `/** */` that document nothing; the fix works on the reported span and keeps the line break behind a `///` that follows code | RH3201-001 to -008 |
| RH5020 analyzer | Every ordinary comment, one verdict in every mode; a comment on the previous token's line exempts nothing | RH5020-001 to -004 |
| RH5306 analyzer | Any comment inside, on its own line in front, or behind `]` on its line withholds the report | RH5306-001 |
| `BlankLineCodeFixUtilities`, `StatementShouldBePrecededByABlankLineCodeFixProviderBase` | The blank line goes below the comments of the previous line, for every statement rule, RH5030, and RH3208 | SHARED-STMT-004, -006, SHARED-AFTERBRACE-001 |
| `StatementBracesCodeFixProviderBase` | The line ends of header and body are read from the whole gap | SHARED-BRACE-002, -003 |
| RH5114, RH5203, RH3102, RH7004 fixes | RH5114 keeps every comment of the gap in front; RH5203 moves own-line comments of every kind; RH3102 and RH7004 are withheld for a parsed comment behind the `;` | RH5114-003, RH5203-003, RH3102-004, RH7004-007 |
| `sdd/formatter-architecture.md`, `sdd/specs/README.md`, `sdd/specs/shared/comment-placement.md` | Description of `KeptDocumentationComments` and of the documentation-comment phase; `CommentLineUtilities` as code owner | — |

Unchanged on purpose, tests green: RH5101, RH5102, RH5107 to RH5109, RH3103, RH7102, RH7103, RH7107 to RH7109.

## Policy owners

- `rg "CountLeadingTriviaOnPreviousLine|GetPreviousLineEnd|HoldsDocumentationCommentOfPreviousLine" src -g '*.cs'` — one definition, `CommentLineUtilities`; the private copy in `KeptDocumentationComments` is gone.
- `rg "IsDocumentationOfNothing|IsReadAsDocumentation|IsOrdinaryComment\(" src -g '*.cs'` — `DocumentingCommentUtilities`. `TriviaListUtilities.IsOrdinaryComment` (formatter) is an older check of the trivia kind alone, correct on settled trees.

## Production diff size

34 files changed, 793 insertions(+), 475 deletions(-). New type: `CommentLineUtilities`.

## Deleted special cases

- `KeptDocumentationComments`: the condition that a comment on a line of its own is not settled.
- `UsingDirectiveOrderingPhase`: the second run of the text normalization.
- `CleanupPhase`: the `///` branch for the line break at the end of the file.
- RH5114 fix: the refusal for a documentation comment in the gap.

## Tests run

Release, complete projects, on the committed tree:

| Project | Result |
|---|---|
| architecture | 368 passed |
| core | 1149 passed |
| cli | 703 passed, 1 skipped |
| formatter | 14395 passed, 1 failed (disputed) |
| analyzer (self-hosting tests included) | 21053 passed, 1 failed (disputed) |

Beyond the tests: fixtures outside the repository, with RH3201, RH5002, RH5003, RH5005, RH5020, RH5030, RH5114, RH5203, RH5405, RH5406, RH8303 under LF and CRLF, and one formatter fixture compared with its `//` twin and formatted twice (stable). Their results match the specs; RH5005 and RH5406 found nothing to report in them, and not every rule of the shared statement base was tried.

## Disputed tests or scope

1. `UsingDirectiveHeaderBlankLineTests.LineOfSpacesBelowDocumentationCommentEndsTheHeader` expects no blank line between `/// Doc` and `using System;`. The comment documents nothing, so FMT-BLANK-010 keeps the blank line. Its sibling `EmptyLineBelowDocumentationCommentEndsTheHeader`, with the same input apart from the spaces, was changed to expect it; this one was missed. The expected text needs one blank line below `/// Doc`.
2. `RH5020CommentsShouldBePrecededByABlankLineAnalyzerTests.DocumentationOfADeclarationIsNotReported`: line 10 of the fixture is `// note` directly below `int _d;`, an ordinary comment that RH5020-001 reports whatever stands below it. The fixture needs a blank line above `// note`, or a marker on it.

I changed neither.

## Architecture findings

None.

## Follow-up candidates

None new. Seen and already covered or bound to a spec:

- `squad/deferred/three-star-comment-taken-for-documentation.md`: RH5020, RH3201, RH8302, RH8303, and RH8308 now read `/***` as the compiler does. The rules that call `DocumentingCommentUtilities.IsOrdinaryComment` still take it for documentation.
- `squad/deferred/rh3201-fix-joins-detached-doc-comment.md`: unchanged, no spec decides it.
