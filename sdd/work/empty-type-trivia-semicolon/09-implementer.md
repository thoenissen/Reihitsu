Role: implementer
Commit: <see git log: "Implementer: withhold empty-type fix where the removal puts the containing closing brace at a line start">
Verdict: tests pass

Repair round for `00-lead.md`, *Decisions taken* 12 (SHARED-EMPTY-009). My prompt carried no intended fix, suspected cause, or hoped-for verdict. The three withholding tests were red before the change, as 08-test-implementer.md reports.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | New public `PutsContainingClosingBraceAtLineStart(BaseTypeDeclarationSyntax)`: true when the declaration owns a semicolon behind its closing brace, the next token is a `}`, only whitespace lies behind the semicolon on its line, and the gap's last comment, directive, or disabled text ends its line. The "ends its line" decision is extracted from `BuildTriviaBehindRemovedSemicolon` into the private `EndsAtLineBreak`, which both now call, so the removal and the guard share one statement of it (FC-015). `BuildTriviaBehindRemovedSemicolon`'s behavior is unchanged. | SHARED-EMPTY-009 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs` | Registration also withheld when `PutsContainingClosingBraceAtLineStart` holds. This is one call site in the shared base, so it covers RH5412–RH5416 and RH5418. | SHARED-EMPTY-009 |

The guard is a cheap syntactic check: a token kind, the semicolon's trailing trivia, and the gap's trivia. A comment behind the semicolon (`; /* x */ }`) does not withhold, because the removal puts the comment at the line start and not the brace (SHARED-EMPTY-009: "neither does … a comment"). `} /* note */; }` does not withhold, because the gap does not end its line.

## Policy owners

- **Whether the removal puts what stood behind the semicolon at a line start.** Searched with `rg -n 'EndsAtLineBreak|EndsWithLineBreak\(inFront' src`. There is one owner, the private `EndsAtLineBreak` in `EmptyTypeDeclarationSemicolonAnalysisUtilities`, with two callers: `BuildTriviaBehindRemovedSemicolon` and `PutsContainingClosingBraceAtLineStart`.

## Production diff size

- `git diff --shortstat origin/main...HEAD -- src` before this round: 3 files changed, 271 insertions(+), 115 deletions(-).
- This round: 2 files changed, 56 insertions(+), 10 deletions(-). Most of that is XML documentation.
- No new type. There is one new public member on an existing Core utility.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyContaining|FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifySpecificationExampleOfContainingClosingBrace"` gives `Passed! - Failed: 0, Passed: 10`.
- `scripts/test.sh --configuration Debug --project analyzer` gives `Passed! - Failed: 0, Passed: 14958`.
- `scripts/test.sh --configuration Debug --project core` gives `Passed! - Failed: 0, Passed: 1006`.
- `scripts/test.sh --configuration Debug --project formatter` gives `Passed! - Failed: 0, Passed: 9152`.
- `scripts/test.sh --configuration Debug --project architecture` gives `Passed! - Failed: 0, Passed: 282`.

`scripts/format.sh` ran over both changed files and changed nothing. The Debug build reports no warning in either file.

## Disputed tests or scope

_None._ The guard sits in the shared base, so it covers every kind through one call site. 08-test-implementer.md's condition for asking for per-kind cells (a per-kind override) does not apply.

## Architecture findings

_None._

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
