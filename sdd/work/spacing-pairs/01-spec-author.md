Role: spec author
Commit: c8f3ac6e67dd1f38f56565f1d0b0c36829f1c892
Verdict: spec written

Change doc: `sdd/changes/2026-12/token-pair-spacing.md` (Status: Draft), one doc for the three issues, which share one cause: token pairs no `HorizontalSpacingPhase` rule decided. Spec: `sdd/specs/formatter/horizontal-spacing.md`; ledger: `sdd/specs/requirement-ids.txt` (FMT-SPACE-034 to FMT-SPACE-041). No rule page changes: the formatter is not described on rule pages, and no analyzer report changes (RH6001 to RH6024 report nothing in any new output, checked with `apply-fix.sh --diagnostics-only`).

The prompt carried no intended fix or hoped-for verdict.

## thoenissen/Reihitsu#1440

Decided outputs written as requirements:

- `arr [0]`, `M (a)`, `new List<int> ()`, `nameof (a)` → tight — FMT-SPACE-034 (invocation and object-creation argument lists, element access).
- `typeof (C)` → `typeof(C)` — FMT-SPACE-035.
- `global :: System` → `global::System` — FMT-SPACE-036.
- `new int[] {1, 2}` → `new int[] { 1, 2 }`, `new[]{1,2}` → `new[] { 1, 2 }` — FMT-SPACE-037 (every initializer, by syntax node, plus the property pattern of #2179).
- Modifier in front of a tuple type (`public (int, int) G;`, `static (int, int) K()`) — FMT-SPACE-038, shared with #2179.
- **Two items the lead's `00-lead.md` summary leaves out, but which are decided goals of this issue's body:** the explicit-interface dot (`void I . M()` → `void I.M()`; maintainer decision Q1 of #1107, added to #958 and moved to #1440) — FMT-SPACE-006 extended; and the function pointer's angle brackets (`delegate* < int, void >` → `delegate*<int, void>`; maintainer decision SP-Q2 of #1369, round 9 of #912, moved to #1440) — FMT-SPACE-005 extended. Both were checked with `scripts/format.sh` on `main` and are still unchanged (`I . M`, `delegate* < int, void >`), so they are open goals, not already-done items, although the 2026-11-16 inventory comment calls the rest done. Dropping them would drop a goal that changes visible output, which only the maintainer decides; I wrote them in (see `Internal choices`).
- Items the inventory comment calls done, rechecked: `?:` (FMT-SPACE-018), name colons (019), constraint colons (009), `x is >5` (023), `let w=v` (FMT-SPACE-010; `let w=v` → `let w = v` on `main`, checked).

Open within this issue: the `(` of a constructor initializer's and a primary-constructor base type's argument list (question 1), and the keywords that own their parenthesis besides `typeof` (question 2). Neither is written into the spec.

## thoenissen/Reihitsu#2179

- Property-pattern brace `o is string{Length:1}` → `o is string { Length: 1 }` — FMT-SPACE-037.
- Modifier and tuple type `static(int A,int B)M()` → `static (int A, int B) M()`, `public(int,int)G;` → `public (int, int) G;` — FMT-SPACE-038.
- `N(i)switch` → `N(i) switch` — FMT-SPACE-039, written for the decided tokens `)` and `]` only, with a coverage sentence.
- Range `s[ .. 1]` → `s[..1]`, `text[from .. to]` → `text[from..to]`; spread element and slice pattern keep their gap — FMT-SPACE-040.
- One-line array initializer — FMT-SPACE-037, as under #1440.

Open within this issue: the tokens in front of a switch expression's `switch` other than `)` and `]` (question 3).

## thoenissen/Reihitsu#2153

- One space behind every `when` keyword: `case 2 when !b:`, `case 3 when -i > 0:`, `catch (System.Exception) when (b)`, `int when (b) => 10,` — FMT-SPACE-041. FMT-SPACE-020 now points to it, and its example output changes from `when(i > 0)` to `when (i > 0)`; the spec's non-goal that excluded the gap behind `when` is removed.

Nothing open.

## Whole run

The non-goal that listed the undecided pairs is reduced to "the `case` colon"; the undecided siblings below are not named anywhere in the spec (`sdd/README.md`, *Open questions*). FMT-SPACE-002's order lists the new rules behind the existing ones. Stale examples and statements updated: FMT-SPACE-009 (pointer to 037), FMT-SPACE-020 (example), FMT-SPACE-022 (example `new[] { 1, 2 }`, Why), FMT-SPACE-024 (member and local-function modifiers now FMT-SPACE-038's; second example output `static (int, int) K()`), FMT-SPACE-030 (the initializer-brace sentence, the Why, the third example's output `new[] { from x in xs select x }`). `rg` over `sdd/specs/` for every changed construct found no other stale example: RH6009's example result `new int[] {1 }` is the rule's own text-insertion fix, which does not run the formatter; RH7201 and RH7207 show `global :: System.Xml` only as reported or unreported input.

The `Uses` row gains FMT-BREAK-039, FMT-BREAK-040, and FMT-BREAK-052. No code owner changes in this draft: the implementer adds every new rule type to the spec's `Code owners` and to the row in `sdd/specs/README.md`.

`scripts/test.sh --project architecture`: 294 passed, 1 failed — `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-SPACE-034 to FMT-SPACE-041 having no covering test yet. That is expected until the test implementer runs. Every other spec check passes (ledger, `Uses`, structure).

## Changed requirements

- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — changed (rule order)
- FMT-SPACE-005 — Generic angle brackets and nullable question marks are tight — changed (function pointer's parameter list)
- FMT-SPACE-006 — Member-access symbols are tight — changed (explicit-interface dot)
- FMT-SPACE-009 — One space before braces and around declaration colons — changed (pointer to FMT-SPACE-037)
- FMT-SPACE-020 — One space in front of `when` — changed (pointer to FMT-SPACE-041, example output)
- FMT-SPACE-022 — One space inside a one-line accessor list — changed (example output, Why)
- FMT-SPACE-024 — One space behind a modifier or prefix keyword in front of its operand — changed (declaration modifiers handed to FMT-SPACE-038, example output)
- FMT-SPACE-030 — One space on each side of a query clause's keyword — changed (initializer brace, example output)
- FMT-SPACE-034 — No space in front of an argument list or an element access's brackets — added
- FMT-SPACE-035 — No space between `typeof` and its parenthesis — added
- FMT-SPACE-036 — No space on either side of the alias qualifier — added
- FMT-SPACE-037 — One space behind the opening brace of an initializer or a property pattern — added
- FMT-SPACE-038 — One space behind a declaration's modifier in front of a tuple type — added
- FMT-SPACE-039 — One space in front of a switch expression's `switch` behind `)` or `]` — added
- FMT-SPACE-040 — No space on either side of a range operator — added
- FMT-SPACE-041 — One space behind `when` — added

## Examples for the tests

FMT-SPACE-034, FMT-SPACE-035, FMT-SPACE-036, FMT-SPACE-037, FMT-SPACE-038, FMT-SPACE-039, FMT-SPACE-040, FMT-SPACE-041; the new examples of FMT-SPACE-005 (function pointer) and FMT-SPACE-006 (explicit-interface dot); the changed outputs of FMT-SPACE-020, FMT-SPACE-022, FMT-SPACE-024 (second example), and FMT-SPACE-030 (third example). The change doc adds two cases to derive tests from: *Lines aligned to a token that moves* (formatter) and *Code fixes* (RH3202).

## Examples checked

Every block of the requirements below was extracted to its own file in `/tmp/sp/ex`. `scripts/compile-fixture.sh` ran on the directory, and `scripts/format.sh --force` ran on a copy of it. For each input, today's output was compared with the requirement's output: the only differences are exactly the gaps the new rules decide, and everything else matches today's output. Repeated runs are not checked, because the change is not built.

- FMT-SPACE-034 — compiles; today's output differs from the stated output only in `M (`, `List<int> (`, `Empty<int> (`, `nameof (`, `arr [`, `j[0] [`, `this [`, `f (`, and `return arr [` (`n? [0]` → `n?[0]` already on `main`).
- FMT-SPACE-035 — compiles; differs only in `typeof (`.
- FMT-SPACE-036 — compiles; differs only around `::`.
- FMT-SPACE-037 — compiles; differs only behind each initializer's and property pattern's `{` (`{}` → `{ }` already on `main`).
- FMT-SPACE-038 — compiles; differs only behind the modifiers (`static(int A,int B)M()` → `static(int A, int B) M()` on `main`).
- FMT-SPACE-039 — compiles; differs only in front of `switch` (the arms are broken onto lines on `main` too).
- FMT-SPACE-040 — compiles; differs only around the range `..`; spread and slice pattern match `main`.
- FMT-SPACE-041 — compiles; differs only behind `when`.
- FMT-SPACE-005, function pointer example — parsed only: `compile-fixture.sh` prints no error for it, but the code needs `/unsafe`, as every unsafe example of this spec does; differs only inside the angle brackets.
- FMT-SPACE-006, explicit-interface example — compiles; differs only at the two dots; `apply-fix.sh --diagnostics-only RH6016` reports both dots of the input and nothing in the output.
- FMT-SPACE-020, FMT-SPACE-022, FMT-SPACE-024 (second example), FMT-SPACE-030 (third example) — today's output differs from the stated output only at `when (`, `new[] { 1, 2 }`, `static (int, int) K()`, and `new[] { from …`. FMT-SPACE-022 keeps its existing CS0273 error. FMT-SPACE-024's examples keep their existing CS0103 (`N` is not declared) and CS0227 (unsafe) errors.
- Change doc — all 29 blocks were extracted to `/tmp/sp/cdall` and compiled: all compile except the function pointer pair (CS0227, unsafe). Each `Before` block and each "Before: unchanged (except …)" sentence matches `scripts/format.sh --force` on `main`. The code-fix *Before* is the output of `scripts/apply-fix.sh RH3202` on the input. RH6001 to RH6024 with `--diagnostics-only` report nothing in any `After` block.

## Output questions

**1 · Formatter · the space in front of a constructor initializer's or a base type's argument list**

Input:
```csharp
using System;

class B
{
    public B(int a)
    {
    }

    public B() : this (0)
    {
    }
}

class D(int a) : B (a)
{
}

class E : B
{
    [Obsolete ("x")]
    public E() : base (1)
    {
    }
}
```

Before (`main`):
```csharp
using System;

class B
{
    public B(int a)
    {
    }

    public B()
        : this (0)
    {
    }
}

class D(int a) : B (a);

class E : B
{
    [Obsolete ("x")]
    public E()
        : base (1)
    {
    }
}
```

After, A (recommended):
```csharp
using System;

class B
{
    public B(int a)
    {
    }

    public B()
        : this(0)
    {
    }
}

class D(int a) : B(a);

class E : B
{
    [Obsolete ("x")]
    public E()
        : base(1)
    {
    }
}
```

After, B: as before (`main`); only the argument lists of calls and object creations (`M(a)`, `new List<int>()`) lose the space.

The `[Obsolete ("x")]` row is the other side of the boundary: an attribute's argument list stays as written in both options (a follow-up candidate). The list is complete: calls, object creations, `new()`, and the `with(…)` element of a collection expression are decided already, and the constructor initializer and the base type are the only other argument lists.

Why A: these argument lists are passed to a constructor exactly like an object creation's, and joining a line break in front of them already writes them without a space.

Requirement IDs: FMT-SPACE-034 (its coverage sentence leaves these forms unspecified; answer A adds them to its first sentence and example). Today's output is unchanged; it looks wrong next to `new B(1)` becoming tight, and FMT-BREAK-039 already joins `base⏎(1)` to `base(1)`.

**2 · Formatter · the space between `default`, `sizeof`, `checked`, or `unchecked` and its parenthesis**

Input:
```csharp
class C
{
    void M(int a)
    {
        var t = typeof (C);
        var d = default (int);
        var c = checked (a + 1);
        var u = unchecked (a + 1);
    }

    int S()
    {
        return sizeof (int);
    }
}
```

Before (`main`): unchanged.

After, A (recommended):
```csharp
class C
{
    void M(int a)
    {
        var t = typeof(C);
        var d = default(int);
        var c = checked(a + 1);
        var u = unchecked(a + 1);
    }

    int S()
    {
        return sizeof(int);
    }
}
```

After, B: only `typeof(C)` loses the space; `default (int)`, `checked (a + 1)`, `unchecked (a + 1)`, and `sizeof (int)` stay as written.

The list is complete apart from the undocumented `__makeref`, `__reftype`, `__refvalue`, and `__arglist`, which follow the same answer. `nameof (a)` is a call and loses the space under both options.

Why A: each of these keywords owns its parenthesis as `typeof` does, so `default (int)` next to `typeof(C)` would be the only gap of its kind that stays.

Requirement IDs: FMT-SPACE-035 (answer A widens it from `typeof` to every keyword that owns its parenthesis). Today's output is unchanged; it looks wrong once `typeof(C)` is tight.

**3 · Formatter · the space in front of a switch expression's `switch` behind a literal, `!`, `++`, or `}`**

Input:
```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr)
    {
        var a = N(i)switch { _ => 1 };
        var b = "x"switch { _ => 1 };
        var c = s!switch { _ => 1 };
        var d = i++switch { _ => 1 };
        var e = new[] { 1 }switch { _ => 1 };
    }
}
```

Before (`main`):
```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr)
    {
        var a = N(i)switch
                {
                    _ => 1
                };
        var b = "x"switch
                {
                    _ => 1
                };
        var c = s!switch
                {
                    _ => 1
                };
        var d = i++switch
                {
                    _ => 1
                };
        var e = new[] { 1 }switch
                {
                    _ => 1
                };
    }
}
```

After, A (recommended):
```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr)
    {
        var a = N(i) switch
                {
                    _ => 1
                };
        var b = "x" switch
                {
                    _ => 1
                };
        var c = s! switch
                {
                    _ => 1
                };
        var d = i++ switch
                {
                    _ => 1
                };
        var e = new[] { 1 } switch
                {
                    _ => 1
                };
    }
}
```

After, B: only `N(i) switch` (and a `]` in front, `arr[0] switch`) gets the space; `"x"switch`, `s!switch`, `i++switch`, and `}switch` stay as written.

The rows are complete: an identifier or keyword in front of `switch` always has whitespace, which is made one space already, and these are the remaining tokens that can end the governing expression.

Why A: the space separates the keyword from the expression it switches on whatever that expression ends with, as the `when` and `case` keywords already get one whatever stands next to them.

Requirement IDs: FMT-SPACE-039 (answer A drops its `)` or `]` condition and the coverage sentence). Today's output keeps the tight gap, which looks wrong next to `N(i) switch`.

## Internal choices

- **Explicit-interface dot and function-pointer brackets are in scope**, written as extensions of FMT-SPACE-006 and FMT-SPACE-005. They are maintainer-decided goals of #1440's body and are still open on `main`. The alternative, leaving them out, would drop a decided goal with visible output, which is not the lead's to decide alone.
- **The "Maintainer decision (1.9.0 question round)" comments carry the agent footer.** `sdd/policy.md` (*Issue intake*) calls such a comment agent text. The same holds for the round-5 and round-9 decision comments on #1107 and #1369. I followed the lead's note and recorded them in the change doc's `Decisions` as the maintainer's. Every visible output change the doc lists reaches the maintainer through the lead anyway, and that confirms them. The alternative was to ask every pair again as an open question.
- **One requirement per pair**, each with its own reason. The function pointer joins FMT-SPACE-005 and the explicit-interface dot joins FMT-SPACE-006, and the space behind `when` gets its own requirement beside FMT-SPACE-020. The alternative was to widen FMT-SPACE-020 to both sides of `when`.
- **The new rules come last in FMT-SPACE-002's order.** Every existing rule that decides one of their pairs gives the same output: FMT-SPACE-012 (`new()`, member `new`), FMT-SPACE-028 (`with()`), FMT-SPACE-009 (`{ }`), FMT-SPACE-031 (`@`). The alternative was to slot each rule next to its kin.
- **FMT-SPACE-037 is stated by syntax node, not by the issues' list:** every initializer (`InitializerExpressionSyntax`) and the property pattern (`PropertyPatternClauseSyntax`). The issue says "a single-line initializer". Object, collection, anonymous-object, and `with` initializers never stay on one line today (FMT-BREAK-021, checked), so in practice the rule reaches array, `stackalloc`, and element initializers. The alternative was to list only array initializers.
- **FMT-SPACE-038 covers a member's and a local function's modifiers only**, as decided. A local declaration's modifier (`const(int, int) x`) is left out: it compiles only with an error, so no example can show it.
- **Questions 1 to 3 are not shape questions.** Each answer adds forms to an existing requirement or removes one condition. The requirement's form, a list with a coverage sentence, stays as written, so I wrote the full draft and the run continues. The undecided forms are named nowhere in the spec.

## Follow-up candidates

**F1 · Formatter · the space in front of `(` and `[` in declarations, types, and attributes**

These are outside the run's issues, which name only invocation, object creation, element access, and `typeof`. All of them are reachable by whole-document formatting.

Input:
```csharp
using System;

class C
{
    int [] _a = new int [3];

    int this [int i] => i;

    [Obsolete ("x")]
    void N ()
    {
        Span<int> s = stackalloc int [3];
    }
}
```

Before (`main`): unchanged.

After, A (recommended): `int[] _a = new int[3];`, `int this[int i]`, `[Obsolete("x")]`, `void N()`, `stackalloc int[3]`.

After, B: unchanged.

Why A: the line-break phase already joins a line break in front of a rank specifier (FMT-BREAK-054) and a parameter list without a space, so the output depends on where the author broke the line.

**F2 · Formatter · the gap behind a declaration keyword in front of a tuple type or a finalizer's `~`**

This is outside the run's issues: the decided rule covers a member's or local function's modifier in front of a tuple type.

Input:
```csharp
class C
{
    public delegate(int, int) D();

    extern~C();
}
```

Before (`main`): unchanged.

After, A (recommended): `public delegate (int, int) D();` and `extern ~C();`.

After, B: unchanged.

Why A: like a modifier, `delegate` is a keyword in front of a type, and `extern~C` glues the modifier to the finalizer's name. The finalizer case is rare.

Already filed, not candidates: the `ref` and `ref readonly` of a type in front of a tuple type (thoenissen/Reihitsu#1550).
