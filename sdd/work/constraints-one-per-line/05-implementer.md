Role: implementer
Commit: 53b36d5 (the working tree on top of it; this handover is in the same commit as the code)
Verdict: tests pass

The prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5128…Analyzer.cs` | New analyzer | RH5128-001, -002, -003, -005 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5129…Analyzer.cs` | New analyzer | RH5129-001, -002, -003, -006 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5130…Analyzer.cs` | New analyzer | RH5130-001, -002, -003, -005 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/ConstraintClauseLayoutCodeFixProviderBase.cs` | New base of the three fixes. Construct: the clause; parts: its constraints; the formatter lays out the lines above a part (`keepsLinesAboveParts: false`). Its own guard is `ReihitsuFormatter.FindUnsupportedSyntax(clause)`, decided once per clause; every other withheld case comes from `ReihitsuCodeFixProviderBase` | RH5129-004, RH5129-005, RH5128-004, RH5130-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5128…`, `RH5129…`, `RH5130…CodeFixProvider.cs` | New; each passes its analyzer, ID, and title to the base | RH5128-004, RH5129-004, RH5130-004 |
| `src/Reihitsu.Analyzer/Core/SeparatedListLineUtilities.cs` | New; the reading of a partly wrapped list that RH5127 held privately, now generic | RH5127-001, -002, RH5129-001, -002 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5127…Analyzer.cs` | Calls that helper instead of its private copy; no change of behavior intended | RH5127-001, -002 |
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | Only the summary of `IsPartlyWrapped`: names RH5129 next to RH5127 as a rule that does not use it | none |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln` | Entries of the three rules, with the texts of the change doc | RH5128, RH5129, RH5130 |
| `sdd/specs/analyzer/RH5129.md` (header), `sdd/specs/README.md` (its row) | `ConstraintClauseLayoutCodeFixProviderBase` added to the code owners, because RH5129-004 and RH5129-005 state the layout it implements | none |

The formatter is unchanged.

## Policy owners
- Partly wrapped list, `rg "HoldsLineBreak|sharesLine|IsPartlyWrapped" src --type cs`: `SyntaxNodeUtilities.IsPartlyWrapped` (RH5102, RH5109: compares start lines and counts a line break in a comment) and the private code of RH5127, whose reading RH5129-001 and RH5129-002 need. The latter is now `SeparatedListLineUtilities`, used by RH5127 and RH5129.
- Line break in a gap: `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`. Comment or directive in a gap: `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`. Syntax error in the file: `SyntaxTreeErrorVerdictCache`. All reused.
- Layout around parts, `rg "FormatAroundPartsAsync" src --type cs`: `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, reused.
- Layout of a constraint clause, `rg "TypeParameterConstraintClause" src --type cs`: `GenericConstraintLineBreakRewriter` and `GenericConstraintContributor` in the formatter; the fixes predict nothing of them.

## Production diff size
`git diff --shortstat origin/main -- src`: 14 files changed, 701 insertions(+), 51 deletions(-) (it includes the three README rows of the spec author). New types besides the six rule types: `ConstraintClauseLayoutCodeFixProviderBase`, `SeparatedListLineUtilities`.

## Deleted special cases
_N/A._

## Tests run
- Before the change, as handed over: the analyzer test project does not compile, 18 × CS0246 for the six missing types.
- `scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH5127|FullyQualifiedName~RH5128|FullyQualifiedName~RH5129|FullyQualifiedName~RH5130"`: 711 passed, 0 failed.
- `scripts/test.sh --project architecture --configuration Debug`: 375 passed, 0 failed.
- `scripts/test.sh --project analyzer --no-build --configuration Debug --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting|FullyQualifiedName~ResourcesTests|FullyQualifiedName~PackageMetadata"`: 22 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~ConstraintClauseLayoutCodeFixCost|FullyQualifiedName~WrappedListAnalysisCost"` (Release): 31 passed, 0 failed; the Formatter part of the selection holds no matching test.
- `scripts/format.sh` ran over the changed C# files before the tests.

## Disputed tests or scope
No test is disputed. Scope, for the lead:

- `RH5127…Analyzer.cs` is a production path the handovers do not name. It changed so that RH5129 does not copy its check; its tests and its cost tests pass.
- Two new shared types, both named above. `SeparatedListLineUtilities` runs in the analysis only and is named in no spec, as a general-purpose utility.

## Architecture findings
_None._

## Follow-up candidates
Nothing new.
