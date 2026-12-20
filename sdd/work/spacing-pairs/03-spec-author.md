Role: spec author
Commit: a07202c1f31d7b2854cd67c5fde71c9049ce5852
Verdict: spec written

Amendment of the spec diff of `01-spec-author.md` at the lead's decisions 2 and 3 (`00-lead.md`, *Decisions taken*), and a completed Q3. Files: `sdd/specs/formatter/horizontal-spacing.md` (FMT-SPACE-024, FMT-SPACE-038) and `sdd/changes/2026-12/token-pair-spacing.md` (still `Status: Draft`). No requirement ID was added or removed; the ledger is unchanged. No rule page changes.

The prompt carried the lead's decisions, which are the amendment asked for, and no suspected cause or hoped-for verdict beyond them.

## thoenissen/Reihitsu#1440

- **FMT-SPACE-038 widened (decision 2).** The rule now applies when the `(` behind the modifier opens a tuple type and is the first token of the declaration's type: the type is the tuple type itself, or an array, nullable, or pointer type built on it (`public(int, int)[] A;`, `public(int, int)? O;`, local `static(int, int)[] K()`, `unsafe(int, int)* P;`). It is stated by its cause, the type's first token, not as a list of wrappers. The other side of the condition is written down too: in `public List<(int, int)> L;` the modifier stands in front of a word, and the `(` behind `<` belongs to FMT-SPACE-005. The Why says the gap is decided by the token in front of the type and cites FMT-SPACE-024's `this (int, int)[] t`. The example gains `public(int, int)[] A;`, `public(int, int)? O;`, and a local `static(int, int)[] L()`. FMT-SPACE-024's pointer sentence now reads "in front of a type that starts with a tuple type" and adds `public(int, int)[] A;`.
- **Change doc.** The *What* bullet of FMT-SPACE-038 is reworded the same way. The visible-output example carries the same three new rows in Before and After. A new *Decisions* subsection, *The modifier rule follows the token in front of the type*, records decision 2.
- **RH6021 (decision 3).** The change doc never claimed that goal; I checked with `grep` for `RH6021` and for "colon". A new *Decisions* subsection, *Not in this change*, now says that analyzer reporting is not changed and that #1440's request to check RH6021's exemption is not part of this change.

## thoenissen/Reihitsu#2179

- FMT-SPACE-038: as above. #2179's row `static(int A,int B)M()` is unchanged.
- Q3 is completed below.

## thoenissen/Reihitsu#2153

No change.

## Whole run

`scripts/test.sh --project architecture`: 310 passed, 1 failed. The failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, for the 8 new IDs FMT-SPACE-034 to FMT-SPACE-041, which have no covering test yet. This is the same expected failure as in `01-spec-author.md`.

## Changed requirements

- FMT-SPACE-024 — One space behind a modifier or prefix keyword in front of its operand — changed (pointer to FMT-SPACE-038 widened to a type that starts with a tuple type)
- FMT-SPACE-038 — One space behind a declaration's modifier in front of a tuple type — changed against the 01 draft (condition: the declaration's type starts with the tuple type's `(`; example)

All other changes of `01-spec-author.md` stand.

## Examples for the tests

As in `01-spec-author.md`. In addition, FMT-SPACE-038's new rows `public(int, int)[] A;`, `public(int, int)? O;`, and a local `static(int, int)[] L()`, plus the boundary `public List<(int, int)> L;`, which keeps the modifier's space and the tight `<(`. The skeptic's pinned values that change (`PrefixKeywordSpacingTests` and `HorizontalSpacingRequirementTests`, listed in `02-skeptic.md`) are unaffected by this amendment.

## Examples checked

- **FMT-SPACE-038, spec and change doc.** Both blocks are copied byte for byte from `/tmp/sa3/in038/in.cs` and `/tmp/sa3/out038/out.cs`.
  - `scripts/compile-fixture.sh`: both files compile.
  - `scripts/format.sh` on copies, against today's code: the input differs only at `static(int A,int B)M()` → `static(int A, int B) M()`, which matches the change doc's Before sentence, so the new rows stay tight today. The output is unchanged, so it is a fixed point of every other rule.
  - The pointer row `public unsafe(int, int)* P;` compiles with CS9401 only (it needs `/unsafe`), so it appears in prose only and not in the example.
- **Q3 fixture** (`/tmp/sa3/q3/q.cs`). Compiles. The Before below is today's `scripts/format.sh` output. After A is that output with the space added at each row, and it compiles. Formatting After A today leaves it unchanged.

## Output questions

Q1 and Q2 of `01-spec-author.md` stand as written; the skeptic confirmed both lists complete.

**3 · Formatter · the space in front of a switch expression's `switch`, whatever token ends the expression in front of it** (replaces Q3 of `01-spec-author.md`)

Input:
```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i)switch { _ => 1 };
        var b = arr[0]switch { _ => 1 };
        var c = "x"switch { _ => 1 };
        var d = $"x"switch { _ => 1 };
        var e = """x"""switch { _ => 1 };
        var f = 'c'switch { _ => 1 };
        var g = 1.5switch { _ => 1 };
        var h = s!switch { _ => 1 };
        var j = i++switch { _ => 1 };
        var k = i--switch { _ => 1 };
        var l = new[] { 1 }switch { _ => 1 };
        var m = i switch { _ => 1 }switch { _ => 1 };
        var n = r.End..switch { _ => 1 };
    }
}
```

Before (`main`):
```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i)switch
                {
                    _ => 1
                };
        var b = arr[0]switch
                {
                    _ => 1
                };
        var c = "x"switch
                {
                    _ => 1
                };
        var d = $"x"switch
                {
                    _ => 1
                };
        var e = """x"""switch
                {
                    _ => 1
                };
        var f = 'c'switch
                {
                    _ => 1
                };
        var g = 1.5switch
                {
                    _ => 1
                };
        var h = s!switch
                {
                    _ => 1
                };
        var j = i++switch
                {
                    _ => 1
                };
        var k = i--switch
                {
                    _ => 1
                };
        var l = new[] { 1 }switch
                {
                    _ => 1
                };
        var m = i switch
                {
                    _ => 1
                }switch
                {
                    _ => 1
                };
        var n = r.End..switch
                {
                    _ => 1
                };
    }
}
```

After, A (recommended):
```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i) switch
                {
                    _ => 1
                };
        var b = arr[0] switch
                {
                    _ => 1
                };
        var c = "x" switch
                {
                    _ => 1
                };
        var d = $"x" switch
                {
                    _ => 1
                };
        var e = """x""" switch
                {
                    _ => 1
                };
        var f = 'c' switch
                {
                    _ => 1
                };
        var g = 1.5 switch
                {
                    _ => 1
                };
        var h = s! switch
                {
                    _ => 1
                };
        var j = i++ switch
                {
                    _ => 1
                };
        var k = i-- switch
                {
                    _ => 1
                };
        var l = new[] { 1 } switch
                {
                    _ => 1
                };
        var m = i switch
                {
                    _ => 1
                } switch
                {
                    _ => 1
                };
        var n = r.End.. switch
                {
                    _ => 1
                };
    }
}
```

After, B: only `N(i) switch` and `arr[0] switch` get the space. Rows `c` to `m` stay as written. Row `n` becomes `r.End..switch` even when the author wrote `r.End.. switch`, because FMT-SPACE-040 removes the whitespace on both sides of a range's `..`, and under B no earlier rule decides this gap.

The rows are complete. Each row is a kind of token that can end the governing expression and needs no whitespace in front of `switch`:
- `)` and `]`;
- `}` of an initializer, an anonymous object, or a switch expression;
- a literal token of any kind: string (regular, verbatim, raw, UTF-8), character, or numeric;
- the closing quote of an interpolated string;
- the postfix `!`, `++`, and `--`;
- the `..` of a range without a right operand.

Every other token that can end the expression is an identifier or a keyword, which needs whitespace in front of `switch` to stay two tokens. FMT-SPACE-002 already makes that whitespace one space.

Why A: the space separates the keyword from the expression it switches on, whatever that expression ends with. `when` (FMT-SPACE-020, FMT-SPACE-041) and `case` (FMT-SPACE-033) already get one space whatever stands next to them, and `is` gets one in front of it in `r.End.. is Range` (FMT-SPACE-010).

Requirement IDs: FMT-SPACE-039. Answer A drops its "`)` or `]`" condition and its coverage sentence, and adds the rows to its example. Row `n` also touches FMT-SPACE-040: under A, FMT-SPACE-039 comes earlier in FMT-SPACE-002's order and keeps the space behind the `..`. Today's output keeps every gap tight, which looks wrong next to `N(i) switch`.

## Internal choices

- **FMT-SPACE-038's title is kept** ("in front of a tuple type"). The modifier still stands in front of a tuple type's `(` in every case the rule covers. The alternative was to retitle it "in front of a type that starts with a tuple type". That is longer and changes no output.
- **The pointer row is shown in prose only.** `unsafe(int, int)* P;` needs `/unsafe`, and the spec's compiled examples avoid it. The alternative was an unsafe example block that only parses.
- **RH6021 is named in the change doc** as not part of the change. Decision 3 drops the goal from the run, and the PR closes #1440, so the doc says outright that the goal is left out. The alternative was to leave the doc silent, since it never claimed the goal.

## Follow-up candidates

None new. F1 and F2 of `01-spec-author.md` and F1 widened, F3, F4, and F5 of `02-skeptic.md` stand.
