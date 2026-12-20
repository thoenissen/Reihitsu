# The attribute rules' scope check is written in the analyzer base and in both code-fix bases

| | |
|---|---|
| Kind | cleanup |
| Component | `AttributeTargetRuleAnalyzerBase.IsAttributeListInScope` and the scope checks of the two attribute code-fix bases |

## Input

`IsAttributeListInScope` in `src/Reihitsu.Analyzer/Base/AttributeTargetRuleAnalyzerBase.cs`, and the same check written out in the two attribute-target code-fix bases under `src/Reihitsu.Analyzer.CodeFixes`.

## Output today

The copies differ: only the analyzer copy excludes a lambda's own attribute list (SHARED-ATTR-027). No defect follows, because a lambda's own list is never reported, so no fix runs on it. Checked by reading the three methods.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | attribute-list-line-breaks | #2325 |
