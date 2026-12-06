Role: spec author
Commit: 3b52b7d4
Verdict: #1291: spec written; #2099: shape question

## thoenissen/Reihitsu#1291

### Changed requirements

- FMT-BREAK-018 — Conditional expressions are on one line or one branch per line — clarified (`Why:` only). "RH5308 reports the same shapes" is replaced by what RH5308 reports (a multi-line conditional not laid out this way) and does not report (a conditional written on one line, also one that contains a nested conditional), with the P11 statement that the formatter spreads the nested one nonetheless. The normative sentence and example are unchanged; the example already shows `return a ? 1 : b ? 2 : 3;` spread.
- FMT-BREAK-021 — Object initializers are always laid out over several lines — clarified (`Why:` and one new example). The sentence "RH5301 and RH5303 report the same shapes, apart from the `with` initializer, which no rule reports" was inaccurate in more places than the issue names. It now says what each rule reports and adds the P11 statement for what no rule reports: a one-line collection initializer assigned to a member (`L = { 1, 2 }`; RH5304 reports only a split or a non-block wrap), an object initializer assigned to a member (`Inner = { X = 1 }`; an RH5304 non-goal), an anonymous object creation (an RH5301 non-goal), and a `with` initializer. The new example shows `L = { 1, 2 }` and `Inner = { X = 1 }` inside a multi-line object creation, the case no rule reports. The normative sentence already stated this behavior ("also when the author wrote it on one line", the assigned-initializer sentence), so no requirement text changed.
- SHARED-EQUAL (struct-equality) — no change. Verified: `sdd/specs/shared/struct-equality.md` already states the definition, as the issue's 2026-11-16 comment says.

No requirement ID was added, so `requirement-ids.txt` is unchanged. The new text names rules, not analyzer requirement IDs, so no `Uses` row changes. The rule pages of RH5301, RH5303, RH5304, and RH5308 are unchanged: what they report does not change.

The premise was checked against the shipped code rather than taken from the issue (its decision section and comments carry the agent footer). The maintainer's choice of option A ("the analyzers stay as they are, the specs state the behavior") is recorded in agent-written decision comments on thoenissen/Reihitsu#1214 (Q1) and thoenissen/Reihitsu#1218 (Q4). Nothing visible depends on that record: the spec now states today's output and today's diagnostics.

### Examples for the tests

None needed. The issue's "Done when" asks for tests and tags to stay unchanged. The new FMT-BREAK-021 example writes down behavior FMT-BREAK-021 already required. If the test implementer wants a covering test for it, its seed is the new example.

### Examples checked

- FMT-BREAK-021, new nested example: `scripts/format.sh` run twice on a copy of the input matches the output block, apart from the final newline the cleanup phase removes. `scripts/compile-fixture.sh` compiles both blocks. `scripts/apply-fix.sh` for RH5301, RH5303, and RH5304 on the input shows `no-diagnostic` for each.
- FMT-BREAK-018, existing example's `return a ? 1 : b ? 2 : 3;`: `scripts/apply-fix.sh RH5308` shows `no-diagnostic`, and `scripts/format.sh` spreads it as the example shows.
- FMT-BREAK-021 `Why:` claims:
  - RH5301 reports `new C { L = { 1, 2 } };` and `Foo b = new() { A = 1 };` on one line (`fixed`).
  - RH5303 reports `new List<int> { 1, 2 };` on one line (`fixed`).
  - RH5304 shows `no-diagnostic` for `new C { L = { 1, 2 } }` on one line and for `L = { 1, 2 }` inside a multi-line creation.
  - RH5301, RH5302, RH5303, RH5305, and RH5306 show `no-diagnostic` for `L = { 1, 2 }` and `Inner = { X = 1 }` inside a multi-line creation.
  - RH5301 and RH5303 show `no-diagnostic` for `var d = new { A = 1 };`.

### Output questions

_None._

### Internal choices

- The struct-equality part of the issue needs no edit, because the shared spec already holds it. The alternative was to restate it, which would be a duplicate.
- The FMT-BREAK-021 `Why:` was corrected for anonymous objects and nested object initializers as well as for `L = { 1, 2 }`, because the old sentence was wrong for all three. The alternative was to fix only the instance the issue names and leave the rest of the sentence false.
- A new example was added to FMT-BREAK-021 for the unreported nested case. The alternative was a `Why:` change only.

### Follow-up candidates

- RH5308-001 says "A conditional expression on one line that contains no nested conditional expression MUST NOT be reported". It leaves the one-line nested conditional unstated, while the analyzer does not report it (verified) and the rule page says a one-line conditional is never reported. This is spec wording only and changes no output: a clarification candidate for `sdd/specs/analyzer/RH5308.md`. It is outside this run's issues.

## thoenissen/Reihitsu#2099

Only the shape question below is written. No spec text is drafted for this issue yet.

### Changed requirements

None yet. The draft waits for the answer below.

### Examples for the tests

None yet. The covering row the issue names is `ArrowJoinsTheParameterListInEveryForm`, DataRow "Element of a collection expression", in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/LambdaArrowJoinTests.cs`. Its method already carries `[Requirement("FMT-BREAK-041")]`, so "the covering test carries the tag" already holds for FMT-BREAK-041.

### Examples checked

Every command below ran `scripts/format.sh` on a fixture of the input, inside `void M()` of `class C`:

- The issue's input `Func<int, int>[] col = [x⏎    => x];` gives `Func<int, int>[] col = [⏎    x => x⏎];` with the `[` on the `=` line. The output is idempotent on the second run and matches the test row's expected value. **The issue's "after" (`col =⏎[` with the `[` on a line of its own) is not today's output.**
- These inputs end on one line:
  - The argument list `N(x⏎    => x, 1);` gives `N(x => x, 1);`.
  - The array initializer `new Func<int, int>[] { x⏎    => x };` gives `new Func<int, int>[] { x => x };`.
- Every FMT-BREAK-022 construct whose only line break stands in a gap that this phase joins gives one element per line:
  - `[x =>⏎x]`, `[(object)⏎1]`, and `[new⏎object()]` (gaps of FMT-BREAK-041)
  - the list pattern `o is [not⏎null]`
  - the property pattern `p is { A: not⏎null }`, whose brace also starts its own line
  - the positional pattern `t is (not⏎null, 1)`
  - the parenthesized pattern `o is [(not⏎null)]`
  - `o is [1 or⏎2]` (the combinator join of FMT-BREAK-017)

  All compile (`scripts/compile-fixture.sh`).

### Output questions

**Q1 — Is a collection expression or pattern judged on the lines as written, or on the lines left after this phase's joins?**

- Requirement IDs: FMT-BREAK-022, FMT-BREAK-041 (and the joins of FMT-BREAK-017 inside a pattern).
- Input:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int>[] col = [x
            => x];
    }
}
```

- Real output (`main`, `scripts/format.sh`, idempotent):

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int>[] col = [
                                   x => x
                               ];
    }
}
```

- Why it may look wrong: the line break was only inside the gap FMT-BREAK-041 joins. Once it is joined, the collection would fit on one line. The other lists of this phase are judged after such joins:
  - an argument list (FMT-BREAK-012 judges an element "once the wraps inside it … are joined") gives `N(x => x, 1);`;
  - an array initializer (FMT-BREAK-046, "on the lines the other requirements of this phase leave") gives `new Func<int, int>[] { x => x };`.

  The spec has two readings for the same input:
  - FMT-BREAK-022 ("written on one line MUST stay on one line. When one of them spans several lines …") reads as the lines as written.
  - FMT-BREAK-041's closing sentence ("laid out by the requirements that lay it out when it is written on one line") reads as the joined line.

  The same holds for every FMT-BREAK-022 construct (list pattern, property pattern clause, parenthesized pattern, positional pattern clause, complex element initializer) and for every join of this phase inside one, not only a lambda's `=>`. For example, `o is [not⏎null]` and `o is [1 or⏎2]` today become one element per line.
- Reading A (today's output; the issue's proposal): such a construct is judged on its lines as written. FMT-BREAK-022 would state it as a principle for all of its constructs and for every line break this phase joins inside one. FMT-BREAK-041's closing sentence would name the joined gap's own construct and point to FMT-BREAK-022 for an enclosing collection expression or pattern. The output is the real output above, and `var a = o is [not⏎null];` gives:

```csharp
        var a = o is [
                         not null
                     ];
```

- Reading B (like argument lists and array initializers): such a construct is judged on the lines the other requirements of this phase leave inside it. This is a behavior change of FMT-BREAK-022, so it needs a change doc and production code, and it leaves the tests lane:

```csharp
        Func<int, int>[] col = [x => x];
        var a = o is [not null];
```

- Recommendation: A. It is today's output, an existing test pins it, and it is stable on the second pass. FMT-BREAK-022's "written on one line" wording already leans that way. The issue only asks to write it down. B would be a formatter behavior change that no issue of this run asks for.

**Shape, within A (internal):** I recommend stating it once in FMT-BREAK-022 as a principle, for every construct it names and every join of this phase inside one, rather than only for a lambda in a collection expression. FMT-BREAK-041's closing sentence would then name the joined gap's own construct and refer to FMT-BREAK-022. The alternative is a sentence in FMT-BREAK-041 only, as the issue proposes. It would miss the same behavior behind `not`, `or`, casts, and `new`.

### Internal choices

- If the answer is A, the covering row already carries FMT-BREAK-041. Whether the collection-expression row also gets FMT-BREAK-022 is the test implementer's decision, for example by moving that row into a method of its own. Tagging the whole DataRow method with FMT-BREAK-022 would over-tag its other rows.
- If the answer is A, the change is spec text plus possibly a requirement tag, so the tests lane holds. If no tag changes, the diff is docs-only. That is the lead's call.

### Follow-up candidates

_None._

## Whole run

No architecture test run was needed: no requirement ID, `Uses` row, or code owner was added or removed. Changed file: `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-018 and FMT-BREAK-021 only).
