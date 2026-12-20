Role: implementer
Commit: <sha>
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict; there was nothing to ignore.

Commits: c36345a5 (production change), the separation-point split commit after it (method size, member order; no behavior change), and the self-hosting reformat commit (blank lines only).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineMemberSpacingRewriter.cs` (new) | Subphase that visits every member list FMT-BREAK-007 names (compilation unit, block and file-scoped namespace, class, struct, interface, record, union, extension block): one blank line between two members at the gap's separation points; two top-level statements left to the statement rules; two declarations of one field group (`const` / `static` / instance fields, static / instance field-like events; kind and `const`/`static` only) get no blank line: gap with a directive or disabled text left as written, comment in front of the second → blank line above the first comment of the gap, comment only in front of the first → author's kept, otherwise the blank lines are removed. Behind the last using directive of a scope (next element: first file attribute list or first member) the blank line goes at the last separation point; behind the head of a file-scoped namespace (next element: first extern alias, using, or member) at the first one | FMT-BLANK-021, FMT-BLANK-022, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-026 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs` | The one owner of FMT-BLANK-026's placement: `ReadGapLines` reads the gap line by line (blank lines aside; glued comments belong to the code's first line; a code token that continues the line of the code in front gives no line, SHARED-COMMENT-012), `FindCodeStartLineIndex` finds the directive run directly above the code (non-conditional, non-region, active directives, regions aside) and returns "left as written" when only the run stands between the two pieces of code, `EndsWhatStandsAbove` / `StartsWhatStandsBelow` classify lines, `FindSeparationPoints` lists the points, and `EnsureBlankLinesAtSeparationPoints` / `EnsureBlankLineAtFirstSeparationPoint` / `EnsureBlankLineAtLastSeparationPoint` insert one blank line at every / the first / the last point that holds none | FMT-BLANK-026 (for 021, 023, 024, 025) |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineBreakSpacingRewriter.cs` | `VisitSwitchStatement`: a section behind one whose last statement ends with `}` (`EndsWithClosingBrace`) gets the blank line at every separation point; the `break` case keeps `EnsureBlankLineBeforeSection` with FMT-BLANK-006 | FMT-BLANK-025, FMT-BLANK-004 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTokenCleanupRewriter.cs` | `CollapseLeadingBlankLines` private → internal (moved to the top of `Methods` for member order), reused for the field-group removal instead of a copy | FMT-BLANK-022 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/BlankLinePhase.cs` | Registers the new subphase after the region rewriter, before statement spacing; summary updated | FMT-BLANK-021 to FMT-BLANK-024 |
| `sdd/specs/formatter/blank-lines.md`, `sdd/specs/README.md` | `BlankLineMemberSpacingRewriter` added to Code owners and to the index row | step 5 |
| 9 files under `src/Reihitsu.Analyzer*`, `tests/Reihitsu.Analyzer.Test` | Self-hosting reformat with the new formatter (`scripts/format.sh --force` over the `FormatterSourceCatalog` directories): blank line between switch sections behind a `}` section (4 analyzer files) and behind a `#pragma warning disable … // reason` above a documentation comment (5 files) — the pragma does not stand directly above the code, so it ends and the comment starts (FMT-BLANK-026). Blank lines only | FMT-BLANK-025, FMT-BLANK-026 |

## Policy owners
- Field group (const / static): `rg -n "IsConst\(|IsStatic\(" src` → `OrderingDeclarationUtilities.IsConst`/`IsStatic`/`GetMemberKind` in `Reihitsu.Core` (also used by RH7103's analyzer and fix). Reused; no copy.
- Collapse of a leading blank-line run: `rg -n "CollapseLeadingBlankLines\(" src` → `BlankLineTokenCleanupRewriter.CollapseLeadingBlankLines` only. Reused (widened to internal).
- Conditional / region / inactive directive predicates: `SyntaxTriviaUtilities.IsConditionalDirective`, `IsRegionDirective`, `IsInactiveDirective`, `EndsWithLineBreak`, `EndsLine`, `IsCommentTrivia` in `Reihitsu.Core`. Reused. `rg -n "EndIfDirectiveTrivia" src/Reihitsu.Formatter` → `ReihitsuFormatterHelpers` (FMT-PIPE-033 hidden-code check, unrelated) and the new `EndsWhatStandsAbove`.
- Separation-point placement (FMT-BLANK-026): one owner, `BlankLineEditor`, read by the member subphase and the switch-section rule.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 10 files changed, 706 insertions(+), 59 deletions(-) — of which 15 insertions are the self-hosting reformat and about 120 lines are the moved `CollapseLeadingBlankLines` (counted as insert and delete). New type: `BlankLineMemberSpacingRewriter`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "<the seven classes of 07's first command>"`: Passed 196 / Failed 0.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~LongExpressionCostTests"`: Formatter Passed 28 / Failed 0 (the two linear-growth tests are `Cost` category, so the formatter run above leaves them out).
- Every class touched by 07 (`git diff --name-only ad430e72..64075cb7 -- tests/`), one run per project, after the last production commit: Formatter Passed 1521 / Failed 0; Analyzer Passed 497 / Failed 0; CLI Passed 23 / Failed 0 (the totals 07 reports).
- `scripts/test.sh --configuration Debug --project architecture`: Passed 311 / Failed 0.
- `scripts/build.sh` (Release, `binaries/` analyzers incl. RH2008/RH2111): 0 warnings, 0 errors.
- `Reihitsu.SelfHosting.Test` not run: the default run leaves it out and a local run does not include it. The scanned directories were reformatted with the new formatter (9 files changed); CI's SelfHosting workflow is the check.

## Disputed tests or scope
- **New type** `BlankLineMemberSpacingRewriter`: the member, using-block, and namespace-head gaps had no subphase; it follows the pattern of `BlankLineStatementSpacingRewriter` and `MemberLineStartRewriter`'s visits. Named in Code owners (step 5).
- **Widened member**: `BlankLineTokenCleanupRewriter.CollapseLeadingBlankLines` is now `internal` and read by the new subphase, to avoid a copy of the collapse.
- **Self-hosting reformat outside the blank-lines code**: 9 files in `src/Reihitsu.Analyzer`, `src/Reihitsu.Analyzer.CodeFixes`, `tests/Reihitsu.Analyzer.Test` (blank lines only, required for `FormatterSelfHostingTests`). Projects outside `FormatterSourceCatalog` (Core.Test, Playground, Tooling, ArchitectureTests) were not reformatted.
- `sdd/formatter-architecture.md`'s `BlankLinePhase` row lists `BlankLineEditor` already; the new subphase is not named in its *Primary policy/guards* column. Left to the spec checker.

## Architecture findings
_None._

## Follow-up candidates
_None._
