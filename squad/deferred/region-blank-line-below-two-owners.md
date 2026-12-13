# The blank line below a region directive (SHARED-BLANK-006) is decided in Core and again in the formatter

| | |
|---|---|
| Kind | cleanup |
| Component | `RegionDirectiveBlankLineUtilities` (RH5032 analyzer and fix, RH5024–RH5027), formatter blank-line phase (`BlankLineRegionDirectiveRewriter`) |

## Input

- `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs`: `RequiresBlankLineBelow(bool isEndRegion, bool doesLineBelowBeginWithCloseBrace)` (the `#endregion`-before-`}` exemption) and `IsMissingRequiredBlankLineAfter`, which reads the facts from the text; used by `RegionDirectiveBlankLineAnalyzerBase`, `RegionDirectiveBlankLineCodeFixProviderBase` (RH5032) and `FollowsRegionDirectiveRequiringBlankLine` (RH5024–RH5027).
- `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineRegionDirectiveRewriter.cs`: `EnsureBlankLineAfterRegionDirectives` decides the same on trivia, with its own exemption (`ownsClosingBoundary && EndRegionDirectiveTrivia`, which covers `}` and the end of the file).

The sibling rule for the line above (SHARED-BLANK-005) already has one Core decision, `IsMissingRequiredBlankLineBefore(bool, bool, bool)`, that the formatter calls with facts it reads from trivia.

## Output today

The two agree on every probe the issue lists. Each probe was run with `scripts/format.sh --dry-run` and `scripts/apply-fix.sh --diagnostics-only RH5032 <dir>` (LF and CRLF): wherever RH5032 reports a directive the formatter inserts exactly one blank line below it, and nowhere else.

| Line below the directive | RH5032 | Formatter |
|---|---|---|
| `// comment` behind `#region` | reported | blank line inserted |
| `#pragma warning disable` behind `#region` | reported | blank line inserted |
| `#if DEBUG` behind `#region` | reported | blank line inserted |
| `#region Inner` behind `#region Outer`; `#endregion // Outer` behind `#endregion // Inner`; a member behind `#endregion // Outer` | 4 reported | 4 blank lines inserted |
| region directives inside `#if NEVER` (inactive) | not reported | unchanged |
| `#endregion` on the last line, with and without a final line break | not reported | unchanged |
| `}` behind `#endregion` | not reported | unchanged |
| `// trailing` then `}` behind `#endregion` | reported | blank line inserted |

Observed on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-03 | issue #1574 | #1573 |
| 2026-11-12 | statement blank-line fixes converge in one application | #1683 |
