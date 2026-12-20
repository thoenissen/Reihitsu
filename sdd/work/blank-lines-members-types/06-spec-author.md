Role: spec author
Commit: bd71ee1c (spec and change doc as of 05, with the P1–P3 answers recorded in `00-lead.md`); the edits below are in the commit that carries this handover
Verdict: spec written

My prompt restated the maintainer's answers to P1 (A), P2 (A), and P3 (B). I checked them against `00-lead.md`, *Maintainer answers*, and they agree. The prompt held no intended fix, suspected cause, or hoped-for verdict.

P1 A and P2 A confirm what 05 already wrote, so for them only the wording changes: they are now stated as decided. P3 B replaces 05's third widening, which left the whole gap as written. The change doc stays `Status: Accepted`.

## Changed requirements

- **FMT-BLANK-026 — changed.**
  - The left-as-written paragraph is replaced by the **directive run**: the directives directly above the code behind (blank lines and region directives skipped) that are neither conditional nor region directives. The run belongs to the code behind. Its first line takes the place of the code's first line as the line that *starts*.
  - The boundary is stated by its cause, which is what stands directly above the run:
    - **The last line of the code in front.** Nothing but the run separates the two pieces of code, and that is the placement the maintainer left open. The gap stays as written. Examples: `}` / `#pragma` / member, and `using System;` / `#nullable enable` / `namespace N;`.
    - **An `#endif`.** It *ends*, so a separation point lies between it and the run, and the blank line goes behind the `#endif`. Separation points higher up in the gap, such as the one in front of an `#if`, are placed as usual (P3 B).
    - **An `#if`, `#elif`, `#else`, or a comment on its own line.** No separation point lies there. The `#if` stays with the code it guards, and the comment itself *starts*.
  - Between the run's lines, and between the run and the code behind, nothing is inserted or removed by FMT-BLANK-021 to 025 or 026.
  - The *ends* bullet now lists `#warning` and `#error` and excludes run members. The *starts* bullet names the run's first line.
  - Why: rewritten. Only the place between the code in front and the directive is open. A conditional group keeps its decided placement. P1 and P2 are now cited as the maintainer's decisions rather than as my reading.
  - A new fourth example is the maintainer's P3 input and output: `M` / `#if DEBUG` / `N` / `#endif` / `#pragma warning disable CA1822` / `O`. It has a blank line in front of the `#if` and one behind the `#endif`, and none between the `#pragma` and `O`.
  - The third example (both sides of the boundary: `#nullable` behind the using block, `#pragma` directly above a member, and `#pragma` / comment / member) is unchanged and still holds.
- **FMT-BLANK-006, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025 — clarified.** "... decides where, or that the gap stays as written" now reads "... decides where, and which part of the gap stays as written". Under P3 B a gap can be partly placed and partly as written.
- **Change doc `sdd/changes/2026-12/blank-lines-members-types.md`:**
  - *What*: the directive sentence now states the run, the `#endif`-above case, and the directive kinds `#line`, `#warning`, and `#error`.
  - *Visible output changes*: the P3 example is added under *Directives in front of a member, …* (Before: unchanged).
  - *Decisions*, *Which cases follow from it*: one bullet each for P1, P2, and P3, all "answered in the run's third batch".
  - *Decisions*, *Directives by the code they guard*: rewritten to the run and its boundary, with P1 and P2 cited as decided.
  - *Alternatives considered*: "the whole gap left as written, a conditional group above the `#pragma` included" is added as rejected by P3.
- `formatter/structural-transforms.md` and the other specs need no change. Every `#endif` followed directly by a non-conditional directive in `sdd/specs/` stands inside a member body (statement gaps, which FMT-BLANK-006 and 016 govern), not in a gap this requirement places.

## Examples for the tests

- FMT-BLANK-026: all five examples. The new fourth example pins P3 B, and the third pins the code-in-front side of the boundary.
- These cases are also worth a test, taken from the text. Each was checked with the scratch checker (see below):
  - Behind the using block: `using A;` / `#if NET` / `using B;` / `#endif` / `#nullable enable` / `namespace N;` gets the blank line behind the `#endif`, in front of `#nullable`.
  - `}` / `#if NEVER` / disabled member / `#endif` / `#line 10` / member gets a blank line in front of the `#if` and one behind the `#endif`.
  - `}` / `#if DEBUG` / `#pragma …` / member / `#endif` gets a blank line in front of the `#if` and none between the `#if`, the `#pragma`, and the member.
  - `}` / `// c` / `#warning w` / member gets the blank line above the comment (FMT-BLANK-011) and none around `#warning`.
  - `namespace N;` / `#pragma …` / `class C` is left as written.
  - `#pragma` with an author's blank line between it and the member keeps that blank line.

## Examples checked

I updated the scratch checker `/tmp/sa4/tool/gapcheck.cs` to the P3 B rule; 05's version is kept as `gapcheck05.cs`. A gap whose directive run is preceded directly by the code in front gets no insertions. Otherwise the gap's points are computed up to the run's first line. Fixtures are under `/tmp/sa6/`.

- `formatter/blank-lines.md`: 87 pairs extracted, each run through `scripts/format.sh --force` twice. All outputs are idempotent.
  - 86 match the example exactly once the checker's insertions are applied. This includes all four changed or added FMT-BLANK-026 examples (084 is the both-sides example, 085 the P3 example).
  - The one that differs is FMT-BLANK-020's first example (`// end of list` column, F2), as before.
- Change doc: 15 input/before/after triples.
  - Every "Before" equals `scripts/format.sh` on the input.
  - Every "After" equals that output with the checker's changes applied, including the new P3 example.
  - Every output is idempotent.
- Boundary probe `/tmp/sa6/probe/in/001.cs` (using-tail `#endif`/`#nullable`, disabled group/`#line`, comment/`#warning`, `#if`/`#pragma`, namespace head/`#pragma`): the checker's insertions are exactly the ones listed under *Examples for the tests*.
- `scripts/compile-fixture.sh /tmp/sa6/comp` on the P3 example and the both-sides example, input and output: 4 of 4 compile.
- No requirement ID, `Uses` row, or code owner was added or removed, so I did not run the architecture tests.

## Output questions

_None._

## Internal choices

- **P3 B applied to every gap this requirement places, by its cause.** The answer's example is between two members. The same rule (an `#endif` directly above the run gets the blank line behind it) also covers the using-block tail: `… #endif` / `#nullable enable` / `namespace N;` gets the blank line behind the `#endif`.
  - Why: P2 A decided that the using tail follows the member rule. The decided using-block placement is already "a conditional group at the end of the block stays with it, the blank line behind its `#endif`".
  - Alternative: leave the using tail fully as written whenever a run stands in it. That would make the using tail differ from the members for the same lines.
  - In front of a switch section the rule is the same. Behind a namespace head, FMT-BLANK-024 places only the first separation point, so a run behind a conditional group there gets nothing extra.
- **An `#if`, `#elif`, or `#else` directly above the run.** The points above it are placed as usual: the blank line goes in front of the `#if`, and none goes between the `#if` and the run.
  - Why: this is P3's "the `#if` group follows C2".
  - Alternative: 05's whole-gap-as-written, which P3 rejected.
- **Wording of the five cross-references:** "which part of the gap stays as written" instead of "or that the gap stays as written", because a gap can now be partly placed.

## Follow-up candidates

_None new._ F4 in `00-lead.md` should name its cause as now stated: the directive run directly above the code behind, where the code in front stands directly above the run. The open placement covers only that point, not an `#endif` above the run.
