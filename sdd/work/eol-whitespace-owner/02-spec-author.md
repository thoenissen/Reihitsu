Role: spec author
Commit: 4e80020
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 1 of `00-lead.md`, which this spec carries out. Nothing was ignored for that reason.

## Changed requirements

- FMT-CLEAN-010 — The cleanup phase alone removes whitespace in front of a line break in the pipeline — added (clarification, `sdd/specs/formatter/cleanup.md`; ledger updated). It states the single owner inside the pipeline and names the two removers that stay, with their reasons:
  - the using-directive phase (`UsingTrailingTriviaBuilder`), because of FMT-PIPE-030;
  - the node-level write-back (`TargetWriteBackUtilities`), because of FMT-PIPE-010 and FMT-PIPE-029.
- FMT-CLEAN-001 — No whitespace before a line break — clarified: one pointer sentence, "Which component removes it is FMT-CLEAN-010." The MUST is unchanged.
- FMT-BREAK-029 — Whitespace in front of a line break is left to the cleanup phase — clarified: its `Why:` cites FMT-CLEAN-010 for the one-owner claim. The MUST is unchanged.
- Headers: the `Uses` row of `cleanup.md` gains FMT-BREAK-029, FMT-BREAK-031, FMT-DOC-001, FMT-PIPE-001, FMT-PIPE-029, FMT-PIPE-030, FMT-SPACE-001, and FMT-STRUCT-004. The `Uses` row of `line-breaks.md` gains FMT-CLEAN-010. Code owners are unchanged. The removers outside the pipeline are named in the requirement text only. They are not code owners of `cleanup.md`.

`scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, "FMT-CLEAN-010: no test covers it". This is expected: the test implementer adds the covering tests in this PR. Every Uses, ledger, and structure check passes.

## Examples for the tests

FMT-CLEAN-010. The normative sentence makes phase-level assertions:
- `DocumentationCommentFormattingPhase` keeps the whitespace behind `int A;` (the `///` relocation), behind a `/* */` comment in front of a moved `///` (FMT-DOC-002 shape), and in the count-zero `/** */` path.
- `ExpressionBodiedMethodTransform` keeps the separator behind `)`, and `ExpressionBodiedConstructorTransform` keeps it behind `)` of the parameter list and of an initializer.

Example 1 is the whole-pipeline seed. Example 2 is the RH7201 / `OrganizeUsingDirectivesInDocumentAsync` seed for the kept using remover. The node-level write-back already has tests in `ReihitsuFormatterNodeTrailingLineEndTests` that may also carry the tag. The skeptic's candidate table (D1–D9, E1–E6, U1) lists the final-output cases.

The reproduction of the bug tags FMT-CLEAN-010: it fails today because those phases remove the whitespace.

## Examples checked

- FMT-CLEAN-010 example 1. Input written to `/tmp/sa-eol/in/Ex1.cs` with three spaces behind `int A;`.
  - `scripts/trace.sh --passes 1` shows today's phase outputs: the documentation phase removes the spaces, and the structural phase writes `void M(){N();}`. So the phase-level statements of the example describe the change, which is not built yet. The final output is unaffected.
  - `scripts/format.sh` run twice on a copy: stable. The output matches the example's output block, with no trailing whitespace (`cat -A`) and no final line break (FMT-CLEAN-005).
  - `scripts/compile-fixture.sh` on the input and the output: both compile.
- FMT-CLEAN-010 example 2. `scripts/apply-fix.sh RH7201 /tmp/sa-eol/fix` on `using Foo;   using System;` + blank line + `class C { }`: fixed (1 action) for LF and CRLF. The result is `using System;`, blank, `using Foo;`, blank, `class C`, which agrees with the prose. The absence of the trailing spaces relies on the skeptic's check (01, item 5); the diff output does not show trailing whitespace.

## Output questions

_None._ No visible output is in question. The requirement only names which component removes whitespace that the final output already lacks.

## Internal choices

1. **New requirement instead of rewording FMT-CLEAN-001's MUST.**
   - The one-owner rule becomes FMT-CLEAN-010, so the bug's reproduction has a requirement to tag. FMT-CLEAN-001 stays a formatter-level output rule that the node-level entry points (FMT-PIPE-010) also rely on.
   - Alternative: add "only the cleanup phase" to FMT-CLEAN-001. That would conflict with the two removers outside the pipeline, which FMT-CLEAN-001's "the formatter MUST" covers too.
   - I count it as a clarification, so no change doc: the principle already stood in FMT-BREAK-029's `Why:` and the issue's `Principle:` line, and nothing visible changes. The lead decides (`sdd/README.md`, *When a change doc is required*).
2. **The using-directive phase is named as an exception also inside the pipeline.**
   - Decision 1 reads "the cleanup phase is the sole remover within the pipeline". But `UsingTrailingTriviaBuilder` runs inside every pipeline run, and there it duplicates the cleanup phase. It must keep removing for FMT-PIPE-030 (skeptic 01, table row).
   - So the spec says the cleanup phase is the only remover in the pipeline except the using-directive phase, with that reason. Saying "outside the pipeline" alone would be false.
   - Alternative: make the builder's removal depend on whether a cleanup phase follows. That is a flag for a duplicate that is harmless, so I rejected it.
3. **Boundary stated by trivia position.** The requirement uses the two shapes the cleanup phase removes (same-list end-of-line; last trailing whitespace with an end-of-line leading the next token), in a gap that holds a line break in the pipeline's output.
   - Joins (FMT-BREAK-031), same-line gaps (FMT-SPACE-001), line-starting whitespace, whitespace-only lines, and directive or comment text are explicitly not decided.
   - Whitespace-only lines are left out because no remover there was checked. The skeptic's survey covered whitespace behind a token or comment only, so the requirement does not claim more.
4. **`sdd/formatter-architecture.md` left alone.** Its ownership row for `CleanupPhase` ("Trailing whitespace … removal") already names the owner. Its `UsingDirectiveOrderingPhase` row does not list the removal. That is acceptable for an ownership summary.

## Follow-up candidates

_None._
