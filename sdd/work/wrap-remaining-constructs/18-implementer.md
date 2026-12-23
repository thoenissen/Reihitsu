Role: implementer
Commit: 393efe0
Verdict: tests pass

One mechanism serves thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230, so everything stands here once. The answer to question 14 (array sizes stay as well) arrived during the work and is included.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/WidthWrap/WidthConstructSurroundings.cs` | New fact `IsInIndexOrSize`, handed down by the existing walk. `IsDirectlyInIndexOrSize` is the one place that names the brackets that count and the delimiters that end them; braces end it in `Enter`, like a tuple | FMT-BREAK-101 |
| `src/Reihitsu.Formatter/Pipeline/Core/WidthWrap/WidthConstruct.cs` | `Create` returns no construct for a binary, conditional, or binary pattern node with that fact | FMT-BREAK-101 |
| `src/Reihitsu.Core/DeclarationModifierUtilities.cs` (2 places), `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/GenericConstraintLineBreakRewriter.cs` (1 place) | Indexes the rewrite broke are joined; layout only | FMT-BREAK-101 |

Commits: 562469f (index), 34d98c5 (joins only), 53e1c97 (array size). 562469f and 34d98c5 alone fail the Release build with RH7103 (member order in `WidthConstructSurroundings.cs`); 53e1c97 repairs it.

A bracketed argument list of any parent counts: apart from an index, only a fixed buffer's size is one. `SyntaxNodeUtilities.IsIndexArgumentList` is therefore not needed here.

## The joins

The places were not searched by eye. The parent of 19ae016 was formatted in a worktree with the new formatter and compared with 19ae016. The difference is exactly five places in four files, in `src` only, all of them indexes; nothing in `tests`, and no array size. It was the same after the array size was added.

- Three of the five are joined in 34d98c5.
- The other two (`UsingDirectiveOrderingRewriter.cs`, `ReihitsuFormatter.SplitField.cs`) no longer exist: the split of 7f76f4f replaced that code. Both files are unchanged.
- `scripts/format.sh --force src tests scripts` after the joins, run twice: 0 of 2441 files formatted each time.
- `scripts/verify-text-only.sh --base HEAD --head worktree` before the commit: PASS, 2 files, layout only.

## Policy owners

`rg -n "BracketedArgumentListSyntax|ArrayRankSpecifierSyntax" src/Reihitsu.Formatter`: `WidthConstructSurroundings` is the only owner of the decision for the wrap. The other hits decide joins, spacing, or columns.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 368 files, 6469 insertions, 2096 deletions. This step (`3b30e60..HEAD`): 5 files, 41 insertions, 9 deletions; no new type.

## Deleted special cases

_N/A._

## Tests run

Release, on 393efe0, after handovers 19 and 20 were committed. `scripts/build.sh`: 0 warnings, 0 errors.

| Command (`scripts/test.sh --no-build`) | Result |
|---|---|
| `--project formatter` (without the cost tests) | 12842 passed, 0 failed |
| `--project architecture` | 367 passed, 0 failed |
| `--project selfhosting --filter "FullyQualifiedName~FormatterSelfHostingTests\|Name~RH2008\|Name~RH2111\|Name~RH7103"` | 6696 passed, 0 failed |
| `--project analyzer --filter "FullyQualifiedName~RH3202\|FullyQualifiedName~RH5307\|FullyQualifiedName~RH0001"` | 590 passed, 0 failed |
| `--project cli --filter "FullyQualifiedName~MaximumLineLength\|FullyQualifiedName~MaxLineLength\|FullyQualifiedName~FormatCommandHandler\|FullyQualifiedName~ProgramTests"` | 330 passed, 0 failed |

Not run: the cost tests, the rest of the Analyzer and CLI projects, and Core, Playground, and Tooling. `Reihitsu.Core` changed in layout only.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._

## Processes

My runs left no process behind. Eight build servers are still running and were not stopped, because their environment names another role: 926, 966, 1051, 1752, 2440, 8158, and 8159 belong to the spec author, 9296 to the test implementer.
