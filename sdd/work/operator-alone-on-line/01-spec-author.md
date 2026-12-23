Role: spec author
Commit: 9f5bc135708c4a4281edfc3cb7b77a10f36c43cd
Verdict: change doc written

Files: `sdd/changes/2026-12/operator-alone-on-line.md`, `sdd/specs/analyzer/RH5302.md`, `sdd/specs/analyzer/RH5308.md`, `sdd/specs/formatter/line-breaks-lists-expressions.md`, `sdd/specs/requirement-ids.txt`, `documentation/rules/RH5302.md`, `documentation/rules/RH5308.md`.

## Changed requirements

- RH5302-006 — An operator without its right operand on its line is reported — added
- RH5302-003 — The diagnostic is on the operator — clarified (one diagnostic also when several requirements apply)
- RH5302-004 — The fix lays out the whole chain — clarified, with an example for the lone operator; the code fix needs no change
- RH5308-008 — An operator without its branch on its line is reported — added
- RH5308-003 — The diagnostic is on the first misplaced operator — clarified (what "misplaced" covers)
- RH5308-004 — The fix lays out the conditional expression — example added; the code fix needs no change
- FMT-BREAK-017 — Binary operators start the continuation line — clarified: the right operand follows its operator on that line, also for an operator that already stands alone (existing behavior; checked for `+ % << >>> == != > | && || ?? as is`)
- FMT-BREAK-018 — `Why:` only: points at RH5308-008 as well

## Examples for the tests

RH5302-006 (both blocks), RH5302-004 (second pair), RH5308-008 (both blocks), RH5308-004 (second pair), FMT-BREAK-017 (first pair, `y`).

Inputs of the issue: `x` of the first RH5302-006 block, `x` of the first RH5308-008 block. Cases without a spec example that are worth a test: a lone `:` in front of a nested conditional or a parenthesized one, a lone operator in a `for` header or a tuple (the fix joins the expression onto one line, FMT-BREAK-099, FMT-BREAK-100), and a parenthesized branch with a lone `?` in a tuple (reported, no fix, RH5308-007).

## Examples checked

The analyzers do not report the new cases yet, so the examples ran on a throwaway clone outside the repository in which both analyzers got a one-condition prototype. No production code of the branch was touched.

- RH5302-001 to RH5302-006: `apply-fix.sh --diagnostics-only RH5302`, `apply-fix.sh RH5302`, `compile-fixture.sh` — every reported position matches the markup under LF and CRLF, the fix results match, all compile.
- RH5308-001 to RH5308-005, RH5308-007, RH5308-008: the same with RH5308 — every reported position matches, the fix results match, all compile.
- Change doc: the same on every block — reported, fixed, or without a fix as stated; all compile.
- FMT-BREAK-017, first pair: `format.sh` on the branch — output matches (it differs only in the final newline). Parsed only: CS0103 for `a`, `b`, `c`, `d`, which the example has never declared.
- Before-state on the branch: `apply-fix.sh --diagnostics-only` reports none of the lone operators that stand in their column.
- The existing RH5302 and RH5308 analyzer tests (187) pass on the prototype, so no existing expected value goes stale.
- `scripts/test.sh --project architecture`: one failure, `EveryRequirementOfAnEnforcedSpecIsCovered` for RH5302-006 and RH5308-008, which the test implementer's tagged tests resolve. The rule-documentation tests pass.

## Output questions

The change doc lists every visible change. The lone operator itself is decided by the maintainer (#1212 Q2, #1218 Q3); the open ones are these.

**1 · RH5302 · Logical expressions should be formatted correctly, and RH5308 · Conditional expressions should be formatted correctly — a comment between the operator and what follows it**

Input:
```csharp
var x = a
        && // note
        b;
var y = a
            ? // note
            b
            : a;
var z = a
        && /* note */ b;
```

Before (`main`): nothing is reported.

After, A (recommended): `&&` of `x` and `?` of `y` are reported, no fix offered; `z` is not reported.
```csharp
var x = a
        {|RH5302:&&|} // note
        b;
var y = a
            {|RH5308:?|} // note
            b
            : a;
var z = a
        && /* note */ b;
```

After, B: nothing is reported, as today.

Why A: `a && // note` with `b` on the next line is already reported without a fix, so the operator at the start of its line is treated the same way. A comment on a line of its own, a directive, and disabled text there follow the answer.

Why it is open: the maintainer's reason was that the formatter joins the lone operator; here it refuses the file instead. Touches RH5302-006, RH5302-005, RH5308-008, RH5308-005, SHARED-DIAG-010.

**2 · RH5302 and RH5308 — a comment in front of the operator on its line**

Input:
```csharp
var x = a
        /* note */ &&
        b;
```

Before (`main`): not reported.

After, A (recommended): `&&` is reported, and the fix writes:
```csharp
var x = a
        /* note */ && b;
```

After, B: not reported, as today.

Why A: the operand is missing from the line whether or not a comment starts it, and the formatter joins it. The same holds for `?` and `:`. Touches RH5302-006, RH5308-008, SHARED-COMMENT-011.

**3 · Rule pages RH5302 and RH5308 — the operand follows the operator on its line**

Before and after: the four text pairs under *Rule pages RH5302 and RH5308* in the change doc.

After, A (recommended): the new texts. After, B: the pages stay as on `main`.

Why A: a user who follows the current text of RH5308, "Put each `?` and `:` at the beginning of its own line", can write exactly the layout that is now reported.

## Internal choices

- A requirement of its own per rule (RH5302-006, RH5308-008) instead of extending RH5302-002 and RH5308-002, which the issue names: the reason differs. Alternative: extend the column requirements.
- The condition is stated by its cause, "the first token behind the operator starts on a later line", not as "alone on its line". It therefore covers comments, directives, and disabled text without a list. Answer B to question 1 or 2 would need an exception to it.
- FMT-BREAK-017 states the join of the right operand as a clarification; so far only its `Why:` implied it. Alternative: leave it out.
- The rule pages are changed although the report is not the most common one, because how to fix it changes. Alternative: leave them (question 3, B).

## Follow-up candidates

_None._

## Architecture findings

_None._
