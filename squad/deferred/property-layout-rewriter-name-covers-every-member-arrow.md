# `PropertyLayoutLineBreakRewriter` lays out the arrow of every expression-bodied member, not only of properties

| | |
|---|---|
| Kind | cleanup |
| Component | formatter line-break phase (FMT-BREAK-026) |

## Input

- `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/PropertyLayoutLineBreakRewriter.cs`: the code owner of FMT-BREAK-026, which now joins or places the `=>` of methods, local functions, constructors, finalizers, operators, and conversion operators as well as of properties, indexers, and accessors.
- The name is repeated in `sdd/specs/formatter/line-breaks-attributes-accessors.md` (code owner), `sdd/specs/README.md`, `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs`, and `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/PropertyLayoutLineBreakRewriterTests.cs`, which calls the private `CollapseExpressionBody` by reflection.

## Output today

No behavior differs; the name no longer states the rewriter's scope. Checked by reading the rewriter and FMT-BREAK-026 after the change that widened it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | issue #2098 | #2376 |
