Role: spec author
Commit: b8f8c6e
Verdict: spec written

Repair round 1: this hands decision 13 (audit 1, finding 1) to the specs and the change doc. My prompt named the change, which is decision 13 in `00-lead.md`. I worked from `00-lead.md`, `11-auditor.md`, `04-spec-author.md`, the specs, and my own probes. The maintainer's chat lines that came with the spawn were background only.

## Changed requirements

- RH3208-003 — The block of a labeled local function is laid out from the first label on its line — changed. The fix is withheld when a comment begins on the colon line of a label in front of the local function and ends on the line of the local function's first token, in front of that token. Such a label is one of the labeled statements that hold the local function, directly or through further labels. The diagnostic stays. The requirement now has a negative example and a positive one: a comment that ends on a line of its own, so the fix is offered. The spec's intro names the new withheld fix. `SHARED-FIX-007` is added to `Uses`, because the `Why:` cites it. The refusal is recorded in the rule's spec, as `sdd/policy.md`, *Code-fix coverage*, requires.
- FMT-PIPE-041 — changed, in the sentence about the context entry point only: the RH3208 fix is withheld for that class (RH3208-003). The normative layout is unchanged.
- Change doc `sdd/changes/2026-12/embedded-statement-lines.md`, which keeps `Status: Accepted`:
  - The RH3208-003 entry in *Affected requirements* is corrected.
  - The *What* sentence "its output does not change" is corrected. It now names the one exception: the fix is no longer offered there, and the diagnostic stays.
  - A new decision is added: *The RH3208 fix is withheld behind a comment that spans lines from a label's colon*.
  - One alternative is rejected: writing the label's column there, because it would take a second owner of the label rule.
- I did not change `documentation/rules/RH3208.md`. This is a withheld fix for a rare class, and `general-notes.md` covers it.

## Examples for the tests

RH3208-003: the new negative block has two cases, `M` for the auditor's input and `N` for `A: /* x` ⏎ `y */ B:`. The positive pair is a comment that ends on its own line.

## Examples checked

Probes in `/tmp/sa12/fix`, run with `scripts/apply-fix.sh RH3208` on the head (LF and CRLF agreed), with the results formatted by `scripts/format.sh` in `/tmp/sa12/fmt`:

- **The class the spec now withholds:**
  - `L: /* a` ⏎ `b */ int F()` (the auditor's input): the block lands at col 16.
  - `A: /* x` ⏎ `y */ B: int F()`: col 16, under `B`. The auditor reports the same column on `main`, so withholding here also removes an old SHARED-FIX-007 break.
  - `L: /* a` ⏎ `b */ /* c */ int F()`: col 24.
  - In all three, formatting the result moves the block to col 8, which breaks SHARED-FIX-007.
- **Outside the class, the fix is offered:**
  - `L: /* a` ⏎ `b */` ⏎ `int F()`: col 8. This matches the new positive example's output.
  - A multi-line comment in front of the label: col 8.
  - `L: /* a */ int F()`: col 8.
  - The label on its own line, with a comment in front of the function: col 8.
  - No label, with a multi-line comment in front of the function: col 8.
- **Compile check:** `scripts/compile-fixture.sh /tmp/sa12/ex` gives 3 of 3 compiled (negative input, positive input, positive output).
- The negative example is not built yet. On the head it is still fixed, at col 16, as above.
- `scripts/test.sh --project architecture`: 331 passed. The first run failed until `SHARED-FIX-007` was added to RH3208's `Uses` row.

## Output questions

_None._ Escalation 10, whether to declare the shape unsupported, is the lead's to ask (decision 13). After the answer, the change doc may need an alternative line for it. I did not write one.

## Internal choices

- **I narrowed decision 13's wording to the cause.** Decision 13 reads "a comment that spans lines stands between a label's colon and the local function". I wrote it as "a comment begins on the colon's line and ends on the local function's line, in front of its first token". Under the wording of decision 13, `L: /* a` ⏎ `b */` ⏎ `int F() => 1;` would also be withheld. The local function starts its own line there, and the fix gives col 8 correctly, so withholding it would give away safe ground. The test implementer and the implementer should take the spec's form. The alternative is decision 13's literal wording.
- **A `/** … */` comment that spans lines behind the colon falls inside the class as I wrote it.** In `L: /** a` ⏎ `b */ int F()`, with documentation comments parsed, the comment leads `int` and does not trail the colon. The fix gives col 8 there today (probe `i`), so this is a small over-refusal. Narrowing it would mean stating the refusal by which token owns the comment (the colon's trailing trivia). I chose position on the line, because it is simpler and the class is rare. The alternative is to state the class by trivia owner.

## Follow-up candidates

_None._
