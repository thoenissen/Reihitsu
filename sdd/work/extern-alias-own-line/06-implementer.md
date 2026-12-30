Role: implementer
Commit: 085cde9be95564aa9b098a6165115d8f034bbd0c
Verdict: tests pass

No prompt or handover carried an intended fix. Before the change, `Reihitsu.Analyzer.Test` did not compile, with CS0246 for the two missing types only, as `05-test-implementer.md` says.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.cs` | New: reports each directive of a file or namespace on the line of the header element in front of it | RH5119-001, RH5119-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs` | New, Fix All: replaces the gap with a line break and the indentation; withheld when the gap holds anything but whitespace | RH5119-003, RH5119-004 |
| `src/Reihitsu.Core/UsingDirectiveOrderingUtilities.cs` | `GetLineIndentation` takes a `SyntaxNode` instead of a `UsingDirectiveSyntax`; summary updated; same logic | SHARED-USING-010 |
| `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs` | Summary of `EndsHeaderElement` names RH5119-001 | none |
| `src/Reihitsu.Analyzer/AnalyzerResources.resx`, `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx`, `CodeFixResources.cs` | Texts of batch 2, answer 2A | none |
| `Reihitsu.sln`, `.editorconfig` | Rule page entry; severity line | none |

## Policy owners
- Which token ends a header element: `rg "EndsHeaderElement" src` — one owner, `SyntaxTokenPositionUtilities`; used by the RH5114 and RH5119 analyzers, `TargetAttributePlacementAnalyzerBase`, and `MemberLineStartRewriter`.
- Whether a directive shares the line: `rg "StartsOnLineOfPreviousElement" src` — one method per rule, RH5114 and RH5119; each code fix calls the one of its analyzer. RH5114's also accepts a using directive in front whose semicolon is missing.
- Indentation of a split-off directive: `rg "\.GetLineIndentation\(" src` — one owner, `UsingDirectiveOrderingUtilities`; the hit in `DocCommentElementNormalizer` is a different decision (XML elements).
- Whether a gap is only whitespace: `rg "IsWhitespaceOnly\(" src` — `FormattingTextAnalysisUtilities`, reused. `TargetAttributePlacementCodeFixProviderBase.HoldsOnlyWhitespace` and `StatementBracesCodeFixProviderBase` hold token-based checks of the same kind; not touched.

## Production diff size
8 files changed, 272 insertions(+), 10 deletions(-) (`src`, the README row of the spec author included). New types: the analyzer and the code fix provider, both already named in the spec and in the index.

## Deleted special cases
_N/A._

## Tests run
| Command | Result |
|---|---|
| `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5119"` | 65 passed |
| `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH5119"` | 3 passed |
| `scripts/test.sh --configuration Debug --project analyzer --filter` RH5114, `AnalyzerResourcesTests`, `CodeFixResourcesTests`, `AnalyzerPackageMetadataTests` | 79 passed |
| `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~UsingDirectiveOrderingUtilitiesTests"` | 36 passed |
| `scripts/test.sh --project architecture` | 368 passed |
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"` | 16 passed |

After these runs only the line wrapping of the `GetLineIndentation` summary changed; the Debug build of the committed tree has 0 warnings and 0 errors.

## Disputed tests or scope
- Scope: the parameter type of the public `UsingDirectiveOrderingUtilities.GetLineIndentation` is widened. Its other consumers, the RH5114 fix and `UsingDirectiveOrderingRewriter`, are unchanged.
- The guard of RH5119-004 is wider than the requirement's words: it checks for whitespace only, so a comment in the gap also withholds the fix by itself. SHARED-FIX-017 withholds it for those inputs anyway, so no output differs.

## Architecture findings
_None._

## Follow-up candidates
- Cleanup (deferred register): `ApplyCodeFixAsync` of the RH5114 and RH5119 fixes is the same except for how the first directive of the block is found. The indentation and line-ending decisions already have one owner each.
- `RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.TryGetEditablePreviousToken` reads all diagnostics of the tree for every fix it registers. `05-test-implementer.md` measured that pattern as quadratic for RH5119 (ratio 74, bound 20) on a file with a syntax error in every gap; it was not measured for RH5114. No user code is damaged. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.
