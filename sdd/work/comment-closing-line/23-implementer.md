Role: implementer
Commit: 2995715
Verdict: tests pass

Repair round 2, finding 1 of 20. My session carried background messages of the user to the coordinator; I took nothing from them. The prompt held no intended fix or suspected cause beyond decision 15.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/ReihitsuFormatter.SplitField.cs`, `CreatePhaseInput` | Where members are left out behind a kept token whose trailing trivia ends on the closing line of a comment over several lines, the copy gets one line break there: behind the type's `{` for members left out in front of the target, in front of the type's `}` for members left out behind it. The span of the first of those members starts one character later, so a reported location still maps to the document. Summary and parameter text updated. | FMT-PIPE-039, RH7101-008 |

The break is on the braces because neither is written back: the target's own trivia, which is, stays untouched. It is written as LF; the preparation phase converts it (FMT-PIPE-019). Where no such comment stands in front of a left-out member, the copy is the same as before.

Size: 21 lines of code and comment, not "a few". There are two places (in front of and behind the target), and each needs the line break and the shift of the location; without the shift, `RefusedCommentInTheTargetIsReportedInsteadOfTheCommentInFrontOfAMemberLeftOut` would report a location one character off. No new type, method, or guard in another component.

## Policy owners
`rg -n 'EndsOnClosingLineOfComment|IsMultiLineDelimitedComment' src -g '*.cs'`: whether trivia ends on such a closing line is decided by `SyntaxTriviaUtilities.EndsOnClosingLineOfComment` (Core), which the change reuses. The input of the phases has one owner, `CreatePhaseInput`, read by `FindUnsupportedSyntax` and `FormatContext`.

## Production diff size
Run: 26 files changed, 255 insertions(+), 236 deletions(-). No new type. This round: 1 file changed, 25 insertions(+), 2 deletions(-).

## Deleted special cases
_N/A._ (nothing further in this round)

## Tests run
| Command | Result |
|---|---|
| `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ReihitsuFormatterFieldSplitTests"` | before: 64 passed, 15 failed, as 22 says; after: 79 passed |
| `… --project formatter --filter "FullyQualifiedName~FieldSplit\|FullyQualifiedName~CommentClosingLine\|FullyQualifiedName~UnsupportedSyntax"` | 375 passed |
| `… --project analyzer --filter "FullyQualifiedName~RH7101\|FullyQualifiedName~ClosingLine"` | 366 passed |
| `… --project cli --filter "FullyQualifiedName~CommentClosingLine"` | 1 passed |
| `scripts/test.sh --project architecture` | 368 passed |

I did not run the analyzer tests before the change; their failures are taken from 22. After all but the first row, `scripts/format.sh` wrapped one argument list of the changed file; only the first row was run again behind it.

## Comparison with main
`scripts/apply-fix.sh RH7101` on `main` (f1eb98c, temporary worktree, removed) and on the repaired tree, LF and CRLF, on two random samples of 240 files each out of 10,080 generated ones; half of each sample holds `/* p⏎q */`. Axes: the comment (`/* */` over one or several lines, `/** */` over several, `//`), what follows it (line break, blank line, `/** e */`, `///`, another comment, directive, code), the members beside the target, the gap to the target, a member on the target's line, the comment in front of or behind the target, a top-level or nested type. One pair of runs took 81 seconds.

- 960 arms: 945 the same, 14 fixed on `main` and withheld on HEAD, 1 that differed only in the tool's summary line, which the script then ignored. Where both offer the fix, the text is the same.
- In all 14, a member that shares the target's line, so is kept, has its code behind the `*/`, for example `int y; int c, d; /** p⏎q */ void M() { }`: the shape answer 1 refuses. The script computes this from the source, apart from the formatter, and also checked that HEAD offers no fix wherever it applies: no exception.
- An earlier run of 1,500 files is only partly usable: the `main` side ran out of memory after 1,099 arms. In the 1,098 compared, 18 differ, all from `fixed` to no fix; I looked at one of each of the 5 groups, and all are of the kind above.

The samples do not cover every combination.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
