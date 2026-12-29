Role: spec author
Commit: 3a78eef
Verdict: change doc written

Files: `sdd/changes/2026-12/anonymous-method-brace-rule.md` (Status: Draft), `sdd/specs/analyzer/RH5207.md`, `sdd/specs/analyzer/RH5204.md`, `sdd/specs/analyzer/RH5205.md`, `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`, `documentation/rules/RH5207.md`, `src/Reihitsu.Analyzer.Package/README.MD`.

## Changed requirements

- RH5207-001 — A misplaced anonymous method block brace is reported — added
- RH5207-002 — A block on one line is not reported — added
- RH5207-003 — The diagnostic is on the opening brace — added
- RH5207-004 — The fix lays out the anonymous method — added
- RH5204 (non-goals, the reason of the requirement on unreported lines, `Uses`) and RH5205 (non-goal) — pointers to RH5207; no behavior changes

The title and message texts are in `00-lead.md` (*Maintainer answers*, 2); the resource entries do not exist yet. The code-fix title is not decided there. RH5205's is "Normalize statement lambda brace alignment".

## Examples for the tests

RH5207-001 (three examples), RH5207-002 (two), RH5207-004 (three). RH5207-003 has no example of its own; those of RH5207-001 show it. The rule page's violation and correction are the pair `RuleDocumentationExampleTests` checks.

## Examples checked

RH5207 is not built, so no example ran through it. Every example, inputs and outputs, and both page blocks were written to a fixture directory: `scripts/compile-fixture.sh` compiles all 12.

- RH5207-001, first and second example — `scripts/format.sh`: every reported brace moves into the column of the anchor. No brace of the second example moves; there, only the statements and closing brace of `e` do.
- RH5207-001, third example, and RH5207-004, last example — `scripts/format.sh` refuses the file because of the comment that spans several lines (FMT-UNSUP-026). Without that anonymous method, it keeps `/* c */ {` in the anchor's column, moves the same line from another column as a whole, and moves the brace of `delegate /* c */ {` and of `delegate { // c` to a line of its own, so the comment's line changes. `scripts/apply-fix.sh --diagnostics-only RH5104` reports every comment of both examples.
- RH5207-002, first example — `--diagnostics-only RH5417` reports all three braces. Second example — `--diagnostics-only RH5417` reports none.
- RH5207-004, first pair — `scripts/format.sh` turns the input into the output and leaves the output unchanged.
- RH5207-004, second pair — whole-document formatting also changes the surrounding code. The same input with `() =>` instead of `delegate` and the brace on a line of its own gives the shown layout through `scripts/apply-fix.sh RH5205`: the block formatted, the code around it as written.
- Rule page — `scripts/format.sh` turns the violation into the correction.
- "Before" in the change doc — `--diagnostics-only` with RH5204, RH5205, and RH5417 reports nothing for the inputs of its changes 1 and 2.

`scripts/test.sh --project architecture`: three failures remain, all because the rule and its tests do not exist yet (`AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`).

## Output questions

_None._ Every change the change doc lists is covered by the maintainer's answers 1 and 2 or by an unchanged shared requirement. The one-line block on a line of its own below `delegate`, in any column, was not shown with the question; answer 2's text, "a block written completely on one line is not reported", decides it. RH5205 does report that shape for a lambda.

## Internal choices

- "On one line" means both braces on one line, the condition of RH5417-001; the alternative, the lines the block's text covers, gives the same result and would repeat the decision.
- A brace behind `)` of a parameter list that spans lines counts as "on the line of `delegate`": the condition is the line the token in front of the brace ends on. The alternative, the line of the keyword itself, would leave that brace undecided.
- Only the opening brace is judged. A misplaced closing brace or statement under a correct opening brace is a non-goal, as in RH5205.
- The fix formats the whole anonymous method (as RH5205-003) instead of keeping its statements as parts (SHARED-FIX-013).
- No requirement for interpolations before C# 11, unlike RH5206-004: any line break in a non-verbatim interpolation there, also inside a string or a comment, is already the error CS8967, so no compiling input reaches the rule. Checked with `scripts/compile-fixture.sh --lang-version 10`.
- No withheld-fix requirement of the rule's own: an anonymous method has no attribute list (RH5205-004), and the comment, directive, and unsupported-shape cases follow from `shared/code-fixes.md`.

## Follow-up candidates

_None._
