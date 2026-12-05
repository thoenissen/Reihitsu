Role: spec author
Commit: 01b032d
Verdict: open question

This is repair round 2. The worklist was: answer 16A, decision 16 (FMT-BREAK-015 postfix exception), and decision 17 (RH5419 in the change doc's *Code fixes*). My prompt quoted the maintainer's answer 16 and the lead's decisions, which I checked against `00-lead.md`. It carried no suspected cause and no hoped-for verdict. I touched no tests, no code, and no rule page.

The answered part of 16A is fully specified. One boundary of the new rule is not covered by any answer, so it is asked below as output question 17. That boundary is the gap between two clauses, and the gap in front of a query's first `from`. The verdict is `open question` because the implementer's predicate depends on the answer. The test implementer can already write the tests for the in-clause gaps, because no reading of Q17 changes them.

## thoenissen/Reihitsu#1927

### Changed requirements

- FMT-SPACE-030 — One space on each side of a query clause's keyword — added (answer 16A). The rule puts exactly one space between a query clause's keyword and each token next to it inside the innermost clause that holds both. These are FMT-BREAK-048's gaps, whether written on one line or joined. It has four conditions:
  - It applies whatever the neighbour is: a word, or punctuation such as `(`, a prefix operator, a literal's start, a closing `)`/`]`/`}`, or a literal's end.
  - It applies to a gap written on one line and to a joined gap alike.
  - An earlier rule decides first: a comma behind `descending` is FMT-SPACE-004's, and the space behind a query `in` is FMT-SPACE-024's.
  - A keyword counts by its clause in the syntax tree.

  Comments and directives in these gaps are refused by FMT-UNSUP-017. I added the ledger entry. `horizontal-spacing.md` `Uses` gains FMT-BREAK-048. I added no code owner, because the rule type does not exist yet, as with FMT-SPACE-029 in `09-spec-author.md`. Once the implementer adds an `ISpacingRule` type, its name goes into `horizontal-spacing.md` and `sdd/specs/README.md`.
- FMT-SPACE-002 — changed. The rule order ends with "a query clause's keyword (FMT-SPACE-030)". At HEAD no earlier rule decides any in-clause pair other than the comma (checked below).
- FMT-BREAK-048 — clarified. The join paragraph now says that a keyword and a punctuation neighbour it joins get one space from FMT-SPACE-030, as on one line (`select⏎(x, x)` → `select (x, x)`, `on F(x)⏎equals F(y)` → `on F(x) equals F(y)`). Its examples hold only word neighbours, so they already agree with 16A and are unchanged. `line-breaks.md` `Uses` gains FMT-SPACE-030.
- FMT-BREAK-015 — clarified (decision 16).
  - "postfix" is back in the list of operator wraps, as on `main`.
  - A new sentence says the operator wrap of a postfix expression is the gap behind its `++`, `--`, or null-forgiving `!`. This rule does not join that gap, even where no other requirement joins it, as in front of a range's `..`: `xs[i++⏎..j]` keeps its line break, while `xs[i⏎..j]` is joined.
  - The gap in front of the operator belongs to FMT-BREAK-053 or FMT-BREAK-040.

Change doc `sdd/changes/2026-12/unowned-gap-joins.md`, which stays Accepted:
- Affected requirements: FMT-SPACE-030 added.
- What: a sentence for the space next to a query clause's keyword.
- Visible output changes: a new section, *A query keyword next to punctuation*, with the joined forms and the one-line forms of answer 16's examples.
- *Code fixes* gets two additions:
  - RH5403 on `if (b) { var a = from x in xs select(x, x); }`: `select(x, x)` on `main`, `select (x, x)` after.
  - The RH5419 sentence for decision 17: on `main`, `int I.⏎this[int a,⏎int b] => a;` and `int I⏎.this[…]` are reported and the fix is withheld. After, the fix is offered and writes `int I.this[int a, int b] => a;` (FMT-BREAK-052, RH5419-004).
- Decisions: item 16 (16A) added.
- Where the requirements live: FMT-SPACE-030 is a spacing requirement for the same reason as FMT-SPACE-029.

No rule page changes. No analyzer reports these spaces: on the 16A outputs and on the one-line inputs, `apply-fix.sh` for RH6001, RH6006, RH6007, RH6008, RH6017, RH6018, RH6019, RH6020, and RH6024 reported nothing. RH6010 reported only the pre-existing `new[] {from … }` brace in my probe, which is unrelated.

### Examples for the tests

- FMT-SPACE-030: both examples, the one-line example and the joined one.
- FMT-BREAK-015: the inline pair `xs[i++⏎..j]` (kept) and `xs[i⏎..j]` (joined). This is `main`'s output, which the code already gives, so the test pins it.
- RH5419: already pinned by `VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis` / `…AndItsDot`. No new test is needed.

### Examples checked

All fixtures are under `/tmp/sa17`. "main" means a worktree at c9a7d5d (`/tmp/sa17/main`).
- FMT-SPACE-030, one-line example (`ex1`):
  - `compile-fixture.sh`: 2 of 2 compile.
  - `format.sh` at HEAD: the only differences from the After are the 16A spaces (`where!b`, `F(x)descending`, `select(x, x)`, `F(x)equals`, `select-x`, `by(x`, `from(int`), which are not built yet. The `descending ,` → `descending,` comma and the `x  by` collapse match. A second pass is stable.
  - main gives the same output as HEAD.
- FMT-SPACE-030, joined example (`ex2`): compiles. At HEAD the joins are built and only the 16A spaces differ. A second pass is stable.
- Change doc, *A query keyword next to punctuation* (`ex`): compiles. On main the output is the input as written, apart from the final newline (cleanup), which confirms "Before: unchanged". At HEAD only the 16A spaces differ from the After.
- Change doc, RH5403 query sentence: `apply-fix.sh RH5403` at HEAD and on main gives `select(x, x)` in the expanded block, under LF and CRLF.
- Change doc, RH5419 sentence: `apply-fix.sh RH5419` gives `fixed` → `int I.this[int a, int b] => a;` at HEAD and `no-fix-offered` on main, under LF and CRLF.
- FMT-BREAK-015 postfix (`in2`, `pf`):
  - `xs[i++⏎..j]` compiles and keeps its break, with `..j` aligned under `i++`.
  - `xs[i⏎..j]` is joined.
  - `xs[i--⏎..]` keeps its break.
  - HEAD and main give identical output.
  - The `xs[r!⏎..j]` probe (`Index? r`) also keeps its break, but it is parsed only: CS0029 (lifted `Range?`). It is not a spec example.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: "FMT-SPACE-030: no test covers it". This is expected until the test implementer tags its tests.

## Output questions

### Q17 — A query keyword next to punctuation across a clause boundary

Answer 16A covered the gaps inside a clause, which are the ones the join touches. It did not cover the gap between two clauses, which is in front of the keyword that starts a clause or a query continuation, or the gap in front of a query's first `from`. These gaps are never joined (FMT-BREAK-048, *Inside one clause*). Today, on `main` and at HEAD alike, they keep what the author wrote, with runs collapsed (FMT-SPACE-002). Where an earlier rule decides the pair, that rule wins in every reading: `(from` (FMT-SPACE-004), `=>from` (FMT-SPACE-017), `= from` (FMT-SPACE-010). This looks wrong because `where (x > 0)select x` glues the keyword to the `)` in the same way 16A just fixed inside a clause. Requirement IDs: FMT-SPACE-030 and FMT-SPACE-002. FMT-BREAK-048 only by reference.

Input, which is also today's output (compiles; `/tmp/sa17/q17/in`):

```csharp
using System.Linq;

class C
{
    void M(int[] xs, bool[] bs)
    {
        var i = from x in xs where (x > 0)select x;
        var j = from x in xs select F(x)into z select z;
        var l = from x in xs let n = F(x)where n > 0 select n;
        var v = from x in xs where bs[0]select x;
        var k = (from x in xs select x).ToArray();
        var u = new[] {from x in xs select x };
        var s = $"{from x in xs select x}";
    }

    static int F(int x)
    {
        return x;
    }
}
```

**A — only inside a clause (the scope 16A's examples showed).** The output is the input as written.

**B — also between two clauses of a query.** The keyword that starts a clause or a continuation gets one space in front of it. The token in front of the query's first `from` stays as today.

```csharp
        var i = from x in xs where (x > 0) select x;
        var j = from x in xs select F(x) into z select z;
        var l = from x in xs let n = F(x) where n > 0 select n;
        var v = from x in xs where bs[0] select x;
        var k = (from x in xs select x).ToArray();
        var u = new[] {from x in xs select x };
        var s = $"{from x in xs select x}";
```

**C — every side of every query keyword, also in front of the first `from`.** This is the literal reading of "on each side". It is B, plus:

```csharp
        var u = new[] { from x in xs select x };
        var s = $"{ from x in xs select x}";
```

`(from` stays tight under C too (FMT-SPACE-004 decides first).

Recommendation: **B**. The gap in front of `select`, `where`, or a continuation's `into` glues a keyword to punctuation exactly as 16A's cases did, and the reader meets it in the same query. The gap in front of the first `from` belongs to the construct around the query: the inside of initializer braces is a non-goal of FMT-SPACE tracked in thoenissen/Reihitsu#1440, and an interpolation hole's `{` is not a query token. C would make `$"{ from …}"` asymmetric. All three files compile (`compile-fixture.sh /tmp/sa17/q17`: 4 of 4).

## Internal choices

- FMT-SPACE-030 is a new requirement rather than a clause of FMT-SPACE-024 or FMT-SPACE-029. It spaces both sides of many keywords, for a reason of its own. The alternative was widening FMT-SPACE-024, which covers only the space behind a keyword.
- FMT-SPACE-030 states its scope through FMT-BREAK-048's gaps, which are read from one place, rather than through a list of neighbour kinds. The neighbour kinds are given only as explanation (role, job 6).
- FMT-BREAK-015: the postfix exception is its own sentence, after the owners' list, rather than an inline parenthesis in the operator-wrap list. The output is the same, and the sentence names the `..` case the audit found.
- FMT-SPACE-030 states no other side for the *inside one clause* condition until Q17 is answered, so the spec does not write the questioned output. Once Q17 is answered, the condition gets its other side and an example.

## Follow-up candidates

_None._

## thoenissen/Reihitsu#1905

Decision 17 only: the RH5419 sentence in the change doc's *Code fixes* (see above). No requirement changed.

## thoenissen/Reihitsu#1875

Decision 16 only: FMT-BREAK-015's postfix exception (see above). This keeps `main`'s output.

## thoenissen/Reihitsu#1876

Nothing in this round.

## Whole run

Files changed:
- `sdd/specs/formatter/horizontal-spacing.md`
- `sdd/specs/formatter/line-breaks.md`
- `sdd/specs/requirement-ids.txt`
- `sdd/changes/2026-12/unowned-gap-joins.md`
- this handover
