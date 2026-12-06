Role: spec author
Commit: 71b4bfd
Verdict: #1889: shape question; #2123: shape question

Both issues ask the same output question — whether, and how far, the formatter joins a wrapped parameter list of an indexer — and its answer decides the shape of the whole spec diff (which declarations a new requirement covers, which examples of FMT-BREAK-011, FMT-BREAK-012, RH5419, and SHARED-DIAG-010 go stale). As `squad/roles/spec-author.md`, *Before the full draft*, prescribes, this handover carries only the shape questions and the inputs they need; no spec, change doc, or requirement ID is written yet. The prompt carried no intended fix or verdict to ignore.

## thoenissen/Reihitsu#1889

### Changed requirements

None yet — written on the answer to questions 1 and 2.

### Examples for the tests

None yet.

### Examples checked

- Question 1 input (`/tmp/ipj/in/q1.cs`, the input below plus a parameter with a multi-line attribute argument list that was dropped from the question): `scripts/format.sh` on a copy prints the *Before* block below for every declaration shown; the formatter keeps each wrapped indexer list one parameter per line, the accessor-list indexer and the interface indexer included. `scripts/compile-fixture.sh` reports only CS0592 for the dropped attribute parameter; the input as shown compiles.
- Question 1 output A (`/tmp/ipj/a/a.cs`): compiles (`compile-fixture.sh`: 1 compiled, 0 with errors); every declaration the option does not change is a fixed point of today's formatter (`format.sh` changed only the missing final newline), and each joined indexer line is one today's formatter keeps.
- Question 2 input (`/tmp/ipj/in2/q2.cs`): `format.sh` prints the *Before* block below; a list written with both parameters on the first line and the raw string spanning lines is split one parameter per line today (FMT-BREAK-013). Parsed and compiled; the only compiler error, CS0111, came from the fixture holding two indexers with the same signature, not from either declaration. Output B of question 2 is not produced by any code today: the column of the raw string's content follows the alignment today's formatter gives it (under the opening quotes), recomputed for the joined line.

### Output questions

**1 · Formatter · a wrapped indexer parameter list — which declarations join it onto one line**

Input:
```csharp
interface I
{
    int this[int a,
             int b] { get; }

    void M(int a,
           int b);
}

class C
{
    int this[byte a,
             byte b] => a;

    int this[short a,
             short b]
    {
        get => a;
        set
        {
        }
    }

    int this[long a, // note
             long b] => 1;

    void M(int a,
           int b)
    {
    }
}
```

Before (`main`): unchanged — every wrapped list stays one parameter per line.

After, A (recommended) — every indexer joins, with an expression body or an accessor list; methods stay:
```csharp
interface I
{
    int this[int a, int b] { get; }

    void M(int a,
           int b);
}

class C
{
    int this[byte a, byte b] => a;

    int this[short a, short b]
    {
        get => a;
        set
        {
        }
    }

    int this[long a, // note
             long b] => 1;

    void M(int a,
           int b)
    {
    }
}
```

After, B — only the expression-bodied indexer joins (`int this[byte a, byte b] => a;`); the two accessor-list indexers and the methods stay as in *Before*.

After, C — every wrapped parameter list joins, indexers and methods alike: as A, and in addition `void M(int a, int b);` in `I` and `void M(int a, int b)` in `C`.

After, D — unchanged, as *Before*; only RH5419's code fix joins an expression-bodied indexer.

Under every option the indexer with `// note` inside its list stays as written: a join never crosses a comment, a directive, or disabled text. The lists of the options are complete for these declaration kinds: an indexer has either an expression body or an accessor list; C reaches every other parameter list as well (constructors, delegates, local functions, operators, records, lambdas).

Why A: an indexer's signature is short and reads like the index it takes — the formatter already always joins the index list of an element access (`m[1,⏎2]`) — so one layout for every indexer, whatever its body, while methods keep their wrapped lists.

**2 · Formatter · a wrapped indexer parameter list with a parameter that spans lines**

Asked only for the options of question 1 that join an indexer's list (A, B, C); it is the boundary of that join.

Input:
```csharp
class C
{
    int this[int a,
             string s = """
                 x
                 """] => a;
}
```

Before (`main`):
```csharp
class C
{
    int this[int a,
             string s = """
                        x
                        """] => a;
}
```

After, A (recommended) — as *Before*: a parameter that spans lines keeps the list one parameter per line.

After, B — the parameters join although one spans lines:
```csharp
class C
{
    int this[int a, string s = """
                               x
                               """] => a;
}
```

Why A: it is the rule the formatter already applies to the index list of an element access and to type argument lists, which join only when no element spans lines.

### Internal choices

- RH5419 keeps reporting an expression-bodied indexer whose parameter list holds a comment, a directive, or disabled text and spans lines (RH5419-001, RH5419-004), as today; with option A, B, or C the formatter keeps only that shape on several lines, so the RH5419 exception in SHARED-DIAG-010 narrows to it instead of going away entirely, as #1889 claims. Alternative: stop reporting that shape, which would change a diagnostic — a visible output — that neither issue asks to change. Nothing visible changes under the recommendation.
- One change doc for both issues, which share one cause (the line-break decision for an indexer's bracketed parameter list in `sdd/specs/formatter/line-breaks.md`). Alternative: one change doc per issue.

### Follow-up candidates

_None._ The issue's *Additional Context* mentions whether RH5106 and RH5107 check an indexer's bracketed list; it is a different question and is not taken up here.

## thoenissen/Reihitsu#2123

### Changed requirements

None yet — written on the answer to question 1 above, which is this issue's own question (its options A, B, C map to this issue's A, B, C plus option B of #1889; its option D to this issue's C).

### Examples for the tests

None yet.

### Examples checked

See #1889 above; the input of question 1 holds this issue's input (`interface I` with an indexer and a method) unchanged.

### Output questions

Questions 1 and 2 under #1889 above; the answers of the two issues are one answer.

### Internal choices

_None_ beyond those under #1889. FMT-BREAK-024, which #2123 names, needs no change of its own: with a joined parameter list the declaration is on one line, and today's formatter keeps `int this[int a, int b] { get; }` on one line (verified as part of output A).

### Follow-up candidates

_None._
