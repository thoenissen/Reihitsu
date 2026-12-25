Role: test implementer
Commit: 44d9420, with the open merge of 738d9ca
Verdict: tests written

The three test conflicts are resolved, decision 18 is carried out, and the cases of `12-spec-author.md` are covered. Nothing is committed. `src/` still has its two conflicts and is untouched, so no test has run in the repository itself: every result below comes from a copy outside it with a provisional resolution of `src/`, which is deleted and not handed on. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## The conflicts

In each file both sides added tests at the same place. All of them are kept unchanged, this branch's first and main's behind them. Compared with this branch, each file only gains main's lines (156, 447, and 27).

| File | Kept from main | Kept from this branch |
|---|---|---|
| `Documentation/RH8305…AnalyzerTests.cs` | 4 tests | 2 new, 2 changed |
| `Documentation/RH8307…AnalyzerTests.cs` | 11 tests | 2 new, 2 changed |
| `Formatter/Documentation/RH8307…FormatterTests.cs` | 1 test | 1 new |

The four changed ones are this branch's tests of an element inside a parameter list, which is no longer reported (RH8305-002, RH8307-002; batch 1, answer 3). Main did not change them.

## Tests

*Merged* is the provisional resolution: main's side of the two comments, all other code as merged. *Everything laid out* is *Merged* with the formatter phase laying out the elements of a comment that documents nothing too. *Old layout* is `src/` of 44d9420, without main's element layout.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5205…AnalyzerTests.FixKeepsTheTextOfCommentsInFrontOfLocalFunctionsInsideTheLambda` (rewritten, was `FixLaysOutTheDocumentationElementsInsideTheLambda`) | FMT-DOC-003 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | green on *Merged*, red on *Everything laid out* |
| `RH5404…LinesAboveMembersTests.FixLaysOutTheElementsOfDocumentationCommentsWrittenBehindMembers` (new) | FMT-DOC-016, FMT-DOC-017 | the same | green on *Merged*, red on *Old layout* |
| `DocumentationCommentThatDocumentsNothingOnItsOwnLineTests.SpecExampleElementsOfACommentInFrontOfALocalFunctionStayAsWritten` (new, spec example) | FMT-DOC-003, SHARED-COMMENT-001 | `AssertRuleResult`: LF, CRLF, second pass | green on *Merged*, red on *Everything laid out* |
| `…ElementsOfTheSameCommentInFrontOfAMethodAreLaidOut` (new) | FMT-DOC-008, FMT-DOC-016, FMT-DOC-017, FMT-DOC-020, FC-003 | the same | green on *Merged*, red on *Old layout* |

I read the messages of the red runs of the RH5205 and RH5404 tests: each differs only in the end tag's line and, for *Old layout*, in the inline element's line breaks. The two formatter tests are red on the arm named, but I did not read their messages.

### Existing tests with a changed expected value

| Test | Change | Decided by |
|---|---|---|
| The RH5205 test above | `/// Second line.</remarks>` stays; no `/// </remarks>` line. Input unchanged. The tags FMT-DOC-016 and FMT-DOC-017 are gone, FMT-DOC-003 replaces them | decision 18: batch 1, answer 3, and FMT-DOC-003 |

No other expected value changed.

### Where the lost coverage went

The RH5205 test covered a code fix that lays out elements while it formats code. The RH5404 fix still does this for a declaration's documentation: a `///` comment written behind the member in front belongs to no part, so the formatter moves and lays it out (FMT-PIPE-037, fourth example). The new RH5404 test holds the same two comments there. A comment on its own lines above a member keeps its text in that fix (FMT-PIPE-037), so it could not carry the test.

## Tests that merged cleanly

- I went through the code below each `///` comment main's new tests add: outside the RH5205 test, the comments stand in front of members and types, or behind a member. The exception is one comment in front of a `}` in `DocumentationAdjacentElementTests`, whose test is green. So the RH5205 test was the only one whose value this change alters.
- This branch's tests that the filters below select are green with main's element layout; for the others I rely on the spec author's complete run (`12-spec-author.md`).
- I found no output that nothing decides.

## What ran, and against which code

In the copy, Release, on *Merged*, with the test files as staged:

| Project | Scope | Result |
|---|---|---|
| analyzer | RH8301 to RH8309, RH5205, RH5404 | 1111 passed |
| formatter | filter below | 2845 passed |
| core | `Comment` | 260 passed |
| architecture | complete | 368 passed |

The RH5205, RH5404 (lines above members), RH8305, and RH8307 tests and the class `DocumentationCommentThatDocumentsNothingOnItsOwnLineTests`, on the two other arms:

| Arm | Analyzer | Formatter |
|---|---|---|
| *Everything laid out* | 8 failed, 328 passed | 5 failed, 7 passed |
| *Old layout* | 25 failed, 311 passed | 1 failed, 11 passed |

These results do not prove the implementer's resolution. Run the filters again on it. The complete analyzer and formatter projects did not run here; the spec author ran them on its own provisional resolution, where the RH5205 test was the one failure.

## Not covered, and why

- **Each of FMT-DOC-016 to FMT-DOC-020 alone in a comment that documents nothing**: all of the element layout of whole comments goes through one call site, `NormalizeDocumentationText`, which skips such a comment through `DocumentationCommentUtilities.IsLeftAsWritten`. One test covers them.
- **RH8305 and RH8307 on a comment that documents nothing; inline elements at the top level**: pinned by `SpecExampleCommentsThatDocumentNothingAreNotReported` and by main's `VerifyNoTopLevelInlineElementIsReported`.
- **New layout in a comment that sorting moves above its directive** (FMT-USING-006): the same call site; the kept text is pinned by this branch's `UsingDirectiveDocumentationCommentTests`.
- **The complete analyzer and formatter projects**: left to the validator.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH830|FullyQualifiedName~.RH5205|FullyQualifiedName~.RH5404"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationComment|FullyQualifiedName~DocumentingComment|FullyQualifiedName~DocumentationElement|FullyQualifiedName~UsingDirective|FullyQualifiedName~ReihitsuFormatterNode|FullyQualifiedName~FinalLineBreakTests|FullyQualifiedName~GluedComment"
scripts/test.sh --project core --filter "FullyQualifiedName~Comment"
scripts/test.sh --project architecture
```

`scripts/format.sh`, run in the copy on the six test files, changed nothing.

## Follow-up candidates

_None._
