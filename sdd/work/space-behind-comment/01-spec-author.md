Role: spec author
Commit: 2749db00 (code as on `main`; nothing is built yet)
Verdict: change doc written

Both issues share one cause, one requirement, and one change doc, `sdd/changes/2026-12/space-behind-bracket-comment.md` (Status: Draft; every visible change it lists follows answers 1A and 2A).

## thoenissen/Reihitsu#2040

### Changed requirements

- FMT-SPACE-045 — One space behind a comment that follows an opening bracket or a `->` — added (`horizontal-spacing.md`, ledger).
- FMT-SPACE-013 — A comment the left token carries keeps its place — changed: names FMT-SPACE-045 as an exception; its example `M( /* four */ a);` now stays.
- Examples only, output updated to the new space: RH2001-007 (`Offset(/* three */ 3)`), RH5111's fix-guard example (`A[/* i */ 0]`), RH7101 (`Offset(/* horizontal */ 1)`, `Offset(/* c */ 1)`), the two `Offset(…)` outputs in `structural-transforms.md`, and the "other side" examples of FMT-UNSUP-016 and FMT-UNSUP-017 in `unsupported-syntax.md` (six lines).

The deferred entry about `[/* c */ A, B]` is deleted (decision 3). No rule page changes: no diagnostic changes.

### Examples for the tests

FMT-SPACE-045, FMT-SPACE-013, and the updated examples named above.

Tests that hold the old tight form today, found with `rg` for a comment glued to the token behind an opening bracket. Lines are as of the commit above; the list may miss a differently written input:

- `Reihitsu.Formatter.Test`: `AttributeListStructuralFinalOutputTests` 562, `FieldDeclarationSplitTests` 882 and 971, `IndexerParameterListJoinTests` 904, `MultiLineCommentGapSpacingTests` 114 and the expected `b */T>` above it, `UnsupportedDeclarationHeadCommentTests` 219, 222, 540-542, `UnsupportedUnownedGapCommentTests` 631 and 635, `UnsupportedTypePartCommentTests` 211, `UnsupportedLinkDotNameCommentTests` 310 and 919.
- `Reihitsu.Analyzer.Test`: `RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests` 689, `RH7101DoNotCombineFieldsCommentAndDirectiveTests` 1791 and 1826, `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests` 97, `RH5112WrappedFluentCallsShouldKeepFirstCallOnOriginalLineAnalyzerTests` 1014.
- `Reihitsu.Cli.Test`: `CliDeclarationHeadCommentEndToEndTests` 97, `CliTypePartCommentEndToEndTests` 40.
- Not affected: the RH3002 tests with `(/* a */c`; the RH3002 fix keeps the gap as written (run: `if (/* a */ (a) > 1)` gives `if (/* a */ a > 1)`).

### Examples checked

- FMT-SPACE-045, five examples, and FMT-SPACE-013: `scripts/compile-fixture.sh` on inputs and outputs. All compile except the `->` and function-pointer example, which is parsed only: CS9401, the script does not compile with `/unsafe`.
- The same inputs through `scripts/format.sh`: today's output differs from the written output only in the missing space behind the comment, at every place the examples show. The "other side" example and the line-break example equal today's output.
- The written outputs through `scripts/format.sh`: today's code gives them the same result as their inputs, so nothing else in them changes.
- Change doc, main example: input and *After* compile; *Before* equals today's output. RH3202 and RH7101: `scripts/apply-fix.sh` gives the *Before* results shown. For RH2001 and RH5111, *Before* is the output of the spec examples and their tests, not run again.
- Updated examples in the other specs: only the space changed; not run again, since the change is not built.
- New output against the rules: RH6001 to RH6024, RH5201 to RH5203, and RH3201 with `scripts/apply-fix.sh --diagnostics-only` on a file in the new form, with 18 positions of the space: no diagnostic.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` reports that no test covers FMT-SPACE-045; it stays red until a tagged test exists.

### Output questions

_None._

One correction to the first version of this handover: it called the `->` the one token besides the brackets with this loss. The alignment comma of an interpolation has it too: `$"{a,/* d */ 3}"` gives `$"{a,/* d */3}"`. It is no open question. FMT-SPACE-008 allows no space behind that comma, and RH6002 reports the space behind the comment and removes it (run). FMT-SPACE-045 states it on its other side.

### Internal choices

- `b[/* c */ ..2]` gets the space, although FMT-SPACE-040 removes the space in front of a range's `..`. Answer 2A covers every `[`, and its reason, reading like a later element, gives one output: `F(a, /* c */ ..2)` keeps its space today. Alternative: keep `b[/* c */..2]`. This case was not shown to the maintainer; the lead records it as covered by the answered pattern, or asks.
- A requirement of its own instead of a longer FMT-SPACE-013: it has its own reason. FMT-SPACE-004 to FMT-SPACE-006 stay unchanged, because FMT-SPACE-013 already says where their decision applies behind a comment.
- A `/** */` comment behind a bracket is left to the documentation-comment phase, which moves it onto its own line in front of a token that starts a node (run for a call, element access, tuple, cast, collection expression, `typeof`, `nameof`, `if`, `->`, and a leading `..`); `F(/** c */ )` gives `F(/** c */)` under FMT-SPACE-014.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1556

Covered by FMT-SPACE-045: `M(/* c */ [A] int a)` is in its first example and stays as written. The issue calls the loss a possible defect; today's output followed FMT-SPACE-004 and FMT-SPACE-013, so it is a behavior change. Everything else is in the section above.
