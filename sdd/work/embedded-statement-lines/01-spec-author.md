Role: spec author
Commit: 84450d2
Verdict: #2250: shape question; #2232: shape question

Before the full draft (`squad/roles/spec-author.md`, *Before the full draft*): three questions decide the shape of the requirements, so only they are written here. No spec, change doc, or ledger line is written yet.

My prompt carried no intended fix or suspected cause. One note on the inputs: `00-lead.md` treats the two issue comments of 2026-12-20 as maintainer answers (decision 1). `sdd/policy.md`, *Issue intake*, says something different: an issue comment under the maintainer's account that carries the agent footer is agent text, "never a maintainer clarification". Both comments carry the footer. I write the draft on the lead's decision. Since the first batch goes to the maintainer anyway, I recommend that the lead add one line to it: confirm that the two recorded decisions (#2250 question 1 = A, nested `using`/`lock`/`fixed` indented and not stacked; #2232 question 2 = A) are the maintainer's.

## thoenissen/Reihitsu#2250

### Changed requirements

None yet. Planned once the questions are answered: a new FMT-BREAK requirement in `formatter/line-breaks-statements.md`, which replaces that spec's non-goal "Unbraced embedded statements keep the line breaks the author wrote" for `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, including the `while` of a `do` whose body is not a block. FMT-INDENT-004 gets a nested `using` example. FMT-BREAK-036's example (`while (b)` / `if (a) // why`) gets checked for staleness.

### Examples for the tests

Not yet.

### Examples checked

Today's output on `main` (84450d2), from `scripts/format.sh` on fixtures under `/tmp/esl/`:
- `while (x)x = false;`, `do x = false; while (x);`, `for (;;) x = false;`, `foreach … x = false;`, `lock (this) x = false;`, `using (…) x = false;`, `while (a) while (b) x = false;`, `while (b) do x = false; while (a);`: each stays on one line, and the empty gap in `while (x)x` is kept.
- `using (…) using (…) { }`, `lock (this) lock (this) { }`, `fixed (…) fixed (…) { }`, `while (b) try { } finally { }`, `while (b) switch …`: the header stays on one line and the braces go one level deeper (12).
- `while (a) ;` becomes `while (a);`, and `for (; a;) ;` becomes `for (; a;);`.
- `foreach (var c in xs) /* c */ x = false;` and `do x = false; /* c */ while (x);` stay on one line.
- `if (a) M(); else while (b) { … }`: the transform braces the `else` body, so `else while` never reaches whole-document output.

Cases the draft decides without asking:
- A comment between `)` and the embedded statement, as in `foreach (…) /* c */ x = false;`, stays behind `)`, because the line break goes in front of the moved token (FMT-BREAK-001).
- An `if`/`else` body that the structural transform leaves unbraced stays as written, as the answer says ("as today").

### Output questions

**3 · Formatter · an empty statement as the embedded statement of a loop**

The recorded answer ("an unbraced embedded statement … that shares its owner's line starts its own line") taken literally covers this. Today the formatter keeps an empty statement where it is, and FMT-BREAK-006 leaves empty statements in a block as written. The lead may judge this covered by the answer and not ask it.

Input:
```csharp
class C
{
    void M(bool a)
    {
        while (a) ;
        for (; a;) ;
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool a)
    {
        while (a);

        for (; a;);
    }
}
```

After, A (recommended):
```csharp
class C
{
    void M(bool a)
    {
        while (a)
            ;

        for (; a;)
            ;
    }
}
```

After, B: as today: the `;` stays on its owner's line, with no space in front of it.

Why A: the empty body is an embedded statement like any other, and on its own line it shows that the loop body is empty instead of looking like the loop's terminator.

Requirement IDs it touches: the new FMT-BREAK requirement, FMT-BREAK-006 (empty statements as written), FMT-INDENT-004. Its boundary neighbour, an embedded statement that is not empty, is decided by the answer (`while (x)` / `    x = false;`).

### Internal choices

- The planned requirement for #2250 states its cause as "the embedded statement of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement that is not a block and starts on the line that ends its owner's header (the `)`, or the `do` keyword)". It does not list statement kinds, so `try`, `switch`, `if`, another loop, and `checked` bodies are all covered. The alternative was to list the kinds found so far.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2232

### Changed requirements

None yet. Point 2 (`while (b) if (a)`) follows from #2250's requirement. The `while (b)` / `if (x) … else if (y)` layout from the issue becomes an example of it. Point 1 waits for question 1, and RH5204's result waits for question 2.

### Examples for the tests

Not yet.

### Examples checked

Today's output on `main` (84450d2):
- `scripts/format.sh` on `L: if (a) { … }`, `K: while (a) { … }`, and `S: switch (c) { … }` (label at 4): the label goes to 8 and its statement stays behind it. The braces stand at 8 and the body at 12, for every statement kind.
- `J: { … }`: the block starts its own line below `J:`.
- `scripts/apply-fix.sh RH5403` on `L: if (a) { … }`, `K: while (a) { … }`, `c++; if (c > 0) { c--; }`, and `while (b) if (a) { … }`: the fix puts the braces under the keyword in every case (`if`, `while`), not only for `if`.
- `scripts/apply-fix.sh --diagnostics-only RH5204`:
  - reported: braces under the `if` of `L: if`, under the `while` of `K: while`, under the `if` of `c++; if (c > 0)`, and under the `while` of `else while (y)`;
  - not reported: braces at the label's depth (8) behind `L: if` (today's whole-document output), and braces at 12 under the `if` of `while (b)` / `if (a)`.
  - Only lines whose first token is a brace or a keyword are checked (RH5204-001), so `c++;` in the body is never reported.
- Whole-document formatting moves an `if` or a loop that follows another statement onto its own line: `c++; /* x` ⏎ `*/ if (a) { … }` and `; while (a) { … }` are split by the blank-line requirement in front of a block statement. Behind a label, the statement stays on the label's line.

### Output questions

**1 · Formatter · the braces and body of a statement other than `if` behind a label**

The recorded answer to #2232 question 2 puts the braces of `L: if (a)` under the `if` and the body one level deeper. It names only `if`.

Input:
```csharp
class C
{
    void M(bool a, int c)
    {
    K: while (a) { a = false; }
    W: while (a) a = false;
    S: switch (c) { default: break; }
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool a, int c)
    {
        K: while (a)
        {
            a = false;
        }

        W: while (a) a = false;
        S: switch (c)
        {
            default:
                break;
        }
    }
}
```

After, A (recommended): every statement behind a label lays out like `L: if (a)`. Its braces and its `while` of a `do` stand under its first token. Its body, its switch sections, and its unbraced embedded statement are one level deeper than that token:
```csharp
class C
{
    void M(bool a, int c)
    {
        K: while (a)
           {
               a = false;
           }

        W: while (a)
               a = false;
        S: switch (c)
           {
               default:
                   break;
           }
    }
}
```

After, B: only `if` behind a label lays out under its keyword. Every other statement keeps its braces at the label's column, and its embedded statement is one level deeper than the label:
```csharp
class C
{
    void M(bool a, int c)
    {
        K: while (a)
        {
            a = false;
        }

        W: while (a)
            a = false;
        S: switch (c)
        {
            default:
                break;
        }
    }
}
```

The two options cover every statement kind that can follow a label, not only the three shown. A block behind a label (`J: { … }`) is not affected: it starts its own line below the label today, and does so under both options. In both options `L: if (a) { … }` lays out as the answer decided: braces at 11, body at 15.

Why A: the cause is that the statement does not start its line, not that it is an `if`. A is also what the RH5403 fix already writes for `K: while (a) { … }`. Under B, RH5204 would need a separate exception for `if`.

Requirement IDs it touches: FMT-INDENT-002 (labeled statement indented like any other), FMT-INDENT-004, FMT-PIPE-017, FMT-PIPE-036 (its *Why* records the node-level decision "braces under the `if` keyword"), RH5204-001.

**2 · RH5204 · Indentation must use 4 spaces per scope level — the braces of a statement that does not start its line**

The recorded answer says that RH5204 does not report the braces of `L: if (a)` under the `if`. #2232 (*Interaction with RH5204*) also asks for RH5204's result on the other shapes in which a fix writes the braces under a statement that does not start its line: behind another statement (`c++; if (c > 0)`, the RH5403 fix's output) and behind an `else` other than `else if` (`else while (y)`, which FMT-PIPE-036 places under the `while`). It also leaves open what RH5204 does with the column the formatter wrote until now: braces at the label's depth.

Input:
```csharp
class C
{
    void M(bool a, bool y, int c)
    {
        L: if (a)
        {
            c++;
        }

        K: if (a)
           {
               c++;
           }

        c++; if (c > 0)
             {
                 c--;
             }

        if (a)
        {
        }
        else while (y)
             {
                 y = false;
             }
    }
}
```

Before (`main`): reported are the four braces of `K: if` (lines 11 and 13), of `c++; if (c > 0)` (lines 16 and 18), and of `else while (y)` (lines 24 and 26). The braces of `L: if` at the label's depth are not reported.

After, A (recommended): RH5204 accepts both columns for every statement that does not start its line, the depth column and the column under the statement's first token (with the body one level deeper). No line of the input is reported.

After, B: RH5204 expects only the column under the statement's first token. Reported are the two braces of `L: if` at the depth (lines 6 and 8), and the fix moves each one to 11. `K: if`, `c++; if`, and `else while` are not reported.

After, C: only behind a label are the braces under the keyword accepted. Reported are the braces of `c++; if (c > 0)` and of `else while (y)`, as today, and `L: if` and `K: if` are not reported.

Why A: both columns are ones a Reihitsu tool writes. The depth column is the formatter's earlier output, and it is also where the braces end up once whole-document formatting has moved an `if` behind another statement onto its own line. The keyword column is the formatter's new output and the RH5403 fix's output. A therefore never reports a fix's or the formatter's result. B would make RH5204's fix move `c++; if (c > 0)` ⏎ `{` (at 8) to 13, which whole-document formatting then moves back to 8 when it splits the line.

Requirement IDs it touches: RH5204-001, RH5204-006, SHARED-DIAG-010, FMT-PIPE-036.

### Internal choices

- RH5204's rule page (`documentation/rules/RH5204.md`): to be decided on the answer to question 2. Under A, it reports less only in a corner case, so the page stays unchanged (`squad/roles/spec-author.md`, job step 4).

### Follow-up candidates

_None._

## Whole run

No build or test run yet; only `scripts/format.sh`, `scripts/apply-fix.sh`, and `scripts/compile-fixture.sh` on fixtures under `/tmp/esl/`. The output-question numbering (1, 2 for #2232 and 3 for #2250) is the order I recommend for the batch.
