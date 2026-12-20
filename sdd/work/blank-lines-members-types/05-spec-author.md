Role: spec author
Commit: e0bd3727 (spec and change doc as of 04, with the O1 and O2 answers recorded in `00-lead.md`); the edits below are in the commit that carries this handover
Verdict: spec written

My prompt restated the maintainer's answers to O1 (C) and O2 (A). I checked them against `00-lead.md`, *Maintainer answers*, and they agree. The prompt held no intended fix, suspected cause, or hoped-for verdict.

O2-A was already the text of the spec, so only the "still open" markers in the change doc had to go. O1-C changes FMT-BLANK-026, and I have now amended it. The change doc is `Status: Accepted`.

## Changed requirements

- **FMT-BLANK-026 — changed.**
  - New paragraph: a gap is left as written when the line directly above the code behind is a directive that is neither a conditional directive nor a region directive (blank lines and region directives are skipped when finding that line). FMT-BLANK-026 then inserts nothing at any separation point of the gap, and FMT-BLANK-021 to FMT-BLANK-025 insert and remove nothing there. The requirements that apply to any gap, such as FMT-BLANK-011, 013, and 014, still decide its blank lines.
  - The boundary is stated by its cause. If a comment on its own line or an `#if` stands between the directive and the code, the directive is not directly above the code. The separation points then place the gap: the blank line goes behind the directive (S5's answered comment case). A comment glued to the code's first token belongs to that code's line, so the directive is still directly above the code.
  - The *ends* and *starts* classification is unchanged. A `#pragma`-class directive still *ends* what stands above it, so S5 and `#pragma` followed by `#if` keep the blank line behind the directive.
  - Why: the sentence "a directive that changes the compiler's state is followed by the blank line" is replaced. The new text states the maintainer's "left as written for now" and why the condition is position, not directive kind.
  - Examples:
    - The second example no longer has the `#pragma` / `int _r;` tail, and its title no longer mentions `#pragma`.
    - A new example shows both sides of the boundary:
      - `#nullable enable` directly above `namespace N;` behind the using block stays as written.
      - `#pragma warning disable` directly above a member stays as written.
      - `#pragma warning restore`, then `// about O`, then a member gets the blank line behind the directive, above the comment.
      - The namespace head without a directive still gets its blank line.
- **FMT-BLANK-006, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025 — clarified.** "FMT-BLANK-026 decides where" now reads "... decides where, or that the gap stays as written".
- **Change doc `sdd/changes/2026-12/blank-lines-members-types.md`:**
  - Status is `Accepted`.
  - *What*: the `#pragma` sentence is replaced with the left-as-written rule.
  - *Visible output changes*: the `#pragma` tail and the "(still open …)" marker are removed from the disabled-group example. The new both-sides example is added (Before: unchanged).
  - *Decisions*, *Which cases follow from it*: one bullet each for O2 (A) and O1 (C), with the maintainer's acceptance of the less uniform result.
  - *Decisions*, *Directives by the code they guard*: the open-questions paragraph is replaced by the decided placement and the cause.
  - *Alternatives considered*: two entries added (O1 A/B not taken for now; O2 B rejected).
- `formatter/structural-transforms.md` needs no change. Its one `#pragma` example in a gap (FMT-STRUCT-031, `#pragma` then `// f`) is the comment case, so the blank line behind the directive stays. I re-checked it.

## Examples for the tests

- FMT-BLANK-026: all four examples. The new third example pins both sides of the O1 boundary, behind the using block and between members.
- These cases are also worth a test, taken from the paragraph's text:
  - `#pragma` directly above a switch section behind a `}`-ending section is left as written.
  - `#nullable` directly above the first member behind `namespace N;` is left as written.
  - `#pragma` followed by `#if` and a member gets the blank line behind the `#pragma`.
  - A glued comment (`#pragma` above `/* c */ void N()`) is left as written.
  - An author's blank line in front of or behind such a directive is kept.
- Everything else is unchanged from 04.

## Examples checked

I updated the scratch checker `/tmp/sa4/tool/gapcheck.cs` with the new rule: a gap whose last line above the code, skipping blank lines and region lines, is a non-conditional, non-region directive gets no insertions. Fixtures are under `/tmp/sa4/s5/`.

- `formatter/blank-lines.md`: 86 pairs extracted and each run through `scripts/format.sh --force` twice. All outputs are idempotent. 85 match the example exactly once the checker's insertions are applied, including both changed FMT-BLANK-026 examples. The one that differs is FMT-BLANK-020's first example (`// end of list` column, F2), as before.
- `formatter/structural-transforms.md`: 66 pairs. 65 match. The 1 that differs is the same non-blank-line difference as in 04.
- Change doc: 15 input/before/after triples. Every "Before" equals `scripts/format.sh` on the input, and every "After" equals that output with the checker's changes applied. That includes the new both-sides example, whose "Before" is the input unchanged, and the shortened disabled-group example.
- `scripts/compile-fixture.sh` on the change doc's inputs and "After"s and on FMT-BLANK-026's examples 2 and 3 (34 files): all compile except the known top-level-statement triple, which is parsed only, with CS8805 ("Program using top-level statements must be an executable").
- No requirement ID, `Uses` row, or code owner was added or removed, so I did not run the architecture tests.

## Output questions

_None._

## Internal choices

These are my recommendations on how to read the O1-C answer. They are visible only for inputs the maintainer was not shown, and in each case the output is "as written", which is today's output on `main`. The lead may still choose to confirm them.

- **Directive kinds, by cause.** The answer names `#pragma` and `#nullable`. I stated the condition as every directive that is neither a conditional directive nor a region directive, which also covers `#line`, `#warning`, and `#error`.
  - Why: O1 framed the choice as "every directive other than `#if`/`#endif` treated the same", and a refusal is stated by its cause (role file, step 6).
  - Alternative: the two named kinds only. That would leave `#line` and `#warning` with a blank line behind them, a placement nobody decided.
- **All four gaps, not only between members.** The same position leaves the gap as written in front of a switch section (FMT-BLANK-025), behind the using block (FMT-BLANK-023), and behind the namespace head (FMT-BLANK-024).
  - The commonest visible case is `using System;` / `#nullable enable` / `namespace N;`. It now stays as written; 04 gave it a blank line behind `#nullable`.
  - Alternative: members only. The using-block and namespace-head gaps would then keep 04's "blank line behind the directive", the placement the maintainer declined to fix for members.
- **The whole gap is left as written, not only the point next to the directive.** Example: `}` / `#if X` / … / `#endif` / `#pragma` / member gets no blank line in front of the `#if` either.
  - Why: this follows the recorded answer ("the gap is left as written") and O1's option C ("unchanged").
  - Alternative: fill the other separation points. The `#if` would then get its blank line.
- **Not covered by O1-C.** When an `#if` stands between the directive and the code, the separation points still apply. The blank line goes behind the directive, as in S5's comment case, because the directive is not directly in front of the member.

## Follow-up candidates

_None new._ F4 in `00-lead.md` (O1', options B, D, A, for the gaps now left as written) covers the deferred placement. Its wording should name the cause as stated above: any non-conditional, non-region directive directly above the code behind, in all four gaps.
