Role: implementer
Commit: 419817d
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/AttachedPartGapUtilities.cs` | New `OpensArgumentList` names the `(` of every argument list, an attribute's included; `IsAttachedPartGap` includes it. `StartsAttachedPart` gives the same answers as before. | RH5124-001, FMT-BREAK-107, FMT-UNSUP-014 |
| `PrecheckPhase.cs`, `AttachedPartLineStartRewriter.cs`, `ListElementInteriorJoinRewriter.cs` | Comments only. Through `IsAttachedPartGap` the precheck now refuses trivia in an attribute's gap, and the join of that gap moves from the list-element join to `AttachedPartLineStartRewriter`, its one owner. | FMT-UNSUP-014, FMT-BREAK-107, FMT-BREAK-015 |
| `RH5124…Analyzer.cs`, `RH5125…Analyzer.cs` | New. A line break inside a comment's text does not count (`SyntaxTriviaUtilities.AreSeparatedByEndOfLine`). | RH5124-001 to -003, RH5125-001 to -003 |
| `RH5124…CodeFixProvider.cs` | New, on `AttachedPartLineBreakCodeFixProviderBase`. Outside a chain it moves the parenthesis, then the formatter lays out the list. | RH5124-004 to -007 |
| `RH5125…CodeFixProvider.cs` | New, built like the RH5107 fix, with one verdict per list. | RH5125-004, RH5125-005 |
| `AttachedPartLineBreakCodeFixProviderBase.cs` | Two virtual members for a part outside a chain, `MayJoinOutsideChain` and `JoinOutsideChainAsync`; RH5115 and RH5116 keep the defaults. | RH5124-004, RH5124-007 |
| `FluentChainCodeFixHelper.cs` | `FindChainNodeWithLinks` moved here from the base and extended to argument lists and to an object creation at a chain's root. | RH5124-005 |
| `ConstructPartsCodeFixUtilities.cs`, `RH5118…CodeFixProvider.cs` | The gap check of the RH5118 fix moved here as `MayLayOutAroundArguments`, together with the check for unsupported syntax; RH5118, RH5124, and RH5125 share it. | RH5118-004, RH5124-007, RH5125-005 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln` | Texts, severities, and rule pages of both rules. | change doc, *Texts* |

Decision 6: the fix shifts no later line itself. The formatter moves an argument's later lines only when it moves the argument's first token, so for a list that starts on the parenthesis's line the fix puts the last line break of the gap behind the parenthesis, with the first argument in its old column. The layout-only mode then sees `M(⏎ x => …` and does the whole move.

Decision 7: both helpers were moved, neither was copied.

## Policy owners

- Which `(` opens an argument list: `rg -n "AttributeArgumentListSyntax" src -g '*.cs'` — `AttachedPartGapUtilities`. `TightTokenUtilities.OpensListOfTypeOrDeclaration` still names the attribute's `(` for the spacing on one line, which is another decision. Every other hit reads a list's arguments or its closing parenthesis.
- Which chain a part belongs to: `rg -n "GetOutermostChainNode" src -g '*.cs'` — `FluentChain` for the walk, `FluentChainCodeFixHelper` for the chain of an attached part. The RH5111 fix calls the walk for an assignment, which is another decision.
- Which gaps of an argument list withhold a fix: `rg -n "ContainsUnjoinableTrivia\(child" src -g '*.cs'` — `ConstructPartsCodeFixUtilities` only.

## Production diff size

`16 files changed, 606 insertions(+), 90 deletions(-)`, the package README of the spec author included. New types: the two analyzers and the two code fix providers.

## Deleted special cases

None in production code, as the change doc says; I found no further one.

## Tests run

Before the change, the formatter command of `05-test-implementer.md`: 37 failed, 325 passed. The Analyzer test project did not compile, because the types did not exist; I did not run the CLI test before the change.

After it, each with `scripts/test.sh --configuration Debug`:

| Project and filter | Result |
|---|---|
| analyzer: RH5124, RH5125, AttributesArgumentList, RH5107Comma, RH6025, RH5115, RH5116, RH5118, RH6006 | 895 passed |
| analyzer: `Reihitsu.Analyzer.Test.SelfHosting` | 16 passed |
| cost: RH5124, RH5125, RH5118, `WrappedListAnalysisCostTests` | 22 passed |
| formatter: Unsupported, OpeningBracketSpacing, ArgumentListLineStart, AttachedPart, ListElementInterior, Attribute | 5672 passed |
| formatter: LineBreaks, Precheck, Parts, Layout, Idempoten | 8780 passed |
| cli: `CommentOrDirectiveInFrontOfAnAttachedPart` | 8 passed |
| core: AttachedPart, TightToken, Chain | 70 passed |
| architecture | 375 passed |

Only documentation comments changed after these runs, apart from the self-hosting run, which came last.

`scripts/apply-fix.sh RH5124` on a file of my own (named arguments, spaces inside the parentheses, a nested list, an interpolation, a `?.` chain with a lambda) gave the specified layouts under LF and CRLF. It offered no fix for a raw string argument with a comment behind the statement, as SHARED-FIX-017 asks.

## Disputed tests or scope

- Two shared helpers with other consumers changed: the base class of the RH5115 and RH5116 fixes, and `IsAttachedPartGap`, which the precheck, two line-break rewriters, and `TightTokenUtilities` read. The handovers name both.
- No test is disputed.

## Architecture findings

_None._

## Follow-up candidates

_None._
