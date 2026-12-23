Role: auditor
Commit: 2732875bdc72026bea1dc333c940d2dbac4eddb7
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `2732875`, base `1787428` (`git ls-remote origin refs/heads/main` and the merge base are the same commit). The diff holds the 20 paths the handovers describe. `scripts/lane-check.sh behavior-change`: "LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change".

Besides tracing, a harness outside the repository ran the head's and `main`'s analyzer assemblies:

- 25,000 generated sources, each with documentation mode `Parse` and `None`, LF or CRLF, most of them code that does not parse. RH3201 was compared with an oracle written from RH3201-001 to RH3201-003 alone: no difference. RH5033 to RH5049 and RH7501, whose rules use the changed helper, were compared with `main`: no difference. No analyzer threw. This covers comments around skipped tokens, which `06-implementer.md` leaves unverified.
- `scripts/apply-fix.sh RH3201` on five fixtures, on the head and on `main`: every fixture converged, no invalid result.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | RH3201-001 and RH3201-002 with the code fix; decision 9 of `00-lead.md`; change doc, *Visible output changes* | FC-008 | – | undecided output | Fix All and the single fixes give different results for an empty comment behind an empty multi-line comment on one line, against SHARED-FIX-002. Details below | Ask it as an output question; list the answered output in the change doc |
| 2 | medium | `CommentPositionUtilities.GetDocumentingCommentsStart` and `IsDocumentingComment`; `CommentBlockLines.AddToken` | FC-046 | – | PR-introduced | Three inputs that `main` analyzes in linear time now take quadratic time, one of them in rules this run is not about. Details below | Decide by a cheap check that the token starts a declaration before scanning the trivia, as `main` did; see below |

### 1 — Fix All and the single fixes disagree

```csharp
class C
{
    // First.
    {|RH3201:/*
    */|} {|RH3201:/* */|}
    // Second.
    int _a;
}
```

- Fix All removes both comments. The single fixes from the top stop after the first one: `/* */` then stands alone between two comment lines, is not reported, and stays. Shown by a test in a copy of the head (`FixedCode` with `/* */`, `BatchFixedCode` without it): passed.
- On `main`, both ways remove both comments, so the change introduces the difference for this input.
- SHARED-FIX-002, unchanged, demands that the result of Fix All "MUST equal the result of applying those single fixes one after another", and gives as its reason that Fix All gives what the user reaches one at a time from the top.
- Decision 9 calls the output decided by answer 2A. 2A decides which comments are reported, not that the two ways of fixing may differ. `squad/maintainer.md`, *Ask unless an example decides it*, names a kept output that contradicts the main statement of an unchanged requirement as a case the lead does not resolve itself. The reason the change doc records for 2A points the other way: "the result does not depend on whether the comments are fixed together or one at a time".
- The single-fix result is a visible change, and the change doc does not list it (`sdd/README.md`, *Change docs*: every change).

Class: a starting diagnostic that an earlier fix, in document order, turns into a paragraph break.

| Member | Result |
|---|---|
| multi-line, then `/* */` | fails; held on `main` |
| multi-line, then several `/* */` | fails: the single fixes leave `/* */ /* */`; held on `main` |
| multi-line, then `//` | fails; failed on `main` as well |
| `/* */`, then multi-line | holds in document order |
| runs of empty lines at an edge of a block; an empty multi-line comment on the line above | hold: the comment left over is not reported on the starting code |
| an empty comment that shares its line with code, a directive, or a comment that has text | hold: the rest of the line stays |

### 2 — Quadratic analysis where `main` is linear

Best of three runs on Release builds, in milliseconds, with 500 / 1000 / 2000 / 4000 comments:

| Input | `main` | Head |
|---|---|---|
| RH5038, `/** a */` lines in an argument list, mode `Parse` | 9 / 16 / 31 / 86 | 48 / 103 / 126 / 306 |
| RH5038, `///` lines in an argument list, mode `None` | 11 / 20 / 26 / 42 | 9 / 32 / 121 / 328 |
| RH5036, `///` lines in front of a statement, mode `None` | 3 / 4 / 8 / 15 | 6 / 22 / 85 / 191 |
| RH3201, one empty `//` in the file and a `///` line in front of each `.M()` of a call chain | 1 / 2 / 3 / 6 | 7 / 25 / 95 / 324 |
| RH3201, the same with `/** y */` in front of each `+` of a sum | 1 / 1 / 3 / 5 | 3 / 12 / 46 / 177 |

- Rows 1 to 3: `IsDocumentingComment` on `main` checks the token first and stops where it starts no declaration. Now it scans the documentation comments in front of the token first, once per comment. Every rule on `CommentPositionAnalyzerBase`, and RH5048, reaches it. A `dotnet build` without `GenerateDocumentationFile` runs the analyzers with the mode `None`, where each `///` line is a comment of its own.
- Rows 4 and 5: `AddToken` asks `GetDeclarationStartingWith` for each token with a documentation comment in front of it, and that calls `GetFirstToken` on a parent whose depth grows with the chain. RH3201 did not do this before; the other rules already did (RH5036 on the last input: 173 ms on `main` and on the head).
- Members that hold: `///` lines separated by `//` in front of a member (quadratic on `main`, linear now); `///` lines without a separator in front of a member, mode `None` (quadratic on both, not worse); long chains with `//` comments; nested parentheses; many comments and multi-line comments on one line; skipped tokens.
- No test covers a failing member. The two cost tests use the separated `///` lines and many comments on one line.
- Suggested change: in `IsDocumentingComment`, check that the token starts a declaration before the scan. In `GetDeclarationStartingWith`, reject a node whose `FullSpan.Start` differs from the token's before calling `GetFirstToken`; that also removes the older cost of the other rules. Add a cost test for `/** */` lines in front of a token that starts no declaration, and one for a chain with a documentation comment per link.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Own line is an empty line (`IsParagraphBreak`) | every token, trivia, and directive that touches the line, the lines of multi-line comments included | RH3201-002, *empty line* | agrees; code, directive, comment with text, `/** */`, and multi-line comment on both sides of the comment tested | ok |
| Line is a comment line of the block (`IsCommentLineOfBlock`) | the whole neighbouring line, and every line of each comment on it | RH3201-002, *follows code*, *shares its last line with code* | agrees; first and last line of the file bounded | ok |
| Comment follows code (`_isBehindCode`) | from the last code to the comment, across tokens, ended only by a line break outside comments | `SyntaxTriviaUtilities.EndsLine` | agrees, also behind directives, disabled text, and `///` comments that carry their line break | ok |
| Comment documents a declaration (`GetDocumentingCommentsStart`) | the leading trivia of the token, read backwards | SHARED-COMMENT-001; `main`'s forward scan | same answers in the generated sources, both documentation modes | ok; its cost is finding 2 |
| Comment is empty (`IsEmptyComment`) | the text of the comment | RH3201-001, RH3201-003 | agrees; unterminated comments excluded | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comment is empty | `CommentBlockLines.IsEmptyComment`; `rg "IsEmptyComment\|Substring\(2\)"` finds no other for comments | one owner |
| Which comment documents a declaration | `CommentPositionUtilities` (`GetDocumentingCommentsStart`, `IsDocumentingComment`), used by `CommentBlockLines`, `CommentPositionAnalyzerBase`, RH5034, RH5048 | one owner |
| Which empty line is a paragraph break | `CommentBlockLines`; the text-based check of the analyzer is gone | one owner |
| What ends a line | `SyntaxTriviaUtilities.EndsLine`, reused | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Rows of `RH3201EmptyLineBetweenCommentsTests` that use `VerifyDiagnostics` | RH3201-001, RH3201-002 | a missing or an extra diagnostic | exact markup, `//` and `/* */`, LF and CRLF, `Parse` and `None` | adequate |
| `FixRemoves...` (3) | RH3201-005, SHARED-FIX-002 | another text, or a second Fix All application | exact text, single fixes and Fix All | adequate |
| `SeveralEmpty...` (2), `EmptyLineNextToAnEmptyCommentOnTwoLinesIsNotReported` | output after convergence | another number of applications or another result | fixed iteration counts, LF and CRLF | adequate |
| `EmptyCommentThatIsNoEmptyLineIsReportedBetweenCommentLines`, rows with an empty comment on two lines | the diagnostics only | – | the fix results, where single fixes and Fix All differ, are not pinned | depends on finding 1 |
| `EmptyLinesBetweenTripleSlashLinesAreAnalyzedInLinearTime` | FC-046 | ratio above 20 | with `main`'s forward scan per comment put back in a copy of the head, it fails with ratios of 36 and 42 | adequate for its input; finding 2 names the inputs without a test |
| `EmptyCommentsOnOneLineAreAnalyzedInLinearTime` | FC-046 | ratio above 20 | same helper | adequate for its input |
| Three rewritten tests and one moved tag in `RH3201CommentsMustContainTextAnalyzerTests` | answers 1A, 3A, 4A | exact markup and text | `Verify`, `VerifyCodeFixUnderBothLineEndings` | adequate |

Every changed expected value is decided by an answer or by a decision that follows an answered pattern; the one exception is finding 1. The sentence on the rule page is the maintainer's choice (second batch, 3A).

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-005, FC-019, FC-020, FC-021, FC-022, FC-027 — traced or constructed; the guards agree with the spec on both sides of each boundary, and the generated sources show no difference.
- FC-007 — each fix silences its own diagnostic; the comment left over at an edge is not reported on the starting code, decided by decision 6.
- FC-015, FC-016 — one owner per policy (above); no sibling shape or private copy keeps the old text-based check.
- FC-017, FC-033, FC-034, FC-035 — the expected values follow from the spec; the rows keep the reported shapes, line endings, and documentation modes.
- FC-031 — every changed summary describes the new code; no `TODO`, no tracker number.
- FC-044 — SHARED-COMMENT-001 is read from the syntax tree; no computed result is modelled.
- FC-004, FC-006, FC-009, FC-018, FC-023 to FC-026, FC-028 to FC-030, FC-036, FC-045 — the code fix is unchanged, and the diff rewrites, renames, and types nothing.
- FC-010 to FC-014, FC-032, FC-038, FC-039, FC-041 to FC-043 — no formatter phase, formatter input, handled node type, or precheck shape is involved.
- FC-037 — the lane needs no text-only proof.
- FC-040 — retired.

The new type and its size fit the job: analysis code only, one responsibility, built only when a file holds an empty comment. No edit lies outside the run's scope.

## Architecture findings

_None._

## Hints

- A single `///` line in front of a declaration's first token costs `GetFirstToken` once per enclosing node there, which is older than this change and bounded by the nesting depth.

## Follow-up candidates

_None new._ The one in `00-lead.md` stands.
