Role: spec author
Commit: 00c9f83 (code change: 224d290)
Verdict: spec written

## Changed requirements
- FMT-PIPE-017 — clarified: the horizontal-spacing phase leaves every gap in front of a target as written. The second way now names line breaks and a tab, and the two examples with several spaces are targets the layout leaves in their column.
- FMT-PIPE-024 — clarified: the spacing phase reads the target's mark too. The text said that the indentation phase alone reads the target position.
- FMT-PIPE-010, FMT-SPACE-046 — clarified: a comment's missing space in front of a target stays missing during the layout too.
- RH5111-006 — clarified: the anchor's column is the one behind the spacing the author wrote. "As formatting the document lays it out" could be read as the old result. New example.
- `sdd/formatter-architecture.md`: the `HorizontalSpacingPhase` row, and the sentence on that phase in the pipeline paragraph.
- Change doc: the RH5111 results of row 15 as a visible output change, the decision behind them, and three affected requirements.

## Examples for the tests
RH5111-006: `a  .B?.B`, `a[0,  1]?.B`, `(a+a)?.B`, `a/* c */ ?.B`.

## Examples checked
- RH5111-006 and the change doc's new section: `compile-fixture.sh` compiles input, Before, and After. `apply-fix.sh RH5111`, LF and CRLF: the current code writes After, `origin/main` writes Before.
- FMT-PIPE-017, declarator behind several spaces, and behind tabs (`int<TAB><TAB>x =`): run in a combined fixture through `apply-fix.sh RH5111`; the wrapped argument stands under the first one.
- FMT-PIPE-017, RH3208 examples: code blocks unchanged, not run again.
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions
_None._ RH5111-006 demanded the listed results before this run.

## Internal choices
- RH5111-006 is clarified, not only FMT-PIPE-017; the alternative leaves two readings of its first sentence.
- `origin/main` also misplaces the link behind `a/* c */ ?.B`, `a[0,/* c */1]?.B`, and `(a/* c */+ a)?.B`. The change doc shows the first; the other two have the same cause.

## Follow-up candidates
The RH5111 fix still misplaces a wrapped link when another phase moves the anchor in front of the target. Both are bugs against FMT-PIPE-017 and RH5111-006, unchanged in cause since `main`:

- **A tab in the receiver.** The preparation phase replaces it with four spaces. For `a<TAB>.B?.B` with a wrapped `.C`, the `?` stands in column 12. `main` puts `.C` in column 11, the current code in column 15, so **this run changes the output from one wrong column to another**. RH5201 reports the current result.
- **A line break in the receiver that the layout moves.** The operator moves to the next line in the layout only.

```csharp
// Input
(a +
 a)?.B
   .C =
    5;

// Current result (main: one column further right)
(a +
 a)?.B
    .C = 5;

// Expected: under the ?
(a +
 a)?.B
   .C = 5;
```

Recommendation: file both as one candidate, and name the tab case in the PR.
