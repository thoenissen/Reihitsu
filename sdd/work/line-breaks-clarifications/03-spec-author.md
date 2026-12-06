Role: spec author
Commit: 15483793
Verdict: #1291: spec written; #2099: spec written

This round carries out `00-lead.md` Decisions taken rows 2, 4, and 5 and the maintainer's batch-2 answers 1A, 2A, 3A, and 4A. My prompt pointed me at those answers and decisions and carried no intended fix or hoped-for verdict, so I had nothing to set aside. Every change is in `sdd/specs/formatter/line-breaks.md`. No requirement ID, `Uses` row, or code owner changed, and no rule page changed.

## thoenissen/Reihitsu#1291

### Changed requirements

- **FMT-BREAK-018 — Conditional expressions are on one line or one branch per line — clarified.**
  - Decision 2: the `Why:` no longer says RH5308 skips a one-line conditional that "contains a nested conditional". It now says "when one of its branches is a nested conditional", which matches the normative sentence.
  - Answer 4A: the normative sentence now reads "A conditional expression on one line MUST stay on one line". The words "written on one line" are gone. A new paragraph says this is judged on the lines the other requirements of this phase leave inside the conditional:
    - A line break this phase writes inside a branch counts. That covers an initializer (FMT-BREAK-021), a lambda or anonymous-method block (FMT-BREAK-002, FMT-BREAK-006), and a collection expression or pattern that FMT-BREAK-022 wraps. So `i > 0 ? new D { X = 1 } : null` gets one branch per line.
    - A line break that a join removes inside a branch does not count, by reference to FMT-BREAK-039. So `b ? x⏎=> x : null` stays on one line.
  - The `Why:` gives the reason, records the maintainer's decision, and says RH5308 does not report the spread case (P11).
  - One new example covers both sides.
- **FMT-BREAK-021 — Object initializers are always laid out over several lines — clarified (`Why:` only).** The RH5304 wording now follows the skeptic's Internal choice: RH5304 reports when target, `=`, and opening brace are not on one line, or when the initializer is wrapped without being laid out as a block. The example from round 01 is unchanged.

### Examples for the tests

- **FMT-BREAK-018:** the new example, "a conditional written on one line whose branch this phase lays out over several lines". It is today's output, so a test tagged FMT-BREAK-018 can pin it.
- **FMT-BREAK-021:** the example from round 01, inside a multi-line `new C { … }`: `L = { 1, 2 }` and `Inner = { X = 1 }`. This is optional (01-spec-author).

### Examples checked

- **FMT-BREAK-018, new example:** `compile-fixture.sh` compiles both blocks. `format.sh` run twice on a copy of the input matches the output block, and the second pass is idempotent.
  - `apply-fix.sh RH5308`, LF and CRLF, reports and fixes only `g` (`b ? x⏎=> x : null`, which becomes one line, the same as the formatter).
  - It does not report `t` or `f`, as the new P11 sentence says.
- **FMT-BREAK-018, inline claim:** a pattern branch FMT-BREAK-022 wraps (`b ? o is [not⏎null] : false`) spreads the conditional (`format.sh`, compiles).
- **FMT-BREAK-021, example from round 01:** re-run this round. It compiles, `format.sh` run twice matches, and it is idempotent.

### Output questions

_None._

### Internal choices

- **No change doc for 4A.** The output is unchanged. The text resolves a conflict between FMT-BREAK-018's "written on one line" and FMT-BREAK-021/-002/-006 in favour of today's output, as the maintainer answered. So it is a clarification. The lead decides (`sdd/README.md`, *When a change doc is required*).
- **The removed-line-break side in FMT-BREAK-018 refers to FMT-BREAK-039 instead of listing joins.** For a conditional branch, every row of the skeptic's join matrix ends on one line, FMT-BREAK-056 included. The alternative was to state no removed side in FMT-BREAK-018. I rejected it because "judged on the lines the phase leaves" then needed both sides.

### Follow-up candidates

These are unchanged from 00-lead.md:
- the RH5308-001 wording;
- the unchecked "reports the same shape(s)" sentences.

## thoenissen/Reihitsu#2099

### Changed requirements

- **FMT-BREAK-022 — Wrapped collection expressions and patterns get one element per line — clarified.** Per decision 5 and answers 1A, 2A, and 3A, this requirement now owns the rule, and the paragraph from round 01 is replaced by two bullets.
  - **Removed line breaks.** A line break the author wrote counts, also when another requirement of this phase removes it, whichever requirement that is. The named joins are:
    - FMT-BREAK-041: `=>`, `not`, `is`, cast, `new`, and modifier;
    - FMT-BREAK-016 (assignment operator), FMT-BREAK-015 (wrap inside an argument), and FMT-BREAK-020 (split member access);
    - FMT-BREAK-039, FMT-BREAK-040, FMT-BREAK-050, FMT-BREAK-053, and FMT-BREAK-049;
    - **FMT-BREAK-056.** For this join the spec states intended behavior the code does not meet yet (answer 2A; see below).

    FMT-BREAK-017 is dropped (decision 4): a combinator keeps its line break. The bullet's inline cases are:
    - `[x⏎=> x]`, `[x⏎+= 1, y]`, and `o is [not⏎null]`;
    - `[Ov(out int⏎z), 2]` and `q is [var⏎y, 2]` (2A).
  - **Inserted line breaks (1A).** A line break this phase writes inside an element counts as one the author wrote. That covers an initializer, a lambda or anonymous-method block, and a conditional with a nested conditional in a branch. So `[new D { X = 1 }]`, `[() => { return 1; }]`, and the complex element initializer `{ "a", new D { X = 1 } }` get one element per line.
  - **The "other side" sentence is dropped** (decision 4): FMT-BREAK-012, -018, -039, and -046 own lists, conditionals, and array initializers.
  - **`Why:`.** The maintainer's decision now covers both bullets. "RH5305 and RH5306 report the same shapes" is replaced by what each rule reports:
    - RH5305 reports a wrapped collection expression;
    - RH5306 reports a list pattern whose inner patterns are each on one line and that holds no comment or directive;
    - RH5303 reports a misaligned complex element;
    - no rule reports the cases the formatter handles beyond these (P11).
  - **Examples.** The round-01 example (with the `N(x⏎=> x, 1)` contrast) is replaced by two:
    - (a) joins: `[x⏎=> x]`, `[x => x]`, `o is [not⏎null]`, and the three thoenissen/Reihitsu#2061 inputs (3A): `[x⏎+= 1, y]`, `[Ov(out⏎var z), y]`, `[e.⏎B, y]`;
    - (b) inserted: `[new D { X = 1 }]`, `[() => { return 1; }]`, and a dictionary's complex element initializer.
- **FMT-BREAK-041 — clarified.** Decision 4: the closing sentence now points to FMT-BREAK-022 for the FMT-BREAK-022 side ("as FMT-BREAK-022 states"). It points to FMT-BREAK-039 only for the list and conditional side, which it keeps for its own gaps (verified: matrix rows for `=>`, cast, and `is`).
- **FMT-BREAK-039 — clarified.** Decision 5: the first bullet no longer restates the rule. It reads "it still counts, as FMT-BREAK-022 states". The `Why:` refers to FMT-BREAK-022 instead of the FMT-BREAK-020 analogy.
- **FMT-BREAK-040 and FMT-BREAK-053 — clarified.** Each gains "as FMT-BREAK-022 states" on its FMT-BREAK-022 side. Each keeps its own list and conditional side.
- **FMT-BREAK-056 — clarified.** It gains one sentence:
  - a construct FMT-BREAK-022 decides still counts the removed line break, as FMT-BREAK-022 states (`[Ov(out int⏎z), 2]` gets one element per line). This is intended and not met by the code (2A).
  - a list and a conditional are judged as the line they become (`N(Ov(out int⏎z), 2)` becomes `N(Ov(out int z), 2)`). This is today's output.

### Answer 2A: intended behavior the code does not meet yet

- **What the rulebook asks.** `sdd/README.md` says a spec states the intended behavior, and a difference between the code and a spec is a bug. A non-goal must not list a known defect, and an open question is never a note. So the spec states the decided behavior as a plain requirement, with no "not yet" note and no non-goal.
- **What I wrote.**
  - FMT-BREAK-022, first bullet: FMT-BREAK-056 is named among the joins, and the inline case `[Ov(out int⏎z), 2]` / `q is [var⏎y, 2]` becomes `[⏎Ov(out int z),⏎2⏎]` / `q is [⏎var y,⏎2⏎]`.
  - FMT-BREAK-056: the cross-reference sentence above.
  - Neither case is in an `Example:` block. The test implementer must not write a test for them in this run: today the code gives `[Ov(out int z), 2]` and `q is [var y, 2]` on one line (`format.sh`, compiles).
- **The follow-up bug.**
  - It is measured against **FMT-BREAK-022** (first bullet, the FMT-BREAK-056 case), with FMT-BREAK-056's cross-reference sentence as the join-side statement.
  - Its reproduction tags FMT-BREAK-022.
  - This is a bug, not a behavior change. `main`'s FMT-BREAK-022 already said a construct that spans several lines as written gets one element per line, and batch 1 (A) read it as "judged as written". So no change doc is needed.
- **Second gap, same class.** The FMT-PIPE-004 bug already among the candidates in `00-lead.md`: a one-line nested conditional inside a collection expression or complex element initializer is only partly wrapped on the first pass. It now also violates FMT-BREAK-022's second bullet, which names "a conditional expression with a nested conditional in a branch". It is not in an example either. For argument, parameter, and attribute argument lists, FMT-BREAK-013 already demands the second-pass result.

### Examples for the tests

- **FMT-BREAK-022, example (a), "written over several lines only at a gap this phase joins".** This is the test decision 6 asks for, tagged FMT-BREAK-022. Its thoenissen/Reihitsu#2061 rows pin answer 3A.
- **FMT-BREAK-022, example (b), "written on one line … when this phase lays out one of their elements over several lines"** (1A). A test tagged FMT-BREAK-022.
- **Not to be tested in this run:** the FMT-BREAK-056 case in FMT-BREAK-022 and FMT-BREAK-056, and the nested-conditional member of the inserted bullet (see above).

### Examples checked

- **FMT-BREAK-022, examples (a) and (b):** `compile-fixture.sh` compiles all four blocks. `format.sh` run twice on a copy of each input matches its output block, apart from the final newline that cleanup removes, and the second pass is idempotent.
  - Example (a) first differed by the blank line FMT-BLANK puts in front of `return` in the `Ov` helper. I added the blank line to both blocks, and the example then matched.
  - On example (b), `apply-fix.sh RH5305` (LF and CRLF) gives `no-diagnostic`, as the P11 sentence says. `apply-fix.sh RH5303` reports the one-line dictionary initializer (`fixed`), which is RH5303's own collection-initializer report, not the complex element.
- **Inline claims, checked with `format.sh` (compiles):**
  - FMT-BREAK-056: `N(Ov(out int⏎w), 2)` gives `N(Ov(out int w), 2);`.
  - Today `[Ov(out int⏎z), 2]` and `q is [var⏎y, 2]` end on one line. This is the 2A gap.
- **FMT-BREAK-041, -039, -040, -053:** wording only, no new examples. The round-01 cases `[x⏎=> x]` and `N(x⏎=> x, 1)` are unchanged.

### Output questions

_None._ Batch 2 answered 1A–4A.

### Internal choices

- **The removed-line-break bullet says "whichever requirement of this phase removes the line break" and names the verified joins plus FMT-BREAK-056 as examples.** The maintainer's batch-1 and 2A answers make the rule general. The alternative was a closed list, which would miss joins.
- **The round-01 `N(x⏎=> x, 1)` contrast is gone from FMT-BREAK-022's example.** FMT-BREAK-022 no longer states the other side, and FMT-BREAK-041's sentence still shows the contrast. The alternative was to keep the contrast as illustration in a requirement that no longer owns it.
- **FMT-BREAK-040 and FMT-BREAK-053 keep a one-clause pointer.** They point to FMT-BREAK-022 rather than lose the clause entirely, so each join still says where its collection-side rule lives. The alternative was to drop the clause.
- **No change doc for 1A, 3A, or the wording changes.** Nothing visible changes. For 2A, see the bug reasoning above.

### Follow-up candidates

- **Bug (2A), measured against FMT-BREAK-022 / FMT-BREAK-056.** A collection expression or list pattern whose only line break is the FMT-BREAK-056 gap ends on one line.
  - Inputs, today's output, and the decided output are above.
  - The cause, per 02-skeptic: the declaration-head `ContinuationJoinRewriter` runs before `LineBreakInitializerRewriter`.
- **Bug (FMT-PIPE-004).** Already in `00-lead.md`. It is now also measured against FMT-BREAK-022's inserted bullet for collection expressions and complex element initializers.
- **thoenissen/Reihitsu#2061.** Example (a) now pins its three inputs at today's output (3A), so the issue manager can record the answer there.

## Whole run

- `scripts/test.sh --project architecture`: Passed 282, Failed 0.
- `scripts/lane-check.sh tests --head worktree`: `LANE CHECK: confirmed — claimed tests, diff needs only docs`.
- Changed file: `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-018, -021, -022, -039, -040, -041, -053, -056).
