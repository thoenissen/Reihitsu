Role: implementer
Commit: 473bc8179aae15fa8da19f72ef0d2e3cef1dd5cf
Verdict: tests pass

For the amendment of batch 3 only (RH5119-001 clarified, RH5119-005 new). No prompt or handover carried an intended fix. Before the change, the `RH5119` filter gave 10 failed, 72 passed of 82: the 10 tests `11-test-implementer.md` names.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.cs` | New `internal static HasAliasKeyword`; `StartsOnLineOfPreviousElement` requires the keyword of the directive and, where the token in front ends a parsed extern alias directive, of that one too | RH5119-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs` | `GetFirstDirective` returns the first directive of the scope that has the `alias` keyword | RH5119-005, SHARED-USING-010 |

The clarified sentence of RH5119-001 (missing semicolon in front) needed no change; its tests passed before.

## Policy owners
- Whether a parsed directive has the `alias` keyword: `rg "HasAliasKeyword|AliasKeyword\.IsMissing" src` — one owner, the RH5119 analyzer; its code fix calls it.
- Which token ends a header element: `SyntaxTokenPositionUtilities.EndsHeaderElement`, unchanged (decision 9 of `00-lead.md`).

## Production diff size
Run: 8 files changed, 290 insertions(+), 10 deletions(-) in `src`. This change: 2 files, 29 insertions(+), 11 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
| Command | Result |
|---|---|
| `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5119"` | 82 passed |
| `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH5119"` | 4 passed |
| `scripts/test.sh --project architecture` | 368 passed |

The Debug build of the solution has 0 warnings and 0 errors. The Analyzer self-hosting tests were not run again: this change touches neither the rule page nor the package README.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
