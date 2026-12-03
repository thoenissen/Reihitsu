Role: spec author
Commit: 67c1be6
Verdict: spec written

This round applies the maintainer's batch 3 answer A (`00-lead.md`) to RH3002-004 and records it in the change doc. The change doc stays `Status: Accepted`. The prompt carried no intended fix or hoped-for verdict. No test was touched. `RH3003.md`, the rule pages, `requirement-ids.txt`, and `sdd/specs/README.md` are unchanged.

**Read this first: the end result stated in the question was wrong for line 1.** The question in `05-test-implementer.md`, which the maintainer answered, gave `M(G < A, (B > 7))` as the final result of `M((G < A), (B > (7)))`. That result is not final. RH3002-001 and RH3002-004 are unchanged by this run, and on `main` they already report the pair in `M(G < A, (B > 7))`: `scripts/apply-fix.sh RH3002` on that input gives `M(G < A, B > 7)`. The existing tests at lines 1248 and 2179 of `...AmbiguousShapeTests.cs` assert the same. So under A, the fixes end in `M(G < A, B > 7)` on both lines. The spec and the change doc say so, and the change doc's Decisions section records the correction. Keeping `(B > 7)` would need a new exception in RH3002-004, and the answer did not ask for one. I recommend you treat this as a corrected prediction, not a new question. Whether to tell the maintainer is your call.

## Changed requirements

- RH3002-004 — Parentheses the parser needs are not reported — clarified. The normative sentence is unchanged.
  - `Why:` gains one sentence: a kept pair is decided again on the code the fixes leave, so it is reported in the next pass once the reported pair behind `>`, such as `(7)`, is gone.
  - The generic-name example now has four lines:
    - `M({|RH3002:(G < A)|}, (B > (A + 1)))`: the kept pair holds content RH3002-002 does not report, so it stays.
    - `M({|RH3002:(G < A)|}, (B > {|RH3002:(7)|}))`
    - `M((G < A), B > {|RH3002:(7)|})`
    - `M(a < (b), c > {|RH3002:(d)|})`: the skeptic's cell.
  - The example's output is the result after all fixes converge: `M(G < A, (B > (A + 1)))`, `M(G < A, B > 7)` twice, and `M(a < b, c > d)`.
  - The text in front of the example explains the per-pass sequence.

Change doc `sdd/changes/2026-12/rh3002-rh3003-named-constructs.md`:
- `Affected requirements` adds RH3002-004.
- *What* gains a RH3002-004 bullet.
- A new visible-output section, "an operand behind the `>` of a would-be generic name", shows the input, Before, After markup, and the fix result in two passes.
- *Decisions* gains "An operand behind the `>` of a would-be generic name (maintainer, batch 3)", which includes the end-result correction above.
- *Alternatives considered* gains the rejected option B.

## Examples for the tests

- RH3002-004: the generic-name example. Its input changed: `Run(int a, int b, int c, int d)` and four lines instead of one. The test that mirrors it, `ArgumentsThatWouldJoinIntoAGenericNameKeepTheSecondPair`, needs this input and the converged output. The fix needs two passes, so Fix All needs more than one iteration. The `(A + 1)` line and the `F(a < (b), c > (d))` cell are new cells for the test implementer.

## Examples checked

Fixtures are in `/tmp/sa6`, with the markup stripped.
- RH3002-004 input: `scripts/compile-fixture.sh` compiles. `scripts/apply-fix.sh RH3002` on `main` (LF and CRLF) reports and fixes only `(G < A)` on lines 1 and 2, giving `M(G < A, (B > (A + 1)))` and `M(G < A, (B > (7)))`. That matches the change doc's Before, and the `(A + 1)` line's kept pair matches the spec.
- RH3002-004 output: `scripts/compile-fixture.sh` compiles.
- Second-pass states on `main`:
  - `M(G < A, (B > 7))` gives `M(G < A, B > 7)`.
  - `M((G < A), B > 7)` gives `M(G < A, B > 7)`.

  Both are fixed in 1 iteration. `M(a < (b), c > d)` depends on the new operand rule, so I checked only that it compiles.
- `scripts/test.sh --project architecture`: 282 of 282 pass. I ran it in a clean worktree of 67c1be6 plus my two files, because the shared tree does not build right now. The test implementer's in-progress `...AmbiguousShapeTests.cs` fails RH5205 at lines 1159, 1275, 1420, 1509, and 1647. That needs `scripts/format.sh` on their side.

## Output questions

_None._ See the correction at the top. It follows from unchanged requirements, so I did not raise it as a question.

## Internal choices

- I kept the original `(7)` lines in the RH3002-004 example. To show that the rule still keeps a pair, I added `(B > (A + 1))`, whose pair stays for good. The alternative was to replace `(7)` with a non-reported content and move the `(7)` case to the change doc only. I rejected it because the maintainer's answer names the RH3002-004 example markup.
- The skeptic's `F(a < (b), c > (d))` is written as `M(a < (b), c > (d))` in the same example rather than as a separate block.

## Follow-up candidates

_None._ RH3101, RH3105, and RH3005 have examples with `D > (7)` or `(7) < B`. RH3002 now also reports `(7)` there. Those specs specify only their own rule's diagnostics, so their examples stay correct, and no change is needed.
