Role: spec author
Commit: 2c101d5
Verdict: change doc written

The prompt held no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. I worked from `00-lead.md` decisions 6–9, `02-spec-author.md`, and `03-skeptic.md`.

## Changed requirements

- RH5308-001 — An operator that does not start its line is reported — clarified (decision 8). I added one clause: "a conditional expression in parentheses is not nested in the branch that holds it and MUST be checked as a conditional expression of its own". I also added one `Why:` sentence (FMT-INDENT-020) and one negative line in the example, `var w = a ? (b ? 1 : 2) : 3;`, which is not reported. This is the analyzer's behavior today: `OnConditionalExpression` skips only a conditional whose `Parent` is a conditional, and `FindFirstMisalignment` recurses only into a bare `WhenTrue`/`WhenFalse`. The `Uses` row and the rule page do not change.
- Change doc `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md`, amended for decisions 6 and 8 and set to `Status: Accepted`:
  - *What*: new bullets for the one-pass list layout (decision 6) and for RH5308-001. RH5308-001 is added to *Affected requirements*.
  - *Visible output changes*:
    - new section "A nested conditional in parentheses inside a stair, and in a condition" (`a ? b ? (c ? 1 : 2) : 3 : 4`, `a ? 1 : b ? 2 : (c ? 3 : 4)`, `(a ? (b ? x : y) : z) ? 1 : 2`);
    - new section "A list that holds such a conditional", covering the attribute argument list, the parameter list with a default value, the argument list, the complex element initializer, and the collection expression. It absorbs the earlier collection-expression section and adds the bare form's one-pass after;
    - new section with the RH5205 fix result and its class: fixes that format a node holding a switch statement;
    - the false sentence "no code fix of the repository formats a `case` label" is replaced. RH7501 and RH5014 are kept as checked;
    - the provenance paragraph is updated.
  - *Decisions*: new "A list that holds a newly spread conditional" (decision 6) and "RH5308 and a conditional in parentheses" (decision 8).

### Decision 6 needs no spec text

The unchanged requirements already demand the one-pass layout:

- **FMT-BREAK-013** covers argument, parameter, and attribute argument lists. Its own example already counts a line break this phase writes: `Foo(x => { Bar(); }, b)` is written on one line and gets split.
- **FMT-BREAK-022** says explicitly that a line break this phase writes inside an element counts. It covers collection expressions and complex element initializers, and it already names `[a ? (b ? 1 : 2) : 3, 4]`.
- **FMT-PIPE-004** requires the result on the first pass.

## Examples for the tests

- RH5308-001: the new `w` line, not reported. This is today's behavior, so it may already be pinned.
- The change doc sections above serve as the cell list for the #2127 class: each container × bare and parenthesized form × LF and CRLF, in one pass. The skeptic's class matrix in `03-skeptic.md` stays the full list.
- FC-035: derive the expected values from FMT-BREAK-013, FMT-BREAK-022, FMT-INDENT-020, and FMT-INDENT-026, not by copying the blocks.

## Examples checked

All fixtures are under `/tmp/sa1442c/`. "Copy" is the earlier throwaway build at `/tmp/sa1442b/copy`, which carries the item-17 and item-18 change but not the #2127 repair.

- **RH5308-001** (`r1`): compiles. `scripts/apply-fix.sh RH5308` on main fixes `x` and `y` (2 iterations, LF and CRLF) and leaves `z` and `w` untouched.
- **Stair and condition section** (`cs1`):
  - before: main's output, stable on a second pass;
  - after: the copy's first pass, stable on a second pass;
  - main leaves the after unchanged. Input and after compile.
- **List section** (`ls1`):
  - before: main's output, stable on a second pass;
  - after: the copy's second pass. The copy's first pass left `: 3, 4)]`, `: 3, int q = 0)`, `: 3, 4);`, `{ "a", a⏎…⏎: 3 }`, and `[a⏎…⏎: 3, 4];`, which is the #2127 defect. A third pass changed nothing, and main leaves the after unchanged;
  - input and after compile.
- **Bare-form list fragment** (`b1`): before is main's first pass (`: 3, 4);`), and the copy gives the same. The after is derived from FMT-BREAK-013/FMT-PIPE-004 (main's second pass, per `03-skeptic.md`). Input compiles.
- **RH5205** (`f1`): compiles.
  - before: `scripts/apply-fix.sh RH5205` on main (fixed, 1 iteration, LF and CRLF);
  - after: the same command on the copy (fixed, 1 iteration, LF and CRLF). `(` is at column 48 behind `case`, the content is at 52, and `)` is at 48, which agrees with FMT-INDENT-026.
- **`scripts/test.sh --project architecture`**: 282 passed.

## Output questions

_None._ Every added output is demanded by an unchanged requirement or covered by answer 2A and round 9 item 18 (b) (decision 7).

## Internal choices

- **Decision 6 is recorded in the change doc only; FMT-BREAK-013 is unchanged.** The alternative was to add "a conditional expression with a nested conditional in a branch (FMT-BREAK-018)" to FMT-BREAK-013's list of multi-line elements. That list is explanation, and its lambda example already settles that a phase-written break counts.
- **One RH5308 diagnostic example, without a multi-line parenthesized case.** I added the `w` line to RH5308-001's example and no multi-line parenthesized case. A multi-line one would duplicate RH5308-002's columns.
- **RH5308-001's third sentence is left alone.** "A conditional expression on one line that contains no nested conditional expression MUST NOT be reported" is weaker than the code, which never reports a one-line conditional. It is not wrong, so I did not widen it.

## Follow-up candidates

_None new._ The RH5308 gap is already listed in `00-lead.md`.
