Role: spec author
Commit: a3e9aa6
Verdict: text written

Scope: decision 12 of `00-lead.md` only. The only file changed is `sdd/formatter-architecture.md`. No spec, change doc, rule page, code, or test was touched. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2250

### Changed requirements
_None._ No requirement changed. `sdd/formatter-architecture.md` now describes the ownership that FMT-BREAK-070/071 add:
- **`LineBreakPhase` row, "Decisions it owns":** gains the line start of the unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do` when it shares the header's line. It also gains the line start of the `while` of a `do` whose body is not a block (FMT-BREAK-070, FMT-BREAK-071). The row states that `if`/`else` bodies are not part of this decision.
- **`LineBreakPhase` row, policy/guards column:** gains `LineBreakContainedBlockRewriter.GetEmbeddedStatement`/`EnsureEmbeddedStatementStartsLine`. Both members exist at a3e9aa6.

## thoenissen/Reihitsu#2232

### Changed requirements
_None._ The pipeline paragraph of `sdd/formatter-architecture.md` describes how the node-level entry point lays out a target from its first token's column. It now adds the depth anchor of FMT-PIPE-024:
- `FormatNodeInDocumentAsync` passes the line-start column for the `if` of an `else if` on its `else`'s line (FMT-PIPE-036).
- It passes the first label's column for a statement on its label's colon line (FMT-PIPE-041).
- The indentation phase lays out the lines it places by the depth from that anchor, and the first token keeps its column.
- The owners are named: `ReihitsuFormatterHelpers.ComputeDepthAnchorColumn`, and `SyntaxTokenPositionUtilities.GetFirstLabelOnLine` as the single owner of "first label on the line", which the RH3208 fix reads too (decision 4).

## Whole run

### Examples for the tests
_None._ This is a documentation edit with no examples.

### Examples checked
_None._ There are no examples. Every member named in the edit was checked with `rg` against `src` at a3e9aa6.

`dotnet test tests/Reihitsu.ArchitectureTests -c Debug` passed: 331 passed, 0 failed. I ran it directly because `scripts/test.sh --project architecture` builds the whole solution, and that build fails for reasons outside this edit (next section).

### Output questions
_None._

### Internal choices
- I documented the depth anchor in the pipeline paragraph, where the node-level column mechanism is already described, and not in the `IndentationPhase` row. The alternative was the row, but that row lists only whole-document decisions.

### Follow-up candidates
These are observations for the lead. They are not caused by this edit, and both are in the run's own diff:
- **Release build fails:** `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs(19,5): error IDE0032: Use auto property`. This is the implementer's new `GapNormalizer` property. `scripts/test.sh` builds Release by default, so CI will likely fail on it. → for the cleaner or implementer in this run, not a follow-up issue.
- **Debug build of the solution failed while the parallel test implementer was working:** `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineLabelTests.cs(114,15): error CS0103: The name 'VerifyFixAllAndThreeSingleFixes' does not exist`. This is probably work in progress → for the test implementer.
