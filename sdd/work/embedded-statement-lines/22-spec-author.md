Role: spec author
Commit: 29404cc (merge of origin/main 6890905 into 3e2217f)
Verdict: spec written

Task: decision 23 in `00-lead.md`. Resolve the merge conflicts, renumber the run's FMT-BREAK-070 to FMT-BREAK-073 and its FMT-BREAK-071 to FMT-BREAK-074 in `sdd/`, and commit the merge. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Merge

- `sdd/specs/requirement-ids.txt`: both sides kept. The ledger now lists FMT-BREAK-070, 071, 072 (`main`, #2382, `sdd/changes/2026-12/token-alone-joins.md`) and then FMT-BREAK-073, 074 (this run).
- `sdd/formatter-architecture.md`, `LineBreakPhase` row: I took `main`'s row (its new joins of `..`, `yield`/`goto`/directive heads, and declaration/directive `;`) and added this run's two insertions to it. The first is the embedded-statement / `do`-`while` clause behind "in enum member lists," which now cites FMT-BREAK-073 and FMT-BREAK-074. The second is `LineBreakContainedBlockRewriter.GetEmbeddedStatement`/`EnsureEmbeddedStatementStartsLine` behind `BracePlacer`. The run's pipeline-order paragraph (FMT-PIPE-036/041 anchors) merged cleanly and contains no FMT-BREAK-07x.
- `00-lead.md` went into the merge commit exactly as the lead left it.

## Changed requirements

- FMT-BREAK-070 → FMT-BREAK-073: "The unbraced embedded statement of a loop, `using`, `lock`, or `fixed` starts its own line". Renumbered, text unchanged.
- FMT-BREAK-071 → FMT-BREAK-074: "The `while` of a `do` whose body is not a block starts its own line". Renumbered, text unchanged.

Every renumbered occurrence in `sdd/` outside `sdd/work/`:

- `sdd/specs/formatter/line-breaks-statements.md`
  - line 15: the non-goal names both IDs.
  - line 1086: heading of FMT-BREAK-073.
  - line 1297: heading of FMT-BREAK-074.
  - line 1304: two references to 073.
  - line 1306: two references to 073.
- `sdd/specs/analyzer/RH5403.md`
  - line 12: the `Uses` row (073).
  - line 360: the body text (073).
- `sdd/specs/formatter/switch-case-braces.md`
  - line 8: the `Uses` row (073).
  - line 161: FMT-SWITCH-003's clarification (073).
- `sdd/changes/2026-12/embedded-statement-lines.md`
  - line 7: Affected requirements, three occurrences (073 added, 074 added, FMT-SWITCH-003 "the line break of FMT-BREAK-073 counts").
- `sdd/formatter-architecture.md`
  - line 25: the `LineBreakPhase` row (073, 074).
- `sdd/specs/requirement-ids.txt`
  - the run's two entries, now 073 and 074.

`main`'s uses of 070-072 are unchanged. They all mean `main`'s joins and sit only in `main`'s files: `token-alone-joins.md`, `line-breaks-joins.md`, `horizontal-spacing.md`, `indentation.md`, `line-breaks-lists-expressions.md`, `line-breaks.md`, `unsupported-syntax.md`. None of the run's files had any, and `main` did not touch the run's four spec/change files.

`sdd/work/` (including `00-lead.md` and earlier handovers) still says 070/071. Those are historical notes and were not changed.

## For the next roles (not done here: src/ and tests/ are outside my job)

In each file below, every FMT-BREAK-070 / FMT-BREAK-071 belongs to this run. `main`'s copy of these files has no 070-072. Change 070 to 073 and 071 to 074.

Test implementer: `[Requirement]` tags and doc comments.
- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/EmbeddedStatementLineBreakTests.cs`
  - doc comments at lines 29, 91, 143, 194, 229, 281, 326, 846, 881.
  - tags at lines 34, 95, 147, 198, 234, 286-287, 331-332, 429-430, 512-513, 598-599, 637-638, 682, 724, 772-773, 798, 851, 885, 918, 953, 1008-1009.
- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ChainedContinuationKeywordTests.cs`
  - lines 272-273 (070, 071).
- `tests/Reihitsu.Formatter.Test/Regression/Spacing/LabelColonSpacingTests.cs`
  - line 817 (070).
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.cs`
  - line 804 (070).

Cleaner:
- `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakContainedBlockRewriter.cs`
  - doc comments at lines 60, 160, 176 (070) and 178 (071).

Architecture tests (`scripts/test.sh --no-install --project architecture` on the merge result): 330 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` reports "FMT-BREAK-073: no test covers it" and "FMT-BREAK-074: no test covers it". This is expected until the test implementer retags. I did not fix it.

## Examples for the tests

FMT-BREAK-073 and FMT-BREAK-074. Their examples did not change; only the IDs did.

## Examples checked

None re-run: the example text is unchanged. Only the IDs changed.

## Output questions

_None._

## Internal choices

_None._ The numbering follows decision 23.

## Follow-up candidates

_None._
