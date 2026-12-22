Role: spec author
Commit: d1a9325 (merge of `origin/main` cbf45cd74522003103ca1dd8b9a46cebffa2b6fe into the renamed branch 5b6ca9c)
Verdict: text written

## Changed requirements

- FMT-BREAK-075 (was FMT-BREAK-073 on the branch) — An `orderby` clause is on one line or one ordering per line — renumbered
- FMT-BREAK-076 (was FMT-BREAK-074 on the branch) — A nullable type's `?`, a pointer type's `*`, and a type argument list's `<` join the token in front of them — renumbered
- FMT-INDENT-041 — unchanged

The rename touches 28 files and 94 lines. Substituting the new IDs back gives the previous commit's files byte for byte, so no line changed apart from the ID. `00-lead.md` keeps the old IDs, which it describes.

## Merge

- Conflicts: the three named files, and `requirement-ids.txt`, where both sides added two lines. Long lines and `Uses` rows were merged word by word against the merge base c4d9a26.
- For `formatter-architecture.md`, `RH5403.md`, `pipeline.md`, and `indentation.md`, the word diff of the merge to each parent equals the other side's word diff to the merge base.
- FMT-BREAK-073 and FMT-BREAK-074 now name only `main`'s requirements.
- No text of either side misstates the other's behavior, so none was corrected. Checked: the ownership table (it states both), FMT-BREAK-063, FMT-BREAK-051's bullet on the empty statement, FMT-SWITCH-003, FMT-PIPE-017/018/024/035/036/041, and RH5403-003.

## Examples checked

- Release build: 0 warnings. Tests, `--no-build`: architecture 331, analyzer 1294, formatter 616, cli 167, tooling 45, cost (`LongExpressionCostTests`) 30; all passed.
- `format.sh`: an unbraced `while` body behind a label that holds a wrapped `orderby` clause and a split `List<int?>` moves below the label's line, and both are joined; the second pass changes nothing. The same holds for these shapes in loop headers and a `do` body, and for an unbraced loop inside a lambda in an ordering.
- `apply-fix.sh RH5403`: in a `foreach` header, `orderby xs.Count(z => { while (z > 0) z--; return true; }),⏎-y` is joined, as FMT-PIPE-035 states: the line break FMT-BREAK-073 would write inside the kept lambda does not count. A labeled `foreach` with a wrapped `orderby` clause gets its braces under the label.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
