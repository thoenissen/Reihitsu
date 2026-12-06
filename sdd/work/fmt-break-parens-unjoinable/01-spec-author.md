Role: spec author
Commit: 4878b32
Verdict: shape question

No spec diff and no change doc yet: item 15's shape decides the draft (question 1), and item 17's boundary is asked alongside it (question 2) because the earlier decision reads two ways there. Item 18 needs no question. The full draft follows the answers.

My prompt carried no intended fix or verdict to ignore.

## State of `main` per item

Established at 4878b32 (= `main` 47eb0e4 plus the run's own claim and lead files) by running `scripts/format.sh` on fixtures under `/tmp/sa1442/`. The issue's requirement mapping is crossed: nested conditionals are FMT-BREAK-018, accessor lists FMT-BREAK-024/-025, parenthesized patterns FMT-BREAK-022.

- **Item 15 (accessor list that cannot be joined).** Partly settled on `main`.
  - The `public⏎int B { get; }` half is done: the modifier join (FMT-BREAK-041) and FMT-BREAK-024 together give `public int B { get; }`.
  - A declaration that stays over several lines (for example `public int // c⏎P { get; set; }`) was decided by the maintainer in thoenissen/Reihitsu#1830: the list joins the line the declaration ends on, however the list was written. That decision supersedes round 9's "left as written" for that shape. The comment between type and name is due to be declared unsupported in thoenissen/Reihitsu#2122.
  - Still open: a comment, a directive, or disabled text **in the gap between the token in front of `{` and `{`**. FMT-BREAK-024 says it does not decide this. `AccessorListLayout.Apply` guards it with `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` and lays such a list out over several lines. That happens also when the trivia leaves `{` on the token's line (`int Q /* q */ { get; set; }` becomes four lines, and so do `int R // r⏎{ get; set; }`, `int T /* t */ { get;⏎set; }`, `int V /* v */ { get; set; } = 5;`, `int this[int a] /* i */ { get; }`, and the active branch's `{ get; }` behind `#if X … #else`).
  - RH5408 reports none of these shapes (`scripts/apply-fix.sh RH5408`: only the plain `int P⏎{⏎get; set;⏎}` was fixed).
- **Item 17 (parenthesized nested conditional).** Open on `main`. Every input in question 2's *Input* stays on one line. Two further facts:
  - Inside a conditional that already spans several lines, an unparenthesized nested branch is spread (`: b⏎? 2⏎: 3`), but a parenthesized one stays `? (b ? 1 : 2)`. This also shows in the RH5308 fix result (`scripts/apply-fix.sh RH5308`, measured), which will change with the item.
  - `[a ? (b ? 1 : 2) : 3, 4]` stays on one line. FMT-BREAK-022's second bullet makes it one element per line once the branch counts as nested.
- **Item 18 (parenthesized `case` pattern).** Open on `main`. FMT-BREAK-022 now states "The opening parenthesis of a wrapped parenthesized pattern MUST start its own line", with no `case` exception. Its `case`-introduction condition, which covers combinators and `not`, is already stated for the brace. Measured:
  - `case (1 or⏎2):` becomes `case⏎(⏎1⏎or 2⏎):`.
  - `case not (3 or⏎4):` becomes `case not⏎(⏎…`.
  - `case 7 or (8 or⏎9):` becomes `case 7⏎or⏎(⏎…`.
  - Not introduced by the label, and these keep their `(` on its own line: `case P { A: (5 or⏎6) }:`, `v is (1 or⏎2)` (`is⏎(`), and a switch-expression arm `(1 or⏎2) => 1`.
  - Round 9 item 18 (b) ("the `(` rule in FMT-BREAK-022 with the same `case` exception as for property patterns") decides the target with one reading. Only the opening `(` of a pattern the label introduces stays on the line it is written on. The inner pattern and `)` keep the one-element-per-line layout, so `case (⏎1⏎or 2⏎):`, as `case P {⏎A: 1⏎or 2⏎}:` already is. No question.

## Changed requirements

_None yet._ This handover holds only the shape questions.

## Examples for the tests

_None yet._

## Examples checked

All of the following are under `/tmp/sa1442/q`.

- Every input and option file of the questions below compiles: `scripts/compile-fixture.sh /tmp/sa1442/q` reported 7 compiled, 0 with errors.
- The *Before* outputs were measured with `scripts/format.sh`.
- The options' unchanged parts match today's output (A17, B17: `scripts/format.sh` on a copy, run twice, showed no diff apart from the final newline the cleanup removes).
- Where an option differs from today, its output is derived, not measured:
  - item 15: the one-line lists of A and the kept lines of B;
  - item 17: `x` in both options, and `s` and `t` in B.
  - The column of each `{` line and of continuation lines is the indentation phase's, taken from the nearest measured shape.

## Output questions

### 1 · Formatter · auto-property accessor list with a comment in front of its `{` (thoenissen/Reihitsu#1442 item 15; FMT-BREAK-024, FMT-BREAK-025, FMT-BREAK-001)

Input:
```csharp
class C
{
    int Q /* q */ { get; set; }

    int R // r
    { get; set; }

    int S /* s */
    {
        get;
        set;
    }

    int T /* t */ { get;
        set; }
}
```

Before (`main`): every one of the four lists is spread, as below for `Q`:
```csharp
    int Q /* q */
    {
        get;
        set;
    }
```

After, A (recommended) — the list is on one line wherever its `{` stands. The `{` joins the declaration's line only when no comment is between them:
```csharp
class C
{
    int Q /* q */ { get; set; }

    int R // r
    { get; set; }

    int S /* s */
    { get; set; }

    int T /* t */ { get; set; }
}
```

After, B — a list that cannot join the declaration's line is left as written (the literal round-9 wording, thoenissen/Reihitsu#912 item 15 (b)):
```csharp
class C
{
    int Q /* q */ { get; set; }

    int R // r
    { get; set; }

    int S /* s */
    {
        get;
        set;
    }

    int T /* t */ { get;
        set; }
}
```

After, C — a comment, directive, or disabled text in front of an accessor list's `{` is declared unsupported, in a change of its own. The file is left unchanged and the CLI reports it as unsupported at the comment. The code fixes that format such a property (among them RH5111's) are no longer offered there. Escalation 10.

Why A: the maintainer's answer in thoenissen/Reihitsu#1830 made the list's layout independent of how it was written. A keeps that, so a comment outside the list does not change its layout. B would keep a half-wrapped `T` that no rule reports. C would delete only the one special case that spreads such a list.

Both sides of the boundary (unchanged by every option, already decided): `int P⏎{⏎get; set;⏎}` with no comment gives `int P { get; set; }` (FMT-BREAK-024), and a comment inside the list (`{⏎get; // w⏎set;⏎}`) keeps the list spread (FMT-BREAK-025).

Complete list: the options treat a comment, a directive, and disabled text in that gap alike. They apply to properties and indexers, an initializer behind the list included (`int V /* v */ { get; set; } = 5;`).

### 2 · Formatter · which conditionals count as nested (thoenissen/Reihitsu#1442 item 17; FMT-BREAK-018)

Round 9 item 17 (c) reads "parentheses transparent, lambda body not". The issue reads this as "a branch that, without its parentheses, is a conditional". Because the decision names the lambda body as an exception, it can also be read as "any conditional inside a branch, except in a lambda body". The two readings differ below.

Input:
```csharp
class C
{
    int N(int i)
    {
        return i;
    }

    void M(bool a, bool b, bool c)
    {
        var x = a ? (b ? 1 : 2) : 3;
        var s = a ? (b ? 1 : 2) + 1 : 3;
        var t = a ? N(b ? 1 : 2) : 3;
        var u = (a ? b : c) ? 1 : 2;
        System.Func<int> f = a ? () => b ? 1 : 2 : null;
    }
}
```

Before (`main`): unchanged; all five stay on one line.

After, A (recommended) — only a branch that is itself a conditional, with or without parentheses around it, counts as nested. `s`, `t`, the condition of `u`, and the lambda body of `f` do not count:
```csharp
        var x = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var s = a ? (b ? 1 : 2) + 1 : 3;
        var t = a ? N(b ? 1 : 2) : 3;
        var u = (a ? b : c) ? 1 : 2;
        System.Func<int> f = a ? () => b ? 1 : 2 : null;
```

After, B — a conditional anywhere inside a branch counts as nested, except inside a lambda body. The condition is not a branch:
```csharp
        var x = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var s = a
                    ? (b
                           ? 1
                           : 2) + 1
                    : 3;
        var t = a
                    ? N(b
                            ? 1
                            : 2)
                    : 3;
        var u = (a ? b : c) ? 1 : 2;
        System.Func<int> f = a ? () => b ? 1 : 2 : null;
```

Why A: it is the issue's own reading. It spreads exactly the shape that reads like `a ? 1 : b ? 2 : 3`, and a conditional buried in an operand or an argument stays a value on its line.

Complete list: in both options, `x` changes and `u` and `f` stay. Options A and B differ only in `s` and `t`.

## Internal choices

- Item 15's scope is the gap between the token in front of `{` and `{`. The shape the issue's `public⏎int B` example stands for (a wrapped declaration) is already decided by thoenissen/Reihitsu#1830 and is not reopened. Alternative: re-ask it under round 9's "left as written", which a later maintainer answer superseded.
- Item 18 is treated as decided by round 9 item 18 (b). The `case`-introduction condition that FMT-BREAK-022 already states for the brace will be reused for the `(`, by reference within the requirement, not restated. Alternative: ask whether `case not (` and `… or (` follow the label, which FMT-BREAK-022's existing condition already settles.
- The change doc will name the requirements by their real IDs (FMT-BREAK-018, -022, -024, and -025 only if option A or B changes its scope), not by the issue's crossed mapping.

## Follow-up candidates

_None._
