Role: spec author
Commit: 1fa7218
Verdict: #2149: spec written; #2146: spec written

The prompt carried no intended fix or suspected cause beyond the issues' own proposals; the issues' goals were read as proposals (`agent-filed`).

## thoenissen/Reihitsu#2149

### Changed requirements

- FMT-BREAK-063 — A line break a join removes counts by the construct around it — added (clarification of existing behavior; no change doc, per `00-lead.md` decision 2).
- FMT-BREAK-012 — A list is on one line or one element per line — clarified: the incomplete enumeration of counted joins (015, 016/047, 020/061, 027/062, 059) is replaced by "every join of this phase inside it" with a pointer to FMT-BREAK-063.
- FMT-BREAK-013 — A multi-line element splits its list — clarified: one sentence pointing to FMT-BREAK-063.
- FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — clarified: "a requirement of this phase joins" becomes "a join of this phase removes (FMT-BREAK-063)"; the examples now start with a FMT-BREAK-015 wrap (`m[i:⏎1,⏎2]`), which the old list omitted.
- FMT-BREAK-058 — An indexer's parameter list is joined onto one line — clarified: pointer to FMT-BREAK-063 in the first condition.

The issue's code goal (one owner for "does an element span lines after the phase") is not a spec matter; the spec names no implementation and the code owners are unchanged.

### Examples for the tests

FMT-BREAK-063 (three examples: the "does not count" side across an argument list, a nested argument list, an index list, a conditional expression, an array initializer, and a parameter list; the "counts" side for a collection expression, a list pattern, and a collection expression nested in an argument; and the kept-by-comment condition). No new test is needed for the pointer edits in 012/013/014/058: their examples are unchanged.

### Examples checked

See *Whole run*.

### Output questions

_None._ Every statement written matches today's output (see *Whole run*).

### Internal choices

- The one statement is a new requirement (FMT-BREAK-063) rather than an extension of FMT-BREAK-039, which held the fullest statement so far; alternative: make FMT-BREAK-039 the owner. Recommended because FMT-BREAK-039 is the rule for one join, and every other join already points to it only as "the line break in front of an argument list".
- FMT-BREAK-063 states the principle "every join of this phase" and lists the joins only as explanation ("Among them"). Alternative: an exhaustive enumeration. Basis for the principle: `LineBreakListRewriter` runs after every rewriter of the phase that joins a gap inside an expression (`LineBreakAssignmentRewriter`, `DeclarationSemicolonLineBreakRewriter`, `AttachedPartLineStartRewriter`, `ContinuationJoinRewriter`, `ListElementInteriorJoinRewriter`), and judges an element after predicting the two later ones that join inside an element (`AttributeTargetFormattingRewriter`, `ChainLineBreakRewriter`); the other later rewriters (binary operator, second ternary, switch-case `when`, array-initializer braces, member/property/declaration-brace/constraint rewriters) only move or write line breaks, or act inside a block, which already spans lines. The skeptic may want to attack this claim with a join of a later rewriter inside a list element.
- The constructs FMT-BREAK-063 names are the ones whose requirements already decide them (012, 014, 058, 018, 046, 037 on one side; 022 on the other). A coverage sentence leaves every other construct to its own requirement. Binary-operator chains, pattern combinator chains, and fluent chains behave as "the line it becomes" today (`i is >⏎1 or 2 or 3`, `x + -⏎i + 3`, `s.Foo⏎(1).Bar().Baz()` all end on one line), but no requirement lays them out by "spans several lines", so they are not named.
- Line breaks this phase *writes* are left out of FMT-BREAK-063 and stay with the requirements that state them (013, 014, 018, 022, 061), since both issues ask only about removed line breaks. See the follow-up candidate for the one place they differ.

### Follow-up candidates

Phase-written line break behind a lambda's attribute list counts in an argument list but not in an index list. Not within this run's issues: both ask how a *removed* line break counts, and the run keeps output unchanged. Today (verified, input compiles):

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int j] => j;

    void M(C m)
    {
        N([A] (int x) => x, 1);
        _ = m[[A] (int x) => x,
            1];
    }

    void N(Func<int, int> f, int j)
    {
    }
}
```

becomes

```csharp
        N([A]
          (int x) => x,
          1);
        _ = m[[A]
              (int x) => x, 1];
```

Why it looks wrong: the same element, which the phase spreads over two lines, makes an argument list one argument per line (FMT-BREAK-013) but leaves an index list on one line behind a multi-line element, which is the shape FMT-BREAK-013's Why calls hiding elements; FMT-BREAK-014 states the exception ("The one line break the phase writes that does not count is the one behind the attribute list of a lambda") without a reason of its own. Requirements: FMT-BREAK-013, FMT-BREAK-014. Readings: (a) keep both as today; (b) the index list counts it too, giving `_ = m[[A]⏎(int x) => x,⏎1];` with the `1` on its own line; (c) the argument list does not count it either, giving `N([A]⏎(int x) => x, 1);`. Recommendation: (b), so a phase-written line break counts alike for every list, as FMT-BREAK-061 and FMT-BREAK-022 already state for written line breaks; rare input (an attribute on a lambda inside an index). Relevant to the run only as a fact: a shared judgment that keeps today's output has to keep this difference.

## thoenissen/Reihitsu#2146

### Changed requirements

- FMT-BREAK-063 — added (shared with #2149; the one requirement the issue asks for).
- FMT-BREAK-018 — Conditional expressions are on one line or one branch per line — clarified: points to FMT-BREAK-063 instead of FMT-BREAK-039.
- FMT-BREAK-022 — Wrapped collection expressions and patterns get one element per line — clarified: pointer to FMT-BREAK-063 on the "still counts" bullet; the examples stay.
- FMT-BREAK-037 — The constraints of a clause are on one line or one constraint per line — clarified: the clause is judged after every join of the phase inside it (the old text named only FMT-BREAK-052, although FMT-BREAK-014 joins a type argument list inside a constraint: `where T : I<⏎T>, new()` ends on one line today).
- FMT-BREAK-039 — An argument list starts on the line of the code in front of it — clarified: the two bullets that stated the count become one sentence pointing to FMT-BREAK-063, keeping the interpolation-hole example.
- FMT-BREAK-040, FMT-BREAK-041, FMT-BREAK-053, FMT-BREAK-056, FMT-BREAK-059 — clarified: "as FMT-BREAK-039 states for the line break in front of an argument list" becomes "as FMT-BREAK-063 states"; FMT-BREAK-040's and FMT-BREAK-059's Why sentences point to FMT-BREAK-063 too.
- FMT-BREAK-046 — A multi-line array initializer puts its braces on lines of their own — clarified: pointer to FMT-BREAK-063.
- FMT-BREAK-047, FMT-BREAK-061, FMT-BREAK-062 — clarified: their "counts for nothing" bullets point to FMT-BREAK-063. Their normative sentences stay: each is the requirement of one join, with its own examples and maintainer decisions.

The issue's FMT-BREAK-012 point (the nested single-line list joined behind its opening parenthesis, `void P([A(⏎1)] int a, int b)`) is covered: FMT-BREAK-063 names "the join of a nested single-line list behind its opening delimiter (FMT-BREAK-012)", and that input is one line today. No rule page changes: nothing a user sees changes.

### Examples for the tests

FMT-BREAK-063, as under #2149.

### Examples checked

See *Whole run*.

### Output questions

_None._

### Internal choices

As under #2149. In addition: Why paragraphs of FMT-BREAK-061 and FMT-BREAK-062 that list "the joins of FMT-BREAK-015, FMT-BREAK-039, FMT-BREAK-047, and FMT-BREAK-059 ... already leave their list on one line" are left as they are: they record why each decision was taken, not which joins count.

### Follow-up candidates

_None_ beyond the one under #2149.

## Whole run

### Examples checked

Fixtures outside the repository, each example's input and output as their own file:

- FMT-BREAK-063 example 1 (list, nested list, index list, conditional, array initializer, parameter list): `scripts/format.sh` twice on a copy — first-pass output equals the example's output (apart from the final newline the cleanup phase removes), second pass unchanged; `scripts/compile-fixture.sh` on inputs and outputs: compiles.
- FMT-BREAK-063 example 2 (collection expression, list pattern, collection expression inside an argument): same commands, matches, idempotent, compiles.
- FMT-BREAK-063 example 3 (comment keeps the line break): same commands, matches, idempotent, compiles.
- FMT-BREAK-014 new inline case `m[i:⏎1,⏎2]` → `m[i: 1, 2]`: formatted, matches (inline example, not compiled on its own).
- FMT-BREAK-037 inline case `where T : I<⏎T>, new()` → one line: formatted, matches.

Sweep that backs the "every join" principle (formatted, idempotent on a second pass; parse only, not compiled): joins of FMT-BREAK-012 (nested open paren), 014 (nested index and angle lists), 015, 016, 020, SHARED-CHAIN-003, 027/062, 039, 040, 041 (`=>` both sides, `new`, cast, `is`, `not`, modifier, `stackalloc`), 045, 048, 049, 050, 052, 053, 054, 056, 059 — each inside an argument list, a parameter list (where it can stand), an attribute argument list, an index list, a type argument list, an indexer parameter list, a conditional expression branch, and an array initializer: every construct ended on the line it becomes; the same joins inside a collection expression, a list pattern, a property pattern, and a positional pattern gave one element per line. No case departed from what FMT-BREAK-063 states.

### Checks

- `scripts/test.sh --project architecture`: 281 passed, 1 failed — `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`: "FMT-BREAK-063: no test covers it". Expected until the test implementer tags a test with FMT-BREAK-063; ledger, ID format, and `Uses` checks pass.
- `scripts/lane-check.sh bug-fix --head worktree`: `LANE CHECK: confirmed — claimed bug-fix, diff needs only docs`.
