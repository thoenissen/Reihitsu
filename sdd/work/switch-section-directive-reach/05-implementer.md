Role: implementer
Commit: 6704036
Verdict: tests pass

No prompt text pointed at an intended fix or a hoped-for verdict.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `SwitchCaseBraceRewriter.cs` | New guard `CanDirectiveBreakBraces` with the four conditions; `SectionCarriesDirectives` stays the first. `HasConditionalDirectiveBetweenBraces` runs once per switch, only when the switch is to be braced, and its result gates the other three conditions; `DeclaresLocalOrLabel` reuses `GetDirectlyDeclaredLocalNames` (FMT-SWITCH-014) | FMT-SWITCH-010 |
| `BlockWrapTriviaUtilities.cs` | New shared checks `CanBeContinuedBehindIfDirective` and `ContainsConditionalDirective`, moved from `ControlFlowBraceTransform` | FMT-SWITCH-010, FMT-STRUCT-003 |
| `ControlFlowBraceTransform.cs` | Its three private checks are deleted; it calls the shared ones, output unchanged | FMT-STRUCT-003 |
| `sdd/formatter-architecture.md` | `SwitchCaseBracePhase` row names the new guards | - |

The checks went into `BlockWrapTriviaUtilities`, not beside `ReihitsuFormatterHelpers.StartsConditionalGroup` as the skeptic suggested: that class states that phases do not use it, and the former is what both brace-inserting phases share already.

## Policy owners

`git grep -n "IfStatementSyntax { Else: null }\|ContainsConditionalDirective\|CanBeContinuedBehindIfDirective" -- src`

- Whether an `#if` can continue the code in front of a new brace: `BlockWrapTriviaUtilities.CanBeContinuedBehindIfDirective`, the only owner; callers `ControlFlowBraceTransform`, `SwitchCaseBraceRewriter`.
- Whether a conditional directive stands in a span: `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary` (Core), reached by both through `BlockWrapTriviaUtilities.ContainsConditionalDirective`.
- What a section declares directly: `SwitchCaseBraceRewriter.GetDirectlyDeclaredLocalNames`, the only owner.

## Production diff size

 3 files changed, 113 insertions(+), 64 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Before the change: the `SwitchCaseBrace` filter had 22 failures of 198, as handed over (the RH5205 test was not run red again). After it, in Debug, build with 0 warnings:

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SwitchCaseBrace|FullyQualifiedName~SwitchSectionDirective|FullyQualifiedName~EmbeddedStatement|FullyQualifiedName~ControlFlowBrace"`: 301 passed, 0 failed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambda|FullyQualifiedName~RH7501|FullyQualifiedName~RH5010"`: 301 passed, 0 failed
- `scripts/test.sh --project architecture`: 368 passed, 0 failed

## Disputed tests or scope

_None._

## Architecture findings

_None._ The skeptic's finding (lead decision 4) is resolved by the shared checks.

## Follow-up candidates

_None._
