Role: spec author
Commit: a95505f23ffb6f538f720ed3b80ecfd2c7e0837c
Verdict: shape question

No spec diff and no change doc is written yet: the answers below decide which constructs the requirements name (`squad/roles/spec-author.md`, *Before the full draft*). All "before" outputs are from `scripts/format.sh` on this commit; `main` differs only by the claim commits. Every "after" output, for each option, is stable under the formatter today.

## thoenissen/Reihitsu#2357

### Changed requirements

_None yet._

### Examples for the tests

_None yet._

### Examples checked

- Question 1, input and both outputs: `scripts/format.sh` changes nothing, `scripts/compile-fixture.sh` compiles.
- Question 2, input and both outputs: `scripts/format.sh` changes nothing; parsed only, the one compiler error is CS9401 (the `unsafe` modifier needs `/unsafe`).

### Output questions

**1 · Formatter · a space in front of the parameter list of a struct or a union**

The complete list of answer 1A names the primary constructor of a record and a class. It does not name a struct or a union, while the answer's main statement ("no space in front of the `(` of a declaration") reaches both.

Input:
```csharp
struct S (int a)
{
    public int P => a;
}

readonly struct T (int a)
{
    public int P => a;
}

union U (int, string);
```

Before (`main`): unchanged, every gap is kept as written. A line break in the same gap is already joined without a space (`struct S⏎(int a)` becomes `struct S(int a)`, and a union likewise).

After, A (recommended):
```csharp
struct S(int a)
{
    public int P => a;
}

readonly struct T(int a)
{
    public int P => a;
}

union U(int, string);
```

After, B: unchanged from today; `struct S (int a)` keeps its space.

The two shapes added under A, a struct's primary constructor and a union's list of case types, are complete. The neighbours are decided by answer 1A and tight under both options: `class K(int a)`, `record R(int A);`, `record struct R(int A);`.

Why A: a struct's and a union's list are written like a class's and a record's, so `struct S (int a)` would otherwise stay apart next to `class K(int a)`.

**2 · Formatter · a space in front of the `[` of a fixed-size buffer and of a function pointer's calling convention**

One is the `[` of a declaration and one the `[` of a type; the complete list of answer 1A names neither.

Input:
```csharp
unsafe struct F
{
    public fixed int _b [4];
    public delegate* unmanaged [Cdecl]<int, void> _f;
}
```

Before (`main`): unchanged, both gaps are kept as written.

After, A (recommended):
```csharp
unsafe struct F
{
    public fixed int _b[4];
    public delegate* unmanaged[Cdecl]<int, void> _f;
}
```

After, B: unchanged from today.

The two shapes under A are complete. Neighbours, the same under both options: `int[] _a` is tight by answer 1A, and `delegate* unmanaged` keeps the space behind the `*`.

Why A: both are written tight in the C# documentation style the formatter's own examples already use, and every other `[` behind a name or a type is then tight too.

Requirements the two questions touch: FMT-SPACE-002, FMT-SPACE-024, FMT-SPACE-027, FMT-SPACE-034.

### Internal choices

- `record struct R (int A);` counts as a record's primary constructor in answer 1A and becomes tight; the alternative, asking it with question 1, is not needed because the answer names "record".
- Planned form of the requirement, by its cause and not by a list of owners: a new requirement decides the gap by its right token, the opening bracket of an array rank specifier, an indexer's parameter list, an attribute's argument list, or a declaration's or an anonymous method's parameter list. A lambda's parameter list is outside it (FMT-SPACE-024, FMT-SPACE-026). With 1B or 2B it gets the excluded owners as explicit conditions.

### Follow-up candidates

**Formatter · a space in front of the `(` of a positional pattern** (outside the run: a pattern is no declaration, type, or attribute)

Input: `return o is R (1);`

Before (`main`): kept as written; `o is R⏎(1)` is joined to `o is R(1)`.

After, A (recommended): `return o is R(1);`

After, B: unchanged.

Why A: the same gap across a line break is already written tight. Touches FMT-SPACE-002. Filter facts: does not damage user code; no corpus hit found for the spaced shape in `src/` or `thoenissen/Scruffy`. Reached by whole-document formatting through the CLI.

## thoenissen/Reihitsu#2358

### Changed requirements

_None yet._

### Examples for the tests

_None yet._

### Examples checked

- Question 3, input and both outputs: `scripts/format.sh` changes nothing, `scripts/compile-fixture.sh` compiles, together with an extension `GetEnumerator(this Range range)`, which the spread of a range needs.

### Output questions

**3 · Formatter · the gap behind the `..` of a spread whose operand is a range that starts with a value**

Answer 2A gives every spread element one space and lists the spread of a range (`[.. ..5]`) as unchanged. For a range with a left operand the two readings differ.

Input:
```csharp
List<int> a = [..1..n];
List<int> b = [..^3..^1];
```

Before (`main`): unchanged, the gap behind the first `..` is kept as written.

After, A (recommended):
```csharp
List<int> a = [.. 1..n];
List<int> b = [.. ^3..^1];
```

After, B: unchanged from today; `[..1..n]` stays, and `[.. 1..n]` stays too.

Neighbours, the same under both options: `[..arr]` becomes `[.. arr]`, `[..(1..n)]` becomes `[.. (1..n)]`, `[.. ..5]` stays, and the range itself stays tight (`1..n`).

Why A: the first `..` spreads and the second builds the range; the space tells them apart, and every spread element is then written alike.

Requirements touched: FMT-SPACE-002, FMT-SPACE-040.

### Internal choices

- Planned form: a new requirement for the `..` of a spread element and of a slice pattern with a pattern behind it, decided by the left token, whatever token follows; FMT-SPACE-040 then points to it. `[.. ..5]` needs no exception, because one space is what it has today. The alternative, extending FMT-SPACE-040, would put two decisions with different reasons into one requirement.
- FMT-BREAK-072 states that the join behind a spread's or a slice's `..` keeps the empty separator (`..⏎xs` becomes `..xs`) and shows it in its examples. The joined gap follows answer 2A (`.. xs`), because the spacing phase decides a gap by its tokens and not by whether it held a line break (FMT-SPACE-002). Its text and examples change with the full draft.

### Follow-up candidates

_None._
